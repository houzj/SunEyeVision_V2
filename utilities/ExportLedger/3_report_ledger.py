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
    return {'等价': 'ok', '部分': 'warn', '缺': 'bad', '待核': 'neutral'}[st]


parts = []
parts.append(f'''<!DOCTYPE html><html lang="zh-CN"><head><meta charset="utf-8">
<title>服务端导出能力台账（242 项）</title>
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
<h1>服务端导出能力台账（ModuleFrame + PlatformManager，共 242 项）</h1>
<p>生成时间：{now:%Y-%m-%d %H:%M:%S}　口径：原厂 4.4.0 原生导出 → 本产品承载能力。每项都给出落点或缺口理由，不留空。</p>
<div class="box">
<p><b>取证来源</b>：<code>docs/07-工具逆向/native/ModuleFrame/functions_0.tsv</code>（233 个 <code>VM_M_*</code>）、
<code>docs/07-工具逆向/native/PlatformManager/functions.tsv</code>（9 个 <code>PF_M_*</code>）；
逐项伪代码文件已按地址逐一对应（242/242 均有）。签名取自伪代码内的日志格式串，191 项有完整参数名，其余按反编译函数原型记入参个数。</p>
<p><b>量级更正</b>：<code>ModuleFrame.dll</code> 11033 个函数中 4535 个是 <code>Unwind_*</code> 异常桩、456 个 <code>Catch_*</code>、其余多为匿名 <code>FUN_*</code>；
<code>PlatformManager.dll</code> 6222 个中 6216 个是匿名 <code>FUN_*</code>。
真正的业务契约是 <b>233 + 9 = 242 个导出</b>，本台账以这 242 项为准，不再用函数总数衡量。</p>
</div>
<div class="cards">
<div class="card"><div class="num">242</div><div class="lab">导出总数</div></div>
<div class="card"><div class="num ok">{cnt['等价']}</div><div class="lab">等价（有落点）</div></div>
<div class="card"><div class="num warn">{cnt['部分']}</div><div class="lab">部分（缺变体/缺服务端消费）</div></div>
<div class="card"><div class="num bad">{cnt['缺']}</div><div class="lab">缺（无对应能力）</div></div>
<div class="card"><div class="num neutral">{cnt['待核']}</div><div class="lab">待核（未逐项验证）</div></div>
</div>
''')

# 家族汇总
parts.append('<h2>一、按家族汇总</h2>')
parts.append('<table><tr><th>家族</th><th>合计</th><th>等价</th><th>部分</th><th>缺</th><th>待核</th><th>我方落点</th></tr>')
for f in fam_order:
    c = collections.Counter(i[6] for i in fams[f])
    parts.append('<tr><td><b>%s</b></td><td>%d</td><td class="ok">%d</td><td class="warn">%d</td><td class="bad">%d</td><td class="neutral">%d</td><td>%s</td></tr>'
                 % (esc(f), len(fams[f]), c['等价'], c['部分'], c['缺'], c['待核'], esc(LANDING.get(f, ''))))
parts.append('<tr><td><b>合计</b></td><td><b>%d</b></td><td class="ok"><b>%d</b></td><td class="warn"><b>%d</b></td><td class="bad"><b>%d</b></td><td class="neutral"><b>%d</b></td><td></td></tr></table>'
             % (len(items), cnt['等价'], cnt['部分'], cnt['缺'], cnt['待核']))

# 缺口清单
parts.append('<h2>二、缺口清单（%d 项「缺」+ %d 项「部分」，逐项列出，不得遗漏）</h2>' % (cnt['缺'], cnt['部分']))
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
parts.append('<h2>三、待核清单（%d 项，实施批必须逐项确认，不得直接当作已覆盖）</h2>' % cnt['待核'])
parts.append('<table><tr><th>家族</th><th>导出</th><th>签名</th><th>需确认什么</th></tr>')
for it in sorted([i for i in items if i[6] == '待核'], key=lambda x: (x[5], x[2])):
    parts.append('<tr><td>%s</td><td><code>%s</code></td><td>%s</td><td>%s</td></tr>'
                 % (esc(it[5]), esc(it[2]), esc(it[4]), esc(it[8])))
parts.append('</table>')

# 全量台账
parts.append('<h2>四、全量台账（242 项）</h2>')
parts.append('<p>按家族分组，族内按导出名排序。地址可用于 <code>mcp__rea__inspect_address_context</code> 直接回查。</p>')
for f in fam_order:
    parts.append('<h3>%s（%d 项）</h3>' % (esc(f), len(fams[f])))
    parts.append('<table><tr><th>导出</th><th>地址</th><th>签名</th><th>状态</th><th>落点 / 说明</th><th>伪代码</th></tr>')
    for d, a, n, fn, sig, fam, st, landing, note in sorted(fams[f], key=lambda x: x[2]):
        parts.append('<tr><td><code>%s</code></td><td>0x%s</td><td>%s</td><td class="%s">%s</td><td>%s</td><td><code>%s</code></td></tr>'
                     % (esc(n), esc(a), esc(sig), status_class(st), st, esc(note), esc(fn)))
    parts.append('</table>')

parts.append('''<h2>五、实施顺序（按依赖，不按数量）</h2>
<table><tr><th>批</th><th>家族</th><th>为什么这个顺序</th><th>验收口径</th></tr>
<tr><td>1</td><td>全局变量值读写（20）</td><td>它是参数绑定、脚本共享变量、结果上报的共同底座；当前界面报「参数错误」的根因就在这里</td><td>GlobalValueList / VarCount 由服务端侧生成；对话框能列出变量并增删；保存重开变量还在</td></tr>
<tr><td>2</td><td>内存池与共享内存（12）</td><td>句柄与内存生命周期，错误会表现为随机崩溃或句柄耗尽，必须先补</td><td>分配/释放成对；方案关闭后无残留</td></tr>
<tr><td>3</td><td>导出 / 导入 + 方案生命周期缺项（16）</td><td>取消/批量/共享内存形态与方案往返一致性</td><td>导出→导入→参数与连线一致；取消后状态回到空闲</td></tr>
<tr><td>4</td><td>流程 / 组 / 循环（14）</td><td>循环节点类型缺失，属功能缺口</td><td>建循环→执行→删除；批量建组</td></tr>
<tr><td>5</td><td>回调、结果缺项、后继模块（12）</td><td>事件与执行顺序，影响联动与自动化</td><td>事件能收到；后继列表可读写</td></tr>
<tr><td>6</td><td>45 项「待核」</td><td>先确认是否有等价语义，再决定补或登记不实现</td><td>每项给出「已等价（落点）」或「不实现（理由）」</td></tr>
</table>
<p class="neutral">说明：本台账只判定「服务端导出 ↔ 本方能力」，不判定界面表现。界面问题按各自链路单独跟踪。</p>
</body></html>''')

outdir = 'docs/05-框架架构/2026/12/05'
os.makedirs(outdir, exist_ok=True)
path = os.path.join(outdir, '服务端导出能力台账-242项-%s.html' % ts)
io.open(path, 'w', encoding='utf-8').write('\n'.join(parts))
print(path)
print('rows', len(items), dict(cnt), 'families', len(fam_order))
