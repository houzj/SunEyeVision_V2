# -*- coding: utf-8 -*-
"""第 5 步：消费方使用矩阵（检查消费方是否绕开平台能力自己实现）。

解决「只看注释会不会漏掉消费方」的问题：不靠代码自述，靠两种锚枚举。

  锚 A  平台内部符号 → 消费层引用。
        消费层（controls/host/tools）引用 SevEngineWorld / SevCorePlatformBackend /
        SevPlatformStateStore / SevDynamicParamStore / SevModuleResultCache /
        SevSolutionFileStore / SevSolutionPackageCodec / SevExecutionEngine 等内部类型，
        说明它在直接操作平台内部状态，属绕过候选。允许的例外只有宿主组装根。

  锚 B  平台入口 → 消费方调用点。
        以 sdk-ledger.tsv 的 SDK 家族为行，统计消费层里
        ① 直接写 IMVS_* 入口名的调用点；② 调托管门面的调用点（ModuleManager.X 等）。
        某个家族「功能在用但两个计数都是 0」= 一定有别的实现路径，必须人工判定。

输出：docs/07-工具逆向/native/consumer-matrix.tsv（家族 / 入口数 / 直连 / 门面 / 内部引用 / 判定列留空）
退出码：锚 A 出现未登记例外时返回 1，作为「新增绕过」的守卫。
"""
import collections
import io
import os
import re
import sys

SDK_LEDGER = 'docs/07-工具逆向/native/sdk-ledger.tsv'
OUT_TSV = 'docs/07-工具逆向/native/consumer-matrix.tsv'
CONSUMER_ROOTS = ['controls', 'host', 'tools']

# 消费层不得直接引用的平台内部符号 → 允许的例外（相对路径前缀, 说明）
INTERNAL = {
    'SevCorePlatformBackend': [],
    'SevPlatformHostBackend': ['host/SunEyeVision/Startup/Program.cs'],
    'SevEngineWorld': [],
    'SevEngineModule': [],
    'SevPlatformStateStore': [],
    'SevDynamicParamStore': [],
    'SevModuleResultCache': [],
    'SevSolutionFileStore': [],
    'SevSolutionPackageCodec': [],
    'SevExecutionEngine': [],
    'SevExecutionRecord': [],
}

# 托管门面方法 → SDK 家族（人工归类，落到 sdk-ledger.tsv 的家族名；
# 未列出的门面调用会进「未归类」行，提醒补表，不静默丢弃）
FACADE = {
    'SetParamValue': '参数读写', 'GetParamValue': '参数读写',
    'SetParamList': '参数读写', 'GetParamList': '参数读写',
    'SetBinaryData': '参数读写', 'GetBinaryData': '参数读写',
    'SetUIParamValue': '参数读写', 'GetUIParamValueByKey': '参数读写',
    'QueryModuleHistoryResult': '结果与回调', 'ReleaseModuleHistoryResult': '结果与回调',
    'ClearModuleHistoryResult': '结果与回调', 'SetReportModuleResult': '结果与回调',
    'RegisterResultCallBack': '结果与回调', 'UnRegister': '结果与回调', 'Register': '结果与回调',
    'Execute': '执行控制', 'ExecuteOnce': '执行控制', 'StopExecute': '执行控制',
    'SelfExecuteOneModule': '执行控制',
    'CheckSolution': '方案', 'CheckPassword': '方案', 'SaveSolution': '方案',
    'LoadSolution': '方案', 'GetSolutionPath': '方案',
    'AddOneModule': '模块与流程', 'AddOneModuleWithProcId': '模块与流程',
    'CloseOneModule': '模块与流程', 'AddOneProcess': '模块与流程',
    'DeleteOneProcess': '模块与流程', 'GetFirstLayerModuleTree': '模块与流程',
    'GetAllProcessList': '模块与流程', 'AddGroupSonModule': '模块与流程',
    'AddDynamicParam': '参数读写', 'AddDynamicParamRelation': '参数读写',
    'DeleteDynamicParam': '参数读写', 'GetDynamicParamRelationByKey': '参数读写',
    'GetAllDynamicParam': '参数读写',
    'SetGroupIOReportMode': '平台信息与配置', 'GetGlobalConfig': '平台信息与配置',
    'SetGlobalConfig': '平台信息与配置', 'GetAutoLoadSolution': '平台信息与配置',
    'SetAutoLoadSolution': '平台信息与配置', 'SetAutoSaveSolState': '平台信息与配置',
    'StartGlobalScript': '全局脚本', 'OpenGlobalScriptInteface': '全局脚本',
    'SetModuleResultBuffer': '内存与缓冲', 'GetSetProcedureReentrant': '平台信息与配置',
    'SetVarReportState': '结果与回调', 'GetEncryptionFromDongle': '授权与密码',
    'GetLoginUser': '授权与密码', 'GetTechCode': '授权与密码',
    'GetOperatorCode': '授权与密码', 'GetAdminCode': '授权与密码',
    'SetAdminEnable': '授权与密码', 'SetTechEnable': '授权与密码',
    'SetOperatorEnable': '授权与密码',
    'OpenImportDialog': '模块与流程', 'CheckLocalVariableModule': '模块与流程',
    'GlobalGetParams': '全局脚本', 'IsAutoLoad': '平台信息与配置',
    # 2026-12-06 首轮跑出的未归类项，按门面职责补入
    'DeleteDynamicParamRelation': '参数读写', 'GetBindGlobalVarParam': '参数读写',
    'ModifyDynamicParam': '参数读写',
    'CheckDataEncryptByDongle': '授权与密码', 'DataEncryptByDongle': '授权与密码',
    'DataDecryptByDongle': '授权与密码', 'MakeServerReportDongleInfo': '授权与密码',
    'LightSaveSolutionEx': '方案',
    'GetCustomOutputSubscribeInfo': '结果与回调', 'EnableCallBackModuResult': '结果与回调',
    'ShieldModuleCbResult': '结果与回调',
    'GetGroupIOReportMode': '平台信息与配置', 'GetProcessOrInfo': '平台信息与配置',
    'GetProcedureRunPolicy': '平台信息与配置', 'SetProcedureRunPolicy': '平台信息与配置',
    'SetSetProcedureReentrant': '平台信息与配置',
    'GetProcedureWaitTime': '平台信息与配置', 'SetProcedureWaitTime': '平台信息与配置',
    'GetMaxModuleNum': '平台信息与配置', 'SetMaxModuleNum': '平台信息与配置',
    'GetPlatformDetailedInfo': '平台信息与配置',
    'GetAutoSaveSolState': '平台信息与配置', 'bIsThirdSoftwareRun': '平台信息与配置',
    'GetContinousRunInterval': '执行控制', 'SetContinousRunInterval': '执行控制',
    'GetModuleResultBuffer': '内存与缓冲',
    'GetSaveImageModuBigFile': '文件与传输', 'SetSaveImageModuBigFile': '文件与传输',
    'GlobalScriptStartRunOnce': '全局脚本', 'GlobalScriptStartContinueRun': '全局脚本',
    'GlobalScriptStopRun': '全局脚本',
    'DestoryHandle': '句柄与初始化',
    # 2026-12-06 二轮：按调用上下文归类（PreProData 取模块结果，导出弹窗属文件导出）
    'PreProData': '结果与回调',
    'OpenExportDialogNotifyError': '文件与传输',
    'GlobalSetParams': '全局脚本',
}

