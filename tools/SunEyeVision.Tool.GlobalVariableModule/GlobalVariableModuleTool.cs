using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.XmlParser.Variable;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Tool.GlobalVariableModule;

public class GlobalVariableModuleTool : SevModule, IVarModule
{
	private const string VarCountParam = "VarCount";

	private const string VarGroupInfoParam = "VarGroupInfo";

	private const string GlobalValueListParam = "GlobalValueList";

	private const string GlobalValueListTextParam = "GlobalValueList-str";

	private const string AddVarParam = "AddVar";

	private const string ModifyVarParam = "ModifyVar";

	private const string DeleteVarParam = "DeleteVar";

	private const string AddGroupParam = "AddGroup";

	private const string DeleteGroupParam = "DeleteGroup";

	private const string RenameGroupParam = "ReNameGroup";

	private const string InitGroupInfoParam = "InitGroupInfo";

	private const string ScriptValuePrefix = "GlobalScipt-";

	private VariableManager varManager = null;

	/// <summary>
	/// 变量表真源：原厂由 <c>GlobalVariableModule.dll</c> 的 <c>CVariableModuBase</c> 持有，
	/// 对外经 <c>VarCount</c> / <c>GlobalValueList</c> / <c>GlobalValueList-str</c> / <c>VarGroupInfo</c>
	/// 四个参数暴露；本产品没有原生模块，改由本对象持有并回写同名参数。
	/// </summary>
	private readonly GlobalVariableStore varStore = new GlobalVariableStore();

	private uint VarValueReportUseCount = 0u;

	public override bool IsGlobalModu => true;

	bool IVarModule.VarValueReportEnable
	{
		set
		{
			if (value)
			{
				if (VarValueReportUseCount == 0)
				{
					ServerSDKManager.serverSDKManager.mModuleManager.SetVarReportState(ID, 1);
				}
				VarValueReportUseCount++;
			}
			else if (VarValueReportUseCount != 0)
			{
				VarValueReportUseCount--;
				if (VarValueReportUseCount == 0)
				{
					ServerSDKManager.serverSDKManager.mModuleManager.SetVarReportState(ID, 0);
				}
			}
		}
	}

	private event EventHandler VarValueReport;

