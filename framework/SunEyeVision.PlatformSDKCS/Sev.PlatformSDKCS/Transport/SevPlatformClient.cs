using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SunEyeVision.Log;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 客户端侧到服务端的连接，对应原厂 <c>nHandleType == 2</c>。
///
/// 原厂证据（<c>.testdata/rea/imvs6000-pseudocode/04899_1806165e0</c> 的
/// <c>param_3 == 2</c> 分支）：从全局服务信息取服务端端口后 <c>SM_Init</c>；
/// 客户端到服务端的请求是文本 <c>"&lt;命令码&gt;-&lt;字段&gt;..."</c>
/// （<c>PlatformManager/02119_180602df0</c> 的 <c>FUN_18058ce70(param_2, param_3, "-")</c> + <c>atoi</c>），
/// 错误应答是 <c>"Err*&lt;码&gt;"</c>、成功应答以 <c>"OK"</c> 起头
/// （<c>02140_18061bb30</c> 的 <c>"Err*%d"</c> 与 <c>"OK"</c> 常量）。
///
/// 原厂把服务端事件放在独立 PUB/SUB socket 上（<c>scommunication</c> 的 HkrmqPub/Sub 两套类，
/// <c>CServerManager::InitServerLib</c> 注册消息 / 模块数据 / 运行结果三个回调，
/// <c>05778_180661f10</c>），订阅回调签名是 <c>(buf, len, userData)</c>（<c>06034_1806bd6c0</c>
/// <c>ServerMsgCallbackFuncSub</c>）。本产品用长度前缀替代 nanomsg，一条连接即可承载两类帧，
/// 因此按宏号区间分流：请求命令码 1000–1999，推送宏 2000 起（<c>ParsePubBuf</c> 的
/// <c>0x7d0</c>–<c>0x805</c> 与 5000 全部 ≥ 2000）。应答仍然与请求一一对应。
/// </summary>
internal sealed class SevPlatformClient : IDisposable
{
	/// <summary>客户端注册命令（原厂 1001，<c>ControlRegisterCommandDealer</c>）。</summary>
	internal const uint CommandRegister = 1001u;

	/// <summary>客户端注销命令（原厂 1002，<c>FUN_18061ca10</c> → 删心跳地址 <c>FUN_18061d830</c>）。</summary>
	internal const uint CommandUnregister = 1002u;

	/// <summary>
	/// 执行一次（原厂 1003，客户端 <c>058</c> 侧 <c>CServerManager::SM_ExecuteOnce</c>）。
	/// 原厂 <c>IMVS_ExecuteOnce(handle, p)</c> 的 <c>p</c> 由托管层恒传 0，
	/// 因此实际报文只有 <c>"1003"</c>，语义是执行方案内全部流程。
	/// </summary>
	internal const uint CommandExecuteOnce = 1003u;

	/// <summary>
	/// 查询流程工作状态（原厂 1054，<c>CServerManager::SM_GetProcessWorkStatus</c>，
	/// 报文 <c>"%d-%d"</c> = (1054, 流程 ID)，应答 <c>"OK-&lt;状态&gt;"</c>，
	/// <c>05925_180696cc0:73</c> / 应答解析 <c>:112-119</c>）。
	/// </summary>
	internal const uint CommandGetProcessWorkStatus = 1054u;

	/// <summary>
	/// 查询模块状态（原厂 1039，<c>CServerManager::SM_GetModuleState</c>，报文 <c>"%d-%u"</c> =
	/// (1039, 模块 ID)，应答第 1 段 <c>"OK"</c>、第 2 段 <c>nEnableFlag</c>、第 3 段 <c>nCallBackFlag</c>，
	/// <c>05859_1806780b0:100</c> / 应答解析 <c>:130-145</c>）。
	/// </summary>
	internal const uint CommandGetModuleState = 1039u;
	internal const uint CommandGetMultiObjectLoadState = 1142u;

	/// <summary>
	/// 关闭方案（原厂 1084，<c>CServerManager::SM_CloseSolution</c>，报文 <c>"%d-%u"</c> =
	/// (1084, 客户端类型)，<c>05815_1806698f0:34-35</c>；入口 <c>IMVS_CloseSolution</c>
	/// 只有一个句柄参数，无其它字段）。
	/// </summary>
	internal const uint CommandCloseSolution = 1084u;
	internal const uint CommandSaveSolution = 1085u;

	/// <summary>
	/// 加载方案（原厂 <c>SM_LoadSolution</c>）：命令码 <c>0x43e</c> = 1086，
	/// 报文 <c>"%d-%d\t%s\t%s\t%s\t%d"</c>（<c>05808_180666cb0:415-419</c>）。
	/// 服务端按同一文件重建自己的对象图与引擎表，客户端随后只建本地投影。
	/// </summary>
	internal const uint CommandLoadSolution = 1086u;
	internal const uint CommandBindGlobalVarParam = 1047u;
	internal const uint CommandUnbindGlobalVarParam = 1048u;
	internal const uint CommandSetModuleParamBinding = 1116u;
	internal const uint CommandDelModuleParamBinding = 1117u;

	/// <summary>
	/// 新增一个模块（原厂 1020，<c>CServerManager::SM_AddOneModule</c>，
	/// 报文 <c>"%d-%u\t%u\t%s\t%s\t%u"</c> = 命令码、父节点类型、父节点 ID、模块 DLL 名、显示名、等待毫秒；
	/// 实参落点见 <c>05792_180663ab0:83</c> 的调用点 <c>0x180663bf7</c>。
	/// 应答按 <c>\t</c> 拆分，首段 <c>OK</c>，其后依次回填 <c>nNodeID</c>、<c>nModuleType</c>、
	/// <c>strModuleName</c>、<c>strDisplayName</c>（解析侧 <c>05792_180663ab0:100-180</c>）。
	/// </summary>
	internal const uint CommandAddOneModule = 1020u;

	/// <summary>
	/// 删除一个流程（原厂 1026，<c>CServerManager::SM_DeleteOneProcess</c>，报文 <c>"%d-%u-%d"</c> =
	/// 命令码、流程 ID、发起方客户端类型；实参落点见 <c>05831_180671500:28</c> 前的
	/// <c>r9d=0x402</c>、<c>[rsp+0x20]=EBX</c>(流程 ID)、<c>[rsp+0x28]=[rdi+0x1ac]</c>(客户端类型)）。
	/// 服务端删完记录后按该客户端类型广播 2017，客户端据 <c>nClientType != 0</c> 摘除对象。
	/// </summary>
	internal const uint CommandDeleteOneProcess = 1026u;

	/// <summary>
	/// 设置模块显示名（原厂 1018，<c>CServerManager::SM_SetModuDisplayName</c>，
	/// 报文 <c>"%d-%u-%s"</c> = 命令码、模块 ID、显示名；<c>05833_180671900:28</c>。
	/// 入口校验模块 ID &lt; <c>0x80000000</c> 且名字非空。
	/// </summary>
	internal const uint CommandSetModuleDisplayName = 1018u;

	/// <summary>
	/// 设置流程名（原厂 1027，<c>CServerManager::SM_SetProcName</c>，
	/// 报文 <c>"%d-%u-%s"</c> = 命令码、流程 ID、名称；<c>05832_180671690:59</c>。
	/// 入口校验流程 ID ≥ 1、名称非空、UTF-8 字符数 ≤ 16 且字节数 &lt; 64。
	/// </summary>
	internal const uint CommandSetProcessName = 1027u;

	/// <summary>
	/// 模块参数读写（原厂 1016，<c>CServerManager::SM_SetParamValue</c> 与
	/// <c>SM_GetParamValue</c> 共用命令码）。写报文 <c>"%d-%u-Set*%s*%s"</c>、
	/// 读报文 <c>"%d-%u-Get*%s*%u"</c>；首参 <c>0x3f8</c> 即 1016
	/// （<c>05809_180667770:58</c>、<c>05810_1806679c0:134</c>），
	/// 服务端分派 <c>PlatformManager/02119_180602df0:3723 case 0x3f8</c>。
	/// </summary>
	internal const uint CommandSetParamValue = 1016u;

