using System;
using System.Collections.Generic;

namespace SunEyeVision.Frontend.Base.Interface;

public interface IDataSourceHost
{
	Action[] Actions { get; }

	IList<IDataSource> DataSources { get; }

	string DisplayName { get; }

	uint ProcessId { get; }

	int nNodeID { get; }

	string strPubAddress { get; }

	string HashId { get; }

	IDataSource[] InputParamInfoTitle_Frontend { get; }

	IDataSource[] OutputParamInfoTitle_Frontend { get; }

	Dictionary<IDataSource, IDataSource> RelationDic_Frontend { get; }

	string ProcessName { get; }

	object GetModuleParams();
}
