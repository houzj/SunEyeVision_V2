using SunEyeVision.SourceModel.Model;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceParameter.ParamTab;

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
