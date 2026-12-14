using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Log;
using SunEyeVision.ExternalCall.Common;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.BaseInterface;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 原厂 DataAnalysisModuleDynamicIO（反编译 legacy/docs/07-工具逆向/decompiled/ModuleControls/
/// DataAnalysisModuleControl/Apps.XmlParser.ParamTab/DataAnalysisModuleDynamicIO.cs:12-52）。
/// 换页时 GetCategoryOperation.cs:36 按 ModuleTypeName+DynamicIO 反射创建此类，缺则抛异常。
/// 逐行照搬，仅机械改名 Apps.*→SunEyeVision.*、VM→Sev、DynamicVmIO→DynamicSevIO。
/// </summary>
public class DataAnalysisModuleDynamicIO : DynamicIOContainer<DataAnalysisDynamicIO>
{
	public DataAnalysisModuleDynamicIO(string name, IOwner dataSorce)
		: base(name, dataSorce)
	{
	}

	public int InitByteData()
	{
		try
		{
			byte[] array = ((IUserBytesData)DataSource.Params)["BytesData"];
			if (array == null)
			{
				return 0;
			}
			List<Analy_BYTES_RULE> list = ExternalCallHelper.BytesToStructs<Analy_BYTES_RULE>(array);
			if (list == null)
			{
				return 0;
			}
			for (int i = 0; i < list.Count; i++)
			{
				string paramName = StringUtil.UTF8GetString(list[i].chName);
				DataAnalysisDynamicIO dataAnalysisDynamicIO = (DataAnalysisDynamicIO)ItemsA.FirstOrDefault((object x) => (x as DynamicIO).NameA == paramName);
				if (dataAnalysisDynamicIO != null)
				{
					dataAnalysisDynamicIO._orderType = (int)list[i].eOrderType;
					(dataAnalysisDynamicIO.ByteStartEndValue.IntegersA[0] as Integer).CurValue = list[i].nStartIndex;
					(dataAnalysisDynamicIO.ByteStartEndValue.IntegersA[1] as Integer).CurValue = list[i].nEndIndex;
				}
			}
			return 0;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("InitByteData error:" + ex.ToString());
			return -1;
		}
	}
}
