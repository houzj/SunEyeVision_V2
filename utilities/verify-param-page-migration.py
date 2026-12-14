#!/usr/bin/env python3
"""【线索级·口径未收敛，不可直接判定】参数页迁移完整性扫描（P 维度，2026-12-12）。

⚠️ 警告：本脚本存在已知口径问题，输出**仅供人工复核线索，不可直接判 A/B/C**：
  1. 原厂 .xaml.cs / 内联 DataTemplate 的 x:Key 与本仓承载方式对应关系复杂，"缺类"误报率高；
  2. 相似度归一未覆盖全部改名/中文注释/跨程序集搬移（如 GrayMatch 实为照搬却被判 0.53）；
  3. 修口径后 P-红 35→48，说明口径未收敛。
  **定罪必须靠人工逐项对照原厂**（见 .tmp/paudit-*.md 裁决报告），脚本只用来"找候选、不遗漏"。
  已裁决结论固化在消费层清单 §9.3 逐工具复核表，查状态读那份，不读本脚本输出。

（原始设计说明，保留供追溯：）

背景：现有黄绿红判据判的是「算法层」（Algorithm.cs/SDK头/行数/文件名），
129 工具的参数页界面层只写「由公共参数控件承载」一句带过，从未逐项判定。
今天 7 个工具 bug 全部在这个盲区：自研摊平界面/解析类、声明迁了实现没迁、
照搬一半、改名漏资源路径、继承体系不对、初始化漏项。

本脚本给出参数页 P 维度机械判据（与算法层状态并列，不混用）：
  分母 = 原厂 76 个 *ModuleControl 工程里的解析类 + UserControl
  判定三要素（每要素独立）：
    ① 原厂 UserControl 是否迁到本仓（同名类存在）
    ② 原厂解析类是否"照搬"（同名类相似度 >= 阈值；低=自研摊平嫌疑）
    ③ 该工具涉及的 Operation 是否有实现（见 verify-operation-implementations.py）
  P 状态：
    P-绿 = 三要素齐 + 相似度>=0.9（照搬）
    P-黄 = 部分齐 / 需人工裁决（相似度0.6-0.9 或 缺 UserControl 但非参数页相关）
    P-红 = 自研摊平（同名类相似度<0.6 且原厂有完整实现）/ 解析类缺失 / 关键 Operation 缺

用法: python utilities/verify-param-page-migration.py
只读扫描，输出 per-控件判定表，不自动改码。
"""
import os
import re
import difflib

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
os.chdir(ROOT)
R = 'legacy/docs/07-工具逆向/decompiled/ModuleControls'

# 归一化：去掉今天已确认的四类豁免差异（改名/语言/命名空间），只留语义
def norm(path):
    try:
        s = open(path, encoding='utf-8-sig', errors='ignore').read()
    except Exception:
        return []
    out = []
    for l in s.splitlines():
        t = l.strip()
        if not t or t.startswith('//') or t.startswith('using ') or t.startswith('/*') or t.startswith('namespace '):
            continue
        for a, b in [('SunEyeVision.DynamicObjectConfigControl', 'DynamicObjectConfigControl'),
                     ('SunEyeVision.XmlParser.ParamTab', 'Apps.XmlParser.ParamTab'),
                     ('SunEyeVision.', 'Apps.'), ('VM.', ''), ('Sev', ''), ('Vm', ''),
                     ('Microsoft.Xaml.Behaviors', 'System.Windows.Interactivity')]:
            t = t.replace(a, b)
        out.append(t)
    return out

# 本仓所有 .cs 的类名 -> 路径（取第一个）
local_cls = {}
for top in ['framework', 'controls', 'tools', 'gateway']:
    for dp, _, fns in os.walk(top):
        if 'obj' in dp.split(os.sep) or 'bin' in dp.split(os.sep):
            continue
        for f in fns:
            if not (f.endswith('.cs') or f.endswith('.xaml')):
                continue
            fp = os.path.join(dp, f)
            try:
                s = open(fp, encoding='utf-8-sig', errors='ignore').read()
            except Exception:
                continue
            for m in re.finditer(r'\bclass\s+(\w+)', s):
                local_cls.setdefault(m.group(1), fp)
            if f.endswith('.xaml'):
                for m in re.finditer(r'x:(?:Class|Key)="([^"]+)"', s):
                    k = m.group(1).split('.')[-1]
                    local_cls.setdefault(k, fp)

rows = []
for proj in sorted(os.listdir(R)):
    dp = os.path.join(R, proj)
    if not os.path.isdir(dp):
        continue
    orig_cs = []
    orig_xaml_cls = []
    for root, _, fns in os.walk(dp):
        for f in fns:
            fp = os.path.join(root, f)
            if f.endswith('.cs'):
                orig_cs.append(fp)
            elif f.endswith('.xaml'):
                try:
                    s = open(fp, encoding='utf-8-sig', errors='ignore').read()
                except Exception:
                    continue
                m = re.search(r'x:Class="([^"]+)"', s)
                if m:
                    orig_xaml_cls.append(m.group(1).split('.')[-1])

    # 解析类照搬判定（取该工程所有 cs 的平均相似度，只看本仓有同名类的）
    sims = []
    missing_cls = []
    for fp in orig_cs:
        bn = os.path.basename(fp)
        cls = bn[:-8] if bn.endswith('.xaml.cs') else bn[:-3]
        if cls in ('AssemblyInfo', 'Properties'):
            continue
        a = norm(fp)
        if len(a) < 8:
            continue
        if cls in local_cls:
            b = norm(local_cls[cls])
            sims.append(difflib.SequenceMatcher(None, a, b).ratio())
        else:
            missing_cls.append(cls)

    # UC 判定
    uc_missing = [c for c in orig_xaml_cls if c not in local_cls]
    avg = sum(sims) / len(sims) if sims else None
    if avg is None:
        p = 'P-红' if orig_cs else 'P-?'
        why = '原厂有类但本仓无可比类'
    elif avg >= 0.9 and not missing_cls and not uc_missing:
        p = 'P-绿'
        why = f'照搬(avg={avg:.2f})'
    elif avg < 0.6:
        p = 'P-红'
        why = f'自研摊平嫌疑(avg={avg:.2f})'
    else:
        p = 'P-黄'
        why = f'部分/待裁决(avg={avg:.2f})'
    if missing_cls:
        why += f' 缺类{len(missing_cls)}'
    if uc_missing:
        why += f' 缺UC{len(uc_missing)}'
    rows.append((p, proj, len(sims), avg, len(missing_cls), len(uc_missing), why))

print('== 参数页迁移完整性校验（P 维度）==')
print(f'原厂界面控件工程: {len(rows)}')
from collections import Counter
cnt = Counter(r[0] for r in rows)
for k in ['P-绿', 'P-黄', 'P-红', 'P-?']:
    print(f'  {k}: {cnt.get(k,0)}')
print('\n[P-红] 自研摊平/类缺失嫌疑（需优先复核）:')
for r in rows:
    if r[0] == 'P-红':
        print(f'  {r[1]:45s} {r[6]}')
print('\n[P-黄] 部分/待裁决:')
for r in rows:
    if r[0] == 'P-黄':
        print(f'  {r[1]:45s} {r[6]}')
