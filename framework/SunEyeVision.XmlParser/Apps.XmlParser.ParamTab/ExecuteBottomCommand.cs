using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class ExecuteBottomCommand : BottomCommand
{
	public object Solution => SevSolution.Instance;

	public object Procedure
	{
		get
		{
			SevModule vmModule = (GetTopBaseNode() as AlgorithmTabRoot)?.Owner as SevModule;
			return (vmModule is SevProcedure) ? vmModule : vmModule?.Root;
		}
	}

	protected override bool IsBusy => (Procedure as ISevRun)?.IsRunning ?? false;
}