	event EventHandler IVarModule.VarValueReportEvent
	{
		add
		{
			VarValueReport += value;
		}
		remove
		{
			VarValueReport -= value;
		}
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public GlobalVariableModuleTool()
	{
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public GlobalVariableModuleTool(object param)
		: base(param, "GlobalVariableModule")
	{
		varManager = new VariableManager(this);
	}

	public GlobalVariableModuleTool(ISubjectModel proxyModule)
		: base(proxyModule)
	{
	}

	public override void InitGlobalIo()
	{
		base.InitGlobalIo();
		GlobalVarHelper.InitGlobalVarOutputIO(IsParastic ? HostModule : this);
	}

	/// <summary>
	/// 模块创建完成：按已有变量表建立参数与输出端口。
	///
	/// 两条路径都要照顾：
	/// 1. 新建方案——此时表为空，写入四个参数初值（原厂这四个参数由原生模块对象在构造时建立，
	///    读取端 <c>VariableManager.GetAllVar</c> 与回写端 <c>InitGlobalVarOutputIO</c> 都直接取数）；
	/// 2. 装载方案——文件层先还原引擎参数表、后建模块对象（<c>SevSolutionFileStore.Load</c> 的
	///    RestoreEngineModule → EnsureGlobalVariableModule），此时表已在引擎侧，
	///    必须按它还原，不能用空表覆盖，否则刚读出的变量表会被清空。
	/// </summary>
	protected override void OnModuleCreated()
	{
		base.OnModuleCreated();
		if (RestoreFromExistingTable())
		{
			// 装载路径：表来自方案，不回写参数，只物化取值通道与端口。
			PublishVarTable(rebuildOutputs: false, markModified: false);
			GlobalVarHelper.InitGlobalVarOutputIO(IsParastic ? HostModule : this);
			return;
		}
		// 新建路径：此时模块尚未登记到 SevSolution.AllModules，按表建端口的读取会落空；
		// 创建期表必为空，无需同步端口，只把四个参数写成初始值。
		PublishVarTable(rebuildOutputs: false);
	}

	/// <summary>
	/// 从引擎侧已有的变量表还原（方案装载时文件层先写参数/自定义段，再建模块对象）。
	/// 返回 false 表示引擎侧没有变量表，属新建模块。
	/// </summary>
	private bool RestoreFromExistingTable()
	{
		byte[] varData = GetCustomData(VarDataSectionName);
		if (varData != null && varData.Length > 0 && varStore.LoadFromXml(StringUtil.UTF8GetString(varData)))
		{
			return true;
		}
		if (TryGetParam(GlobalValueListTextParam, out string text) && varStore.LoadFromXml(text))
		{
			return true;
		}
		return TryGetBinaryParam(GlobalValueListParam, out byte[] table) && varStore.LoadFromVariableBuffer(table);
	}

	/// <summary>
	/// 字符串命令参数的业务含义。原厂由 <c>GlobalVariableModule.dll</c> 的
	/// <c>CVariableModuBase::SetParam</c> 解释（<c>0x18001f8c0.c</c>），本产品在此落地：
	/// 变量增删改、分组增删改、默认分组、以及 <c>GlobalScipt-&lt;变量名&gt;</c> 赋值。
	/// </summary>
	protected override void OnParamChanged(string key, string value)
	{
		base.OnParamChanged(key, value);
		if (string.IsNullOrEmpty(key))
		{
			return;
		}
		int result;
		switch (key)
		{
		case DeleteVarParam:
			result = varStore.DeleteVariable(value);
			break;
		case AddGroupParam:
			result = varStore.AddGroup(value);
			break;
		case DeleteGroupParam:
			result = varStore.DeleteGroup(value);
			break;
		case RenameGroupParam:
			result = varStore.RenameGroup(value);
			break;
		case InitGroupInfoParam:
			result = varStore.InitGroupInfo(value);
			break;
		case VarGroupInfoParam:
			result = varStore.SetGroupInfo(value);
			break;
		default:
			if (key.StartsWith(ScriptValuePrefix, StringComparison.Ordinal))
			{
				result = varStore.SetValueFromText(ScriptVarName(key.Substring(ScriptValuePrefix.Length)), value);
				break;
			}
			return;
		}
		PublishVarTable();
		ThrowIfVarOperationFailed(result);
	}

	/// <summary>
	/// 二进制命令参数的业务含义：<c>AddVar</c>（完整 <c>IMVS_VARIABLE</c>）与
	/// <c>ModifyVar</c>（<c>IMVS_MODIFY_VAR</c>）对应原厂同名动作（<c>0x18001f8c0.c:1755/1919</c>）。
	/// </summary>
	protected override void OnBinaryParamChanged(string key)
	{
		base.OnBinaryParamChanged(key);
		if (string.IsNullOrEmpty(key))
		{
			return;
		}
		if (key.StartsWith(ScriptValuePrefix, StringComparison.Ordinal))
		{
			// 超过 256 字节的变量值由客户端走二进制写入（GlobalVariableModuleTool.SetGlobalVar），
			// 载荷是补零的 UTF-8 文本；与原厂字符串通道同一语义。
			byte[] textPayload = TryGetBinaryParam(key, out byte[] scriptValue) ? scriptValue : null;
			string text = StringUtil.UTF8GetString(textPayload ?? Array.Empty<byte>()).TrimEnd('\0');
			int scriptResult = varStore.SetValueFromText(ScriptVarName(key.Substring(ScriptValuePrefix.Length)), text);
			if (scriptResult != 0)
			{
				// 变量不存在/类型不符时写入被拒：引擎参数表里的这条取值通道必须回滚，
				// 否则后续 GetGlobalVariable 会读到从未生效的幻影值（实测：写 var1 失败但读回 123）。
				RemoveParam(key);
				ThrowIfVarOperationFailed(scriptResult);
			}
			PublishVarTable();
			return;
		}
		if (key != AddVarParam && key != ModifyVarParam)
		{
			return;
		}
		if (!TryGetBinaryParam(key, out byte[] payload))
		{
			throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
		}
		int result = key == AddVarParam ? varStore.AddVariable(payload) : varStore.ModifyVariable(payload);
		PublishVarTable();
		ThrowIfVarOperationFailed(result);
	}

	/// <summary>
	/// 方案参数恢复后重建变量表：优先用 <c>GlobalValueList-str</c>（带分组、链接、组合子项），
	/// 文本缺失时退回 <c>GlobalValueList</c> 二进制清单。
	/// 只重建内部表并补端口，不回写参数（参数已是文件里的值，回写会把打开方案误标为已修改）。
	/// </summary>
	protected override void OnParamsRestored()
	{
		base.OnParamsRestored();
		// 原厂方案的变量表落在 13000 块的自定义数据段 V440VarData（vm-full.sol 实测：该块参数区
		// 没有 VarCount / GlobalValueList），文件层按同名 UI 参数注入，这里优先按它还原。
		byte[] varData = GetCustomData(VarDataSectionName);
		bool restored = varData != null && varData.Length > 0
			&& varStore.LoadFromXml(StringUtil.UTF8GetString(varData));
		if (!restored)
		{
			string xml = TryGetParam(GlobalValueListTextParam, out string text) ? text : null;
			restored = varStore.LoadFromXml(xml);
			if (!restored && TryGetBinaryParam(GlobalValueListParam, out byte[] table))
			{
				varStore.LoadFromVariableBuffer(table);
			}
		}
		// 恢复态不回写变量表参数，只物化取值通道与端口，避免打开方案即被标记为已修改。
		PublishVarTable(rebuildOutputs: false, markModified: false);
		GlobalVarHelper.InitGlobalVarOutputIO(IsParastic ? HostModule : this);
	}

	/// <summary>
	/// 方案保存：把变量表交给文件层，落到 13000 块的 <c>V440VarData</c> 自定义数据段。
	/// 原厂方案的变量表只写这一处（vm-full.sol 的 13000 块参数区没有 VarCount / GlobalValueList）。
	/// </summary>
	public override string ExportCustomData()
	{
		return varStore.BuildVarDataXml();
	}

	/// <summary>方案装载：从 <c>V440VarData</c> 段还原变量表（与 <see cref="ExportCustomData"/> 成对）。</summary>
	public override void ImportCustomData(string data)
	{
		if (string.IsNullOrWhiteSpace(data))
		{
			return;
		}
		varStore.LoadFromXml(data);
		PublishVarTable(rebuildOutputs: true, markModified: false);
	}

	/// <summary>已经物化过的脚本取值通道完整参数名（含带 <c>%</c> 与短名两种写法），用于删除后清理。</summary>
	private readonly HashSet<string> publishedScriptValues = new HashSet<string>(StringComparer.Ordinal);

	/// <summary>
	/// 方案持久化只保留模块自定义数据段（<c>V440VarData</c>，见 <see cref="ExportCustomData"/>）。
	/// <c>VarCount</c> / <c>VarGroupInfo</c> / <c>GlobalValueList</c> 是读取时由变量表派生的投影
	/// （原厂 <c>0x18001c5a0.c</c> 现场计算，二进制里的 <c>stVarValue</c> 指针不跨进程），
	/// <c>GlobalValueList-str</c> 是同一份表的运行期文本投影，原厂方案帧里也不出现这两项；
	/// 其余是原厂一次性命令参数与 <c>GlobalScipt-</c> 取值通道，都不应落盘。
	/// </summary>
	protected override bool IsTransientParam(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		if (key.StartsWith(ScriptValuePrefix, StringComparison.Ordinal))
		{
			return true;
		}
		switch (key)
		{
		case VarCountParam:
		case VarGroupInfoParam:
		case GlobalValueListParam:
		case GlobalValueListTextParam:
		case AddVarParam:
		case ModifyVarParam:
		case DeleteVarParam:
		case AddGroupParam:
		case DeleteGroupParam:
		case RenameGroupParam:
		case InitGroupInfoParam:
			return true;
		default:
			return false;
		}
	}

	/// <summary>把变量表回写为同名参数，并按需同步输出端口集合（原厂变量增删后重绑 IO）。</summary>
	private void PublishVarTable(bool rebuildOutputs = true, bool markModified = true)
	{
		if (markModified)
		{
			SetParamValue(VarCountParam, varStore.GetVarCountText());
			SetParamValue(VarGroupInfoParam, varStore.GetGroupInfoText());
			SetBinaryParamValue(GlobalValueListParam, varStore.BuildVariableBuffer());
			SetParamValue(GlobalValueListTextParam, varStore.BuildXml());
		}
		else
		{
			SetRuntimeParamValue(VarCountParam, varStore.GetVarCountText());
			SetRuntimeParamValue(VarGroupInfoParam, varStore.GetGroupInfoText());
			SetRuntimeBinaryParamValue(GlobalValueListParam, varStore.BuildVariableBuffer());
			SetRuntimeParamValue(GlobalValueListTextParam, varStore.BuildXml());
		}
		PublishScriptValues(markModified);
		if (rebuildOutputs)
		{
			GlobalVarHelper.InitGlobalVarOutputIO(IsParastic ? HostModule : this);
		}
	}

	/// <summary>
	/// 把每个变量的当前值物化为 <c>GlobalScipt-&lt;变量名&gt;</c> 参数。
	/// 原厂由模块在 <c>GetParam</c> 里按需取值（<c>0x18001c5a0.c</c> 的 <c>GlobalScipt-</c> 分支），
	/// 本产品后端是参数表而非原生计算，因此在变量表变化时写入同名参数，
	/// 保证 <c>SetGlobalVar/GetGlobalVar</c>（≤256 字节走字符串、超出走二进制）两条通道都能取到。
	///
	/// 名字写法：落库变量名恒为 <c>%&lt;名&gt;%</c>（<c>VariableManager.AddVar</c> 经 <c>RepairVarName</c> →
	/// <c>AppLocalizationService.UnDoTranslate</c> 补百分号），而脚本传的是不带 <c>%</c> 的名字。
	/// 原厂 <c>GetParam</c> 会在剥掉前缀后把不带 <c>%</c> 的名字补成 <c>%&lt;名&gt;%</c> 再查表
	/// （<c>0x18001c5a0.c:1229-1250</c> 的 <c>LAB_18001eb09</c>），所以两种写法都能取到值；
	/// 参数表实现没有现场归一化，必须在物化时把两种通道都写上。
	/// </summary>
	private void PublishScriptValues(bool markModified)
	{
		IReadOnlyDictionary<string, string> values = varStore.GetValueTexts();
		HashSet<string> channels = new HashSet<string>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, string> pair in values)
		{
			string stored = ScriptValuePrefix + pair.Key;
			channels.Add(stored);
			WriteScriptChannel(stored, pair.Value, markModified);
			string shortName = ScriptShortVarName(pair.Key);
			if (!string.IsNullOrEmpty(shortName))
			{
				string alias = ScriptValuePrefix + shortName;
				channels.Add(alias);
				WriteScriptChannel(alias, pair.Value, markModified);
			}
		}
		List<string> stale = new List<string>();
		foreach (string name in publishedScriptValues)
		{
			if (!channels.Contains(name))
			{
				stale.Add(name);
			}
		}
		foreach (string name in stale)
		{
			RemoveParam(name);
			publishedScriptValues.Remove(name);
		}
		foreach (string name in channels)
		{
			publishedScriptValues.Add(name);
		}
	}

	/// <summary>写一条脚本取值通道（字符串与二进制同写：≤256 字节读字符串，超出读二进制）。</summary>
	private void WriteScriptChannel(string channel, string value, bool markModified)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		if (markModified)
		{
			SetParamValue(channel, value);
			SetBinaryParamValue(channel, bytes);
		}
		else
		{
			SetRuntimeParamValue(channel, value);
			SetRuntimeBinaryParamValue(channel, bytes);
		}
	}

