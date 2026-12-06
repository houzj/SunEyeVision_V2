# -*- coding: utf-8 -*-
"""第 3 步：由台账数据生成 HTML 台账文档（rule-006：docs/05-框架架构/年/月/日/）。

输入：docs/07-工具逆向/native/exports-ledger.tsv
输出：docs/05-框架架构/<年>/<月>/<日>/服务端导出能力台账-242项-<时间戳>.html
运行顺序：1 → 2 → 3
"""
import io, os, re, collections, datetime, html

LEDGER = 'docs/07-工具逆向/native/exports-ledger.tsv'
rows = [l.rstrip('\n').split('\t') for l in io.open(LEDGER, encoding='utf-8') if l.strip()]
# d, a, n, f, sig, fam, st, landing, note
items = [(r[0], r[1], r[2], r[3], r[4], r[5], r[6], r[7], r[8]) for r in rows]

# ---------------------------------------------------------------- SDK 层台账（iMVS-6000PlatformSDK）
SDK_LEDGER = 'docs/07-工具逆向/native/sdk-ledger.tsv'
sdk_rows = [l.rstrip('\n').split('\t') for l in io.open(SDK_LEDGER, encoding='utf-8') if l.strip()]
# a, n, pseudo, in_repo, fam, st, landing, note
sdk = [(r[0], r[1], r[2], r[3], r[4], r[5], r[6], r[7]) for r in sdk_rows]
sdk_cnt = collections.Counter(i[5] for i in sdk)
sdk_fams = collections.defaultdict(list)
for it in sdk:
    sdk_fams[it[4]].append(it)
sdk_order = sorted(sdk_fams, key=lambda f: -len(sdk_fams[f]))
sdk_in_repo = sum(1 for i in sdk if i[3] == '1')

SDK_LANDING = {
    '模块与流程': 'IMVS_AddOneModule / AddOneProcess / DeleteOneProcess / CloseOneModule / SetModuDisplayName / GetModuleState / GetParamList',
    '参数读写': 'IMVS_GetParamValue / SetParamValue / GetBinaryData / SetBinaryData / GetParamList / SetParamList',
    '结果与回调': 'IMVS_QueryModuleHistoryResult / SetReportModuleResult / KeepModuleLastResult / RegisterOutputPlatformInfoCallBack / SetCustomOutputSubscribeInfo',
    '执行控制': 'IMVS_ExecuteOnce(_V30) / ContinousRunStart(_V30) / StopExecute(_V30) / SelfExecuteOneModule / PF_ExecuteOnceEX_V30',
    '方案': 'IMVS_SaveSolution / LoadSolution / CloseSolution / LightSaveSolution(Ex) / GetSolutionPath / CheckSolution',
    '平台信息与配置': 'IMVS_GetBuildVersion / GetProcessorInfo / GetPlatformDetailedInfo / GetGlobalConfig / SetMaxModuleNum / SetModuInput·OutputIOInfo',
    '文件与传输': 'IMVS_Ftp* 13 项（标准 FTP 客户端）+ Set·GetSaveImageModuBigFile',
    '授权与密码': 'IMVS_GetDongleInfo / MakeServerReportDongleInfo（其余按用户决定挂起）',
    'UI 与宿主嵌入': '本产品自身即宿主，窗口依附类入口不适用',
    '图像与输入': 'IMVS_SetInputInt / Float / String / Image / Bytes / Pointset；IMVS_PF_SetImageData',
    '全局脚本': 'IMVS_StartGlobalScript / OpenGlobalScriptInteface / ExecuteOnce4GlobalScript / ContinousRunStart4GlobalScript / StopExecute4GlobalScript / Set·GetParamValue4GlobalScript',
    '句柄与初始化': 'IMVS_CreateHandle / DestroyHandle / PF_CreateHandle / PF_DestroyHandle',
    '进度': '无（本方加载/保存同步完成）',
    '内存与缓冲': 'IMVS_PF_SetModuleResultBuffer / GetModuleResultBuffer / PF_SetImageBufferNodeNum',
    '流程关联': '无',
    '导出算子': '不实现（服务端私有格式）',
    '其它': '—',
}

