# -*- coding: utf-8 -*-
"""第 2b 步：逐项判定 iMVS-6000PlatformSDK.dll 的 312 个导出在本方的承载状态。

状态口径与本方「平台能力迁移对照总表」保持一致，避免两处数字互相矛盾：
  实现               有托管入口且转出到后端/宿主
  等价               能力由其它入口/层承担（命名差、版本/编码/跨进程变体）
  语义等价（空操作）   同进程无对端/无对象，保留空实现并已登记依据
  不实现（形态外）     服务端密码 3 项 + 导出算子私有格式 1 项
  已挂起             加密狗 5 + 跨机/Linux 3 + 3D 1（按用户决定本次不接入）
  缺                 全仓无对应能力
  待核               未逐项验证

输入：docs/07-工具逆向/native/iMVS-6000PlatformSDK/functions.tsv
      framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/NativeMethods.cs
输出：docs/07-工具逆向/native/sdk-ledger.tsv
运行顺序：1 → 2 → 2b → 3
"""
import io, os, re, collections

SDK_DIR = 'docs/07-工具逆向/native/iMVS-6000PlatformSDK'
NATIVES = 'framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/NativeMethods.cs'
OUT = 'docs/07-工具逆向/native/sdk-ledger.tsv'
FULL_PSEUDO = '.testdata/rea/imvs6000-pseudocode'

SEMANTIC = {
    'IMVS_SetServerReadyEvent', 'IMVS_NotifyLoadSolutionEnd', 'IMVS_VersionUpgradeFlag',
    'IMVS_ReleaseUIParamData', 'IMVS_CheckDataEncryptByDongle',
}
NOTIMPL = {
    'IMVS_CheckServerPasswordStatus', 'IMVS_SetServerPassword', 'IMVS_ModifyServerPassword',
    'IMVS_GetDataForExportOperator',
}
SUSPENDED = {
    # 加密狗 5
    'IMVS_GetEncryptionFromDongle', 'IMVS_DataEncryptByDongle', 'IMVS_DataDecryptByDongle',
    'IMVS_GetDongleSeries', 'IMVS_PF_GetDongleAuthority',
    # 跨机 / Linux 3
    'IMVS_SetFilePathFromWindows', 'IMVS_GenerateFileToWindows',
    'IMVS_StartupVmFrontendWindowOnLinux', 'IMVS_StartupSevFrontendWindowOnLinux',
    # 3D 1
    'IMVS_PF_SetImageData3D',
}

