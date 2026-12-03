namespace SunEyeVision.GateWay.Util.MathUtil;

public class LogicSevMatrix : SevMatrix
{
	public LogicSevMatrix()
	{
		Init();
	}

	public LogicSevMatrix(int nRows, int nCols)
		: base(nRows, nCols)
	{
		Init();
	}

	public LogicSevMatrix(double[,] value)
		: base(value)
	{
		Init();
	}

	public LogicSevMatrix(int nRows, int nCols, double[] value)
		: base(nRows, nCols, value)
	{
		Init();
	}

	public LogicSevMatrix(int nSize)
		: base(nSize)
	{
		Init();
	}

	public LogicSevMatrix(int nSize, double[] value)
		: base(nSize, value)
	{
		Init();
	}

	private void Init()
	{
		for (int i = 1; i <= RowsCount; i++)
		{
			for (int j = 1; j <= ColumnsCount; j++)
			{
				if (base[i, j] != 0.0)
				{
					SetElement(i - 1, j - 1, 1.0);
				}
				else
				{
					SetElement(i - 1, j - 1, 0.0);
				}
			}
		}
	}

	public static implicit operator bool(LogicSevMatrix lfm)
	{
		for (int i = 1; i <= lfm.RowsCount; i++)
		{
			for (int j = 1; j <= lfm.ColumnsCount; j++)
			{
				if (lfm[i, j] == 0.0)
				{
					return false;
				}
			}
		}
		return true;
	}
}