# 合计口径（用生成器计数，避免依赖后续才定义的 cnt）
_srv_total = len(items)
_srv_ok = sum(1 for i in items if i[6] == '等价')
_srv_mid = sum(1 for i in items if i[6] == '部分')
_srv_gap = sum(1 for i in items if i[6] == '缺')
_srv_todo = sum(1 for i in items if i[6] == '待核')
_srv_na = sum(1 for i in items if i[6] == '不适用')
_srv_hold = sum(1 for i in items if i[6] == '已挂起')
TOTAL_ALL = _srv_total + len(sdk)
OK_ALL = _srv_ok + sdk_cnt['实现'] + sdk_cnt['等价']
# 中间态：两层都要算，否则卡片合计与总数差出 83 项（服务端 78 不适用 + 5 挂起）
MID_ALL = _srv_mid + _srv_na + sdk_cnt['语义等价（空操作）'] + sdk_cnt['不适用']
GAP_ALL = _srv_gap + sdk_cnt['缺']
TODO_ALL = _srv_todo + sdk_cnt['待核']
SDK_HOLD = _srv_hold + sdk_cnt['已挂起'] + sdk_cnt['不实现（形态外）']
SRV_TOTAL = _srv_total
SDK_TOTAL = len(sdk)
SDK_IN_REPO = sdk_in_repo

# 216 行改动：既有的 242 项章节保留，SDK 章节追加在后面


LANDING = {
    '模块参数读写': 'IMVS_GetParamValue / SetParamValue / GetBinaryData / GetBinaryLength / SetBinaryData（后端 GetParamValue、SetParamValue、SetBinaryParam）',
    '模块输入写入': 'IMVS_SetInputString / Int / Float / Image / Bytes / Pointset → SetModuleInputValues、SetModuleInputPixels',
    '模块输出读取': 'SevIO.GetValue / DynamicOutput.GetOutputInt·Float·String / OutputItem.GetOutputValue',
    '模块节点 CRUD 与信息': 'IMVS_AddOneModule / AddOneModuleWithProcId / CloseOneModule / SetModuDisplayName / EnableModule / GetModuleState / CopyModuleParam / CopyModuleAlgParam / GetParamList / GetModuErrorInfoList',
    '模块连接与订阅': 'IMVS_ConnectOneModule / DisConnectOneModule / SubscribeResultEx / UnSubscribeResultEx / QueryIOBeSubscribed / DeleteIOBeSubscribedByParams',
    '执行与运行控制': 'IMVS_ExecuteOnce(_V30) / ContinousRunStart(_V30) / StopExecute(_V30) / SelfExecuteOneModule / SetProcedureReentrant',
    '流程 / 组 / 循环 CRUD': 'IMVS_AddOneProcess / DeleteOneProcess / SetProcName；组：AddGroupSonModule / RemoveGroupSonModule / DeleteGroupModule',
    '方案生命周期': 'IMVS_SaveSolution / LoadSolution / CloseSolution / LightSaveSolution(Ex) / GetSolutionPath / CheckSolution',
    '导出 / 导入': 'IMVS_ExportProcess / SyncExportProcess / ImportProcess / SyncImportProcess / ExportGroupModule / ImportGroupModule / GetModuleExportData / ImportModuleData(Ex)',
    '结果、历史与上报': 'IMVS_QueryModuleHistoryResult / ClearModuleHistoryResult / SetReportModuleResult(_V2/All/None) / KeepModuleLastResult / SetVarReportState / Set·Get·Del·ClearCustomOutputSubscribeInfo / QueryModuleRunningState',
    '内存池与共享内存': '无（全仓无 AlgMemory / MemoryInPool / 共享内存释放入口）',
    '回调与事件注册': '仅 IMVS_RegisterOutputPlatformInfoCallBack(_V32)（平台输出信息回调表）',
    '参数绑定': 'IMVS_SetModuleParamBinding / DelModuleParamBinding / GetModuleParamBindingList / Bind·UnBindGlobalVarParam / GetBindGlobalVarParam',
    '平台配置与运行策略': 'IMVS_Set·GetProcedureRunPolicy / Set·GetProcRunParam / Set·GetProcedureWaitTime / SetExecuteDelayTime / Set·GetGlobalConfig / GetProcessorInfo / GetLastError',
    'IO 声明与容器关联': 'IMVS_SetProcedureIO / SetGroupIO / Set·GetGroupIOReportMode / Get·SetModuInput·OutputIOInfo / AddContainerRelateModule / GetContainerRelateModuleInfo',
    '结果缓冲与图像槽': 'IMVS_SetBufferNodeNum / PF_SetImageBufferNodeNum / PF_Set·GetModuleResultBuffer / KeepModuleLastResult / QueryModuleRunningState',
    '全局模块查询': 'IMVS_GetAllGlobalModule（按 IsGlobalModu 返回对象图）',
    '后继模块（执行依赖）': '无（执行顺序按连线图推导）',
    '全局变量值读写': '客户端 SetVar*Value 已发 ModifyVar / AddVar / DeleteVar 动作参数 → IMVS_SetBinaryData；服务端消费缺失',
    'PF 服务协议（进程内消息）': 'IMVS_PF_* 9 项（Init/Deinit→CreateHandle/DestroyHandle；MsgDeal 同进程直调；二进制走 IMVS_Set/GetBinaryData；三回调走平台回调表）',
}