	/// <summary>
	/// 二进制参数写入（原厂 PF 层命令 0xbd2 = 3026）。证据链：
	/// <c>CClientManager::PF_SetBinaryData</c>（<c>04994_1806318f0:2eaa</c>，类型码 1=WriteString/
	/// 2=WriteInt/3=WriteFloat/4=WriteBytes，非法类型 0xE0000001）→
	/// <c>CServerManager::SM_SetBinaryData</c>（<c>FUN_18066f150:10ec</c>）：报文 <c>"%u\t%s"</c>
	/// = 模块 ID、参数名，数据经第三参指针另行传递，实际下发命令 0xbd2 →
	/// 服务端 <c>PF_M_SetBinaryData</c>（<c>02972_1806a0320:56</c>）→ <c>FUN_1805f62e0</c>：
	/// 载荷按 <c>'\t'</c> 拆两段（格式串 <c>.rdata 0x7cc60c</c>），经请求槽登记（<c>FUN_18066cd10</c>）
	/// 后由 <c>VM_PROXY_RecvServerCommand</c>（<c>.rdata 0x7e3ba8</c>）转发给模块代理取数。
	///
	/// 本产品形态适配：模块在服务端进程内（无 ModuleProxy 三进程），数据不另走共享内存通道，
	/// 直接作为报文第三段随帧送达（base64 编码，帧为文本协议）；前两段与分隔符保持原厂口径。
	/// </summary>
	internal const uint CommandSetBinaryData = 3026u;

	/// <summary>
	/// 二进制参数读取（原厂 PF 层命令 0xbd3 = 3027）。证据：<c>CServerManager::SM_GetBinaryData</c>
	/// （<c>05822_18066f6b0:0x377</c>/<c>:0xbd3</c>）：报文 <c>"%u\t%s"</c> = 模块 ID、参数名，
	/// 数据经第三参缓冲回填；前置断言模块 ID &lt; 0x80000000 与「申请容量非 0」（-0x1fffffff），
	/// 服务端回填长度超过申请容量时返回 -0x1fffffe6。
	/// 本产品应答把数据 base64 编码放正文，客户端按 <c>nBinaryDataMallocSize</c> 自行校验容量。
	/// </summary>
	internal const uint CommandGetBinaryData = 3027u;

	/// <summary>
	/// 设置模块数量上限（原厂 1010，<c>CServerManager::SM_SetMaxModuleNum</c>，
	/// 报文 <c>"%d-%u"</c> = 命令码、上限；<c>05850_180677020:18</c>）。
	/// </summary>
	internal const uint CommandSetMaxModuleNum = 1010u;

	/// <summary>
	/// 模块启用/禁用与结果回调开关（原厂 1038，<c>CServerManager::SM_EnableModule</c>，
	/// 报文 <c>"%d-%u-%u-%u"</c> = 命令码、模块 ID、启用标志、回调标志；
	/// <c>05858_180677ee0:44</c>。入口 <c>IMVS_EnableModule</c> 的回调标志恒传 1
	/// （<c>05364_180648ad0:43</c> 的 <c>FUN_180677ee0(...,1)</c>），发送失败原厂抛异常）。
	/// </summary>
	internal const uint CommandEnableModule = 1038u;

	/// <summary>
	/// 流程屏蔽/解屏蔽（原厂 1034，<c>CServerManager::SM_ShieldProcess</c>，
	/// 报文 <c>"%d-%u-%u"</c> = 命令码、流程 ID、屏蔽标志；<c>05839_180673290:27</c>。
	/// 入口校验流程 ID ≥ 1。
	/// </summary>
	internal const uint CommandShieldProcess = 1034u;
	internal const uint CommandGetProcedureShieldGlobalCtrl = 1037u;
	internal const uint CommandGetAllProcedureShieldState = 1104u;

	/// <summary>
	/// 取方案修改标记：<b>原厂 1078</b>（SM_GetSolModifyInfo，`05959_1806a5dd0:72-73` 立即数 0x436，
	/// 报文 `"%d"` 只带命令码；应答 `OK-&lt;标记&gt;`，客户端 `atoi` 取整数）。
	/// </summary>
	internal const uint CommandGetSolModifyInfo = 1078u;

	/// <summary>
	/// 写方案修改标记：<b>原厂 1080</b>（SM_SetSolModifyFlag，`05962_1806a6c80:52-53` 立即数 0x438，
	/// 报文 `"%d-%u"` = 命令码、标记）。
	/// </summary>
	internal const uint CommandSetSolModifyFlag = 1080u;

	/// <summary>启动连续运行（方案级）：<b>原厂 1007</b>（SM_ContinousRunStart，字节扫描取证，
	/// 与 1003/1038/1039/1011 等既有取证交叉吻合）。载荷：间隔毫秒（可空=默认周期）。</summary>
	internal const uint CommandStartContinuousRun = 1007u;

	/// <summary>启动连续运行（单流程 V30）：<b>原厂 1031</b>（SM_ContinousRunStart_V30）。</summary>
	internal const uint CommandStartContinuousRunV30 = 1031u;

	/// <summary>停止全部连续运行：<b>原厂 1008</b>（SM_StopExecute）。载荷为空。</summary>
	internal const uint CommandStopContinuousRun = 1008u;

	/// <summary>停止单流程连续运行（V30）：<b>原厂 1032</b>（SM_StopExecute_V30）。</summary>
	internal const uint CommandStopContinuousRunV30 = 1032u;

	/// <summary>
	/// 方案级连续运行间隔：<b>原厂 1009</b>（SM_SetContinousRunInterval，
	/// `05802_180665350:19` 立即数 0x3f1，报文 `"%d-%u"` = 命令码、间隔毫秒）。
	/// </summary>
	internal const uint CommandSetContinuousRunInterval = 1009u;

	/// <summary>
	/// 单流程连续运行间隔：<b>原厂 1033</b>（SM_SetContinousRunInterval_V30，
	/// `05828_180670550:28` 立即数 0x409，报文 `"%d-%u-%u"` = 命令码、流程 ID、间隔毫秒）。
	/// </summary>
	internal const uint CommandSetContinuousRunIntervalV30 = 1033u;

	/// <summary>
	/// 批量订阅查询：<b>原厂 1075</b>（SM_GetMultiModuleSubscribe）。载荷 = 模块 ID 逗号串；应答 <c>OK-&lt;base64&gt;</c>。
	/// 模式 2 客户端 LoadModuleRelateIO 建立端口关联依赖本查询；首层范围走 <see cref="CommandGetFirstLayerModuleSubscribe"/>。
	/// </summary>
	internal const uint CommandGetSubscriptions = 1075u;

	/// <summary>单模块自执行：<b>原厂 1013</b>（SM_SelfExecuteOneModule，字节扫描取证）。
	/// 参数页/缩略图触发的单模块执行走本命令；服务端同步执行完应答。</summary>
	internal const uint CommandSelfExecuteModule = 1013u;

	/// <summary>单流程执行 V30：<b>原厂 1030</b>（SM_ExecuteOnce_V30）。载荷流程 ID。</summary>
	internal const uint CommandExecuteOnceV30 = 1030u;

	/// <summary>
	/// 首层连线：<b>原厂 1064</b>（SM_GetFirstLayerModuleConnect，`05935_18069b100:93-95` 立即数 0x428，
	/// 报文 `"%d-%u-%u"` = 命令、对象 ID、对象类型）。应答 <c>OK-&lt;base64(pre:next;…)&gt;</c>。
	/// </summary>
	internal const uint CommandGetFirstLayerModuleConnect = 1064u;

	/// <summary>
	/// 首层订阅：<b>原厂 1065</b>（SM_GetFirstLayerModuleSubscribe，`05936_18069bce0:80-82` 立即数 0x429，
	/// 报文 `"%d-%u-%u"`）。应答 <c>OK-&lt;base64 订阅项序列化&gt;</c>。
	/// </summary>
	internal const uint CommandGetFirstLayerModuleSubscribe = 1065u;

