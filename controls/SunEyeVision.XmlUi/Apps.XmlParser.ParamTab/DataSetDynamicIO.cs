// 来源：原厂 DataSetModuleControl/Apps.XmlParser.ParamTab/DataSetDynamicIO.cs（逐行照搬，仅机械改名 VM.PlatformSDKCS→SunEyeVision.PlatformSDKCS）。
// 原厂反编译 legacy/docs/07-工具逆向/decompiled/ModuleControls/DataSetModuleControl/Apps.XmlParser.ParamTab/DataSetDynamicIO.cs
// 本仓此前自研 SetParamUnit（只调 WriteAndText），与原厂 SDK 写回链不同——照原厂恢复。
using System.Collections.Generic;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.XmlParser.ParamTab;

public class DataSetDynamicIO : DynamicIO
{
	public List<string> SelectValueBasicTypes => new List<string> { "int", "float", "string" };

	public override int SetParamUnit()
	{
		int num = 0;
		foreach (DataSetDynamicIO item in (GetParentNode() as DataSetModuleDynamicIO)?.ItemsA)
		{
			if (item.CustomVisibleA)
			{
				ServerSDKManager.serverSDKManager.mModuleManager.SetParamValue(IoDataSource.Root.ID, "var" + num, item.NameA);
				ServerSDKManager.serverSDKManager.mModuleManager.SetParamValue(IoDataSource.Root.ID, "type" + num, item.ValueTypeA);
				num++;
			}
		}
		ServerSDKManager.serverSDKManager.mModuleManager.SetParamValue(IoDataSource.Root.ID, "DataCount", num.ToString());
		return 0;
	}
}