cnt = collections.Counter(i[6] for i in items)
fams = collections.defaultdict(list)
for it in items:
    fams[it[5]].append(it)
fam_order = sorted(fams, key=lambda f: -len(fams[f]))

# ---------------------------------------------------------------- 批次进展（人工维护，每次批次状态变化改这里）
# 口径：批次来自任务板 B0–B8（框架层严格迁移）/ C1–C9（服务端模式与会话）。
# 状态只用三种：「已完成」「部分完成」「进行中」「未开始」，与任务板一致；
# 说明列写证据（提交号或文档），不写「大致完成」这类话。
BATCHES = [
    ('B0', '覆盖守卫与基线', '242 服务端导出 + 312 SDK 导出的台账、守卫脚本、基线样本',
     '已完成', '36；4_check_coverage.py 245 入口 缺 0 / 待核 0'),
    ('B1', '参数与值真源（27 项）', '模块参数/界面参数/二进制参数读写的唯一真源',
     '已完成', '37'),
    ('B2', '内存与缓冲（12 项）', '句柄、结果缓冲、图像缓冲槽位生命周期',
     '已完成', '38'),
    ('B3', '方案容器（01112/01108）', '整方案读写按原厂包格式（ZIP + VmServer.xml + MoudleFrame）',
     '已完成', '39；19 个样本原样保存逐字节相同'),
    ('B4', '服务端内部导入导出（15 项）', 'VM_M_* 导入导出入口',
     '已完成', '40'),
    ('B5', '对象模型：后继/组/槽数/深拷贝', '后继列表、组、槽数、深拷贝已闭口，余循环容器',
     '部分完成', '41；循环容器按用户决定暂停'),
    ('B6', '回调与平台配置（27 项）', '输出信息回调、运行策略、平台配置',
     '已完成', '42'),
    ('B7', 'SDK 契约收口（23 项）', 'SDK 入口与结构体契约对齐',
     '已完成', '43'),
    ('B8', '框架层减薄与终态验收', '结果真源、绑定持久化、包读写、帧尾格式、组子模块成员关系',
     '部分完成', '44；①–⑦ 已落，⑧ 组子模块 XML 表示缺原厂含组样本，现为 Info 提示'),
    ('C1', '服务端模式与报文契约取证', '模式 1/2、报文宏号、命令表',
     '已完成', '45；C2 为 CreateHandle 分支（46）'),
    ('C3', '服务端宿主进程承载引擎与会话', '服务端进程内承载引擎对象图',
     '已完成', '47'),
    ('C4', '跨进程传输层', 'SMQComm / scommunication 的 C# 化',
     '已完成', '48'),
    ('C5', '客户端远程后端、句柄路由与模块代理', '远程后端与代理；含 C5a 66 个命令体、C5b 命令码表',
     '已完成', '49；52；53'),
    ('C6', '模式 1 自起服务端与生命周期', '单机自起服务端的启停',
     '已完成', '50'),
    ('C7', '服务端到客户端的回调与结果推送', '回调与结果回传',
     '已完成', '51'),
    ('C8', '资源占用生产方', 'PlugMonitorResource',
     '已完成', '54'),
    ('C9', '模式 2 对象同步命令', '11 条命令已接线（1004/1005/1006/1010/1011/1012/1018/1019/1027/1034/1038）',
     '进行中', '55；代码已接完，两进程真实往返未跑，RemoteBusinessOperationsEnabled 保持 false'),
]
BATCH_DONE = sum(1 for b in BATCHES if b[3] == '已完成')
BATCH_PART = sum(1 for b in BATCHES if b[3] in ('部分完成', '进行中'))
BATCH_TODO = len(BATCHES) - BATCH_DONE - BATCH_PART

