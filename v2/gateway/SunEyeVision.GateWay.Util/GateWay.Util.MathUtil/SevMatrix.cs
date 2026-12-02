using System;
using System.Collections.Generic;

namespace SunEyeVision.GateWay.Util.MathUtil;

public class SevMatrix : Matrix
{
	public static string SevMatrixColon = ":";

	public new double this[int row, int col]
	{
		get
		{
			if (row > 0 && row <= RowsCount && col > 0 && col <= ColumnsCount)
			{
				return base[row - 1, col - 1];
			}
			throw new Exception("越界！");
		}
		set
		{
			if (row > RowsCount || col > ColumnsCount)
			{
				int nRows = RowsCount;
				int nCols = ColumnsCount;
				if (row > RowsCount)
				{
					nRows = row;
				}
				if (col > ColumnsCount)
				{
					nCols = col;
				}
				SevMatrix sevMatrix = new SevMatrix(nRows, nCols);
				for (int i = 0; i < RowsCount; i++)
				{
					for (int j = 0; j < ColumnsCount; j++)
					{
						sevMatrix.SetElement(i, j, base[i, j]);
					}
				}
				Init(nRows, nCols);
				elements = (double[])sevMatrix.elements.Clone();
			}
			base[row - 1, col - 1] = value;
		}
	}

	public SevMatrix this[string colon, int col]
	{
		get
		{
			if (colon == SevMatrixColon)
			{
				double[] array = new double[RowsCount];
				for (int i = 0; i < RowsCount; i++)
				{
					array[i] = base[i, col - 1];
				}
				return new SevMatrix(RowsCount, 1, array);
			}
			throw new Exception("输入错误！");
		}
		set
		{
			if (colon == SevMatrixColon)
			{
				if (value.ColumnsCount != 1 || value.RowsCount != RowsCount)
				{
					throw new Exception("输入错误！");
				}
				for (int i = 1; i <= value.RowsCount; i++)
				{
					this[i, col] = value[i, 1];
				}
				return;
			}
			throw new Exception("输入错误！");
		}
	}

	public SevMatrix this[string colon, int colStart, int colEnd]
	{
		get
		{
			if (colon == SevMatrixColon)
			{
				double[,] array = new double[RowsCount, colEnd - colStart + 1];
				for (int i = 0; i < RowsCount; i++)
				{
					for (int j = colStart; j <= colEnd; j++)
					{
						array[i, j - colStart] = base[i, j - 1];
					}
				}
				return new SevMatrix(array);
			}
			throw new Exception("输入错误！");
		}
		set
		{
			if (colon == SevMatrixColon)
			{
				if (value.ColumnsCount != colEnd - colStart + 1 || value.RowsCount != RowsCount)
				{
					throw new Exception("输入错误！");
				}
				for (int i = 1; i <= value.RowsCount; i++)
				{
					for (int j = colStart; j <= colEnd; j++)
					{
						this[i, j] = value[i, j - colStart + 1];
					}
				}
				return;
			}
			throw new Exception("输入错误！");
		}
	}

	public SevMatrix this[int row, string colon]
	{
		get
		{
			if (colon == SevMatrixColon)
			{
				double[] array = new double[ColumnsCount];
				for (int i = 0; i < ColumnsCount; i++)
				{
					array[i] = base[row - 1, i];
				}
				return new SevMatrix(1, ColumnsCount, array);
			}
			throw new Exception("输入错误！");
		}
		set
		{
			if (colon == SevMatrixColon)
			{
				if (value.RowsCount != 1 || value.ColumnsCount != ColumnsCount)
				{
					throw new Exception("输入错误！");
				}
				for (int i = 1; i <= ColumnsCount; i++)
				{
					this[row, i] = value[1, i];
				}
				return;
			}
			throw new Exception("输入错误！");
		}
	}

	public SevMatrix this[int rowStart, int rowEnd, string colon]
	{
		get
		{
			if (colon == SevMatrixColon)
			{
				double[,] array = new double[rowEnd - rowStart + 1, ColumnsCount];
				for (int i = rowStart; i <= rowEnd; i++)
				{
					for (int j = 0; j < ColumnsCount; j++)
					{
						array[i - rowStart, j] = base[i - 1, j];
					}
				}
				return new SevMatrix(array);
			}
			throw new Exception("输入错误！");
		}
		set
		{
			if (colon == SevMatrixColon)
			{
				if (value.RowsCount != rowEnd - rowStart + 1 || value.ColumnsCount != ColumnsCount)
				{
					throw new Exception("输入错误！");
				}
				for (int i = rowStart; i <= rowEnd; i++)
				{
					for (int j = 1; j <= ColumnsCount; j++)
					{
						this[i, j] = value[i - rowStart + 1, j];
					}
				}
				return;
			}
			throw new Exception("输入错误！");
		}
	}

	public SevMatrix this[int rowStart, int rowEnd, int colStart, int colEnd]
	{
		get
		{
			double[,] array = new double[rowEnd - rowStart + 1, colEnd - colStart + 1];
			for (int i = rowStart; i <= rowEnd; i++)
			{
				for (int j = colStart; j <= colEnd; j++)
				{
					array[i - rowStart, j - colStart] = base[i - 1, j - 1];
				}
			}
			return new SevMatrix(array);
		}
		set
		{
			if (value.RowsCount != rowEnd - rowStart + 1 || value.ColumnsCount != colEnd - colStart + 1)
			{
				throw new Exception("输入错误！");
			}
			for (int i = rowStart; i <= rowEnd; i++)
			{
				for (int j = colStart; j <= colEnd; j++)
				{
					this[i, j] = value[i - rowStart + 1, j - colStart + 1];
				}
			}
		}
	}

