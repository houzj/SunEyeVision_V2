using System.Collections;
using System.Collections.ObjectModel;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public interface IGlobalData : IParamList
{
	ObservableCollection<DynamicNameValueItemOfGroup> AllParamCollection { get; }

	ObservableCollection<GlobalParamConfigItem> GlobalParamItems { get; }

	IList EnumEntrys { get; }

	AlgorithmTabRoot SolutionTabRoot { get; }

	ObservableCollection<DynamicNameValueItemOfGroup> GetProcedureParams(SevProcedure procedure);

	void OnUpdateDecorateEvent(IDecorate decorate);
}