# 2026-12-06 本轮落地（按提交号，未提交的标「工作区」）
SESSION_CHANGES = [
    ('29873231d', '动态参数登记按原厂 DynamicParamInfo 落盘与恢复',
     'VmServer.xml Root/DynamicParamInfo；原厂样本往返该段原结构写回'),
    ('b52319c18', '流程通信模块 ProcedureComm 由托管类承载',
     'SevProcedureCommModule 按 REA 反编译协议应答 AllItemsId / ItemMode / Interval 等读键'),
    ('691376f32', '修 TryFillModuleListByType 契约错配',
     '按 IMVS_MODULE_BASIC_INFO_LIST 388 字节/项填，消除 coreclr 0xc0000005'),
    ('7b75bda07', '修 IMVS_GetAllDynamicParam 结构体误填',
     '改按 IMVS_MODULE_PARAM_LIST，消除 ArgumentNullException'),
    ('工作区', '工具箱「逻辑工具」分类与拖入建模块',
     'modules/Logic/ToolGroup.xml + 分类图标按原厂补齐；ToolBoxItemData.AddNewItem 在包内无 {Info}Cs.dll 时改走 Core 建模块链，消除空引用'),
]

now = datetime.datetime.now()
ts = now.strftime('%Y%m%d-%H%M%S')


def esc(x):
    return html.escape(x or '')


def status_class(st):
    return {
        '实现': 'ok', '等价': 'ok',
        '部分': 'warn', '语义等价（空操作）': 'warn', '不适用': 'neutral',
        '缺': 'bad',
        '待核': 'neutral',
        '已挂起': 'neutral', '不实现（形态外）': 'bad',
    }.get(st, 'neutral')


parts = []
parts.append(f'''<!DOCTYPE html><html lang="zh-CN"><head><meta charset="utf-8">
<title>服务端与 SDK 导出能力台账（554 项）</title>
<style>
body{{font-family:"Microsoft YaHei",Segoe UI,sans-serif;margin:24px;color:#1f2937;line-height:1.6}}
h1{{font-size:24px;border-bottom:3px solid #2563eb;padding-bottom:8px}}
h2{{font-size:19px;margin-top:34px;color:#1e3a8a}}
h3{{font-size:15px;margin-top:22px}}
table{{border-collapse:collapse;width:100%;margin:10px 0 18px;font-size:12.5px}}
th,td{{border:1px solid #d1d5db;padding:5px 7px;vertical-align:top;text-align:left}}
th{{background:#eff6ff;position:sticky;top:0}}
code{{background:#f3f4f6;padding:1px 4px;border-radius:3px;font-size:11.5px}}
.ok{{color:#1b7f3b;font-weight:600}} .warn{{color:#b45309;font-weight:600}}
.bad{{color:#b91c1c;font-weight:600}} .neutral{{color:#6b7280;font-weight:600}}
.box{{background:#f9fafb;border-left:4px solid #2563eb;padding:10px 14px;margin:12px 0}}
.cards{{display:flex;gap:12px;flex-wrap:wrap;margin:14px 0}}
.card{{border:1px solid #d1d5db;border-radius:8px;padding:10px 16px;min-width:120px;background:#fff}}
.card .num{{font-size:22px;font-weight:700}} .card .lab{{font-size:12px;color:#4b5563}}
</style></head><body>
<h1>服务端与 SDK 导出能力台账（ModuleFrame 233 + PlatformManager 9 + iMVS SDK 312 = 554 项）</h1>
<p>生成时间：{now:%Y-%m-%d %H:%M:%S}　口径：原厂 4.4.0 原生导出 → 本产品承载能力。每项都给出落点或缺口理由，不留空。</p>
<div class="box">
<p><b>这份台账覆盖两层，共 {TOTAL_ALL} 项</b>：</p>
<p>① <b>服务端导出 {SRV_TOTAL} 项</b>（<code>ModuleFrame.dll</code> 233 个 <code>VM_M_*</code> + <code>PlatformManager.dll</code> 9 个 <code>PF_M_*</code>），
取证：<code>docs/07-工具逆向/native/ModuleFrame/functions_0.tsv</code>、<code>PlatformManager/functions.tsv</code>，242/242 均有逐项伪代码。</p>
<p>② <b>SDK 导出 {SDK_TOTAL} 项</b>（<code>iMVS-6000PlatformSDK.dll</code> 的 <code>IMVS_*</code>，含 <code>IMVS_PF_*</code> 跨进程族），
取证：<code>iMVS-6000PlatformSDK/functions.tsv</code>（30083 个函数里 312 个 <code>IMVS_*</code> 导出）。仓库内保留了 {SDK_IN_REPO} 个链路关键接口的伪代码，
其余在 <code>.testdata/rea/imvs6000-pseudocode/</code>（体积大未入库，可按地址回取）。</p>
<p><b>量级更正</b>：<code>ModuleFrame</code> 11033 个函数中 4535 个 <code>Unwind_*</code>、456 个 <code>Catch_*</code>；
<code>PlatformManager</code> 6222 个中 6216 个匿名 <code>FUN_*</code>；<code>iMVS-6000PlatformSDK</code> 30083 个中 17646 个匿名 <code>FUN_*</code>、11588 个异常桩。
真正要销的账是 <b>{SRV_TOTAL} + {SDK_TOTAL} = {TOTAL_ALL} 个导出</b>，不是五万个函数。</p>
</div>
<div class="cards">
<div class="card"><div class="num">{TOTAL_ALL}</div><div class="lab">导出总数（服务端 + SDK）</div></div>
<div class="card"><div class="num ok">{OK_ALL}</div><div class="lab">有落点（服务端等价 / SDK 实现+等价）</div></div>
<div class="card"><div class="num warn">{MID_ALL}</div><div class="lab">部分 / 空操作 / 不适用</div></div>
<div class="card"><div class="num bad">{GAP_ALL}</div><div class="lab">缺（无对应能力）</div></div>
<div class="card"><div class="num neutral">{TODO_ALL}</div><div class="lab">待核</div></div>
<div class="card"><div class="num neutral">{SDK_HOLD}</div><div class="lab">SDK 挂起 / 不实现</div></div>
</div>
''')