	/// <summary>
	/// 脚本通道名归一化：原厂 <c>GetParam</c> 剥掉 <c>GlobalScipt-</c> 后，名字不带 <c>%</c> 就补成
	/// <c>%&lt;名&gt;%</c> 再查变量表（<c>0x18001c5a0.c:1203-1250</c>），与
	/// <c>AppLocalizationService.UnDoTranslate</c>（<c>"%" + info + "%"</c>）同一口径。
	/// </summary>
	private static string ScriptVarName(string raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return raw;
		}
		if (raw.Length > 1 && raw[0] == '%' && raw[raw.Length - 1] == '%')
		{
			return raw;
		}
		return "%" + raw + "%";
	}

	/// <summary>从落库名 <c>%&lt;名&gt;%</c> 取脚本侧使用的短名；不带百分号包裹时返回 null。</summary>
	private static string ScriptShortVarName(string storedName)
	{
		if (string.IsNullOrEmpty(storedName) || storedName.Length <= 2)
		{
			return null;
		}
		if (storedName[0] != '%' || storedName[storedName.Length - 1] != '%')
		{
			return null;
		}
		return storedName.Substring(1, storedName.Length - 2);
	}

	private static void ThrowIfVarOperationFailed(int result)
	{
		if (result != 0)
		{
			throw new SevCoreException(result);
		}
	}

	public override void Dispose()
	{
		varStore.Dispose();
		base.Dispose();
	}

	protected override void ReloadModuleData()
	{
		try
		{
			for (int num = ((Collection<SevIO>)(object)Outputs).Count - 1; num >= 0; num--)
			{
				((Collection<SevIO>)(object)Outputs)[num].Dispose();
			}
			InitDynamicIO();
		}
		catch
		{
		}
	}

	/// <summary>
	/// CH: 设置全局变量 | EN：Set global var
	/// </summary>
	public void SetGlobalVar(string strParam, string strVal)
	{
		if (string.IsNullOrEmpty(strParam) || strVal == null)
		{
			throw new SevCoreException(-536870911);
		}
		string text = "GlobalScipt-" + strParam;
		int num = 0;
		num = ((Encoding.UTF8.GetByteCount(strVal) <= 256) ? ServerSDKAPI.IMVS_SetParamValue(CSevObjectBase.mhandle, 13000u, text, strVal) : ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(13000u, text, StringUtil.UTF8GetBytesPadZero(strVal)));
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	/// <summary>
	/// CH: 获取全局变量 | EN：Get global var
	/// </summary>
	public string GetGlobalVar(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			throw new SevCoreException(-536870911);
		}
		string text = "";
		string paramName = "GlobalScipt-" + strParam;
		byte[] data = new byte[0];
		int binaryData = GetBinaryData(13000u, paramName, ref data);
		if (binaryData != 0)
		{
			SevCoreException ex = new SevCoreException(binaryData);
			throw ex;
		}
		return StringUtil.UTF8GetString(data);
	}

	/// <summary>
	/// CH: 获取所有全局变量 | EN：Get all global var
	/// </summary>
	/// <returns></returns>
	public List<GlobalVarInfo> GetAllGlobalVar()
	{
		List<GlobalVarInfo> list = new List<GlobalVarInfo>();
		try
		{
			List<VarItem> varList = new List<VarItem>();
			varManager?.GetAllVar(ref varList);
			if (varList != null && varList.Count > 0)
			{
				for (int i = 0; i < varList.Count; i++)
				{
					list.Add(new GlobalVarInfo
					{
						strValueName = RealName(varList[i].Name),
						strValue = varList[i].Value,
						bCommEnable = varList[i].IsCommInit,
						strValueType = varList[i].Type,
						strRemark = varList[i].RemarkInfo
					});
				}
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
		return list;
	}

	/// <summary>
	/// 设置变量int类型数据
	/// @~english Set int value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="intList">数据</param>
	public void SetVarInt(string varName, int[] intList)
	{
		varManager?.SetVarIntValue(varName, intList);
	}

	/// <summary>
	/// 设置变量float类型数据
	/// @~english Set float value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="floatList">数据</param>
	public void SetVarFloat(string varName, float[] floatList)
	{
		varManager?.SetVarFloatValue(varName, floatList);
	}

	/// <summary>
	/// 设置变量string类型数据
	/// @~english Set string value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stringList">数据</param>
	public void SetVarString(string varName, string[] stringList)
	{
		varManager?.SetVarStringValue(varName, stringList);
	}

	/// <summary>
	/// 设置变量byte类型数据
	/// @~english Set byte value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stBytesData">数据</param>
	public void SetVarByte(string varName, ByteArrayData stBytesData)
	{
		if (stBytesData.pData != null && stBytesData.nDataLen != 0)
		{
			varManager?.SetVarByteValue(varName, stBytesData.pData);
		}
	}

	/// <summary>
	/// 设置变量图像类型数据
	/// @~english Set IMAGE value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stImageData">数据</param>
	public void SetVarImage(string varName, ImageBaseData stImageData)
	{
		varManager?.SetVarImageValue(varName, stImageData);
	}

	/// <summary>
	/// 设置变量点类型数据
	/// @~english Set Point value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="pointList">数据</param>
	public void SetVarPoint(string varName, List<SunEyeVision.PlatformSDKCS.PointF> pointList)
	{
		varManager?.SetVarPointValue(varName, pointList);
	}

	/// <summary>
	/// 设置变量RectBox类型数据
	/// @~english Set RectBox value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stRoiBox">数据</param>
	public void SetVarBox(string varName, List<RectBox> stRoiBox)
	{
		varManager?.SetVarBox(varName, stRoiBox);
	}

	/// <summary>
	/// 设置变量圆环类型数据
	/// @~english Set Annulus value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stAnnulus">数据</param>
	public void SetVarAnnulus(string varName, List<Annulus> stAnnulus)
	{
		varManager?.SetVarAnnulus(varName, stAnnulus);
	}

	/// <summary>
	/// 设置变量椭圆数据
	/// @~english Set Ellipse value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stEllipse">数据</param>
	public void SetVarEllipse(string varName, List<Ellipse> stEllipse)
	{
		varManager?.SetVarEllipse(varName, stEllipse);
	}

	/// <summary>
	/// 设置变量直线数据
	/// @~english Set Line value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stLine">数据</param>
	public void SetVarLine(string varName, List<Line> stLine)
	{
		varManager?.SetVarLine(varName, stLine);
	}

	/// <summary>
	/// 设置变量矩形数据
	/// @~english Set Rect value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stRectF">数据</param>
	public void SetVarRect(string varName, List<RectF> stRectF)
	{
		varManager?.SetVarRect(varName, stRectF);
	}

	/// <summary>
	/// 设置变量位置修正数据
	/// @~english Set Rect value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stFixture">数据</param>
	public void SetVarFixture(string varName, List<Fixture> stFixture)
	{
		varManager?.SetVarFixture(varName, stFixture);
	}

	/// <summary>
	/// 设置变量多边形数据
	/// @~english Set Rect value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stRectF">数据</param>
	public void SetVarPolygon(string varName, List<Polygon> stPolygon)
	{
		varManager?.SetVarPolygon(varName, stPolygon);
	}

	/// <summary>
	/// 获取变量int类型数据
	/// @~english Get int value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public IntDataArray GetVarInt(string varName)
	{
		if (varManager == null)
		{
			return default;
		}
		return varManager.GetVarIntValue(varName);
	}

	/// <summary>
	/// 获取变量float类型数据
	/// @~english Get float value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public FloatDataArray GetVarFloat(string varName)
	{
		if (varManager == null)
		{
			return default;
		}
		return varManager.GetVarFloatValue(varName);
	}

	/// <summary>
	/// 获取变量string类型数据
	/// @~english Get string value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public string[] GetVarString(string varName)
	{
		return varManager?.GetVarStringValue(varName);
	}

	/// <summary>
	/// 获取变量byte类型数据
	/// @~english Get byte value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public ByteArrayData GetVarByte(string varName)
	{
		if (varManager == null)
		{
			return default;
		}
		return varManager.GetVarByteStringValue(varName);
	}

	/// <summary>
	/// 获取变量图像类型数据
	/// @~english Get image value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public ImageBaseData GetVarImage(string varName)
	{
		return varManager?.GetVarImageData(varName);
	}

	/// <summary>
	/// 获取变量点类型数据
	/// @~english Get point value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<SunEyeVision.PlatformSDKCS.PointF> GetVarPoint(string varName)
	{
		return varManager?.GetVarPointArray(varName);
	}

	/// <summary>
	/// 获取变量直线类型数据
	/// @~english Get line value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<Line> GetVarLine(string varName)
	{
		return varManager?.GetVarLineArray(varName);
	}

	/// <summary>
	/// 获取变量椭圆类型数据
	/// @~english Get Ellipse value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<Ellipse> GetVarEllipse(string varName)
	{
		return varManager?.GetVarEllipseArray(varName);
	}

	/// <summary>
	/// 获取变量Rectbox类型数据
	/// @~english Get RectBox value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<RectBox> GetVarBox(string varName)
	{
		return varManager?.GetVarRectBoxArray(varName);
	}

	/// <summary>
	/// 获取变量矩形类型数据
	/// @~english Get rect value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<RectF> GetVarRect(string varName)
	{
		return varManager?.GetVarRectFArray(varName);
	}

	/// <summary>
	/// 获取变量圆环类型数据
	/// @~english Get Annulus value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<Annulus> GetVarAnnulus(string varName)
	{
		return varManager?.GetVarAnnulusArray(varName);
	}

	/// <summary>
	/// 获取变量修正位置类型数据
	/// @~english Get Fixture value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<Fixture> GetVarFixture(string varName)
	{
		return varManager?.GetVarFixtureArray(varName);
	}

	/// <summary>
	/// 获取变量多边形类型数据
	/// @~english Get Fixture value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<Polygon> GetVarPolygon(string varName)
	{
		return varManager?.GetVarPolygonArray(varName);
	}

	private int GetBinaryData(uint moduleId, string paramName, ref byte[] data, uint recvTimeOut = 3000u)
	{
		ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO strValue = new ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256)
		};
		int num = ServerSDKAPI.IMVS_GetBinaryLength(CSevObjectBase.mhandle, moduleId, ref strValue, recvTimeOut);
		if (num != 0)
		{
			return num;
		}
		if (strValue.nBinaryLength == 0)
		{
			return 0;
		}
		ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue2 = new ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256),
			nBinaryDataMallocSize = strValue.nBinaryLength,
			nBinaryLength = strValue.nBinaryLength
		};
		data = new byte[strValue.nBinaryLength];
		GCHandle gCHandle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			strValue2.pBinaryData = gCHandle.AddrOfPinnedObject();
			if (!gCHandle.IsAllocated)
			{
				return -536870911;
			}
			num = ServerSDKAPI.IMVS_GetBinaryData(CSevObjectBase.mhandle, moduleId, ref strValue2, recvTimeOut);
			if (num != 0)
			{
				data = null;
				return num;
			}
			gCHandle.Free();
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
		}
		return 0;
	}

	private string RealName(string name)
	{
		try
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			if (name.First() == '%' && name.Last() == '%' && name.Length > 1)
			{
				return name.Substring(1, name.Length - 2);
			}
			return name;
		}
		catch
		{
			return "";
		}
	}

	private string GetSplitValue(string paramValue, char splitChar)
	{
		if (string.IsNullOrEmpty(paramValue))
		{
			return null;
		}
		string[] array = paramValue.Split(splitChar);
		return (array.Length > 1) ? array[1] : null;
	}

	void IVarModule.VarValueReport(object obj)
	{
		if (obj == null || !(obj is List<SevIO> list))
		{
			return;
		}
		list.ForEach((SevIO p) =>
		{
			VarItem varitem = new VarItem();
			varitem.Type = p.TypeName;
			varitem.Name = p.Name;
			object value = p.Value;
			if (p.IsLeafNode && value != null)
			{
				string[] valueArray = null;
				if (varitem.Type == "int")
				{
					valueArray = Array.ConvertAll(value as int?[], (int? s) => s.ToString());
				}
				else if (varitem.Type == "float")
				{
					valueArray = Array.ConvertAll(value as float?[], (float? s) => s.ToString());
				}
				else if (varitem.Type == "string")
				{
					valueArray = Array.ConvertAll(value as ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[], (ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX s) => s.strValue);
				}
				varitem.ValueArray = valueArray;
			}
			VarValueReport?.Invoke(this, new ValueEventArgs
			{
				Value = varitem
			});
			((ISevIO)((IEnumerable<SevIO>)Outputs).FirstOrDefault((SevIO x) => x.Name == varitem.Name))?.OnVarIOChanged(new ValueEventArgs
			{
				Value = varitem
			});
		});
	}
}
