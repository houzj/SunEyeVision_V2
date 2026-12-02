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
			SevModule sevModule = (GetTopBaseNode() as AlgorithmTabRoot)?.Owner as SevModule;
			return (sevModule is SevProcedure) ? sevModule : sevModule?.Root;
		}
	}

	protected override bool IsBusy => (Procedure as ISevRun)?.IsRunning ?? false;
}
