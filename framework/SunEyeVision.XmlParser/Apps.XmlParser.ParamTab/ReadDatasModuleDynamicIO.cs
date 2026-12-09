using SunEyeVision.AppInterface;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 接收数据动态 IO 容器（原厂 ReadDatasModuleDynamicIO，见
/// artifacts/decompile/Communication-ReadDatasControl/ReadDatasModuleControl.decompiled.cs:1659-1760）。
///
/// 本仓只迁移参数页加载所需的最小接缝：
///   · 类型名必须为 <c>ReadDatasModuleDynamicIO</c>，供 AlgorithmTab 的
///     <c>GetCategoryOperation("Output")</c> 按“模块名+DynamicIO”反射创建
///     （framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/GetCategoryOperation.cs:36）；
///   · 行模板与逐行 OutputFilter 读写仍由原厂 ReadDatasModuleControl.dll 提供；该控件 DLL
///     未部署到本方模块目录，逐行过滤器 UI 未验证（已登记）。
/// </summary>
public class ReadDatasModuleDynamicIO : DynamicIOContainer<ReadDataDynamicIO>
{
	public ReadDatasModuleDynamicIO()
	{
	}

	public ReadDatasModuleDynamicIO(string name, IOwner dataSource)
		: base(name, dataSource)
	{
	}

	public override bool IsInitAdd => true;

	public override string DefaultTypeName => "string";

	/// <summary>PLC 地址刷新回调（原厂 PLCItemReceive 注册 GetCommAddress）；逐行 PLC 地址列表未迁移，保留空操作。</summary>
	public void GetCommAddress()
	{
	}
}

/// <summary>
/// 接收数据行（原厂 ReadDataDynamicIO，ReadDatasModuleControl.decompiled.cs:1762-1972）。
/// 仅保留 DynamicIO 基类行为；逐行过滤器 ReadDataModuleIO 依赖的原厂控件模板未在本仓部署。
/// </summary>
public class ReadDataDynamicIO : DynamicIO
{
}