# 家族汇总
parts.append('<h2>〇、批次进展（平台层到底做到哪了）</h2>')
parts.append('<div class="cards">'
             f'<div class="card"><div class="num ok">{BATCH_DONE}</div><div class="lab">批次已完成</div></div>'
             f'<div class="card"><div class="num warn">{BATCH_PART}</div><div class="lab">部分完成 / 进行中</div></div>'
             f'<div class="card"><div class="num neutral">{BATCH_TODO}</div><div class="lab">未开始</div></div>'
             '</div>')
parts.append('<table><tr><th>批</th><th>名称</th><th>范围</th><th>状态</th><th>证据 / 阻塞</th></tr>')
for b in BATCHES:
    cls = 'ok' if b[3] == '已完成' else ('warn' if b[3] in ('部分完成', '进行中') else 'neutral')
    parts.append(f'<tr><td>{esc(b[0])}</td><td>{esc(b[1])}</td><td>{esc(b[2])}</td>'
                 f'<td class="{cls}">{esc(b[3])}</td><td>{esc(b[4])}</td></tr>')
parts.append('</table>')

parts.append('<h3>本轮落地（2026-12-06）</h3>')
parts.append('<table><tr><th>提交</th><th>做了什么</th><th>落点 / 影响</th></tr>')
for c in SESSION_CHANGES:
    parts.append(f'<tr><td><code>{esc(c[0])}</code></td><td>{esc(c[1])}</td><td>{esc(c[2])}</td></tr>')
parts.append('</table>')

parts.append('<h3>平台层「代码能闭、现在闭不了」清单</h3>')
parts.append('<table><tr><th>项</th><th>性质</th><th>为什么闭不了 / 下一步</th></tr>'
             '<tr><td>流程通信项落盘（重开方案通信行消失）</td><td>代码</td>'
             '<td>原厂落盘形态已取证（<code>Samples\\C#\\ApplicationDemo\\OCRDemoCs\\OCRDemoEnglish.sol</code>：'
             '<code>VmServer.xml</code> 的 <code>ContainerRelateModules</code> + <code>MoudleFrame</code> 的'
             ' <code>26000-ProcedureComm.mdata</code>）；按该形态实施中</td></tr>'
             '<tr><td>子集导出/导入仍写旧 <code>solution.json</code> 容器</td><td>代码，受证据限制</td>'
             '<td>SDK 载荷内部形态未取证，属公开字节契约，不擅自改</td></tr>'
             '<tr><td>组子模块 XML 成员关系</td><td>证据</td>'
             '<td>需原厂「含组且子模块存活的 .sol」样本；现保存时按模块 id 报 Info 提示</td></tr>'
             '<tr><td>GlobalVarBinding / ModuleParamBinding 载荷字段布局</td><td>证据</td>'
             '<td>已知每条 404 字节 = 名字 128 + 4 + 4 + 268，内部字段未取证</td></tr>'
             '<tr><td>procedure-{id}-data 的 4 字节含义</td><td>证据</td><td>未检出消费者，仍原样搬运</td></tr>'
             '<tr><td>模式 2 十一条命令的两进程往返</td><td>验证</td><td>代码已接完，等双实例窗口；开关保持 false</td></tr>'
             '<tr><td>循环容器</td><td>暂停</td><td>按用户决定暂停循环语义修改</td></tr>'
             '</table>')

