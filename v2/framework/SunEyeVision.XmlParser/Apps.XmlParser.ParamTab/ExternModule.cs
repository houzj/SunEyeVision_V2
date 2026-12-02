using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Data;
using SunEyeVision.AppInterface;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class ExternModule : SevModule, IItemsRoot
{
	public List<IFilter> ConstomFilters { get; set; } = new List<IFilter>();

	object IItemsRoot.GetItemByName(string name)
	{
		return ConstomFilters.FirstOrDefault((IFilter p) => p.Owner.GetPropertyValueByName("Guid")?.ToString() + "_" + p.Name == name);
	}
}
