using System;
using System.Collections;

namespace SunEyeVision.SourceCommon.UtilSpace.MathUtil;

public class MathTool
{
	private delegate Matrix ModelDelegate(Matrix x, Matrix p);

	private MathTool()
	{
	}

	public static double[] MLR(int order, double[] calX, double[] calY)
	{
		if (calX == null || calY == null || calX.Length != calY.Length)
		{
			return null;
		}
		int num = calX.Length;
		double[,] array = new double[order + 1, num];
		for (int i = 0; i < order + 1; i++)
		{
			for (int j = 0; j < num; j++)
			{
				array[i, j] = Math.Pow(calX[j], order - i);
			}
		}
		Matrix matrix = new Matrix(array);
		Matrix matrix2 = new Matrix(1, num, calY);
		Matrix matrix3 = matrix * matrix.Transpose();
		matrix3.InvertGaussJordan();
		Matrix matrix4 = matrix2 * matrix.Transpose() * matrix3;
		double[] array2 = new double[matrix4.ColumnsCount];
		for (int k = 0; k < matrix4.ColumnsCount; k++)
		{
			array2[k] = matrix4[0, k];
		}
		return array2;
	}

	public static double[] GaussianFit(double[] x, double[] y)
	{
		Matrix x2 = new Matrix(x.Length, 1, x);
		Matrix y2 = new Matrix(y.Length, 1, y);
		double num = y[0];
		int num2 = 0;
		double num3 = y[0];
		int num4 = 0;
		for (int i = 1; i < y.Length; i++)
		{
			if (y[i] < num)
			{
				num = y[i];
				num2 = i;
			}
			if (y[i] > num3)
			{
				num3 = y[i];
				num4 = i;
			}
		}
		double num5 = num - 0.1;
		double num6 = Math.Abs(num3 - num);
		Matrix matrix = Mean(x2);
		double num7 = matrix[0, 0];
		ArrayList arrayList = new ArrayList();
		for (int j = 0; j < y.Length; j++)
		{
			if (y[j] >= num3 / 2.0)
			{
				arrayList.Add(j);
			}
		}
		double num8 = ((arrayList.Count <= 3) ? Math.Abs(x[1] - x[0]) : Math.Abs(x[num4] - x[0]));
		Matrix p = new Matrix(4, 1, new double[4] { num6, num7, num8, num5 });
		p = NoLineFit(x2, y2, Model, p);
		return new double[2]
		{
			p[1, 0],
			Math.Abs(p[2, 0] * 2.3548)
		};
	}

