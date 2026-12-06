using System.Collections.Generic;

namespace SunEyeVision.PropertyGrid.Interface;

public interface IShowPropertyFilter
{
	List<FilterProperty> ShowPropertyLstA { get; set; }

	List<FilterProperty> HidePropertyLstA { get; set; }
}
