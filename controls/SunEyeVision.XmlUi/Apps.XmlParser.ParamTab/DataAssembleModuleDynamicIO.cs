using SunEyeVision.AppInterface;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 原厂 DataAssembleModuleDynamicIO（反编译 legacy/docs/07-工具逆向/decompiled/ModuleControls/
/// DataAssembleModuleControl/Apps.XmlParser.ParamTab/DataAssembleModuleDynamicIO.cs:5-13）。
/// GetCategoryOperation.cs:36 按 ModuleTypeName+DynamicIO 反射创建此类，缺则换页抛异常。
/// 逐行照搬，仅机械改名 Apps.*→SunEyeVision.*。
/// </summary>
public class DataAssembleModuleDynamicIO : DynamicIOContainer<DataAssembleDynamicIO>
{
	public override string DefaultTypeName => "string";

	public DataAssembleModuleDynamicIO(string name, IOwner dataSorce)
		: base(name, dataSorce)
	{
	}
}