	public SevVector this[LogicSevMatrix lfm]
	{
		get
		{
			List<double> list = new List<double>();
			if (lfm.RowsCount > RowsCount || lfm.ColumnsCount > ColumnsCount)
			{
				throw new Exception("逻辑矩阵数据越界,无法取值！");
			}
			for (int i = 1; i <= lfm.RowsCount; i++)
			{
				for (int j = 1; j <= lfm.ColumnsCount; j++)
				{
					if (lfm[i, j] == 1.0)
					{
						list.Add(this[i, j]);
					}
				}
			}
			return new SevVector(VectorType.ColVector, list.ToArray());
		}
	}

	public SevMatrix()
	{
	}

	public SevMatrix(int nRows, int nCols)
		: base(nRows, nCols)
	{
	}

	public SevMatrix(double[,] value)
		: base(value)
	{
	}

	public SevMatrix(int nRows, int nCols, double[] value)
		: base(nRows, nCols, value)
	{
	}

	public SevMatrix(int nSize)
		: base(nSize)
	{
	}

	public SevMatrix(int nSize, double[] value)
		: base(nSize, value)
	{
	}

	public SevMatrix(Matrix other)
		: base(other)
	{
	}

	public SevMatrix(SevMatrix other)
		: base(other)
	{
	}

	public static explicit operator SevVector(SevMatrix fm)
	{
		if (fm.RowsCount == 1)
		{
			return new SevVector(VectorType.RowVector, fm.elements);
		}
		if (fm.ColumnsCount == 1)
		{
			return new SevVector(VectorType.ColVector, fm.elements);
		}
		throw new Exception("转换错误,距阵的行或列不等于 1 ！");
	}

	public static LogicSevMatrix operator >(SevMatrix fm, double d)
	{
		LogicSevMatrix logicSevMatrix = new LogicSevMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				if (fm[i, j] > d)
				{
					logicSevMatrix[i, j] = 1.0;
				}
				else
				{
					logicSevMatrix[i, j] = 0.0;
				}
			}
		}
		return logicSevMatrix;
	}

	public static LogicSevMatrix operator >(double d, SevMatrix fm)
	{
		return fm < d;
	}

	public static LogicSevMatrix operator >=(SevMatrix fm, double d)
	{
		LogicSevMatrix logicSevMatrix = new LogicSevMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				if (fm[i, j] >= d)
				{
					logicSevMatrix[i, j] = 1.0;
				}
				else
				{
					logicSevMatrix[i, j] = 0.0;
				}
			}
		}
		return logicSevMatrix;
	}

	public static LogicSevMatrix operator >=(double d, SevMatrix fm)
	{
		return fm <= d;
	}

	public static LogicSevMatrix operator ==(SevMatrix fm, double d)
	{
		LogicSevMatrix logicSevMatrix = new LogicSevMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				if (fm[i, j] == d)
				{
					logicSevMatrix[i, j] = 1.0;
				}
				else
				{
					logicSevMatrix[i, j] = 0.0;
				}
			}
		}
		return logicSevMatrix;
	}

	public static LogicSevMatrix operator ==(double d, SevMatrix fm)
	{
		return fm == d;
	}

	public static LogicSevMatrix operator !=(SevMatrix fm, double d)
	{
		LogicSevMatrix logicSevMatrix = new LogicSevMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				if (fm[i, j] != d)
				{
					logicSevMatrix[i, j] = 1.0;
				}
				else
				{
					logicSevMatrix[i, j] = 0.0;
				}
			}
		}
		return logicSevMatrix;
	}

	public static LogicSevMatrix operator !=(double d, SevMatrix fm)
	{
		return fm != d;
	}

	public static LogicSevMatrix operator <(SevMatrix fm, double d)
	{
		LogicSevMatrix logicSevMatrix = new LogicSevMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				if (fm[i, j] < d)
				{
					logicSevMatrix[i, j] = 1.0;
				}
				else
				{
					logicSevMatrix[i, j] = 0.0;
				}
			}
		}
		return logicSevMatrix;
	}

	public static LogicSevMatrix operator <(double d, SevMatrix fm)
	{
		return fm > d;
	}

	public static LogicSevMatrix operator <=(SevMatrix fm, double d)
	{
		LogicSevMatrix logicSevMatrix = new LogicSevMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				if (fm[i, j] <= d)
				{
					logicSevMatrix[i, j] = 1.0;
				}
				else
				{
					logicSevMatrix[i, j] = 0.0;
				}
			}
		}
		return logicSevMatrix;
	}

	public static LogicSevMatrix operator <=(double d, SevMatrix fm)
	{
		return fm >= d;
	}

	public static LogicSevMatrix operator &(SevMatrix fm1, SevMatrix fm2)
	{
		if (fm1.RowsCount != fm2.RowsCount || fm2.ColumnsCount != fm1.ColumnsCount)
		{
			throw new Exception("矩阵行列不一致！");
		}
		LogicSevMatrix logicSevMatrix = new LogicSevMatrix(fm1.RowsCount, fm1.ColumnsCount);
		for (int i = 1; i <= fm1.RowsCount; i++)
		{
			for (int j = 1; j <= fm1.ColumnsCount; j++)
			{
				if (fm1[i, j] == 0.0 || fm2[i, j] == 0.0)
				{
					logicSevMatrix[i, j] = 0.0;
				}
				else
				{
					logicSevMatrix[i, j] = 1.0;
				}
			}
		}
		return logicSevMatrix;
	}

	public void RemoveRow(SevVector fvDel)
	{
	}

	public void RemoveCol(SevVector fvDel)
	{
	}

	public void RemoveRow(int RowNum)
	{
	}

	public void RemoveCol(int ColNum)
	{
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object other)
	{
		return base.Equals(other);
	}
}