	private static Matrix NoLineFit(Matrix x, Matrix y, ModelDelegate modelfunc, Matrix p)
	{
		int num = 1000;
		double num2 = 1E-08;
		double num3 = 1E-08;
		double fdiffstep = Math.Pow(2.0, -17.0);
		double num4 = 0.01;
		double num5 = Math.Sqrt(Math.Pow(2.0, -52.0));
		int rowsCount = p.RowsCount;
		Matrix matrix = modelfunc(x, p);
		Matrix matrix2 = y - matrix;
		double num6 = (matrix2.Transpose() * matrix2)[0, 0];
		Matrix matrix3 = new Matrix(rowsCount, 1);
		matrix3.SetAllElementsValue(0.0);
		bool flag = false;
		int num7 = 0;
		while (num7 < num)
		{
			num7++;
			Matrix matrix4 = (Matrix)p.Clone();
			double num8 = num6;
			Matrix jacobian = GetJacobian(p, fdiffstep, modelfunc, x, matrix);
			Matrix matrix5 = new Matrix(1, jacobian.ColumnsCount);
			for (int i = 0; i < jacobian.ColumnsCount; i++)
			{
				double num9 = 0.0;
				for (int j = 0; j < jacobian.RowsCount; j++)
				{
					num9 += jacobian[j, i] * jacobian[j, i];
				}
				matrix5[0, i] = num9;
			}
			Matrix matrix6 = new Matrix(matrix5.ColumnsCount, matrix5.ColumnsCount);
			matrix6.SetAllElementsValue(0.0);
			for (int k = 0; k < matrix5.ColumnsCount; k++)
			{
				matrix6[k, k] = Math.Sqrt(num4 * matrix5[0, k]);
			}
			Matrix matrix7 = CombinateMatrix(jacobian, matrix6, isCombinateRow: true);
			Matrix matrix8 = CombinateMatrix(matrix2, matrix3, isCombinateRow: true);
			Matrix matrix9 = new Matrix();
			Matrix mtxU = new Matrix();
			Matrix mtxV = new Matrix();
			matrix7?.InvertUV(matrix9, mtxU, mtxV, Math.Pow(2.0, -52.0));
			Matrix matrix10 = matrix9 * matrix8;
			p += matrix10;
			matrix = modelfunc(x, p);
			matrix2 = y - matrix;
			num6 = (matrix2.Transpose() * matrix2)[0, 0];
			if (num6 < num8)
			{
				num4 = 0.1 * num4;
			}
			else
			{
				while (num6 > num8)
				{
					num4 = 10.0 * num4;
					if (num4 > 10000000000000000.0)
					{
						flag = true;
						break;
					}
					matrix5 = new Matrix(1, jacobian.ColumnsCount);
					for (int l = 0; l < jacobian.ColumnsCount; l++)
					{
						double num10 = 0.0;
						for (int m = 0; m < jacobian.RowsCount; m++)
						{
							num10 += jacobian[m, l] * jacobian[m, l];
						}
						matrix5[0, l] = num10;
					}
					matrix6 = new Matrix(matrix5.ColumnsCount, matrix5.ColumnsCount);
					matrix6.SetAllElementsValue(0.0);
					for (int n = 0; n < matrix5.ColumnsCount; n++)
					{
						matrix6[n, n] = Math.Sqrt(num4 * matrix5[0, n]);
					}
					CombinateMatrix(jacobian, matrix6, isCombinateRow: true)?.InvertUV(matrix9, mtxU, mtxV, Math.Pow(2.0, -52.0));
					matrix10 = matrix9 * matrix8;
					p = matrix4 + matrix10;
					matrix = modelfunc(x, p);
					matrix2 = y - matrix;
					num6 = (matrix2.Transpose() * matrix2)[0, 0];
				}
			}
			if (Norm(matrix10) < num3 * (num5 + Norm(p)) || Math.Abs(num6 - num8) <= num2 * num6 || flag)
			{
				break;
			}
		}
		return p;
	}

	private static Matrix Mean(Matrix x)
	{
		Matrix matrix = new Matrix(1, x.ColumnsCount);
		double num = 0.0;
		for (int i = 0; i < x.ColumnsCount; i++)
		{
			num = 0.0;
			for (int j = 0; j < x.RowsCount; j++)
			{
				num += x[j, i];
			}
			matrix[0, i] = num / (double)x.RowsCount;
		}
		return matrix;
	}

	private static Matrix Model(Matrix x, Matrix p)
	{
		Matrix matrix = new Matrix(x.RowsCount, 1);
		for (int i = 0; i < x.RowsCount; i++)
		{
			matrix[i, 0] = p[3, 0] + p[0, 0] * Math.Exp(-0.5 * Math.Pow((x[i, 0] - p[1, 0]) / p[2, 0], 2.0));
		}
		return matrix;
	}