ENTRY_RE = re.compile(r'\bIMVS_(?:PF_)?[A-Za-z0-9_]+\b')
FACADE_RE = re.compile(r'\b(m[A-Za-z]+Manager)\.([A-Za-z0-9_]+)\s*\(')


def read_sdk_families():
    families = collections.OrderedDict()
    with io.open(SDK_LEDGER, encoding='utf-8') as f:
        for line in f:
            if not line.strip():
                continue
            cols = line.rstrip('\n').split('\t')
            if len(cols) < 6:
                continue
            entry, family = cols[1], cols[4]
            families.setdefault(family, []).append(entry)
    return families


def iter_consumer_files():
    for root in CONSUMER_ROOTS:
        for dirpath, dirnames, filenames in os.walk(root):
            rel = dirpath.replace(os.sep, '/')
            if '/obj' in rel or '/bin' in rel:
                dirnames[:] = []
                continue
            for name in filenames:
                if name.endswith('.cs'):
                    yield os.path.join(dirpath, name).replace(os.sep, '/')


def main():
    families = read_sdk_families()
    direct = collections.Counter()
    facade = collections.Counter()
    unclassified = collections.Counter()
    internal_hits = collections.defaultdict(list)

    for path in iter_consumer_files():
        try:
            text = io.open(path, encoding='utf-8', errors='replace').read()
        except OSError:
            continue
        stripped = re.sub(r'//[^\n]*', '', text)

        for match in ENTRY_RE.finditer(stripped):
            name = match.group(0)
            for family, entries in families.items():
                if name in entries:
                    direct[family] += 1
                    break

        for match in FACADE_RE.finditer(stripped):
            method = match.group(2)
            family = FACADE.get(method)
            if family:
                facade[family] += 1
            else:
                unclassified[method] += 1

        for symbol in INTERNAL:
            for hit in re.finditer(r'\b' + symbol + r'\b', stripped):
                line = stripped.count('\n', 0, hit.start()) + 1
                allowed = any(path.startswith(prefix) for prefix in INTERNAL[symbol])
                internal_hits[symbol].append((path, line, allowed))

    rows = []
    for family, entries in families.items():
        bad = [(p, l) for sym in internal_hits for (p, l, ok) in internal_hits[sym] if not ok]
        rows.append((family, len(entries), direct[family], facade[family], len(bad), '待判定'))

    with io.open(OUT_TSV, 'w', encoding='utf-8', newline='\n') as f:
        f.write('家族\t入口数\t直连IMVS\t托管门面\t内部引用\t人工判定\n')
        for row in rows:
            f.write('\t'.join(str(x) for x in row) + '\n')
        for method, count in sorted(unclassified.items(), key=lambda x: -x[1]):
            f.write('未归类\t0\t0\t%d\t0\t门面方法 %s 未归类\n' % (count, method))

    print('消费方使用矩阵：%s' % OUT_TSV)
    print('家族数 %d，直连 IMVS 命中 %d，托管门面命中 %d，未归类门面方法 %d'
          % (len(families), sum(direct.values()), sum(facade.values()), len(unclassified)))

    bypass = [(sym, p, l) for sym in internal_hits for (p, l, ok) in internal_hits[sym] if not ok]
    if bypass:
        print('锚 A 未登记绕过 %d 处：' % len(bypass))
        for sym, p, l in bypass:
            print('  %s  %s:%d' % (sym, p, l))
        return 1
    print('锚 A 通过：消费层没有直接引用平台内部符号（允许的宿主组装根除外）')

    empty = [r for r in rows if r[2] == 0 and r[3] == 0]
    if empty:
        print('待人工确认（该家族消费层两个计数都为 0，需判断是真没人用还是另有实现）：')
        for family, entries, d, fc, bad, _ in empty:
            print('  %s（%d 个入口）' % (family, entries))
    return 0


if __name__ == '__main__':
    sys.exit(main())