OVERRIDE = {
    'IMVS_ReportData': ('等价', 'GlobalScript/PlatformSDKApi → 后端 TryReportGlobalScriptData'),
    'IMVS_SetVmRepAddr4GlobalScript': ('等价', 'GlobalScript/PlatformSdkFunction（单进程无需真实地址）'),
    'IMVS_ExportModuleData': ('等价', 'IMVS_GetModuleExportData / IMVS_ExportMultiModuleData'),
    'IMVS_ExecuteOnceOneModule': ('等价', 'IMVS_SelfExecuteOneModule / IMVS_SyncSelfExecuteOneModule'),
    'IMVS_SyncExecuteOne': ('等价', 'IMVS_PF_ExecuteOnceEX_V30'),
    'IMVS_SyncExecuteOne_V30': ('等价', 'IMVS_PF_ExecuteOnceEX_V30'),
    'IMVS_SyncExecuteOnceEX_V30': ('等价', 'IMVS_PF_ExecuteOnceEX_V30'),
    'IMVS_GetLoadProgress': ('实现', 'SevPlatformHost.GetLoadProgress：本方加载同步完成，返回 100'),
    'IMVS_GetSaveProgress': ('实现', 'SevPlatformHost.GetSaveProgress：本方保存同步完成，返回 100'),
    'IMVS_PF_GetLoadProgress': ('实现', '同 IMVS_GetLoadProgress（原厂 05248_180641f10）'),
    'IMVS_PF_GetSaveProgress': ('实现', '同 IMVS_GetSaveProgress（原厂 05245_180641c40）'),
    'IMVS_ExportMultiProcess': ('不实现（形态外）', '仅原生导出：全盘扫托管程序集零命中（名字只出现在 iMVS-6000PlatformSDK.dll 导出表），纯 C# 侧无消费者；导出侧发送函数 FUN_1806985c0 反编译为空'),
    'IMVS_ImportMultiProcess': ('不实现（形态外）', '仅原生导出：托管程序集零命中，纯 C# 侧无消费者；载荷已取证（1115，05930_180699500:104），多流程容器格式未取证'),
    'IMVS_QueryCurrentModuleResult': ('等价', '与历史结果查询同一函数 FUN_18069e010，nIndex 固定 0、nRequestNum 固定 1（05970_1806a97a0:22）'),
    'IMVS_RegisterResultCallBack4Object': ('实现', 'SevPlatformHost.RegisterResultCallBack4Object：独立槽位 + 同一结构体二次回调，原厂 05853_1806777e0'),
    'IMVS_SaveData': ('不实现（形态外）', '原厂该入口本身即 NOT_SUPPORT 空壳（05300_180644f30:9），本方同码返回'),
    'IMVS_SetGlobalEncoding': ('实现', 'SevPlatformHost.SetGlobalEncoding：原厂 05540_180652da0 为纯赋值，本方保存该值'),
    'IMVS_SetServerPath': ('实现', 'SevPlatformHost.SetServerPath：原厂 05539_180652d90 存全局串，本方保存并供连接使用'),
    'IMVS_DeleteProcRelated': ('实现', 'SevPlatformHost.DeleteProcRelated：原厂服务端 case 0x458 无处理只回 0xE0000007，本方同码（02119:8873）'),
    'IMVS_GetProcRelatedInfo': ('实现', 'SevPlatformHost.GetProcRelatedInfo：原厂 case 0x459 同样回 0xE0000007（02119:13621）'),
    'IMVS_SetProcRelatedWithGlobal': ('实现', 'SevPlatformHost.SetProcRelatedWithGlobal：原厂 case 0x457 无处理只回 0xE0000007，本方同码（02119:8873）'),
    'IMVS_DestroyHandleWithServer': ('实现', 'IMVS_DestroyHandleWithServer：原厂 05537_180652b70 校验句柄后回收，本方句柄同源'),
    'IMVS_PF_GetProcessWorkStatus': ('实现', 'SevPlatformHost.GetProcessWorkStatus：本地读与推送同源的状态表，模式 2 走命令 1054（05290_1806445d0 / 05925_180696cc0）'),
    'IMVS_PF_GetModulesByProcessId': ('不实现（形态外）', '原生插件接口：托管程序集（VM.PlatformSDKCS 及工具层）零命中，纯 C# 侧无消费者；输出结构已定 = IMVS_PF_MODULE_INFO（840 字节，头文件 iMVS-6000PlatformSDKC.h），取数同 IMVS_GetModuleListInProcess（FUN_1806706f0 612 字节元素），转换见 04933_180620cc0:103'),
    'IMVS_PF_GetModulesByProcessId_U': ('不实现（形态外）', '同上；flag=1 走另一套字段拷贝（04933_180620cc0:120-160），输出仍是 840 字节 IMVS_PF_MODULE_INFO；托管侧零消费者'),
    'IMVS_PF_GetCallBackModuResStatus': ('实现', 'SevPlatformHost.GetCallBackModuResStatus：本地读结果上报开关，模式 2 走命令 1039 取第 3 段（05263_180642d50 / 05859_1806780b0）'),
    'IMVS_PF_FilterCallBackResult': ('不实现（形态外）', '原生插件接口：托管程序集零命中；原厂实现是纯本地缓存（不发命令），需先定 IMVS_PF_FILTER_CONDITION 结构（0xa3e0 = 327x128+96），无 C# 消费者'),
    'IMVS_PF_GetProcedureShieldStatus': ('等价', '与 IMVS_GetProcedureShieldGlobalCtrl 同实现（原厂同落 FUN_180674330）'),
    'IMVS_PF_GetCameraConnectStatus': ('不实现（形态外）', '原生插件接口：托管程序集零命中；相机链在工具层（GlobalCameraModule/CameraModule），平台侧只透传'),
    'IMVS_PF_SetAllCameraCheckParam': ('实现', 'SevPlatformHost.SetAllCameraCheckParam：取全部模块，对 GlobalCameraModule/CameraModule 写 CheckCameraOpened=""（04990_180630e10；常量 DAT_180aab591 为空串）'),
    'IMVS_CheckPassword': ('实现', '本方无密码能力，恒定通过（与原方入口统计口径一致）'),
    'IMVS_PF_CheckPassword': ('等价', 'IMVS_CheckPassword（方案文件不带密码，恒定通过）'),
    'IMVS_PF_CtrlShieldProcess': ('等价', 'IMVS_ShieldProcess / CtrlCallBackModuResult'),
    'IMVS_PF_SetContinousExecuteInterval': ('等价', 'IMVS_SetContinousRunInterval'),
    'IMVS_PF_SetContinousExecuteInterval_V30': ('等价', 'IMVS_SetContinousRunInterval_V30'),
    'IMVS_PF_SyncLoadSolution': ('等价', 'IMVS_LoadSolution（同步）'),
    'IMVS_PF_SyncSaveSolution': ('等价', 'IMVS_SaveSolution（同步）'),
    'IMVS_PF_MakeModulesPrepared': ('等价', 'IMVS_MakeModulesPrepared'),
    'IMVS_PF_ImportModuleData': ('等价', 'IMVS_ImportModuleData'),
    'IMVS_PF_ExportProcess': ('等价', 'IMVS_ExportProcess / IMVS_SyncExportProcess'),
    'IMVS_PF_DeleteOneProcess': ('等价', 'IMVS_DeleteOneProcess'),
    'IMVS_PF_CloseSolution': ('等价', 'IMVS_CloseSolution'),
    'IMVS_PF_ShowModuleInterface': ('等价', '宿主内直接打开模块参数页（无跨进程嵌入需求）'),
    'IMVS_PF_GetBuildVersion': ('等价', 'IMVS_GetBuildVersion'),
    'IMVS_PF_GetSolutionVersion': ('等价', 'IMVS_GetSolutionVersion'),
    'IMVS_PF_GetSolutionPath': ('等价', 'IMVS_GetSolutionPath'),
    'IMVS_PF_GetParamValue': ('等价', 'IMVS_GetParamValue'),
    'IMVS_PF_SetParamValue': ('等价', 'IMVS_SetParamValue'),
    'IMVS_PF_GetBinaryData': ('等价', 'IMVS_GetBinaryData'),
    'IMVS_PF_SetBinaryData': ('等价', 'IMVS_SetBinaryData'),
    'IMVS_PF_GetBinaryDataLength': ('等价', 'IMVS_GetBinaryLength'),
    'IMVS_PF_GetParamList': ('等价', 'IMVS_GetParamList'),
    'IMVS_PF_SetParamList': ('等价', 'IMVS_SetParamList'),
    'IMVS_PF_ExecuteOnce': ('等价', 'IMVS_ExecuteOnce'),
    'IMVS_PF_ExecuteOnce_V30': ('等价', 'IMVS_ExecuteOnce_V30'),
    'IMVS_PF_ContinousExecute': ('等价', 'IMVS_ContinousRunStart'),
    'IMVS_PF_ContinousExecute_V30': ('等价', 'IMVS_ContinousRunStart_V30'),
    'IMVS_PF_StopExecute': ('等价', 'IMVS_StopExecute'),
    'IMVS_PF_StopExecute_V30': ('等价', 'IMVS_StopExecute_V30'),
    'IMVS_PF_GetAllModuleList': ('等价', 'IMVS_GetAllModuleList'),
    'IMVS_PF_GetAllProcessList': ('等价', 'IMVS_GetAllProcessList'),
    'IMVS_PF_RegisterResultCallBack': ('等价', 'IMVS_RegisterOutputPlatformInfoCallBack'),
    'IMVS_PF_RegisterResultCallBack_U': ('等价', 'IMVS_RegisterOutputPlatformInfoCallBack（_U 编码变体）'),
    'IMVS_PF_RegisterResultCallBack_V30_U': ('等价', 'IMVS_RegisterOutputPlatformInfoCallBack（_V30_U 变体）'),
    'IMVS_PF_RegisterResultCallBack_V32_U': ('等价', 'IMVS_RegisterOutputPlatformInfoCallBack_V32（_V32_U 变体）'),
    'IMVS_PF_RegisterResultCallBack4CS_U': ('等价', 'IMVS_RegisterOutputPlatformInfoCallBack（4CS_U 变体）'),
    'IMVS_PF_RegisterResultCallBack4CS_V32_U': ('等价', 'IMVS_RegisterOutputPlatformInfoCallBack_V32（4CS_V32_U 变体）'),
    'IMVS_PF_RegisterResultCallBack_V30': ('等价', 'IMVS_RegisterOutputPlatformInfoCallBack'),
    'IMVS_PF_RegisterResultCallBack_V32': ('等价', 'IMVS_RegisterOutputPlatformInfoCallBack_V32'),
    'IMVS_PF_AttachFrontedWnd': ('不适用', '宿主窗口依附：本产品为单一桌面应用，无被依附方'),
    'IMVS_PF_AttachSonFrontedWnds': ('不适用', '同上（子窗口组）'),
    'IMVS_PF_UnAttachFrontedWnd': ('不适用', '同上'),
    'IMVS_PF_UnAttachSonFrontedWnds': ('不适用', '同上'),
    'IMVS_PF_ScreenFrontedWnd': ('不适用', '截屏前置窗口，宿主嵌入形态专用'),
    'IMVS_PF_ShowVisionMaster': ('不适用', '外部拉起/显示主程序：本产品自身即宿主'),
    'IMVS_PF_StartVisionMaster': ('不适用', '同上'),
    'IMVS_PF_CloseVisionMaster': ('不适用', '同上'),
    'IMVS_PF_GetVisionMasterShowStatus': ('不适用', '同上'),
}