	private static Matrix GetJacobian(Matrix p, double fdiffstep, ModelDelegate modelfunc, Matrix X, Matrix yfit)
	{
		int rowsCount = p.RowsCount;
		Matrix matrix = new Matrix(rowsCount, 1);
		matrix.SetAllElementsValue(0.0);
		Matrix matrix2 = new Matrix(X.RowsCount, rowsCount);
		double num = 0.0;
		for (int i = 0; i < rowsCount; i++)
		{
			num += p[i, 0] * p[i, 0];
		}
		num = Math.Sqrt(num);
		for (int j = 0; j < rowsCount; j++)
		{
			if (Math.Abs(p[j, 0]) <= Math.Pow(2.0, -52.0))
			{
				double num2 = Math.Sqrt(num);
				if (Math.Abs(num2) <= Math.Pow(2.0, -52.0))
				{
					matrix[j, 0] = fdiffstep * (num2 + 1.0);
				}
				else
				{
					matrix[j, 0] = fdiffstep * (num2 + 0.0);
				}
			}
			else
			{
				matrix[j, 0] = fdiffstep * p[j, 0];
			}
			Matrix matrix3 = modelfunc(X, matrix + p);
			Matrix matrix4 = matrix3 - yfit;
			Matrix matrix5 = matrix4 * (1.0 / matrix[j, 0]);
			for (int k = 0; k < X.RowsCount; k++)
			{
				matrix2[k, j] = matrix5[k, 0];
			}
			matrix[j, 0] = 0.0;
		}
		return matrix2;
	}

	private static Matrix CombinateMatrix(Matrix a, Matrix b, bool isCombinateRow)
	{
		if (isCombinateRow)
		{
			if (a.ColumnsCount != b.ColumnsCount)
			{
				return null;
			}
			Matrix matrix = new Matrix(a.RowsCount + b.RowsCount, a.ColumnsCount);
			for (int i = 0; i < matrix.RowsCount; i++)
			{
				for (int j = 0; j < matrix.ColumnsCount; j++)
				{
					if (i < a.RowsCount)
					{
						matrix[i, j] = a[i, j];
					}
					else
					{
						matrix[i, j] = b[i - a.RowsCount, j];
					}
				}
			}
			return matrix;
		}
		if (a.RowsCount != b.RowsCount)
		{
			return null;
		}
		Matrix matrix2 = new Matrix(a.RowsCount, a.ColumnsCount + b.ColumnsCount);
		for (int k = 0; k < matrix2.ColumnsCount; k++)
		{
			for (int l = 0; l < matrix2.ColumnsCount; l++)
			{
				if (k < a.ColumnsCount)
				{
					matrix2[l, k] = a[l, k];
				}
				else
				{
					matrix2[l, k] = b[l, k - a.ColumnsCount];
				}
			}
		}
		return matrix2;
	}

	private static double Norm(Matrix x)
	{
		double num = 0.0;
		for (int i = 0; i < x.RowsCount; i++)
		{
			for (int j = 0; j < x.ColumnsCount; j++)
			{
				num += x[i, j] * x[i, j];
			}
		}
		return Math.Sqrt(num);
	}

	public double[] GaussianFit(double[,] data)
	{
		int length = data.GetLength(0);
		double[] array = new double[length];
		double[] array2 = new double[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = data[i, 0];
			array2[i] = data[i, 1];
		}
		return GaussianFit(array, array2);
	}

	public static double Warp(double[] arr)
	{
		if (arr.Length == 1)
		{
			return arr[0];
		}
		double num = Avg(arr);
		double num2 = 0.0;
		for (int i = 0; i < arr.Length; i++)
		{
			num2 += Math.Pow(arr[i] - num, 2.0);
		}
		return Math.Sqrt(num2 / (double)(arr.Length - 1));
	}

	public static double Sum(double[] arr)
	{
		double num = 0.0;
		for (int i = 0; i < arr.Length; i++)
		{
			num += arr[i];
		}
		return num;
	}

	public static double Avg(double[] arr)
	{
		return Sum(arr) / (double)arr.Length;
	}

	public static double Min(double[] arr)
	{
		double num = double.MaxValue;
		for (int i = 0; i < arr.Length; i++)
		{
			if (arr[i] < num)
			{
				num = arr[i];
			}
		}
		return num;
	}

	public static double Max(double[] arr)
	{
		double num = double.MinValue;
		for (int i = 0; i < arr.Length; i++)
		{
			if (arr[i] > num)
			{
				num = arr[i];
			}
		}
		return num;
	}

