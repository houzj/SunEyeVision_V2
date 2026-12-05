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
TOTAL_ALL = _srv_total + len(sdk)
OK_ALL = _srv_ok + sdk_cnt['实现'] + sdk_cnt['等价']
MID_ALL = _srv_mid + sdk_cnt['语义等价（空操作）'] + sdk_cnt['不适用']
GAP_ALL = _srv_gap + sdk_cnt['缺']
TODO_ALL = _srv_todo + sdk_cnt['待核']
SDK_HOLD = sdk_cnt['已挂起'] + sdk_cnt['不实现（形态外）']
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

parts.append('''<h2>八、实施顺序（按依赖，不按数量）</h2>
<table><tr><th>批</th><th>范围</th><th>为什么这个顺序</th><th>验收口径</th></tr>
<tr><td>1</td><td>全局变量值读写（20）</td><td>它是参数绑定、脚本共享变量、结果上报的共同底座；当前界面报「参数错误」的根因就在这里</td><td>GlobalValueList / VarCount 由服务端侧生成；对话框能列出变量并增删；保存重开变量还在</td></tr>
<tr><td>2</td><td>内存池与共享内存（12）</td><td>句柄与内存生命周期，错误会表现为随机崩溃或句柄耗尽，必须先补</td><td>分配/释放成对；方案关闭后无残留</td></tr>
<tr><td>3</td><td>导出 / 导入 + 方案生命周期缺项（16）</td><td>取消/批量/共享内存形态与方案往返一致性</td><td>导出→导入→参数与连线一致；取消后状态回到空闲</td></tr>
<tr><td>4</td><td>流程 / 组 / 循环（14）</td><td>循环节点类型缺失，属功能缺口</td><td>建循环→执行→删除；批量建组</td></tr>
<tr><td>5</td><td>回调、结果缺项、后继模块（12）</td><td>事件与执行顺序，影响联动与自动化</td><td>事件能收到；后继列表可读写</td></tr>
<tr><td>6</td><td>SDK 缺 13 项：加载/保存进度 4、流程关联 3、多流程导入导出 2、按对象结果回调 1、全局编码 1、服务端路径与句柄 2</td><td>进度与关联查询影响外部集成；其余为单进程形态边界</td><td>进度可查（0–100）；关联信息可读写；多流程导入导出往返一致</td></tr>
<tr><td>7</td><td>服务端 45 项 + SDK 10 项「待核」</td><td>先确认是否有等价语义，再决定补或登记不实现</td><td>每项给出「已等价（落点）」或「不实现（理由）」</td></tr>
</table>
<p class="neutral">说明：本台账只判定「原厂导出 ↔ 本方能力」，不判定界面表现。界面问题按各自链路单独跟踪。
镜像源 <code>ImageSourceModule.dll</code>（1049 函数）属工具算法层，按 HALCON 对标迁移，不在本台账；
<code>ModuleProxy</code>（8157）/ <code>SMQComm</code>（919）/ <code>scommunication</code>（524）为远程代理与消息通信形态，单进程产品不迁移，已在原生证据 README 登记。</p>
</body></html>''')


outdir = 'docs/05-框架架构/2026/12/05'
os.makedirs(outdir, exist_ok=True)
path = os.path.join(outdir, '服务端与SDK导出能力台账-%d项-%s.html' % (TOTAL_ALL, ts))
io.open(path, 'w', encoding='utf-8').write('\n'.join(parts))
print(path)
print('rows', len(items), dict(cnt), 'families', len(fam_order))
