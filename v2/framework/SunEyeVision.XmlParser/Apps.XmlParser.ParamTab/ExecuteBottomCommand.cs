using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class ExecuteBottomCommand : BottomCommand
{
	public object Solution => VmSolution.Instance;

	public object Procedure
	{
		get
		{
			VmModule vmModule = (GetTopBaseNode() as AlgorithmTabRoot)?.Owner as VmModule;
			return (vmModule is VmProcedure) ? vmModule : vmModule?.Root;
		}
	}

	protected override bool IsBusy => (Procedure as IVMRun)?.IsRunning ?? false;
}
