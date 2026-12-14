using System.Runtime.InteropServices;

namespace ScriptComponent;

[Guid("35F4FEA6-6389-476B-84F2-129BD1505DB7")]
public interface IScriptCom
{
	[DispId(1)]
	int Process(long input, long output);

	[DispId(2)]
	void SetModuleID(int moduleID);

	[DispId(3)]
	int GetParam(string paramName, out string paramValue);

	[DispId(4)]
	int SetParam(string paramName, string paramValue);

	[DispId(5)]
	int Dispose();
}