KEYS = [
    ('授权与密码', ['Dongle', 'Password', 'Encrypt', 'Decrypt']),
    ('进度', ['Progress']),
    ('流程关联', ['ProcRelated']),
    ('全局脚本', ['GlobalScript']),
    ('文件与传输', ['Ftp', 'FilePath', 'FileToWindows', 'SaveImageModuBigFile']),
    ('UI 与宿主嵌入', ['FrontedWnd', 'FrontendWindow', 'VisionMaster', 'ModuleInterface', 'Screen']),
    ('内存与缓冲', ['Memory', 'BufferNodeNum', 'ResultBuffer', 'DeepCopy']),
    ('结果与回调', ['Result', 'CallBack', 'Callback', 'Report', 'Select', 'Subscribe',
                    'CustomOutput', 'ModuError', 'InnerError']),
    ('执行控制', ['Execute', 'Continous', 'Stop', 'RunModule']),
    ('方案', ['Solution', 'AutoLoad', 'AutoSave', 'SaveData', 'SolModify', 'LightSave']),
    ('参数读写', ['Param', 'Binary']),
    ('模块与流程', ['Module', 'Process', 'Procedure', 'Group', 'Loop', 'ModuId', 'ModuName', 'ProcName', 'ModuDisplayName']),
    ('图像与输入', ['Input', 'Image', 'Camera']),
    ('句柄与初始化', ['Handle', 'Initialize']),
    ('平台信息与配置', ['Version', 'Info', 'Encoding', 'ServerPath', 'ServerReady', 'Interval', 'MaxModuleNum',
                        'ObjectLimits', 'GlobalConfig', 'Delay', 'Takeover', 'FileSuffixVerify',
                        'LastError', 'ErrorMsg', 'Shield', 'MultiModu', 'MultiObject']),
    ('导出算子', ['ExportOperator']),
]


