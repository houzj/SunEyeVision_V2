using System;
using System.Collections.Generic;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.Utility;

namespace SunEyeVision.Frontend.Base;

public class ToolFunctionSourceModle : IDataSourceHost
{
	public List<FunctionInfo> FunctionInfos { get; set; }

	public string strPubAddress { get; set; }

	public IList<IDataSource> DataSources { get; set; }

	public Action[] Actions { get; set; }

	public string DisplayName { get; set; }

	public uint ProcessId { get; set; }

	public int nNodeID { get; set; }

	public string HashId { get; set; }

	public IDataSource[] InputParamInfoTitle_Frontend { get; set; }

	public IDataSource[] OutputParamInfoTitle_Frontend { get; set; }

	public Dictionary<IDataSource, IDataSource> RelationDic_Frontend { get; set; }

	public string ProcessName { get; set; }

	public List<DelegateCommand> RunCommands { get; set; }

	public object GetModuleParams()
	{
		throw new NotImplementedException();
	}
}
