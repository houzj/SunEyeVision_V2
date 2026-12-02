using System;
using System.Collections.Generic;

namespace SunEyeVision.GateWay.Util.MathUtil;

public class SevVector
{
	protected double[] elements = new double[0];

	protected VectorType vType;

	public VectorType VType
	{
		get
		{
			return vType;
		}
		set
		{
			vType = value;
		}
	}

	public double this[int num]
	{
		get
		{
			if (num > elements.Length)
			{
				throw new Exception("最大值越界!");
			}
			if (num < 1)
			{
				throw new Exception("最小值越界!");
			}
			return elements[num - 1];
		}
		set
		{
			if (num < 1)
			{
				throw new Exception("最小值越界!");
			}
			if (num > elements.Length)
			{
				double[] array = new double[num];
				for (int i = 0; i < elements.Length; i++)
				{
					array[i] = elements[i];
				}
				elements = array;
			}
			elements[num - 1] = value;
		}
	}

	public SevVector this[SevVector StationNums]
	{
		get
		{
			SevVector hikVector = new SevVector(VType, StationNums.Length);
			for (int i = 1; i <= StationNums.Length; i++)
			{
				if (StationNums[i] <= (double)Length)
				{
					hikVector[i] = this[(int)StationNums[i]];
					continue;
				}
				throw new Exception("输入位置错误！");
			}
			return hikVector;
		}
	}

	public SevVector this[LogicSevVector lfv]
	{
		get
		{
			if (lfv.Length > Length)
			{
				throw new Exception("长度越界,无法取值！");
			}
			List<double> list = new List<double>();
			for (int i = 1; i <= lfv.Length; i++)
			{
				if (lfv[i] == 1.0)
				{
					list.Add(this[i]);
				}
			}
			return new SevVector(vType, list.ToArray());
		}
	}

	public SevVector this[int numStr, int numEnd]
	{
		get
		{
			if (numEnd >= numStr && numEnd <= Length)
			{
				SevVector hikVector = new SevVector(vType, numEnd - numStr + 1);
				for (int i = 0; i < numEnd - numStr + 1; i++)
				{
					hikVector.elements[i] = elements[i + numStr - 1];
				}
				return hikVector;
			}
			throw new Exception("越界！");
		}
	}

	public int Length => elements.Length;

	public SevVector()
	{
		vType = VectorType.RowVector;
		elements = new double[0];
	}

	public SevVector(VectorType vType)
	{
		this.vType = vType;
		elements = new double[0];
	}

	public SevVector(VectorType vType, double[] elements)
	{
		this.vType = vType;
		this.elements = elements;
	}

	public SevVector(VectorType vType, int size)
	{
		this.vType = vType;
		elements = new double[size];
	}

	public static implicit operator SevMatrix(SevVector fv)
	{
		if (fv.vType == VectorType.RowVector)
		{
			return new SevMatrix(1, fv.elements.Length, fv.elements);
		}
		return new SevMatrix(fv.elements.Length, 1, fv.elements);
	}

	public static implicit operator double[](SevVector fv)
	{
		double[] array = new double[fv.elements.Length];
		for (int i = 0; i < fv.elements.Length; i++)
		{
			array[i] = fv.elements[i];
		}
		return array;
	}

	public static LogicSevVector operator >(SevVector fv, double d)
	{
		List<double> list = new List<double>();
		for (int i = 1; i <= fv.Length; i++)
		{
			if (fv[i] > d)
			{
				list.Add(1.0);
			}
			else
			{
				list.Add(0.0);
			}
		}
		return new LogicSevVector(fv.vType, list.ToArray());
	}

	public static LogicSevVector operator >(double d, SevVector fv)
	{
		return fv < d;
	}

	public static LogicSevVector operator >=(SevVector fv, double d)
	{
		List<double> list = new List<double>();
		for (int i = 1; i <= fv.Length; i++)
		{
			if (fv[i] >= d)
			{
				list.Add(1.0);
			}
			else
			{
				list.Add(0.0);
			}
		}
		return new LogicSevVector(fv.vType, list.ToArray());
	}

	public static LogicSevVector operator >=(double d, SevVector fv)
	{
		return fv <= d;
	}

	public static LogicSevVector operator ==(SevVector fv, double d)
	{
		List<double> list = new List<double>();
		for (int i = 1; i <= fv.Length; i++)
		{
			if (fv[i] == d)
			{
				list.Add(1.0);
			}
			else
			{
				list.Add(0.0);
			}
		}
		return new LogicSevVector(fv.vType, list.ToArray());
	}

	public static LogicSevVector operator ==(double d, SevVector fv)
	{
		return fv == d;
	}

	public static LogicSevVector operator !=(SevVector fv, double d)
	{
		List<double> list = new List<double>();
		for (int i = 1; i <= fv.Length; i++)
		{
			if (fv[i] != d)
			{
				list.Add(1.0);
			}
			else
			{
				list.Add(0.0);
			}
		}
		return new LogicSevVector(fv.vType, list.ToArray());
	}

	public static LogicSevVector operator !=(double d, SevVector fv)
	{
		return fv != d;
	}

	public static LogicSevVector operator <(SevVector fv, double d)
	{
		List<double> list = new List<double>();
		for (int i = 1; i <= fv.Length; i++)
		{
			if (fv[i] < d)
			{
				list.Add(1.0);
			}
			else
			{
				list.Add(0.0);
			}
		}
		return new LogicSevVector(fv.vType, list.ToArray());
	}

	public static LogicSevVector operator <(double d, SevVector fv)
	{
		return fv > d;
	}

	public static LogicSevVector operator <=(SevVector fv, double d)
	{
		List<double> list = new List<double>();
		for (int i = 1; i <= fv.Length; i++)
		{
			if (fv[i] <= d)
			{
				list.Add(1.0);
			}
			else
			{
				list.Add(0.0);
			}
		}
		return new LogicSevVector(fv.vType, list.ToArray());
	}

	public static LogicSevVector operator <=(double d, SevVector fv)
	{
		return fv >= d;
	}

	public static SevVector operator &(SevVector fv1, SevVector fv2)
	{
		return (SevVector)((SevMatrix)fv1 & (SevMatrix)fv2);
	}

	public void Remove(SevVector fvDel)
	{
		List<double> list = new List<double>();
		for (int i = 1; i <= Length; i++)
		{
			bool flag = false;
			for (int j = 1; j <= fvDel.Length; j++)
			{
				if (i == (int)fvDel[j])
				{
					flag = true;
				}
			}
			if (!flag)
			{
				list.Add(this[i]);
			}
		}
		elements = list.ToArray();
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		return base.Equals(obj);
	}
}