def family_of(n):
    for fam, keys in KEYS:
        if any(k in n for k in keys):
            return fam
    return '其它'


rows = [l.rstrip('\n').split('\t') for l in io.open(SDK_DIR + '/functions.tsv', encoding='utf-8') if l.strip()][1:]
exports = [(r[1], r[2]) for r in rows if len(r) > 2 and r[2].startswith('IMVS_')]

repo_pseudo = {}
for f in os.listdir(SDK_DIR):
    m = re.match(r'\d+_([0-9a-f]+)_.*\.c$', f)
    if m:
        repo_pseudo[m.group(1)] = f
full_pseudo = {}
if os.path.isdir(FULL_PSEUDO):
    for f in os.listdir(FULL_PSEUDO):
        m = re.match(r'\d+_([0-9a-f]+)_(.*)\.c$', f)
        if m:
            full_pseudo[m.group(1)] = f

src = io.open(NATIVES, encoding='utf-8-sig').read()
entry = {}
for seg in re.split(r'(?=public static \w+ IMVS_)', src)[1:]:
    n = re.match(r'public static \w+ (IMVS_\w+)', seg).group(1)
    body = re.sub(r'//[^\n]*', '', seg)
    calls = len(re.findall(r'(SevPlatformHost|backend|FtpClient|NativeMethods|ImvsPlatformSDK_API)\.\w+\(', body))
    ns = bool(re.search(r'return\s+\w*\.?NotSupported|return\s+[^;]*不支持', body))
    marshal = bool(re.search(r'Marshal\.|AllocHGlobal|GCHandle|StructureToPtr|PtrToStructure|\.Copy\(', body))
    assign = bool(re.search(r'\b\w+\.\w+\s*=\s*[^=]', body))
    entry[n] = '实现' if (calls >= 1 or marshal or assign) else ('未实现' if ns else '空实现')


