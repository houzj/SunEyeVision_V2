using System.Runtime.InteropServices;

namespace SunEyeVision.GlobalScript.Component;

[Guid("06A61592-5434-4219-847C-DD73891105AF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
public interface IGScriptEvent
{
	[DispId(20)]
	void ReportMsg(ref string msg);
}
