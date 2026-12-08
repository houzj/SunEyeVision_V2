using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.DataFilterModule;

/// <summary>
/// 筛选判定（原厂 Logic/DataFilterModule）。
///
/// 证据（DataFilterModule.dll，SHA-256 abbb9866e4af4baf810a19adbce25513a382b4c1cc77f7a584426e4b96e99a79）：
/// SizeJudge（0x1800112a0）：按条件组遍历条件，每组的掩码初始为全 1，组内条件逐个清除越界下标
/// （= 组内“且”），最后把组掩码按位 OR 进全局掩码（= 组间“或”）。
/// 单条件求值（0x180011890）：下标值超出 [下限, 上限] 即清除该位；int/float 分别用整数/浮点比较。
/// Process（0x180010a00）：按全局掩码逐下标筛选数组并用 BatchSetInt/Float 输出，DataNum = 命中个数。
/// </summary>
internal static class DataFilterAlgorithm
{
	internal static bool[] ComputeMask(int count, IReadOnlyList<FilterGroup> groups,
		IReadOnlyList<FilterCondition> conditions, Func<string, double[]> resolveValues)
	{
		if (count <= 0 || groups == null || groups.Count == 0)
		{
			return new bool[Math.Max(count, 0)];
		}
		bool[] global = new bool[count];
		foreach (FilterGroup group in groups)
		{
			bool[] mask = new bool[count];
			for (int i = 0; i < count; i++)
			{
				mask[i] = true;
			}
			foreach (FilterCondition condition in conditions)
			{
				if (condition.GroupId != group.GroupId)
				{
					continue;
				}
				double[] values = resolveValues(condition.Name);
				if (values == null)
				{
					throw new InvalidOperationException($"数据筛选条件 \"{condition.Name}\" 找不到对应的数据项");
				}
				int length = Math.Min(count, values.Length);
				for (int i = 0; i < length; i++)
				{
					double value = values[i];
					if (value < condition.Low || value > condition.High)
					{
						mask[i] = false;
					}
				}
				for (int i = length; i < count; i++)
				{
					// 数据条数少于筛选条数：该下标没有数据，视为不匹配（原厂报 0xe000030b）。
					mask[i] = false;
				}
			}
			for (int i = 0; i < count; i++)
			{
				global[i] = global[i] || mask[i];
			}
		}
		return global;
	}

	internal static double[] Apply(double[] values, bool[] mask)
	{
		List<double> result = new List<double>();
		for (int i = 0; i < mask.Length; i++)
		{
			if (mask[i] && i < values.Length)
			{
				result.Add(values[i]);
			}
		}
		return result.ToArray();
	}

	internal static int CountTrue(bool[] mask)
	{
		int count = 0;
		foreach (bool item in mask)
		{
			if (item)
			{
				count++;
			}
		}
		return count;
	}
}
