using System;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.WpfCustomPlot.PlotBaseData;

public class WCPAxisTicker
{
	private double mTickOrigin = 0.0;

	public double GetTickStep(WCPRange range)
	{
		int num = 5;
		double input = range.Size / ((double)num + 1E-10);
		return CleanMantissa(input);
	}

	public double CleanMantissa(double input)
	{
		double magnitude = 0.0;
		double mantissa = GetMantissa(input, ref magnitude);
		return PickClosest(mantissa, new List<double> { 1.0, 2.0, 2.5, 5.0, 10.0 }) * magnitude;
	}

	internal void Generate(WCPRange range, ref List<double> ticks, ref List<double> subTicks, ref List<string> tickLabels)
	{
		double tickStep = GetTickStep(range);
		ticks = CreateTickVector(tickStep, range);
		TrimTicks(range, ref ticks, keepOneOutlier: true);
		if (subTicks != null)
		{
			if (ticks.Count != 0)
			{
				subTicks = CreateSubTickVector(GetSubTickCount(1.0), ticks);
				TrimTicks(range, ref subTicks, keepOneOutlier: false);
			}
			else
			{
				subTicks = new List<double>();
			}
		}
		TrimTicks(range, ref ticks, keepOneOutlier: false);
		tickLabels = CreateLabelVector(ticks);
	}

	public double GetMantissa(double input, ref double magnitude)
	{
		return input / (magnitude = Math.Pow(10.0, Math.Floor(Math.Log(input) / Math.Log(10.0))));
	}

	public double GetMantissa(double input)
	{
		double num = Math.Pow(10.0, Math.Floor(Math.Log(input) / Math.Log(10.0)));
		return input / num;
	}

	private double PickClosest(double target, List<double> candidates)
	{
		if (candidates.Count == 1)
		{
			return candidates.First();
		}
		double num = 0.0;
		if (candidates.Any((double p) => p >= target))
		{
			num = candidates.First((double p) => p >= target);
			if (num == candidates.First())
			{
				return num;
			}
			int num2 = candidates.IndexOf(num);
			return (target - candidates[num2 - 1] < num - target) ? candidates[num2 - 1] : num;
		}
		return candidates[candidates.Count - 2];
	}

	public List<double> CreateTickVector(double tickStep, WCPRange range)
	{
		long num = (long)Math.Floor((range.Lower - mTickOrigin) / tickStep);
		long num2 = (long)Math.Ceiling((range.Upper - mTickOrigin) / tickStep);
		int num3 = (int)(num2 - num + 1);
		if (num3 < 0)
		{
			num3 = 0;
		}
		List<double> list = new List<double>(num3);
		for (int i = 0; i < num3; i++)
		{
			list.Add(mTickOrigin + (double)(num + i) * tickStep);
		}
		return list;
	}

	public void TrimTicks(WCPRange range, ref List<double> ticks, bool keepOneOutlier)
	{
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		int num2 = -1;
		for (int i = 0; i < ticks.Count; i++)
		{
			if (ticks[i] >= range.Lower)
			{
				flag = true;
				num = i;
				break;
			}
		}
		for (int num3 = ticks.Count - 1; num3 >= 0; num3--)
		{
			if (ticks[num3] <= range.Upper)
			{
				flag2 = true;
				num2 = num3;
				break;
			}
		}
		if (flag2 & flag)
		{
			int num4 = Math.Max(0, num - (keepOneOutlier ? 1 : 0));
			int num5 = Math.Max(0, ticks.Count - ((!keepOneOutlier) ? 1 : 2) - num2);
			if (num4 > 0 || num5 > 0)
			{
				ticks = ticks.mid(num4, ticks.Count - num4 - num5);
			}
		}
		else
		{
			ticks.Clear();
		}
	}

	public List<double> CreateSubTickVector(int subTickCount, List<double> ticks)
	{
		List<double> list = new List<double>();
		if (subTickCount <= 0 || ticks.Count < 2)
		{
			return list;
		}
		for (int i = 1; i < ticks.Count; i++)
		{
			double num = (ticks[i] - ticks[i - 1]) / (double)(subTickCount + 1);
			for (int j = 1; j <= subTickCount; j++)
			{
				list.Add(ticks[i - 1] + (double)j * num);
			}
		}
		return list;
	}

	public static double Modf(double target, out int intPartf)
	{
		intPartf = (int)target;
		return target % 1.0;
	}

	public int GetSubTickCount(double tickStep)
	{
		int result = 1;
		double num = 0.01;
		double num2 = Modf(GetMantissa(tickStep), out var intPartf);
		if (num2 < num || 1.0 - num2 < num)
		{
			if (1.0 - num2 < num)
			{
				intPartf++;
			}
			switch (intPartf)
			{
			case 1:
				result = 4;
				break;
			case 2:
				result = 3;
				break;
			case 3:
				result = 2;
				break;
			case 4:
				result = 3;
				break;
			case 5:
				result = 4;
				break;
			case 6:
				result = 2;
				break;
			case 7:
				result = 6;
				break;
			case 8:
				result = 3;
				break;
			case 9:
				result = 2;
				break;
			}
		}
		else if (Math.Abs(num2 - 0.5) < num)
		{
			switch (intPartf)
			{
			case 1:
				result = 2;
				break;
			case 2:
				result = 4;
				break;
			case 3:
				result = 4;
				break;
			case 4:
				result = 2;
				break;
			case 5:
				result = 4;
				break;
			case 6:
				result = 4;
				break;
			case 7:
				result = 2;
				break;
			case 8:
				result = 4;
				break;
			case 9:
				result = 4;
				break;
			}
		}
		return result;
	}

	private List<string> CreateLabelVector(List<double> ticks)
	{
		List<string> list = new List<string>(ticks.Count);
		foreach (double tick in ticks)
		{
			list.Add(GetTickLabel(tick));
		}
		return list;
	}

	private string GetTickLabel(double tickCoord)
	{
		if (Math.Abs(tickCoord) > 100000.0 || (Math.Abs(tickCoord) < 1E-06 && tickCoord != 0.0))
		{
			return tickCoord.ToString("e2");
		}
		tickCoord = Math.Round(tickCoord, 6);
		return tickCoord.ToString();
	}
}
