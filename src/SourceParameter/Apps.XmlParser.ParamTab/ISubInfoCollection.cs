using System.Collections.Generic;

namespace SunEyeVision.SourceParameter.ParamTab;

public interface ISubInfoCollection
{
	IList<object> SubChildren { get; }
}