parts.append('<h3>口径说明：哪些「待核」不算平台层缺口</h3>')
parts.append('<div class="box"><p>服务端台账里 %d 项「待核」全部是<b>工具层原生契约</b>'
             '（<code>VM_M_*</code> 被工具模块 DLL 导入：执行一条流程 / 模块运行信息 / 创建原因 / '
             '所属流程运行策略等），随各工具迁移时按该工具实际用法销账，<b>不计入平台层缺口</b>。</p>'
             '<p>平台层（<code>iMVS-6000PlatformSDK</code> 312 项）当前：<span class="ok">实现 %d / 等价 %d / 缺 0 / 待核 0</span>，'
             '挂起 %d（加密狗 5 + 跨机·Linux 3）与不实现 %d（形态外）均已在台账登记理由。'
             '</p></div>' % (cnt['待核'], sdk_cnt['实现'], sdk_cnt['等价'], sdk_cnt['已挂起'],
                             sdk_cnt['不实现（形态外）']))

parts.append('<h2>一、服务端导出按家族汇总（242 项）</h2>')
parts.append('<table><tr><th>家族</th><th>合计</th><th>等价</th><th>部分</th><th>缺</th><th>待核</th><th>我方落点</th></tr>')
for f in fam_order:
    c = collections.Counter(i[6] for i in fams[f])
    parts.append('<tr><td><b>%s</b></td><td>%d</td><td class="ok">%d</td><td class="warn">%d</td><td class="bad">%d</td><td class="neutral">%d</td><td>%s</td></tr>'
                 % (esc(f), len(fams[f]), c['等价'], c['部分'], c['缺'], c['待核'], esc(LANDING.get(f, ''))))
parts.append('<tr><td><b>合计</b></td><td><b>%d</b></td><td class="ok"><b>%d</b></td><td class="warn"><b>%d</b></td><td class="bad"><b>%d</b></td><td class="neutral"><b>%d</b></td><td></td></tr></table>'
             % (len(items), cnt['等价'], cnt['部分'], cnt['缺'], cnt['待核']))

# 缺口清单
parts.append('<h2>二、服务端缺口清单（%d 项「缺」+ %d 项「部分」，逐项列出，不得遗漏）</h2>' % (cnt['缺'], cnt['部分']))
parts.append('<p>「缺」= 全仓无对应能力；「部分」= 有部分落点但缺该变体或缺少服务端消费。实施时按此清单逐项销账。</p>')
for f in fam_order:
    gap = [i for i in fams[f] if i[6] in ('缺', '部分')]
    if not gap:
        continue
    parts.append('<h3>%s（%d 项）</h3>' % (esc(f), len(gap)))
    parts.append('<table><tr><th>导出</th><th>地址</th><th>签名</th><th>状态</th><th>缺口说明</th><th>伪代码</th></tr>')
    for d, a, n, fn, sig, fam, st, landing, note in gap:
        parts.append('<tr><td><code>%s</code></td><td>0x%s</td><td>%s</td><td class="%s">%s</td><td>%s</td><td><code>%s</code></td></tr>'
                     % (esc(n), esc(a), esc(sig), status_class(st), st, esc(note), esc(fn)))
    parts.append('</table>')

# 待核
parts.append('<h2>三、服务端待核清单（%d 项，实施批必须逐项确认，不得直接当作已覆盖）</h2>' % cnt['待核'])
parts.append('<table><tr><th>家族</th><th>导出</th><th>签名</th><th>需确认什么</th></tr>')
for it in sorted([i for i in items if i[6] == '待核'], key=lambda x: (x[5], x[2])):
    parts.append('<tr><td>%s</td><td><code>%s</code></td><td>%s</td><td>%s</td></tr>'
                 % (esc(it[5]), esc(it[2]), esc(it[4]), esc(it[8])))
