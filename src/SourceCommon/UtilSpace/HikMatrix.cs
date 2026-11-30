using System;
using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.UtilSpace.MathUtil;

public class HikMatrix : Matrix
{
	public static string HikMatrixColon = ":";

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
				HikMatrix hikMatrix = new HikMatrix(nRows, nCols);
				for (int i = 0; i < RowsCount; i++)
				{
					for (int j = 0; j < ColumnsCount; j++)
					{
						hikMatrix.SetElement(i, j, base[i, j]);
					}
				}
				Init(nRows, nCols);
				elements = (double[])hikMatrix.elements.Clone();
			}
			base[row - 1, col - 1] = value;
		}
	}

	public HikMatrix this[string colon, int col]
	{
		get
		{
			if (colon == HikMatrixColon)
			{
				double[] array = new double[RowsCount];
				for (int i = 0; i < RowsCount; i++)
				{
					array[i] = base[i, col - 1];
				}
				return new HikMatrix(RowsCount, 1, array);
			}
			throw new Exception("输入错误！");
		}
		set
		{
			if (colon == HikMatrixColon)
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

	public HikMatrix this[string colon, int colStart, int colEnd]
	{
		get
		{
			if (colon == HikMatrixColon)
			{
				double[,] array = new double[RowsCount, colEnd - colStart + 1];
				for (int i = 0; i < RowsCount; i++)
				{
					for (int j = colStart; j <= colEnd; j++)
					{
						array[i, j - colStart] = base[i, j - 1];
					}
				}
				return new HikMatrix(array);
			}
			throw new Exception("输入错误！");
		}
		set
		{
			if (colon == HikMatrixColon)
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

	public HikMatrix this[int row, string colon]
	{
		get
		{
			if (colon == HikMatrixColon)
			{
				double[] array = new double[ColumnsCount];
				for (int i = 0; i < ColumnsCount; i++)
				{
					array[i] = base[row - 1, i];
				}
				return new HikMatrix(1, ColumnsCount, array);
			}
			throw new Exception("输入错误！");
		}
		set
		{
			if (colon == HikMatrixColon)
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

	public HikMatrix this[int rowStart, int rowEnd, string colon]
	{
		get
		{
			if (colon == HikMatrixColon)
			{
				double[,] array = new double[rowEnd - rowStart + 1, ColumnsCount];
				for (int i = rowStart; i <= rowEnd; i++)
				{
					for (int j = 0; j < ColumnsCount; j++)
					{
						array[i - rowStart, j] = base[i - 1, j];
					}
				}
				return new HikMatrix(array);
			}
			throw new Exception("输入错误！");
		}
		set
		{
			if (colon == HikMatrixColon)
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

	public HikMatrix this[int rowStart, int rowEnd, int colStart, int colEnd]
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
			return new HikMatrix(array);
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

	public HikVector this[LogicHikMatrix lfm]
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
			return new HikVector(VectorType.ColVector, list.ToArray());
		}
	}

	public HikMatrix()
	{
	}

	public HikMatrix(int nRows, int nCols)
		: base(nRows, nCols)
	{
	}

	public HikMatrix(double[,] value)
		: base(value)
	{
	}

	public HikMatrix(int nRows, int nCols, double[] value)
		: base(nRows, nCols, value)
	{
	}

	public HikMatrix(int nSize)
		: base(nSize)
	{
	}

	public HikMatrix(int nSize, double[] value)
		: base(nSize, value)
	{
	}

	public HikMatrix(Matrix other)
		: base(other)
	{
	}

	public HikMatrix(HikMatrix other)
		: base(other)
	{
	}

	public static explicit operator HikVector(HikMatrix fm)
	{
		if (fm.RowsCount == 1)
		{
			return new HikVector(VectorType.RowVector, fm.elements);
		}
		if (fm.ColumnsCount == 1)
		{
			return new HikVector(VectorType.ColVector, fm.elements);
		}
		throw new Exception("转换错误,距阵的行或列不等于 1 ！");
	}

	public static LogicHikMatrix operator >(HikMatrix fm, double d)
	{
		LogicHikMatrix logicHikMatrix = new LogicHikMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				if (fm[i, j] > d)
				{
					logicHikMatrix[i, j] = 1.0;
				}
				else
				{
					logicHikMatrix[i, j] = 0.0;
				}
			}
		}
		return logicHikMatrix;
	}

	public static LogicHikMatrix operator >(double d, HikMatrix fm)
	{
		return fm < d;
	}

	public static LogicHikMatrix operator >=(HikMatrix fm, double d)
	{
		LogicHikMatrix logicHikMatrix = new LogicHikMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				if (fm[i, j] >= d)
				{
					logicHikMatrix[i, j] = 1.0;
				}
				else
				{
					logicHikMatrix[i, j] = 0.0;
				}
			}
		}
		return logicHikMatrix;
	}

	public static LogicHikMatrix operator >=(double d, HikMatrix fm)
	{
		return fm <= d;
	}

	public static LogicHikMatrix operator ==(HikMatrix fm, double d)
	{
		LogicHikMatrix logicHikMatrix = new LogicHikMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				if (fm[i, j] == d)
				{
					logicHikMatrix[i, j] = 1.0;
				}
				else
				{
					logicHikMatrix[i, j] = 0.0;
				}
			}
		}
		return logicHikMatrix;
	}

	public static LogicHikMatrix operator ==(double d, HikMatrix fm)
	{
		return fm == d;
	}

	public static LogicHikMatrix operator !=(HikMatrix fm, double d)
	{
		LogicHikMatrix logicHikMatrix = new LogicHikMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				if (fm[i, j] != d)
				{
					logicHikMatrix[i, j] = 1.0;
				}
				else
				{
					logicHikMatrix[i, j] = 0.0;
				}
			}
		}
		return logicHikMatrix;
	}

	public static LogicHikMatrix operator !=(double d, HikMatrix fm)
	{
		return fm != d;
	}

	public static LogicHikMatrix operator <(HikMatrix fm, double d)
	{
		LogicHikMatrix logicHikMatrix = new LogicHikMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				if (fm[i, j] < d)
				{
					logicHikMatrix[i, j] = 1.0;
				}
				else
				{
					logicHikMatrix[i, j] = 0.0;
				}
			}
		}
		return logicHikMatrix;
	}

	public static LogicHikMatrix operator <(double d, HikMatrix fm)
	{
		return fm > d;
	}

	public static LogicHikMatrix operator <=(HikMatrix fm, double d)
	{
		LogicHikMatrix logicHikMatrix = new LogicHikMatrix(fm.RowsCount, fm.ColumnsCount);
		for (int i = 1; i <= fm.RowsCount; i++)
		{
			for (int j = 1; j <= fm.ColumnsCount; j++)
			{
				if (fm[i, j] <= d)
				{
					logicHikMatrix[i, j] = 1.0;
				}
				else
				{
					logicHikMatrix[i, j] = 0.0;
				}
			}
		}
		return logicHikMatrix;
	}

	public static LogicHikMatrix operator <=(double d, HikMatrix fm)
	{
		return fm >= d;
	}

	public static LogicHikMatrix operator &(HikMatrix fm1, HikMatrix fm2)
	{
		if (fm1.RowsCount != fm2.RowsCount || fm2.ColumnsCount != fm1.ColumnsCount)
		{
			throw new Exception("矩阵行列不一致！");
		}
		LogicHikMatrix logicHikMatrix = new LogicHikMatrix(fm1.RowsCount, fm1.ColumnsCount);
		for (int i = 1; i <= fm1.RowsCount; i++)
		{
			for (int j = 1; j <= fm1.ColumnsCount; j++)
			{
				if (fm1[i, j] == 0.0 || fm2[i, j] == 0.0)
				{
					logicHikMatrix[i, j] = 0.0;
				}
				else
				{
					logicHikMatrix[i, j] = 1.0;
				}
			}
		}
		return logicHikMatrix;
	}

	public void RemoveRow(HikVector fvDel)
	{
	}

	public void RemoveCol(HikVector fvDel)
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