	public static Matrix Savgol(Matrix X, int window, int order, int deriv)
	{
		if (X == null)
		{
			return null;
		}
		window = Math.Max(3, 1 + 2 * ((window - 1) / 2));
		order = Math.Min(order, 5);
		order = Math.Min(order, window - 1);
		deriv = Math.Min(deriv, order);
		int num = (window - 1) / 2;
		Matrix matrix = new Matrix(window, 1 + order);
		int num2 = -num;
		for (int i = 0; i < matrix.RowsCount; i++)
		{
			for (int j = 0; j < matrix.ColumnsCount; j++)
			{
				matrix[i, j] = Math.Pow(num2, j);
			}
			num2++;
		}
		Matrix matrix2 = X.Transpose();
		Matrix matrix3 = new Matrix(X.ColumnsCount, X.RowsCount);
		for (int k = 0; k < matrix2.RowsCount; k++)
		{
			Matrix matrix4 = matrix.Transpose() * matrix;
			if (!matrix4.InvertGaussJordan())
			{
				throw new MatrixException("矩阵运算出错");
			}
			Matrix matrix5 = matrix4 * matrix.Transpose();
			for (int l = num + 1; l < matrix2.ColumnsCount - num - 1; l++)
			{
				Matrix matrix6 = new Matrix(2 * num + 1, 1);
				for (int m = 0; m < matrix6.RowsCount; m++)
				{
					matrix6[m, 0] = matrix2[k, m + l - num];
				}
				Matrix matrix7 = matrix5.ReceiveRowVector(deriv) * matrix6;
				matrix3[k, l] = matrix7[0, 0];
			}
			Matrix matrix8 = new Matrix(window, 2);
			for (int n = 0; n < window; n++)
			{
				matrix8[n, 0] = matrix2[k, n];
				matrix8[n, 1] = matrix2[k, matrix2.ColumnsCount - window + n];
			}
			matrix5 *= matrix8;
			for (int num3 = 0; num3 < deriv; num3++)
			{
				Matrix matrix9 = new Matrix(order - num3, order - num3);
				for (int num4 = 0; num4 < matrix9.RowsCount; num4++)
				{
					matrix9[num4, num4] = num4 + 1;
				}
				Matrix matrix10 = new Matrix(order - num3, matrix5.ColumnsCount);
				for (int num5 = 0; num5 < matrix10.RowsCount; num5++)
				{
					for (int num6 = 0; num6 < matrix10.ColumnsCount; num6++)
					{
						matrix10[num5, num6] = matrix5[1 + num5, num6];
					}
				}
				matrix5 = matrix9 * matrix10;
			}
			Matrix subMatrix = matrix.GetSubMatrix(num + 1, 1 + order - deriv);
			Matrix matrix11 = subMatrix * matrix5.ReceiveColVector(0);
			Matrix matrix12 = new Matrix(window - num, 1 + order - deriv);
			for (int num7 = 0; num7 < matrix12.RowsCount; num7++)
			{
				for (int num8 = 0; num8 < matrix12.ColumnsCount; num8++)
				{
					matrix12[num7, num8] = matrix[num + num7, num8];
				}
			}
			Matrix matrix13 = matrix12 * matrix5.ReceiveColVector(1);
			for (int num9 = 0; num9 < num + 1; num9++)
			{
				matrix3[k, num9] = matrix11[num9, 0];
				matrix3[k, matrix2.ColumnsCount - num + num9 - 1] = matrix13[num9, 0];
			}
		}
		Matrix matrix14 = new Matrix();
		return matrix3.Transpose();
	}

	public static double[] Savgol(double[] data, int window, int order, int deriv)
	{
		if (data == null)
		{
			return null;
		}
		Matrix x = new Matrix(data.Length, 1, data);
		Matrix matrix = Savgol(x, window, order, deriv);
		return matrix.GetData();
	}
}