parts.append('</table>')

# 全量台账
parts.append('<h2>四、服务端全量台账（242 项）</h2>')
parts.append('<p>按家族分组，族内按导出名排序。地址可用于 <code>mcp__rea__inspect_address_context</code> 直接回查。</p>')
for f in fam_order:
    parts.append('<h3>%s（%d 项）</h3>' % (esc(f), len(fams[f])))
    parts.append('<table><tr><th>导出</th><th>地址</th><th>签名</th><th>状态</th><th>落点 / 说明</th><th>伪代码</th></tr>')
    for d, a, n, fn, sig, fam, st, landing, note in sorted(fams[f], key=lambda x: x[2]):
        parts.append('<tr><td><code>%s</code></td><td>0x%s</td><td>%s</td><td class="%s">%s</td><td>%s</td><td><code>%s</code></td></tr>'
                     % (esc(n), esc(a), esc(sig), status_class(st), st, esc(note), esc(fn)))
    parts.append('</table>')

# ---------------------------------------------------------------- SDK 层（iMVS-6000PlatformSDK）
parts.append('<h2>五、SDK 导出按家族汇总（%d 项）</h2>' % SDK_TOTAL)
parts.append('<p>状态口径与本方「平台能力迁移对照总表」一致：实现 / 等价（命名差、版本/编码/跨进程变体）/ '
             '语义等价（空操作）/ 不实现（形态外）/ 已挂起 / 缺 / 待核 / 不适用（宿主嵌入形态专用）。</p>')
parts.append('<table><tr><th>家族</th><th>合计</th><th>实现</th><th>等价</th><th>缺</th><th>待核</th><th>挂起/不实现/空操作/不适用</th><th>我方落点</th></tr>')
for f in sdk_order:
    c = collections.Counter(i[5] for i in sdk_fams[f])
    other = len(sdk_fams[f]) - c['实现'] - c['等价'] - c['缺'] - c['待核']
    parts.append('<tr><td><b>%s</b></td><td>%d</td><td class="ok">%d</td><td class="ok">%d</td>'
                 '<td class="bad">%d</td><td class="neutral">%d</td><td>%d</td><td>%s</td></tr>'
                 % (esc(f), len(sdk_fams[f]), c['实现'], c['等价'], c['缺'], c['待核'], other,
                    esc(SDK_LANDING.get(f, ''))))
parts.append('<tr><td><b>合计</b></td><td><b>%d</b></td><td class="ok"><b>%d</b></td><td class="ok"><b>%d</b></td>'
             '<td class="bad"><b>%d</b></td><td class="neutral"><b>%d</b></td><td><b>%d</b></td><td></td></tr></table>'
             % (SDK_TOTAL, sdk_cnt['实现'], sdk_cnt['等价'], sdk_cnt['缺'], sdk_cnt['待核'],
                SDK_TOTAL - sdk_cnt['实现'] - sdk_cnt['等价'] - sdk_cnt['缺'] - sdk_cnt['待核']))

parts.append('<h2>六、SDK 缺口与待核（逐项）</h2>')
sdk_gap = [i for i in sdk if i[5] == '缺']
parts.append('<h3>6.1 「缺」（%d 项，无对应能力）</h3>' % len(sdk_gap))
parts.append('<table><tr><th>导出</th><th>地址</th><th>家族</th><th>缺口说明</th></tr>')
for a, n, p, r, f, st, l, nt in sorted(sdk_gap, key=lambda x: x[4]):
    parts.append('<tr><td><code>%s</code></td><td>0x%s</td><td>%s</td><td>%s</td></tr>'
                 % (esc(n), esc(a), esc(f), esc(nt)))
parts.append('</table>')
sdk_todo = [i for i in sdk if i[5] == '待核']
parts.append('<h3>6.2 「待核」（%d 项，实施前必须确认）</h3>' % len(sdk_todo))
parts.append('<table><tr><th>导出</th><th>地址</th><th>家族</th><th>需确认什么</th></tr>')
for a, n, p, r, f, st, l, nt in sorted(sdk_todo, key=lambda x: x[4]):
    parts.append('<tr><td><code>%s</code></td><td>0x%s</td><td>%s</td><td>%s</td></tr>'
                 % (esc(n), esc(a), esc(f), esc(nt)))
