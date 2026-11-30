using System.Collections.Generic;
using System.Linq;
using SunEyeVision.SourceCommon.Data;
using SunEyeVision.SourceCommon.Interface;
using SunEyeVision.SourceModel.Model;

namespace SunEyeVision.SourceParameter.ParamTab;

public class ExternModule : VmModule, IItemsRoot
{
	public List<IFilter> ConstomFilters { get; set; } = new List<IFilter>();

	object IItemsRoot.GetItemByName(string name)
	{
		return ConstomFilters.FirstOrDefault((IFilter p) => p.Owner.GetPropertyValueByName("Guid")?.ToString() + "_" + p.Name == name);
	}
}