	/// <summary>查询流程列表（<b>我方协议号 1035</b>）：应答 <c>OK-&lt;base64(id:name;…)&gt;</c>。
	/// 原厂流程表查询命令号未取得（SM_GetAllProcessList 经通用发送内层），登记。</summary>
	internal const uint CommandGetProcessList = 1028u;

	/// <summary>批量连线：<b>原厂 1074</b>（SM_GetMultiModuleConnect）：载荷模块 ID 逗号串，应答 <c>OK-&lt;base64(pre:next;…)&gt;</c>。</summary>
	internal const uint CommandGetModuleConnects = 1074u;

	/// <summary>界面参数存在检查：<b>原厂 1145</b>（SM_CheckUIParamExist）。</summary>
	internal const uint CommandCheckUiParamExist = 1145u;

	/// <summary>界面参数写入：<b>原厂 1059</b>（SM_SetUIParamValue）。</summary>
	internal const uint CommandSetUiParamValue = 1059u;

	/// <summary>界面参数删除：<b>原厂 1071</b>（SM_DeleteUIParamValue）。</summary>
	internal const uint CommandDeleteUiParamValue = 1071u;

	/// <summary>
	/// 清空某对象的全部界面参数：<b>原厂 1079</b>（SM_DeleteAllUIParamValue）。
	/// 载荷 = 对象 ID；应答 <c>OK</c>。界面参数表在服务端，客户端只删本地副本会让服务端残留。
	/// </summary>
	internal const uint CommandDeleteAllUiParamValue = 1079u;

	/// <summary>
	/// 恢复模块算法参数为声明默认值：<b>原厂 1049</b>（SM_SetDefaultParamList）。
	/// 载荷 = 模块 ID；应答 <c>OK</c>。参数表在服务端，客户端只重置本地投影会让执行仍用旧值。
	/// </summary>
	internal const uint CommandSetDefaultParamList = 1049u;

	/// <summary>
	/// 复制模块全部参数（运行 + 二进制 + 界面）：<b>原厂 1040</b>（SM_CopyModuleParam）。
	/// 载荷 <c>源ID \t 目标ID</c>；应答 <c>OK</c>。参数表在服务端，复制必须由服务端执行。
	/// </summary>
	internal const uint CommandCopyModuleParam = 1040u;

	/// <summary>
	/// 只复制模块算法参数：<b>原厂 1045</b>（SM_CopyModuleAlgParam）。载荷与应答同 1040。
	/// </summary>
	internal const uint CommandCopyModuleAlgParam = 1045u;

	/// <summary>
	/// 读流程运行参数（停止 NG 动作）：<b>原厂 1056</b>（SM_GetProcRunParam）。
	/// 载荷 = 流程 ID；应答 <c>OK-&lt;动作&gt;</c>。
	/// </summary>
	internal const uint CommandGetProcRunParam = 1056u;

	/// <summary>
	/// 写组 IO 上报模式：<b>原厂 1167</b>（SM_SetGroupIOReportMode）。
	/// 原厂结构是每参数一项（参数名 + 模式）；本方载荷
	/// <c>组ID \t 条目数 \t base64(参数名) \t 模式 …</c>，应答 <c>OK</c>。
	/// Get 侧原生命令号未取得，跨进程读取走宿主镜像。
	/// </summary>
	internal const uint CommandSetGroupIoReportMode = 1167u;

	/// <summary>界面参数按对象取全部：<b>原厂 1061</b>（SM_GetUIParamValueByObject）。</summary>
	internal const uint CommandGetUiParamValueByObject = 1061u;

	/// <summary>界面参数模糊查询：<b>原厂 1062</b>（SM_FuzzyQueryUIParamValue）。</summary>
	internal const uint CommandFuzzyQueryUiParamValue = 1062u;

	/// <summary>界面参数单键读取：<b>原厂 1060</b>（SM_GetUIParamValue 的立即数未提取到，
	/// 由 UI 参数族四连号 1059 写/1060 读/1061 按对象/1062 模糊 的序位推断；登记待实机抓包确认）。
	/// 曾误与按对象命令(1061)共用 → 单键读返回全量序列化 → 流程校准数据解析失败(XmlParse)。</summary>
	internal const uint CommandGetUiParamValue = 1060u;

	/// <summary>
	/// 模块动态 IO 定义的参数名（原厂证据：客户端 <c>CM_GetModuInputIOInfo</c>
	/// 04966_180626770 = 0xbd3(3027) + 参数名 <c>"DynamicInData"</c>；
	/// <c>CM_GetModuOutputIOInfo</c> 04967_180626c60 = 0xbd3 + <c>"DynamicOutData"</c>；
	/// 服务端 <c>SM_SetModuInputIOInfo</c> 05982_1806aca70 经 <c>AssembModuIOInfoProtocol</c>
	/// （05907_180692220）把 IO 列表组装为 XML（ParamRoot/Categorys/Category/Items 元素结构）存入。
	/// 端口项属性名静态取证未恢复（tinyxml Attribute 常量丢失），我方两端同代码库自洽，实机抓包后对齐。
	/// </summary>
	internal const string DynamicInDataParamName = "DynamicInData";
	internal const string DynamicOutDataParamName = "DynamicOutData";

	/// <summary>
	/// 关闭/删除一个模块（原厂 1004，<c>CServerManager::SM_CloseOneModule</c>，
	/// 报文 <c>"%d-%s-%d"</c>；<c>05793_180663f90:27</c> 的 <c>%s</c> 是常量
	/// <c>"none"</c>（<c>.rdata 0xac53f4</c>）、<c>%d</c> 是模块 ID，故实报文为
	/// <c>1004-none-&lt;模块ID&gt;</c>）。
	/// </summary>
	internal const uint CommandCloseOneModule = 1004u;

	/// <summary>
	/// 连接两个模块（原厂 1005，<c>CServerManager::SM_ConnectOneModule</c>，
	/// 报文 <c>"%d-%s-%u-%s-%u"</c>；<c>05796_180664890:20</c>，两处 <c>%s</c> 均为常量
	/// <c>"none"</c>，<c>%u</c> 依次是前置模块 ID、后置模块 ID）。
	/// </summary>
	internal const uint CommandConnectOneModule = 1005u;

	/// <summary>
	/// 断开两个模块（原厂 1006，<c>CServerManager::SM_DisConnectOneModule</c>，
	/// 报文口径同 1005；<c>05797_180664a80:20</c>）。
	/// </summary>
	internal const uint CommandDisconnectOneModule = 1006u;

	/// <summary>
	/// 在指定流程下新建模块（原厂 1019，<c>CServerManager::SM_AddOneModuleWithProcId</c>，
	/// 报文 <c>"%d-%s-%u"</c> = 命令码、模块名、流程 ID；<c>05824_18066fe80:28</c>，
	/// 入口断言模块名非空、流程 ID &gt; 0。模块信息由服务端广播 2002 推给客户端）。
	/// </summary>
	internal const uint CommandAddOneModuleWithProcId = 1019u;

	/// <summary>
	/// 订阅结果（原厂 1011，<c>CServerManager::SM_SubscribeResultEx</c>，
	/// 报文 <c>"%d-%u . %s . %u . %s . %u . %u . %s . %u"</c>；<c>05803_180665490:29</c>）。
	/// 字段顺序由结构 <see cref="ImvsSdkDefine.IMVS_SUBSCRIBE_INFO"/> 与构造点
	/// <c>0x180665681</c> 的栈槽写入逐项吻合：订阅方 ID、订阅输入名、发布方 ID、
	/// 发布输出名、发布常量标志、索引模块 ID、索引名、索引常量标志。
	/// 字段间分隔是 <c>" . "</c>（空格-点-空格），只有命令码后是 <c>'-'</c>。
	/// </summary>
	internal const uint CommandSubscribeResultEx = 1011u;

	/// <summary>撤销结果订阅（原厂 1012，报文口径同 1011；<c>05804_1806659a0:29</c>）。</summary>
	internal const uint CommandUnsubscribeResultEx = 1012u;