def base_variants(name):
    b = name.replace('_PF_', '_')
    changed = True
    while changed:
        changed = False
        for suf in ('_V30', '_V32', '_U', '_L', '_CS'):
            if b.endswith(suf) and len(b) > len(suf):
                b = b[:-len(suf)]
                changed = True
    return b


items = []
for a, n in exports:
    pseudo = repo_pseudo.get(a) or full_pseudo.get(a, '')
    fam = family_of(n)
    if n in SUSPENDED:
        st, note, landing = '已挂起', '按用户决定本次不接入（加密狗 / 跨机 · Linux / 3D）', ''
    elif n in NOTIMPL:
        st, note, landing = '不实现（形态外）', '单进程无服务端密码或私有格式，代码层显式不支持', ''
    elif n in SEMANTIC:
        st, note, landing = '语义等价（空操作）', '同进程无对端/无对象，已登记依据', 'NativeMethods.' + n
    elif n in OVERRIDE:
        st, note = OVERRIDE[n]
        landing = ('NativeMethods.' + n) if st in ('实现', '等价') and n in entry else (
            note if st == '等价' else '')
    elif n in entry:
        st = entry[n]
        note = '本方入口 %s：%s' % (n, st)
        landing = 'NativeMethods.' + n
    else:
        b = base_variants(n)
        if b in entry:
            st, note, landing = '等价', '变体（版本/编码/跨进程后缀），由 %s 承担' % b, 'NativeMethods.' + b
        else:
            st, note, landing = '待核', '无同名入口且无对应主入口', ''
    items.append((a, n, pseudo, '1' if a in repo_pseudo else '0', fam, st, landing, note))

cnt = collections.Counter(i[5] for i in items)
print('SDK 导出', len(items), dict(cnt))
io.open(OUT, 'w', encoding='utf-8').write(
    '\n'.join('\t'.join([a, n, p, r, f, s, l, nt]) for a, n, p, r, f, s, l, nt in items))

famc = collections.defaultdict(collections.Counter)
for it in items:
    famc[it[4]][it[5]] += 1
for f, c in sorted(famc.items(), key=lambda x: -sum(x[1].values())):
    print(f'  {f:16} 合计{sum(c.values()):3} 实现{c["实现"]:3} 等价{c["等价"]:3} 缺{c["缺"]:3} 待核{c["待核"]:3} '
          f'空操作{c["语义等价（空操作）"]} 不实现{c["不实现（形态外）"]} 挂起{c["已挂起"]} 不适用{c["不适用"]}')
