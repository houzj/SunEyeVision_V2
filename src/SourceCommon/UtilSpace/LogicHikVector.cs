namespace SunEyeVision.SourceCommon.UtilSpace.MathUtil;

public class LogicHikVector : HikVector
{
	public LogicHikVector()
	{
		vType = VectorType.RowVector;
		elements = new double[0];
	}

	public LogicHikVector(VectorType vType)
	{
		base.vType = vType;
		elements = new double[0];
	}

	public LogicHikVector(VectorType vType, double[] elements)
	{
		base.vType = vType;
		base.elements = elements;
	}

	public LogicHikVector(VectorType vType, int size)
	{
		base.vType = vType;
		elements = new double[size];
	}

	public static implicit operator bool(LogicHikVector lfm)
	{
		for (int i = 0; i < lfm.elements.Length; i++)
		{
			if (lfm.elements[i] == 0.0)
			{
				return false;
			}
		}
		return true;
	}
}