	/// <summary>
	/// 读全局变量绑定（原厂 <c>SM_GetBindGlobalVarParam</c>）：命令码 <c>0x41a</c> = 1050，协议号 <c>0xc0e</c>。
	/// 证据：公开入口 <c>05401_18064af10_IMVS_GetBindGlobalVarParam.c:36</c> 调 <c>FUN_180695ff0</c>；
	/// 该函数协议组装处（VA <c>0x180695ff0</c> +0x1d6/+0x1db）写入 <c>0xc0e</c> 与 <c>0x41a</c>，
	/// 格式串 <c>"%d-%d-%s"</c>（+0x1e8），日志名 <c>AssembGetBindGlobalVarProtocol</c>。
	/// </summary>
	internal const uint CommandGetBindGlobalVarParam = 1050u;

	/// <summary>
	/// 读模块参数绑定列表（原厂 <c>SM_GetModuleParamBindingList</c>）：命令码 <c>0x45e</c> = 1118，
	/// 协议号 <c>0xc33</c>。证据：<c>05462_18064ed80_IMVS_GetModuleParamBindingList.c:36</c> 调
	/// <c>FUN_1806ab850</c>；该函数 +0x1d6/+0x1db 写入 <c>0xc33</c> 与 <c>0x45e</c>，
	/// 格式串 <c>"%d-%d-%s"</c>（+0x1e8），日志名 <c>AssembGetBindModuleVarProtocol</c>。
	/// </summary>
	internal const uint CommandGetModuleParamBindingList = 1118u;

	/// <summary>
	/// 查 IO 是否被订阅（原厂 <c>SM_QueryIOBeSubscribed</c>）：命令码 <c>0x47a</c> = 1146，协议号 <c>0xc3c</c>。
	/// 证据：<c>05438_18064d560_IMVS_QueryIOBeSubscribed.c:36</c> 调 <c>FUN_1806a6f60</c>；
	/// 该函数 +0x289/+0x291 写入 <c>0xc3c</c> 与 <c>0x47a</c>，格式串 <c>"%d-%u-%s"</c>（+0x299），
	/// 日志名 <c>CServerManager::SM_QueryIOBeSubscribed</c>。
	/// </summary>
	internal const uint CommandQueryIOBeSubscribed = 1146u;

	/// <summary>
	/// 删除某输入端口上的参数订阅（原厂 <c>SM_DeleteIOBeSubscribedByParams</c>）：命令码 <c>0x47b</c> = 1147。
	/// 原厂原生立即数取证见 <see cref="CommandQueryIOBeSubscribed"/> 同族扫描（0x47a / 0x47b 相邻）；
	/// 本方载荷沿用 1146 的口径「模块ID \t 输入名」，应答 <c>OK</c> 或错误码。
	/// </summary>
	internal const uint CommandDeleteIoSubscribedByParams = 1147u;

	/// <summary>
	/// 推送宏的下界（参考口径，不用于分流判定）。原厂请求命令码多在 <c>0x3e9</c>–<c>0x48f</c>
	/// （1001–1167），推送宏从 <c>0x7d0</c>（2000）起；但请求-应答命令也存在超过 2000 的
	/// （原厂 0xbd2=3026 二进制参数写入），故应答一律按「宏号 == 在等命令号」匹配（见读循环）。
	/// </summary>
	internal const uint PushMacroThreshold = 2000u;

	private readonly TcpClient client;

	private readonly NetworkStream stream;

	private readonly object requestGate = new object();

	private readonly CancellationTokenSource shutdown = new CancellationTokenSource();

	/// <summary>当前等待应答的请求。请求按 <see cref="requestGate"/> 串行，因此最多一个。</summary>
	private TaskCompletionSource<string> pendingRequest;

	/// <summary>当前等待应答的命令号：读循环按「宏号与在等命令匹配」判定应答，
	/// 避免用号段阈值粗判（原厂请求-应答命令 0xbd2=3026 大于 2000，会被误当推送丢弃）。</summary>
	private uint pendingCommand;

	private bool disposed;

	/// <summary>注册时使用的客户端地址；注销与重复注册清理都按它定位（原厂以地址为会话键）。</summary>
	internal string RegisteredAddress { get; private set; } = string.Empty;

	/// <summary>
	/// 服务端推送事件：宏号 + 载荷（已去宏号段）。
	/// 对应原厂 <c>ServerMsgCallbackFuncSub(buf, len, userData)</c>；
	/// 在独立读线程上触发，订阅方不要在此阻塞。
	/// </summary>
	internal event Action<uint, string> PlatformOutput;

	/// <summary>待分发的推送帧（读循环只入队，由独立线程处理，见 <see cref="DispatchPushLoopAsync"/>）。</summary>
	private readonly System.Collections.Concurrent.BlockingCollection<(uint Macro, string Body)> pushQueue =
		new System.Collections.Concurrent.BlockingCollection<(uint Macro, string Body)>();

	private SevPlatformClient(TcpClient client)
	{
		this.client = client;
		stream = client.GetStream();
		_ = Task.Run(DispatchPushLoopAsync);
		_ = Task.Run(ReadLoopAsync);
	}

	internal static SevPlatformClient Connect(string host, int port, int timeoutMilliseconds)
	{
		if (string.IsNullOrEmpty(host) || port <= 0 || port > 65535)
		{
			throw new ArgumentException($"服务端地址 {host}:{port} 非法。");
		}
		TcpClient client = new TcpClient
		{
			NoDelay = true
		};
		try
		{
			if (!client.ConnectAsync(host, port).Wait(timeoutMilliseconds))
			{
				throw new TimeoutException($"连接服务端 {host}:{port} 超时（{timeoutMilliseconds} ms）。");
			}
			return new SevPlatformClient(client);
		}
		catch
		{
			client.Dispose();
			throw;
		}
	}

	/// <summary>
	/// 发一条请求并同步等待应答。返回应答载荷原文（已去命令码段）；
	/// 错误应答原样返回 <c>Err*&lt;码&gt;</c>，由调用方判定。
	/// </summary>
	internal string Request(uint command, string payload)
	{
		lock (requestGate)
		{
			if (disposed)
			{
				throw new ObjectDisposedException(nameof(SevPlatformClient));
			}
			TaskCompletionSource<string> pending = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
			Volatile.Write(ref pendingCommand, command);
			Volatile.Write(ref pendingRequest, pending);
			try
			{
				string request = SevPlatformFrameCodec.Compose(command, payload);
				byte[] frame = SevPlatformFrameCodec.Encode(request);
				stream.Write(frame, 0, frame.Length);
				stream.Flush();
			}
			catch
			{
				// 写失败：撤掉刚登记的等待项，避免下一个应答错配到它身上。
				Interlocked.CompareExchange(ref pendingRequest, null, pending);
				throw;
			}
			try
			{
				string response = pending.Task.GetAwaiter().GetResult();
				SunEyeVision.Log.LogHelper.Info($"[平台客户端] 命令 {command} 已应答，响应长度={response?.Length ?? 0}");
				// 【应答诊断·临时】界面参数单键读(1060)返回异常时看原文（UserData「操作不支持」定位）。
				if (command == CommandGetUiParamValue)
				{
					SunEyeVision.Log.LogHelper.Info($"[应答诊断] 1060 载荷={payload} 应答原文={response}");
				}
				return response;
			}
			catch
			{
				Interlocked.CompareExchange(ref pendingRequest, null, pending);
				throw;
			}
		}
	}