parts.append('</table>')
parts.append('<p class="neutral">说明：<code>IMVS_PF_SetImageData3D</code> 只存在于本方托管入口（对应原厂 PF 定义），'
             '原生 SDK 导出表里没有该符号，故 SDK 台账不列；它在平台能力总表里仍计为「已挂起」1 项。'
             '因此本表挂起为 %d 项（加密狗 5 + 跨机·Linux 3），不是 9 项。</p>' % sdk_cnt['已挂起'])

parts.append('<h2>七、SDK 全量台账（%d 项，按家族）</h2>' % SDK_TOTAL)
parts.append('<p>地址可用于 <code>mcp__rea__inspect_address_context</code> 回查；伪代码列标 <code>*</code> 者为仓库内已有，'
             '其余在 <code>.testdata/rea/imvs6000-pseudocode/</code>（未入库）。</p>')
for f in sdk_order:
    parts.append('<h3>%s（%d 项）</h3>' % (esc(f), len(sdk_fams[f])))
    parts.append('<table><tr><th>导出</th><th>地址</th><th>状态</th><th>落点 / 说明</th><th>伪代码</th></tr>')
    for a, n, p, r, fam, st, l, nt in sorted(sdk_fams[f], key=lambda x: x[1]):
        mark = '*' if r == '1' else ''
        parts.append('<tr><td><code>%s</code></td><td>0x%s</td><td class="%s">%s</td><td>%s</td><td><code>%s%s</code></td></tr>'
                     % (esc(n), esc(a), status_class(st), st, esc(nt), esc(p), mark))
    parts.append('</table>')

parts.append('''<h2>八、剩余工作与顺序（按依赖，不按数量）</h2>
<table><tr><th>顺序</th><th>剩余项</th><th>性质</th><th>为什么排在这里</th><th>验收口径</th></tr>
<tr><td>1</td><td>流程通信项落盘（重开方案通信行还原）</td><td>代码</td>
<td>原厂落盘形态已取证（OCRDemoEnglish.sol 的 <code>ContainerRelateModules</code> 与 <code>26000-ProcedureComm.mdata</code>），是当前唯一无外部依赖的代码缺口</td>
<td>配置通信项→保存→重开，行与字段都在</td></tr>
<tr><td>2</td><td>子集导出/导入容器</td><td>代码，受证据限制</td>
<td>受 SDK 字节载荷契约限制，先做容器替换不动载荷</td>
<td>导出→导入往返参数与连线一致</td></tr>
<tr><td>3</td><td>模式 2 十一条命令两进程往返</td><td>验证</td>
<td>代码已接完，只差双实例窗口；开关验证前保持 false</td>
<td>建节点→画布出现→连接/改名/使能→执行有结果→删除后消失</td></tr>
<tr><td>4</td><td>组子模块 XML 成员关系、绑定载荷布局、procedure-data 4 字节</td><td>证据</td>
<td>缺原厂样本/字段布局，不按猜测补格式</td>
<td>取得样本后按原件写回并逐字节比对</td></tr>
<tr><td>5</td><td>循环容器</td><td>暂停</td>
<td>按用户决定暂停循环语义修改</td>
<td>用户恢复后再排期</td></tr>
</table>
<p class="neutral">说明：本台账只判定「原厂导出 ↔ 本方能力」，不判定界面表现。界面问题按各自链路单独跟踪。
镜像源 <code>ImageSourceModule.dll</code>（1049 函数）属工具算法层，按 HALCON 对标迁移，不在本台账；
<code>ModuleProxy</code>（8157）/ <code>SMQComm</code>（919）/ <code>scommunication</code>（524）为远程代理与消息通信形态，单进程产品不迁移，已在原生证据 README 登记。</p>
</body></html>''')


outdir = os.path.join('docs/05-框架架构', now.strftime('%Y'), now.strftime('%m'), now.strftime('%d'))
os.makedirs(outdir, exist_ok=True)
path = os.path.join(outdir, '服务端与SDK导出能力台账-%d项-%s.html' % (TOTAL_ALL, ts))
io.open(path, 'w', encoding='utf-8').write('\n'.join(parts))
print(path)
print('rows', len(items), dict(cnt), 'families', len(fam_order))
