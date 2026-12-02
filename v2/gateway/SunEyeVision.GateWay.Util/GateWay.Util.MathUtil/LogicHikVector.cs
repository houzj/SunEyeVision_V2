namespace SunEyeVision.GateWay.Util.MathUtil;

public class LogicSevVector : SevVector
{
	public LogicSevVector()
	{
		vType = VectorType.RowVector;
		elements = new double[0];
	}

	public LogicSevVector(VectorType vType)
	{
		base.vType = vType;
		elements = new double[0];
	}

	public LogicSevVector(VectorType vType, double[] elements)
	{
		base.vType = vType;
		base.elements = elements;
	}

	public LogicSevVector(VectorType vType, int size)
	{
		base.vType = vType;
		elements = new double[size];
	}

	public static implicit operator bool(LogicSevVector lfm)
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