	/// <summary>按原厂 1001 注册：载荷为 <c>地址-类型</c>（<c>21</c> 详见取证文档字段表）。</summary>
	internal bool Register(string clientAddress, int clientType, out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandRegister, $"{clientAddress}-{clientType}");
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body != null && body.StartsWith("OK", StringComparison.Ordinal))
		{
			RegisteredAddress = clientAddress;
			ClientType = clientType;
			return true;
		}
		return false;
	}

	/// <summary>注册时上报的客户端类型，后续命令（如 1084 关闭方案）要带同一个值。</summary>
	internal int ClientType { get; private set; }

	/// <summary>关闭方案（原厂 1084，报文 <c>"%d-%u"</c> = (1084, 客户端类型)）。</summary>
	internal bool CloseSolution(out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandCloseSolution, ClientType.ToString(CultureInfo.InvariantCulture));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 新增模块（原厂 1020）：载荷 <c>父节点类型\t父节点ID\t模块DLL名\t显示名\t等待毫秒</c>；
	/// 应答 <c>OK\t节点ID\t模块类型\t模块名\t显示名</c>，按原厂解析逐段回填 <c>IMVS_MODULE_INFO</c>。
	/// </summary>
	internal bool AddOneModule(ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO input,
		out uint nodeId, out uint moduleType, out string moduleName, out string displayName, out int errorCode)
	{
		nodeId = 0u;
		moduleType = 0u;
		moduleName = string.Empty;
		displayName = string.Empty;
		errorCode = 0;
		string payload = string.Join(
			"\t",
			input.nParentNodeType.ToString(CultureInfo.InvariantCulture),
			input.nParentNodeID.ToString(CultureInfo.InvariantCulture),
			SunEyeVision.Util.StringUtil.UTF8GetString(input.strModuleDllName),
			SunEyeVision.Util.StringUtil.UTF8GetString(input.strDisplayName),
			input.nWaitTime.ToString(CultureInfo.InvariantCulture));
		string body = Request(CommandAddOneModule, payload);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		string[] fields = SevPlatformFrameCodec.SplitFields(body, '\t');
		if (fields.Length < 5 || !fields[0].StartsWith("OK", StringComparison.Ordinal))
		{
			errorCode = unchecked((int)0xE0000109);
			return false;
		}
		if (!uint.TryParse(fields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out nodeId)
			|| !uint.TryParse(fields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out moduleType))
		{
			errorCode = unchecked((int)0xE0000109);
			return false;
		}
		moduleName = fields[3];
		displayName = fields[4];
		return true;
	}

	/// <summary>
	/// 设置模块显示名（原厂 1018）：载荷 <c>模块ID-显示名</c>。名字可能含 <c>'-'</c>，
	/// 服务端按 <c>"%d-%u-%s"</c> 只切前两段（见 <see cref="SevPlatformHost"/> 的 1018 分支）。
	/// </summary>
	internal bool SetModuleDisplayName(uint moduleId, string name, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandSetModuleDisplayName,
			string.Concat(moduleId.ToString(CultureInfo.InvariantCulture), "-", name ?? string.Empty));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>设置流程名（原厂 1027）：载荷 <c>流程ID-名称</c>，切分口径同 1018。</summary>
	internal bool SetProcessName(uint processId, string name, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandSetProcessName,
			string.Concat(processId.ToString(CultureInfo.InvariantCulture), "-", name ?? string.Empty));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>写模块运行参数（原厂 1016 Set）：载荷 <c>模块ID-Set*名字*值</c>。</summary>
	internal bool SetParamValue(uint moduleId, string name, string value, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandSetParamValue,
			string.Concat(
				moduleId.ToString(CultureInfo.InvariantCulture),
				"-Set*",
				name,
				"*",
				value ?? string.Empty));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 写模块二进制参数（原厂 3026，见 <see cref="CommandSetBinaryData"/> 证据链）。
	/// 载荷：<c>模块ID\t参数名\tbase64(值)</c>——前两段为原厂口径，第三段为本产品数据直达适配。
	/// </summary>
	internal bool SetBinaryData(uint moduleId, string name, byte[] data, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandSetBinaryData,
			string.Concat(
				moduleId.ToString(CultureInfo.InvariantCulture),
				"\t",
				name ?? string.Empty,
				"\t",
				data == null || data.Length == 0 ? string.Empty : Convert.ToBase64String(data)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 读模块二进制参数（原厂 3027，见 <see cref="CommandGetBinaryData"/> 证据链）。
	/// 载荷 <c>模块ID\t参数名</c>，应答正文为 base64(值)。
	/// </summary>
	internal bool TryGetBinaryData(uint moduleId, string name, out byte[] data, out int errorCode)
	{
		errorCode = 0;
		data = null;
		string body = Request(
			CommandGetBinaryData,
			string.Concat(moduleId.ToString(CultureInfo.InvariantCulture), "\t", name ?? string.Empty));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		string encoded = body.Length > 2 ? body.Substring(2) : string.Empty;
		if (encoded.Length == 0)
		{
			data = Array.Empty<byte>();
			return true;
		}
		byte[] buffer = new byte[encoded.Length];
		if (!Convert.TryFromBase64String(encoded, buffer, out int writtenBytes))
		{
			errorCode = unchecked((int)0xE0000001);
			return false;
		}
		if (writtenBytes < buffer.Length)
		{
			Array.Resize(ref buffer, writtenBytes);
		}
		data = buffer;
		return true;
	}

	/// <summary>读模块运行参数（原厂 1016 Get）：载荷 <c>模块ID-Get*名字*缓冲长度</c>，应答 <c>OK&lt;值&gt;</c>。</summary>
	internal bool TryGetParamValue(uint moduleId, string name, uint bufferSize, out string value, out int errorCode)
	{
		errorCode = 0;
		value = null;
		string body = Request(
			CommandSetParamValue,
			string.Concat(
				moduleId.ToString(CultureInfo.InvariantCulture),
				"-Get*",
				name,
				"*",
				bufferSize.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		value = body.Length > 2 ? body.Substring(2) : string.Empty;
		return true;
	}

	/// <summary>设置模块数量上限（原厂 1010）：载荷 <c>上限</c>。</summary>
	internal bool SetMaxModuleNum(uint maxModuleNum, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandSetMaxModuleNum,
			maxModuleNum.ToString(CultureInfo.InvariantCulture));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 模块启用/禁用（原厂 1038）：载荷 <c>模块ID-启用标志-回调标志</c>。
	/// 原厂入口 <c>IMVS_EnableModule</c> 的回调标志恒为 1，故此处不接受调用方传值。
	/// </summary>
	internal bool EnableModule(uint moduleId, uint enableFlag, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandEnableModule,
			string.Concat(
				moduleId.ToString(CultureInfo.InvariantCulture),
				"-",
				enableFlag.ToString(CultureInfo.InvariantCulture),
				"-1"));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>流程屏蔽/解屏蔽（原厂 1034）：载荷 <c>流程ID-屏蔽标志</c>。</summary>
	internal bool ShieldProcess(uint processId, uint shieldFlag, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandShieldProcess,
			string.Concat(
				processId.ToString(CultureInfo.InvariantCulture),
				"-",
				shieldFlag.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>启动连续运行（我方 1030）：载荷为间隔毫秒，可空。</summary>
	internal bool StartContinuousRun(uint intervalMs, out int errorCode)
	{
		errorCode = 0;
		string payload = intervalMs == 0u
			? string.Empty
			: intervalMs.ToString(CultureInfo.InvariantCulture);
		string body = Request(CommandStartContinuousRun, payload);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>方案级连续运行间隔（原厂 1009）：载荷 = 间隔毫秒。</summary>
	internal bool SetContinuousRunInterval(uint intervalMs, out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandSetContinuousRunInterval, intervalMs.ToString(CultureInfo.InvariantCulture));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>单流程连续运行间隔（原厂 1033）：载荷 = 流程 ID-间隔毫秒。</summary>
	internal bool SetContinuousRunIntervalV30(uint processId, uint intervalMs, out int errorCode)
	{
		errorCode = 0;
		string payload = string.Concat(
			processId.ToString(CultureInfo.InvariantCulture),
			"-",
			intervalMs.ToString(CultureInfo.InvariantCulture));
		string body = Request(CommandSetContinuousRunIntervalV30, payload);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>停止全部连续运行（我方 1031）：载荷为空。</summary>
	internal bool StopContinuousRun(out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandStopContinuousRun, null);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>查询流程列表（我方 1035）：应答 base64(id:name;…)。</summary>
	internal bool TryGetProcessList(out string base64Payload, out int errorCode)
	{
		errorCode = 0;
		base64Payload = null;
		string body = Request(CommandGetProcessList, null);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		base64Payload = body.Length > 3 ? body.Substring(3) : string.Empty;
		return true;
	}

	/// <summary>
	/// 保存方案（原厂 <c>SM_SaveSolution</c> 0x43d = 1085，<c>05805_180665c60:242-247</c>）。
	/// 载荷「路径 \t 密码」；服务端按自己的对象图写文件，应答 OK 表示已落盘。
	/// </summary>
	internal bool TrySaveSolution(string path, string password, out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandSaveSolution,
			string.Concat(path ?? string.Empty, "\t", password ?? string.Empty));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 加载方案（原厂 <c>SM_LoadSolution</c> 0x43e = 1086，<c>05808_180666cb0:415-419</c>）。
	/// 载荷「路径 \t 密码」；服务端按同一文件重建自己的对象图与引擎表，应答 OK 表示已装载。
	/// </summary>
	internal bool TryLoadSolution(string path, string password, out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandLoadSolution,
			string.Concat(path ?? string.Empty, "\t", password ?? string.Empty));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 写参数绑定（原厂 <c>SM_BindGlobalVarParam</c> 0x417 = 1047 / <c>SM_SetModuleParamBinding</c> 0x45c = 1116，
	/// 报文原型 <c>"%d-%u-%s"</c>，见 <c>05919_180695950:100-106</c> / <c>05976_1806ab0b0:127-128</c>）。
	/// 本方载荷「模块ID \t 参数名 \t base64(绑定项结构体)」，绑定项结构按现有本地实现原样过界。
	/// </summary>
	internal bool TrySetParamBinding(bool globalVar, uint moduleId, string paramName, byte[] item, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			globalVar ? CommandBindGlobalVarParam : CommandSetModuleParamBinding,
			string.Concat(
				moduleId.ToString(CultureInfo.InvariantCulture),
				"\t",
				paramName ?? string.Empty,
				"\t",
				item == null || item.Length == 0 ? string.Empty : Convert.ToBase64String(item)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 删参数绑定（原厂 <c>SM_UnBindGlobalVarParam</c> 0x418 = 1048 / <c>SM_DelModuleParamBinding</c> 0x45d = 1117，
	/// 报文原型 <c>"%d-%u-%s"</c>，见 <c>05920_180695ca0:97-98</c> / <c>05977_1806ab500:97-98</c>）。
	/// 本方载荷「模块ID \t 参数名」。
	/// </summary>
	internal bool TryDeleteParamBinding(bool globalVar, uint moduleId, string paramName, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			globalVar ? CommandUnbindGlobalVarParam : CommandDelModuleParamBinding,
			string.Concat(moduleId.ToString(CultureInfo.InvariantCulture), "\t", paramName ?? string.Empty));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 读全局变量绑定（原厂 <c>SM_GetBindGlobalVarParam</c> 0x41a = 1050，报文原型 <c>"%d-%d-%s"</c>）。
	/// 本方载荷「模块ID \t 起始下标 \t 页大小」；应答 base64(<c>总数|本页条数|base64(绑定项)…</c>)，
	/// 绑定项字节由服务端原样回传（写入时即为同结构字节，客户端据此还原结构体）。
	/// </summary>
	internal bool TryGetBindGlobalVarParam(uint moduleId, int index, int queNum,
		out string base64Payload, out int errorCode)
	{
		errorCode = 0;
		base64Payload = null;
		string body = Request(CommandGetBindGlobalVarParam, string.Concat(
			moduleId.ToString(CultureInfo.InvariantCulture), "\t",
			index.ToString(CultureInfo.InvariantCulture), "\t",
			queNum.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		base64Payload = body.Length > 3 ? body.Substring(3) : string.Empty;
		return true;
	}

	/// <summary>
	/// 读模块参数绑定列表（原厂 <c>SM_GetModuleParamBindingList</c> 0x45e = 1118，报文原型 <c>"%d-%d-%s"</c>）。
	/// 载荷与应答口径同 <see cref="TryGetBindGlobalVarParam"/>。
	/// </summary>
	internal bool TryGetModuleParamBindingList(uint moduleId, int index, int queNum,
		out string base64Payload, out int errorCode)
	{
		errorCode = 0;
		base64Payload = null;
		string body = Request(CommandGetModuleParamBindingList, string.Concat(
			moduleId.ToString(CultureInfo.InvariantCulture), "\t",
			index.ToString(CultureInfo.InvariantCulture), "\t",
			queNum.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		base64Payload = body.Length > 3 ? body.Substring(3) : string.Empty;
		return true;
	}

	/// <summary>
	/// 查 IO 是否被订阅（原厂 <c>SM_QueryIOBeSubscribed</c> 0x47a = 1146，报文原型 <c>"%d-%u-%s"</c>）。
	/// 本方载荷「模块ID \t 输入名」（输入名为空表示该模块全部订阅）；
	/// 应答 base64(<c>条数|base64(订阅结构)…</c>)。
	/// </summary>
	internal bool TryQueryIOBeSubscribed(uint moduleId, string ioName,
		out string base64Payload, out int errorCode)
	{
		errorCode = 0;
		base64Payload = null;
		string body = Request(CommandQueryIOBeSubscribed,
			string.Concat(moduleId.ToString(CultureInfo.InvariantCulture), "\t", ioName ?? string.Empty));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		base64Payload = body.Length > 3 ? body.Substring(3) : string.Empty;
		return true;
	}

	/// <summary>
	/// 删除某输入端口上的参数订阅（原厂 <c>SM_DeleteIOBeSubscribedByParams</c> 1147）。
	/// 本方载荷「模块ID \t 输入名」（输入名为空表示该模块全部输入端口），应答 <c>OK</c>。
	/// </summary>
	internal bool DeleteIoSubscribedByParams(uint moduleId, string ioName, out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandDeleteIoSubscribedByParams,
			string.Concat(moduleId.ToString(CultureInfo.InvariantCulture), "\t", ioName ?? string.Empty));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 读流程「屏蔽全局控制」标记（原厂 <c>SM_GetProcedureShieldGlobalCtrl</c> 0x40d = 1037，
	/// 报文 <c>"%d-%u"</c> = 命令码 + 流程 ID，见 <c>05843_180674330:70-72</c>）。
	/// 应答 <c>OK-&lt;标记&gt;</c>。
	/// </summary>
	internal bool TryGetProcedureShieldGlobalCtrl(uint processId, out uint shieldFlag, out int errorCode)
	{
		errorCode = 0;
		shieldFlag = 0u;
		string body = Request(CommandGetProcedureShieldGlobalCtrl,
			processId.ToString(CultureInfo.InvariantCulture));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		string value = body.Length > 3 ? body.Substring(3) : "0";
		return uint.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out shieldFlag);
	}

	/// <summary>
	/// 读全方案是否有流程被屏蔽（原厂 <c>SM_GetAllProcedureShieldState</c> 0x450 = 1104，
	/// 报文 <c>"%d"</c> 只带命令码，见 <c>05844_180674840:70-71</c>）。应答 <c>OK-&lt;标记&gt;</c>。
	/// </summary>
	internal bool TryGetAllProcedureShieldState(out uint shieldFlag, out int errorCode)
	{
		errorCode = 0;
		shieldFlag = 0u;
		string body = Request(CommandGetAllProcedureShieldState, null);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		string value = body.Length > 3 ? body.Substring(3) : "0";
		return uint.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out shieldFlag);
	}

	/// <summary>
	/// 取方案修改标记（原厂 <c>SM_GetSolModifyInfo</c> = 1078，报文 <c>"%d"</c> 无字段，
	/// 应答 <c>OK-&lt;标记&gt;</c>，客户端 <c>atoi</c> 取整）。
	/// </summary>
	internal bool TryGetSolModifyInfo(out uint modified, out int errorCode)
	{
		errorCode = 0;
		modified = 0u;
		string body = Request(CommandGetSolModifyInfo, null);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		string value = body.Length > 3 ? body.Substring(3) : "0";
		return uint.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out modified);
	}

	/// <summary>写方案修改标记（原厂 <c>SM_SetSolModifyFlag</c> = 1080，报文 <c>"%d-%u"</c>）。</summary>
	internal bool TrySetSolModifyFlag(uint state, out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandSetSolModifyFlag, state.ToString(CultureInfo.InvariantCulture));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 批量查询模块加载/使能状态（原厂 <c>SM_GetMultiObjectLoadState</c> = 1142，权威表字节扫描；
	/// 客户端实现 <c>05846_180675850</c>）。载荷模块 ID 逗号串，应答 <c>OK-&lt;base64(id,enable,callback;…)&gt;</c>。
	/// </summary>
	internal bool TryGetMultiObjectLoadState(string idPayload, out string base64Payload, out int errorCode)
	{
		errorCode = 0;
		base64Payload = null;
		string body = Request(CommandGetMultiObjectLoadState, idPayload);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		base64Payload = body.Length > 3 ? body.Substring(3) : string.Empty;
		return true;
	}

	/// <summary>查询模块连线（我方 1036）：载荷模块 ID 逗号串，应答 base64(pre:next;…)。</summary>
	internal bool TryGetModuleConnects(string idPayload, out string base64Payload, out int errorCode)
	{
		return TryGetOkBase64(CommandGetModuleConnects, idPayload, out base64Payload, out errorCode);
	}

	/// <summary>
	/// 首层连线（原厂 <c>IMVS_GetFirstLayerModuleConnect</c>）：1064 载荷按原厂 `"%d-%u-%u"`
	/// 拼成 `&lt;对象ID&gt;-&lt;对象类型&gt;`（帧组装再前置命令号，见 `SevPlatformFrameCodec.Compose`）。
	/// </summary>
	internal bool TryGetFirstLayerModuleConnects(uint objectId, uint objectType, out string base64Payload, out int errorCode)
	{
		string payload = objectId.ToString(CultureInfo.InvariantCulture) + "-" + objectType.ToString(CultureInfo.InvariantCulture);
		return TryGetOkBase64(CommandGetFirstLayerModuleConnect, payload, out base64Payload, out errorCode);
	}

	/// <summary>首层订阅（原厂 <c>IMVS_GetFirstLayerModuleSubscribe</c>）：1065，载荷同上。</summary>
	internal bool TryGetFirstLayerModuleSubscribes(uint objectId, uint objectType, out string base64Payload, out int errorCode)
	{
		string payload = objectId.ToString(CultureInfo.InvariantCulture) + "-" + objectType.ToString(CultureInfo.InvariantCulture);
		return TryGetOkBase64(CommandGetFirstLayerModuleSubscribe, payload, out base64Payload, out errorCode);
	}

	/// <summary>发命令并取 <c>OK-&lt;base64&gt;</c> 应答体（无载荷体时为空串）。</summary>
	private bool TryGetOkBase64(uint command, string payload, out string base64Payload, out int errorCode)
	{
		errorCode = 0;
		base64Payload = null;
		string body = Request(command, payload);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		base64Payload = body.Length > 3 ? body.Substring(3) : string.Empty;
		return true;
	}

	/// <summary>界面参数自定义载荷（我方 1037 op=5 等）：payload 由调用方按 1037 契约拼装。</summary>
	internal bool UiParamRaw(int op, string payload, out string base64Result, out int errorCode)
	{
		errorCode = 0;
		base64Result = null;
		uint rawCommand = op switch
		{
			4 => CommandGetUiParamValueByObject,
			5 => CommandFuzzyQueryUiParamValue,
			_ => CommandCheckUiParamExist
		};
		string body = Request(rawCommand, payload);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		base64Result = body.Length > 3 ? body.Substring(3) : string.Empty;
		return true;
	}

	/// <summary>界面参数操作（我方 1037）：op 0=检查 1=读 2=写 3=删。</summary>
	internal bool UiParam(int op, uint moduleId, string key, string base64Value, out string base64Result, out int errorCode)
	{
		errorCode = 0;
		base64Result = null;
		// 原厂空实现证据（02119 case 0x423/0x424）：1059/1060 服务端直接回 -0x1ffffff9（操作不支持），
		// 单键 UI 参数读实际走 1061（按对象取全部）——op 0/1 统一投 1061 后在客户端取键。
		uint uiCommand = op switch
		{
			0 => CommandGetUiParamValueByObject,
			1 => CommandGetUiParamValueByObject,
			2 => CommandSetUiParamValue,
			3 => CommandDeleteUiParamValue,
			4 => CommandGetUiParamValueByObject,
			_ => CommandFuzzyQueryUiParamValue
		};
		string payload = string.Concat(
			moduleId.ToString(CultureInfo.InvariantCulture),
			"",
			key ?? string.Empty,
			op == 2 ? "" + (base64Value ?? string.Empty) : string.Empty);
		string body = Request(uiCommand, payload);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		if (op == 0 || op == 1 || op == 4)
		{
			base64Result = body.Length > 3 ? body.Substring(3) : string.Empty;
		}
		return true;
	}

	/// <summary>
	/// 清空某对象的全部界面参数（原厂 <c>SM_DeleteAllUIParamValue</c> 1079）。载荷 = 对象 ID；应答 <c>OK</c>。
	/// </summary>
	internal bool DeleteAllUiParamValue(uint objectId, out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandDeleteAllUiParamValue, objectId.ToString(CultureInfo.InvariantCulture));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 恢复模块算法参数为声明默认值（原厂 <c>SM_SetDefaultParamList</c> 1049）。载荷 = 模块 ID；应答 <c>OK</c>。
	/// </summary>
	internal bool SetDefaultParamList(uint moduleId, out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandSetDefaultParamList, moduleId.ToString(CultureInfo.InvariantCulture));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 复制模块参数（原厂 <c>SM_CopyModuleParam</c> 1040 / <c>SM_CopyModuleAlgParam</c> 1045）。
	/// 载荷 <c>源ID \t 目标ID</c>；应答 <c>OK</c>。
	/// </summary>
	internal bool CopyModuleParam(uint sourceId, uint destId, bool algorithmOnly, out int errorCode)
	{
		errorCode = 0;
		string body = Request(algorithmOnly ? CommandCopyModuleAlgParam : CommandCopyModuleParam,
			string.Concat(sourceId.ToString(CultureInfo.InvariantCulture), "\t",
				destId.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 写组 IO 上报模式（原厂 <c>SM_SetGroupIOReportMode</c> 1167）。
	/// 载荷 <c>组ID \t 条目数 \t base64(参数名) \t 模式 …</c>；应答 <c>OK</c>。
	/// 参数名用 base64 是为了不依赖名字里的分隔符假设。
	/// </summary>
	internal bool SetGroupIoReportModes(uint groupId, IReadOnlyList<KeyValuePair<string, uint>> modes, out int errorCode)
	{
		errorCode = 0;
		if (modes == null)
		{
			errorCode = SevPlatformHost.ParamNotExist;
			return false;
		}
		StringBuilder payload = new StringBuilder();
		payload.Append(groupId.ToString(CultureInfo.InvariantCulture))
			.Append('\t')
			.Append(modes.Count.ToString(CultureInfo.InvariantCulture));
		foreach (KeyValuePair<string, uint> pair in modes)
		{
			payload.Append('\t')
				.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(pair.Key ?? string.Empty)))
				.Append('\t')
				.Append(pair.Value.ToString(CultureInfo.InvariantCulture));
		}
		string body = Request(CommandSetGroupIoReportMode, payload.ToString());
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 读流程运行参数（停止 NG 动作，原厂 <c>SM_GetProcRunParam</c> 1056）。
	/// 载荷 = 流程 ID；应答 <c>OK-&lt;动作&gt;</c>。
	/// </summary>
	internal bool TryGetProcRunParam(uint processId, out uint stopAction, out int errorCode)
	{
		errorCode = 0;
		stopAction = 0;
		string body = Request(CommandGetProcRunParam, processId.ToString(CultureInfo.InvariantCulture));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		// 值应答是 "OK<值>"（与 1016 读值同口径），不带 '-' 分隔，所以从第 2 位起取。
		string tail = body.Length > 2 ? body.Substring(2) : string.Empty;
		return uint.TryParse(tail, NumberStyles.Integer, CultureInfo.InvariantCulture, out stopAction);
	}

	/// <summary>
	/// 关闭/删除模块（原厂 1004）：载荷 <c>none-模块ID</c>（<c>%s</c> 段是常量 "none"）。
	/// </summary>
	internal bool CloseOneModule(uint moduleId, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandCloseOneModule,
			string.Concat("none-", moduleId.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 连接两个模块（原厂 1005）：载荷 <c>none-前置ID-none-后置ID</c>，两处 <c>%s</c>
	/// 都是常量 "none"，实参只有两个模块 ID。
	/// </summary>
	internal bool ConnectOneModule(uint preModuleId, uint nextModuleId, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandConnectOneModule,
			string.Concat(
				"none-",
				preModuleId.ToString(CultureInfo.InvariantCulture),
				"-none-",
				nextModuleId.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>断开两个模块（原厂 1006）：载荷口径同 1005。</summary>
	internal bool DisconnectOneModule(uint preModuleId, uint nextModuleId, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandDisconnectOneModule,
			string.Concat(
				"none-",
				preModuleId.ToString(CultureInfo.InvariantCulture),
				"-none-",
				nextModuleId.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>在指定流程下新建模块（原厂 1019）：载荷 <c>模块名-流程ID</c>。</summary>
	internal bool AddOneModuleWithProcId(string moduleName, uint processId, out int errorCode)
	{
		return AddOneModuleWithProcId(moduleName, processId, out _, out errorCode);
	}

	/// <summary>按流程新建模块并取回服务端分配的节点 ID（应答 <c>OK-&lt;id&gt;</c>，T11b 方案镜像用）。</summary>
	internal bool AddOneModuleWithProcId(string moduleName, uint processId, out uint remoteNodeId, out int errorCode)
	{
		errorCode = 0;
		remoteNodeId = 0u;
		string body = Request(
			CommandAddOneModuleWithProcId,
			string.Concat(moduleName ?? string.Empty, "-", processId.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		string idSegment = body.Length > 3 ? body.Substring(3) : string.Empty;
		if (idSegment.Length > 0)
		{
			uint.TryParse(idSegment, NumberStyles.Integer, CultureInfo.InvariantCulture, out remoteNodeId);
		}
		return true;
	}

	/// <summary>
	/// 订阅/撤销结果（原厂 1011/1012）：8 个字段按 <see cref="ImvsSdkDefine.IMVS_SUBSCRIBE_INFO"/>
	/// 的成员顺序以 <c>" . "</c> 连接，命令码后用 <c>'-'</c>。
	/// </summary>
	internal bool SubscribeResult(ImvsSdkDefine.IMVS_SUBSCRIBE_INFO info, bool unsubscribe, out int errorCode)
	{
		errorCode = 0;
		string payload = string.Join(
			" . ",
			info.nSubModuleID.ToString(CultureInfo.InvariantCulture),
			SunEyeVision.Util.StringUtil.UTF8GetString(info.strSubInput),
			info.nPubModuleID.ToString(CultureInfo.InvariantCulture),
			SunEyeVision.Util.StringUtil.UTF8GetString(info.strPubOutput),
			info.nIsPubConstant.ToString(CultureInfo.InvariantCulture),
			info.nIndexModuleID.ToString(CultureInfo.InvariantCulture),
			SunEyeVision.Util.StringUtil.UTF8GetString(info.strIndex),
			info.nIsIndexConstant.ToString(CultureInfo.InvariantCulture));
		string body = Request(
			unsubscribe ? CommandUnsubscribeResultEx : CommandSubscribeResultEx,
			payload);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>按原厂 1002 注销：载荷首项为客户端地址（原厂删心跳地址）。</summary>
	internal bool Unregister(string clientAddress, out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandUnregister, clientAddress);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>删除流程（原厂 1026）：载荷 <c>流程ID-客户端类型</c>，服务端删完广播 2017。</summary>
	internal bool DeleteOneProcess(uint processId, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandDeleteOneProcess,
			string.Concat(
				processId.ToString(CultureInfo.InvariantCulture),
				"-",
				ClientType.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 独立读循环：应答交给等待项，推送交给订阅者。
	/// 连接断开时把未完成的请求置为失败，而不是让调用方无限等待。
	/// </summary>
	private async Task ReadLoopAsync()
	{
		try
		{
			while (!shutdown.IsCancellationRequested)
			{
				string frame = await SevPlatformFrameCodec.ReadAsync(stream, shutdown.Token).ConfigureAwait(false);
				if (frame == null)
				{
					break;
				}
				if (!SevPlatformFrameCodec.TryParse(frame, out uint macro, out string body))
				{
					LogHelper.Error($"平台报文无法解析，已丢弃：{frame}");
					continue;
				}
				// 应答判定：宏号等于当前在等的命令号即应答（我方单请求串行，服务端按序应答）。
				// 不能用号段阈值：原厂请求-应答命令 0xbd2=3026 超过推送阈值，曾被当推送丢弃后
				// 客户端一直等到超时（T10d 3026 案例）。
				TaskCompletionSource<string> pendingResponse = Volatile.Read(ref pendingRequest);
				if (pendingResponse != null && Volatile.Read(ref pendingCommand) == macro
					&& Interlocked.CompareExchange(ref pendingRequest, null, pendingResponse) == pendingResponse)
				{
					pendingResponse.TrySetResult(body);
					continue;
				}
				// 推送交给独立分发线程：读循环必须随时回到收包，否则订阅方在推送处理里
				// 再发的请求会自己等自己（请求-应答共用一条连接）。
				try
				{
					pushQueue.Add((macro, body));
				}
				catch (InvalidOperationException)
				{
					// 连接已在关闭，丢弃后续推送。
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (IOException ex)
		{
			if (!shutdown.IsCancellationRequested)
			{
				LogHelper.Error($"平台连接读失败：{ex.Message}");
			}
		}
		finally
		{
			TaskCompletionSource<string> pending = Interlocked.Exchange(ref pendingRequest, null);
			pending?.TrySetException(new IOException("服务端在应答前关闭了连接。"));
		}
	}

	private void RaisePlatformOutput(uint macro, string body)
	{
		Action<uint, string> handlers = PlatformOutput;
		if (handlers == null)
		{
			return;
		}
		try
		{
			handlers(macro, body);
		}
		catch (Exception ex)
		{
			// 订阅方异常不能拖垮分发线程，否则后续推送与应答全部停摆。
			LogHelper.Error($"平台推送处理抛出异常（宏 {macro}）：{ex.Message}");
		}
	}

	/// <summary>
	/// 推送分发线程：把推送处理移出读循环线程。
	///
	/// 读循环同时负责把应答交给等待项，订阅方在推送处理里可能再发请求
	/// （例如结果回灌时客户端按需读端口定义 3027）。若就地处理，读循环被占住，
	/// 自己发的请求永远等不到应答（请求-应答共用一条连接），表现为界面所有操作卡死。
	/// 原厂的 PUB 回调同样在独立线程上触发（<c>ServerMsgCallbackFuncSub</c>），不在收包线程里做业务。
	/// </summary>
	private async Task DispatchPushLoopAsync()
	{
		try
		{
			foreach ((uint macro, string body) in pushQueue.GetConsumingEnumerable(shutdown.Token))
			{
				RaisePlatformOutput(macro, body);
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	public void Dispose()
	{
		if (disposed)
		{
			return;
		}
		disposed = true;
		try
		{
			shutdown.Cancel();
		}
		catch (ObjectDisposedException)
		{
		}
		try
		{
			pushQueue.CompleteAdding();
		}
		catch (ObjectDisposedException)
		{
		}
		stream.Dispose();
		client.Dispose();
		shutdown.Dispose();
	}
}
