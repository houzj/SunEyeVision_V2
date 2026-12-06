using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.WpfCustomPlot.PlotBaseData;

public static class ExtendMethod
{
	public static List<double> mid(this List<double> data, int pos, int len = -1)
	{
		return data.Skip(pos).Take(len).ToList();
	}
}
