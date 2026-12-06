using System.Collections.Generic;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.DesignerModifyDataSource;

public interface IDataDicOperation<T> where T : class
{
	Dictionary<string, T> DataDicA { get; set; }

	void AddDataToDic(IViewLayoutData viewLayoutData);

	void RemoveDataFromDic(IViewLayoutData viewLayoutData);

	void ClearDicData();

	T GetDataByKey(string strKey);
}
