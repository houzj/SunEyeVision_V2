# -*- coding: utf-8 -*-
"""第 4 步：平台契约覆盖守卫（B0）。

检查三件事，任一不通过则退出码 1：
  V1  入口「返回成功但没有任何动作」：无 backend/宿主/FTP/门面 调用、
      无 Marshal/指针/出参赋值，且不在已登记的语义等价清单里。
      —— 这类入口是「假成功」，调用方以为成功却拿不到数据。
  V2  入口显式 NotSupported，但 sdk-ledger 把它标成 实现 / 等价 / 语义等价。
  V3  sdk-ledger 标为「实现」的导出，在 NativeMethods 里找不到同名入口。

信息项（不影响退出码）：
  台账中 缺 / 待核 / 部分 的数量，供分批销账时看进度。

用法：
  python utilities/ExportLedger/4_check_coverage.py            # 常规检查
  python utilities/ExportLedger/4_check_coverage.py --strict   # 终态验收：待核/缺/部分 必须为 0
  python utilities/ExportLedger/4_check_coverage.py --file <cs>  # 对指定文件检查（自测用）
"""
import io
import os
import re
import sys

NATIVES = 'framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/NativeMethods.cs'
SDK_LEDGER = 'docs/07-工具逆向/native/sdk-ledger.tsv'

# 已登记的语义等价空操作（同进程无对端/无对象，依据写在平台能力对照总表）
SEMANTIC_NOOP = {
    'IMVS_SetServerReadyEvent',        # 同进程加载返回即就绪，无独立服务端
    'IMVS_NotifyLoadSolutionEnd',      # 无对端需要「客户端已加载完」通知
    'IMVS_VersionUpgradeFlag',         # 方案容器自带 SchemaVersion，无升级标记对象
    'IMVS_ReleaseUIParamData',         # 界面参数在模块对象上，无跨模块临时缓存
    'IMVS_CheckDataEncryptByDongle',   # 不接加密狗，检查恒通过
    'IMVS_CheckPassword',              # 本产品方案文件不带密码，恒定通过
}

# 已登记的「显式不支持」（形态外/范围外/挂起），必须与台账口径一致
REGISTERED_NOT_SUPPORTED = {
    'IMVS_GetDataForExportOperator',
    'IMVS_CheckServerPasswordStatus', 'IMVS_SetServerPassword', 'IMVS_ModifyServerPassword',
    'IMVS_GetEncryptionFromDongle', 'IMVS_DataEncryptByDongle', 'IMVS_DataDecryptByDongle',
    'IMVS_GetDongleSeries', 'IMVS_PF_GetDongleAuthority',
    'IMVS_SetFilePathFromWindows', 'IMVS_GenerateFileToWindows',
    'IMVS_StartupSevFrontendWindowOnLinux', 'IMVS_StartupVmFrontendWindowOnLinux',
    'IMVS_PF_SetImageData3D',
    # 原厂该入口自身就是 NOT_SUPPORT 空壳（05300_180644f30:9 只有一句 return -0x1ffffff9），
    # 本方按同码返回即为对齐，不是「能力缺失」。
    'IMVS_SaveData',
}

CALL_RE = re.compile(r'(?:SevPlatformHost|backend|FtpClient|NativeMethods|ImvsPlatformSDK_API)\.\w+\(|return\s+IMVS_\w+\(')
ACTION_RE = re.compile(r'Marshal\.|AllocHGlobal|GCHandle|StructureToPtr|PtrToStructure|\.Copy\(')
ASSIGN_RE = re.compile(r'\b\w+\.\w+\s*=\s*[^=]')


def strip_comments(text):
    return re.sub(r'//[^\n]*', '', text)


def entry_bodies(path):
    src = io.open(path, encoding='utf-8-sig').read()
    out = []
    for seg in re.split(r'(?=public static \w+ IMVS_)', src)[1:]:
        m = re.match(r'public static \w+ (IMVS_\w+)', seg)
        if not m:
            continue
        end = seg.find('\n\t}\n')
        body = seg[:end] if end > 0 else seg
        out.append((m.group(1), strip_comments(body)))
    return out


def is_not_supported(body):
    # 兼容本仓两种写法：方法名 NotSupported，以及常量 IMVS_EC_NOT_SUPPORT。
    return bool(re.search(r'return\s+\w*\.?NotSupported|return\s+[^;]*NOT_SUPPORT|return\s+[^;]*不支持', body))


def main():
    strict = '--strict' in sys.argv
    target = NATIVES
    for i, a in enumerate(sys.argv):
        if a == '--file' and i + 1 < len(sys.argv):
            target = sys.argv[i + 1]
    if not os.path.isfile(target):
        print('[FAIL] 找不到 %s' % target)
        return 1

    bodies = entry_bodies(target)
    v1, v2 = [], []
    for name, body in bodies:
        has_call = bool(CALL_RE.search(body))
        has_action = bool(ACTION_RE.search(body)) or bool(ASSIGN_RE.search(body))
        ns = is_not_supported(body)
        if ns:
            if name not in REGISTERED_NOT_SUPPORTED:
                v1.append((name, '返回 NotSupported 但未登记为形态外/挂起'))
            continue
        if not (has_call or has_action):
            if name not in SEMANTIC_NOOP:
                v1.append((name, '无任何动作却返回成功（假成功）'))
        if name in SEMANTIC_NOOP:
            continue

    ledger = {}
    if os.path.isfile(SDK_LEDGER):
        for line in io.open(SDK_LEDGER, encoding='utf-8'):
            f = line.rstrip('\n').split('\t')
            if len(f) >= 6 and f[1].startswith('IMVS_'):
                ledger[f[1]] = f[5]

    for name, body in bodies:
        if not is_not_supported(body):
            continue
        st = ledger.get(name)
        if st in ('实现', '等价', '语义等价（空操作）'):
            v2.append((name, st))

    v3 = []
    names = {n for n, _ in bodies}
    for name, st in ledger.items():
        if st == '实现' and name not in names:
            v3.append((name, st))

    counts = {}
    for st in ledger.values():
        counts[st] = counts.get(st, 0) + 1

    print('入口数: %d' % len(bodies))
    print('台账: 缺 %d / 待核 %d / 部分 %d / 实现 %d / 等价 %d'
          % (counts.get('缺', 0), counts.get('待核', 0), counts.get('部分', 0),
             counts.get('实现', 0), counts.get('等价', 0)))

    if v1:
        print('\n[V1] 假成功或未登记的不支持（%d 项）：' % len(v1))
        for n, why in sorted(v1):
            print('  %-52s %s' % (n, why))
    if v2:
        print('\n[V2] 标为不支持但台账判为有实现（%d 项）：' % len(v2))
        for n, st in sorted(v2):
            print('  %-52s 台账=%s' % (n, st))
    if v3:
        print('\n[V3] 台账判为实现但代码无入口（%d 项）：' % len(v3))
        for n, st in sorted(v3):
            print('  %-52s 台账=%s' % (n, st))

    failed = bool(v1 or v2 or v3)
    if strict:
        gap = counts.get('缺', 0) + counts.get('待核', 0) + counts.get('部分', 0)
        if gap:
            print('\n[STRICT] 台账仍有 %d 项未收口（缺/待核/部分）' % gap)
            failed = True

    print('\n结论: %s' % ('FAIL' if failed else 'PASS'))
    return 1 if failed else 0


if __name__ == '__main__':
    sys.exit(main())
