#!/usr/bin/env python3
"""ROI 初始化实现完整性机械校验（2026-12-12 用户确立）。

背景：线线测量形状栏空白的根因——原厂每个工具的 XxxParam 构造函数里
new RoiManager(this,"RoiType",...) 强制建立 ROI 参数；本仓迁移成 OnModuleCreated
可选空钩子，L2L 没重写导致服务端参数表无 RoiType 键，GetBinaryData 抛 E0000001，
形状栏无按钮。这类遗漏静态 diff（XML 哈希/代码逐行）看不出来，必须机器校验。

口径：有 ROI 声明（AlgorithmTab.xml 含 ROISelecter/ROISelecter_Com）的工具，
其 tools/<项目>/*.cs 必须包含任一 ROI 初始化写法，否则判缺。

认可的初始化写法（本仓实际存在的全部形态）：
  SetDefaultRoi / SetDrawRoi / SetBinaryParamDefault / WriteBinaryParam
  SevRoiCodec.BuildEntry / BuildDefaultDoubleBox / EnsureEmptyExternRoi
  new.*RoiManager / SetRoiDefault / InitRoi

用法: python utilities/verify-roi-init.py
退出码 0 = 无遗漏；1 = 有工具缺 ROI 初始化（构建门禁应拦）。
"""
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
os.chdir(ROOT)

INIT_PATTERNS = [
    'SetDefaultRoi', 'SetDrawRoi', 'SetBinaryParamDefault', 'WriteBinaryParam',
    'BuildEntry', 'BuildDefaultDoubleBox', 'EnsureEmptyExternRoi',
    'RoiManager', 'InitRoi', 'SetRoiDefault', 'SetRoi',
]
ROI_DECL = ('ROISelecter', 'RoiSelecter', 'RoiSelecterCombine')


def mod_name_from_project(proj_path, proj_dir):
    """从 csproj 的 AssemblyName 取模块名（去掉尾部 Cs）。"""
    try:
        text = open(proj_path, encoding='utf-8-sig').read()
    except Exception:
        return None
    m = re.search(r'<AssemblyName>([^<]+)', text)
    if not m:
        return None
    an = m.group(1).strip()
    return an[:-2] if an.endswith('Cs') else an


# 1) modules/ 下所有带 ROI 声明的模块
roi_mods = {}
for cat in os.listdir('modules'):
    cp = os.path.join('modules', cat)
    if not os.path.isdir(cp):
        continue
    for mod in os.listdir(cp):
        mp = os.path.join(cp, mod)
        if not os.path.isdir(mp):
            continue
        for f in os.listdir(mp):
            if not f.endswith('AlgorithmTab.xml'):
                continue
            try:
                s = open(os.path.join(mp, f), encoding='utf-8-sig', errors='ignore').read()
            except Exception:
                continue
            if any(k in s for k in ROI_DECL):
                roi_mods[mod] = os.path.join(mp, f)
                break

# 2) tools/ 项目 -> 模块名 + 是否含 ROI 初始化写法
tool_by_mod = {}
for d in os.listdir('tools'):
    if not d.startswith('SunEyeVision.Tool.'):
        continue
    p = os.path.join('tools', d)
    proj = os.path.join(p, d + '.csproj')
    if not os.path.exists(proj):
        continue
    mod = mod_name_from_project(proj, p)
    if not mod:
        continue
    all_cs = ''
    for f in os.listdir(p):
        if f.endswith('.cs'):
            try:
                all_cs += open(os.path.join(p, f), encoding='utf-8-sig', errors='ignore').read()
            except Exception:
                pass
    tool_by_mod[mod] = {
        'dir': d,
        'has_init': any(pat in all_cs for pat in INIT_PATTERNS),
    }

# 3) 差集：有 ROI 声明却无初始化
missing = []
for mod, decl in sorted(roi_mods.items()):
    ti = tool_by_mod.get(mod)
    if ti is None:
        # 没有对应工具项目：可能是未迁工具，单列（不算工具层 bug，但要登记）
        missing.append((mod, '无对应工具项目', decl))
    elif not ti['has_init']:
        missing.append((mod, ti['dir'] + ' 无任何 ROI 初始化写法', decl))

print('== ROI 初始化完整性校验 ==')
print(f'有 ROI 声明的模块: {len(roi_mods)}')
print(f'可对应工具项目: {len([m for m in roi_mods if m in tool_by_mod])}')
print(f'缺 ROI 初始化: {len(missing)}')
for mod, why, decl in missing:
    print(f'  [缺] {mod}: {why}')
    print(f'       声明: {decl}')

if missing:
    print('\n结论: 存在遗漏，构建应拦截。')
    sys.exit(1)
print('\n结论: 全部有 ROI 初始化的工具均已覆盖，无遗漏。')
sys.exit(0)
