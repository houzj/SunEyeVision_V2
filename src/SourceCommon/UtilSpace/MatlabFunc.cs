using System;
using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.UtilSpace.MathUtil;

public static class MatlabFunc
{
	public enum FuncSortType
	{
		ascend = 1,
		descend
	}

	public static int Matlab_length(HikVector fv)
	{
		return fv.Length;
	}

	public static HikMatrix Matlab_abs(HikMatrix fm)
	{
		HikMatrix hikMatrix = new HikMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 0; i < fm.RowsCount; i++)
		{
			for (int j = 0; j < fm.ColumnsCount; j++)
			{
				hikMatrix.SetElement(i, j, Math.Abs(fm.GetElement(i, j)));
			}
		}
		return hikMatrix;
	}

	public static HikVector Matlab_sum(HikMatrix fm)
	{
		return Matlab_sum(fm, 1);
	}

	public static HikVector Matlab_sum(HikMatrix fm, int i)
	{
		switch (i)
		{
		case 1:
		{
			HikVector hikVector2 = new HikVector(VectorType.RowVector, fm.ColumnsCount);
			for (int l = 1; l <= fm.ColumnsCount; l++)
			{
				double num2 = 0.0;
				for (int m = 1; m <= fm.RowsCount; m++)
				{
					num2 += fm[m, l];
				}
				hikVector2[l] = num2;
			}
			return hikVector2;
		}
		case 2:
		{
			HikVector hikVector = new HikVector(VectorType.ColVector, fm.RowsCount);
			for (int j = 1; j <= fm.RowsCount; j++)
			{
				double num = 0.0;
				for (int k = 1; k <= fm.ColumnsCount; k++)
				{
					num += fm[j, k];
				}
				hikVector[j] = num;
			}
			return hikVector;
		}
		default:
			throw new Exception("输入的 i 有错误, i 应该等于1或2！");
		}
	}

	public static double Matlab_sum(HikVector fv)
	{
		double num = 0.0;
		for (int i = 1; i <= fv.Length; i++)
		{
			num += fv[i];
		}
		return num;
	}

	public static HikVector Matlab_findlast(HikVector fv, int num)
	{
		HikVector hikVector = new HikVector(VectorType.RowVector, num);
		int num2 = 0;
		for (int num3 = fv.Length; num3 > 0; num3--)
		{
			if (fv[num3] != 0.0 && num2 < num)
			{
				num2++;
				hikVector[num2] = num3;
			}
		}
		return hikVector;
	}

	public static HikMatrix Matlab_sort(HikMatrix fm)
	{
		return Matlab_sort(fm, 1, FuncSortType.ascend);
	}

	public static HikMatrix Matlab_sort(HikMatrix fm, int i)
	{
		return Matlab_sort(fm, i, FuncSortType.ascend);
	}

	public static HikMatrix Matlab_sort(HikMatrix fm, int i, FuncSortType st)
	{
		HikMatrix hikMatrix = new HikMatrix(fm.RowsCount, fm.ColumnsCount);
		switch (i)
		{
		case 1:
		{
			for (int k = 1; k <= fm.ColumnsCount; k++)
			{
				HikVector fv2 = (HikVector)fm[HikMatrix.HikMatrixColon, k];
				HikVector hikVector2 = Matlab_sort(fv2, st);
				hikMatrix[HikMatrix.HikMatrixColon, k] = hikVector2;
			}
			return hikMatrix;
		}
		case 2:
		{
			for (int j = 1; j <= fm.RowsCount; j++)
			{
				HikVector fv = (HikVector)fm[j, HikMatrix.HikMatrixColon];
				HikVector hikVector = Matlab_sort(fv, st);
				hikMatrix[j, HikMatrix.HikMatrixColon] = hikVector;
			}
			return hikMatrix;
		}
		default:
			throw new Exception("输入的 i 有错误, i 应该等于1或2！");
		}
	}

	public static HikVector Matlab_sort(HikVector fv, FuncSortType st)
	{
		double[] d = fv;
		double[] elements = sort(d, st);
		return new HikVector(fv.VType, elements);
	}

	public static HikVector Matlab_sort(HikVector fv)
	{
		return Matlab_sort(fv, FuncSortType.ascend);
	}

	public static HikVector[] Matlab_sort2(HikVector fv, FuncSortType st)
	{
		double[] array = fv;
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		if (st == FuncSortType.ascend)
		{
			list.Add(double.MinValue);
			list.Add(double.MaxValue);
		}
		else
		{
			list.Add(double.MaxValue);
			list.Add(double.MinValue);
		}
		list2.Add(0.0);
		list2.Add(0.0);
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j < list.Count - 1; j++)
			{
				if (st == FuncSortType.ascend)
				{
					if (list[j] <= array[i] && list[j + 1] >= array[i])
					{
						list.Insert(j + 1, array[i]);
						list2.Insert(j + 1, i + 1);
						break;
					}
				}
				else if (list[j] >= array[i] && list[j + 1] <= array[i])
				{
					list.Insert(j + 1, array[i]);
					list2.Insert(j + 1, i + 1);
					break;
				}
			}
		}
		list.RemoveAt(0);
		list.RemoveAt(list.Count - 1);
		list2.RemoveAt(0);
		list2.RemoveAt(list2.Count - 1);
		return new HikVector[2]
		{
			new HikVector(fv.VType, list.ToArray()),
			new HikVector(fv.VType, list2.ToArray())
		};
	}

	public static HikVector[] Matlab_sort2(HikVector fv)
	{
		return Matlab_sort2(fv, FuncSortType.ascend);
	}

	private static double[] sort(double[] d, FuncSortType f)
	{
		if (f == FuncSortType.ascend)
		{
			Array.Sort(d);
			return d;
		}
		Array.Sort(d);
		double[] array = new double[d.Length];
		for (int i = 0; i < d.Length; i++)
		{
			array[i] = d[d.Length - 1 - i];
		}
		return array;
	}

	public static HikVector Matlab_uniteHikVector(HikVector v1, HikVector v2)
	{
		if (v1.VType != v2.VType)
		{
			throw new Exception("两个向量类型不一致,无法合并！");
		}
		HikVector hikVector = new HikVector(v1.VType, v1.Length + v2.Length);
		for (int i = 1; i <= v1.Length; i++)
		{
			hikVector[i] = v1[i];
		}
		for (int j = 1; j <= v2.Length; j++)
		{
			hikVector[j + v1.Length] = v2[j];
		}
		return hikVector;
	}

	public static HikVector Matlab_uniteHikVector(double d, HikVector fv)
	{
		HikVector v = new HikVector(fv.VType, new double[1] { d });
		return Matlab_uniteHikVector(v, fv);
	}

	public static HikVector Matlab_uniteHikVector(HikVector fv, double d)
	{
		HikVector v = new HikVector(fv.VType, new double[1] { d });
		return Matlab_uniteHikVector(fv, v);
	}

	public static HikMatrix Matlab_round(HikMatrix fm)
	{
		HikMatrix hikMatrix = new HikMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				hikMatrix[i, j] = Math.Round(fm[i, j], MidpointRounding.AwayFromZero);
			}
		}
		return hikMatrix;
	}

	public static double Matlab_round(double d)
	{
		return Math.Round(d, MidpointRounding.AwayFromZero);
	}

	public static double Matlab_max(HikVector fv)
	{
		double num = double.MinValue;
		for (int i = 1; i <= fv.Length; i++)
		{
			if (fv[i] > num)
			{
				num = fv[i];
			}
		}
		return num;
	}
}
