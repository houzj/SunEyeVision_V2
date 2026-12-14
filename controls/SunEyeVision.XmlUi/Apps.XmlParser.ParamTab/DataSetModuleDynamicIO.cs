// 来源：原厂 DataSetModuleControl/Apps.XmlParser.ParamTab/DataSetModuleDynamicIO.cs（逐行照搬，仅机械改名 VM→Sev / Apps→SunEyeVision）。
// 原厂反编译 legacy/docs/07-工具逆向/decompiled/ModuleControls/DataSetModuleControl/Apps.XmlParser.ParamTab/DataSetModuleDynamicIO.cs
// 本仓此前自研 AddIO/RemoveIO/WriteAndText 重写——但本仓 DynamicIOContainer 基类(:163-202)已逐行含原厂 AddIO 逻辑，
// 重写是多余且重复写回，与"重开不覆盖用户数据"语义冲突。按原厂形态移除重写，直接继承基类原厂行为。
using SunEyeVision.AppInterface;

namespace SunEyeVision.XmlParser.ParamTab;

public class DataSetModuleDynamicIO : DynamicIOContainer<DataSetDynamicIO>
{
	public override string DefaultName => "var";

	public DataSetModuleDynamicIO(string name, IOwner dataSource)
		: base(name, dataSource)
	{
	}
}
