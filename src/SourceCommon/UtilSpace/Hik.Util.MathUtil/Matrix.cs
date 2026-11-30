using System;
using System.Collections;
using System.IO;
using System.Text;

namespace SunEyeVision.SourceCommon.UtilSpace.MathUtil;

[Serializable]
public class Matrix
{
	private int numColumns;

	private int numRows;

	private double eps = 1E-06;

	protected double[] elements;

	public static double[] t_tab = new double[1000]
	{
		12.706, 4.303, 3.182, 2.776, 2.571, 2.447, 2.365, 2.306, 2.262, 2.228,
		2.201, 2.179, 2.16, 2.145, 2.131, 2.12, 2.11, 2.101, 2.093, 2.086,
		2.08, 2.074, 2.069, 2.064, 2.06, 2.056, 2.052, 2.048, 2.045, 2.042,
		2.039, 2.036, 2.034, 2.032, 2.03, 2.028, 2.026, 2.024, 2.022, 2.02,
		2.019, 2.018, 2.017, 2.016, 2.015, 2.014, 2.013, 2.012, 2.011, 2.01,
		2.0095, 2.009, 2.0085, 2.008, 2.0075, 2.007, 2.0065, 2.006, 2.0055, 2.005,
		2.0045, 2.004, 2.0035, 2.003, 2.0025, 2.002, 2.0015, 2.001, 2.0005, 2.0,
		1.9999, 1.9998, 1.9997, 1.9996, 1.9995, 1.9994, 1.9993, 1.9992, 1.9991, 1.999,
		1.9989, 1.9988, 1.9987, 1.9986, 1.9985, 1.9984, 1.9983, 1.9982, 1.9981, 1.998,
		1.9979, 1.9978, 1.9977, 1.9976, 1.9975, 1.9974, 1.9973, 1.9972, 1.9971, 1.997,
		1.9969, 1.9968, 1.9967, 1.9966, 1.9965, 1.9964, 1.9963, 1.9962, 1.9961, 1.996,
		1.9959, 1.9958, 1.9957, 1.9956, 1.9955, 1.9954, 1.9953, 1.9952, 1.9951, 1.995,
		1.9949, 1.9948, 1.9947, 1.9946, 1.9945, 1.9944, 1.9943, 1.9942, 1.9941, 1.994,
		1.9939, 1.9938, 1.9937, 1.9936, 1.9935, 1.9934, 1.9933, 1.9932, 1.9931, 1.993,
		1.9929, 1.9928, 1.9927, 1.9926, 1.9925, 1.9924, 1.9923, 1.9922, 1.9921, 1.992,
		1.9919, 1.9918, 1.9917, 1.9916, 1.9915, 1.9914, 1.9913, 1.9912, 1.9911, 1.991,
		1.9909, 1.9908, 1.9907, 1.9906, 1.9905, 1.9904, 1.9903, 1.9902, 1.9901, 1.99,
		1.9899, 1.9898, 1.9897, 1.9896, 1.9895, 1.9894, 1.9893, 1.9892, 1.9891, 1.989,
		1.9889, 1.9888, 1.9887, 1.9886, 1.9885, 1.9884, 1.9883, 1.9882, 1.9881, 1.988,
		1.9879, 1.9878, 1.9877, 1.9876, 1.9875, 1.9874, 1.9873, 1.9872, 1.9871, 1.987,
		1.9869, 1.9868, 1.9867, 1.9866, 1.9865, 1.9864, 1.9863, 1.9862, 1.9861, 1.986,
		1.9859, 1.9858, 1.9857, 1.9856, 1.9855, 1.9854, 1.9853, 1.9852, 1.9851, 1.985,
		1.9849, 1.9848, 1.9847, 1.9846, 1.9845, 1.9844, 1.9843, 1.9842, 1.9841, 1.984,
		1.9839, 1.9838, 1.9837, 1.9836, 1.9835, 1.9834, 1.9833, 1.9832, 1.9831, 1.983,
		1.9829, 1.9828, 1.9827, 1.9826, 1.9825, 1.9824, 1.9823, 1.9822, 1.9821, 1.982,
		1.9819, 1.9818, 1.9817, 1.9816, 1.9815, 1.9814, 1.9813, 1.9812, 1.9811, 1.981,
		1.9809, 1.9808, 1.9807, 1.9806, 1.9805, 1.9804, 1.9803, 1.9802, 1.9801, 1.98,
		1.97998, 1.97996, 1.97994, 1.97992, 1.9799, 1.97988, 1.97986, 1.97984, 1.97982, 1.9798,
		1.97978, 1.97976, 1.97974, 1.97972, 1.9797, 1.97968, 1.97966, 1.97964, 1.97962, 1.9796,
		1.97958, 1.97956, 1.97954, 1.97952, 1.9795, 1.97948, 1.97946, 1.97944, 1.97942, 1.9794,
		1.97938, 1.97936, 1.97934, 1.97932, 1.9793, 1.97928, 1.97926, 1.97924, 1.97922, 1.9792,
		1.97918, 1.97916, 1.97914, 1.97912, 1.9791, 1.97908, 1.97906, 1.97904, 1.97902, 1.979,
		1.97898, 1.97896, 1.97894, 1.97892, 1.9789, 1.97888, 1.97886, 1.97884, 1.97882, 1.9788,
		1.97878, 1.97876, 1.97874, 1.97872, 1.9787, 1.97868, 1.97866, 1.97864, 1.97862, 1.9786,
		1.97858, 1.97856, 1.97854, 1.97852, 1.9785, 1.97848, 1.97846, 1.97844, 1.97842, 1.9784,
		1.97838, 1.97836, 1.97834, 1.97832, 1.9783, 1.97828, 1.97826, 1.97824, 1.97822, 1.9782,
		1.97818, 1.97816, 1.97814, 1.97812, 1.9781, 1.97808, 1.97806, 1.97804, 1.97802, 1.978,
		1.97798, 1.97796, 1.97794, 1.97792, 1.9779, 1.97788, 1.97786, 1.97784, 1.97782, 1.9778,
		1.97778, 1.97776, 1.97774, 1.97772, 1.9777, 1.97768, 1.97766, 1.97764, 1.97762, 1.9776,
		1.97758, 1.97756, 1.97754, 1.97752, 1.9775, 1.97748, 1.97746, 1.97744, 1.97742, 1.9774,
		1.97738, 1.97736, 1.977341, 97732.0, 1.9773, 1.97728, 1.97726, 1.97724, 1.97722, 1.9772,
		1.97718, 1.97716, 1.97714, 1.97712, 1.9771, 1.97708, 1.97706, 1.97704, 1.97702, 1.977,
		1.97698, 1.97696, 1.97694, 1.97692, 1.9769, 1.97688, 1.97686, 1.97684, 1.97682, 1.9768,
		1.97678, 1.97676, 1.97674, 1.97672, 1.9767, 1.97668, 1.97666, 1.97664, 1.97662, 1.9766,
		1.97658, 1.97656, 1.97654, 1.97652, 1.9765, 1.97648, 1.97646, 1.97644, 1.97642, 1.9764,
		1.97638, 1.97636, 1.97634, 1.97632, 1.9763, 1.97628, 1.97626, 1.97624, 1.97622, 1.9762,
		1.97618, 1.97616, 1.97614, 1.97612, 1.9761, 1.97608, 1.97606, 1.97604, 1.97602, 1.976,
		1.97598, 1.97596, 1.97594, 1.97592, 1.9759, 1.97588, 1.97586, 1.97584, 1.97582, 1.9758,
		1.97578, 1.97576, 1.97574, 1.97572, 1.9757, 1.97568, 1.97566, 1.97564, 1.97562, 1.9756,
		1.97558, 1.97556, 1.97554, 1.97552, 1.9755, 1.97548, 1.97546, 1.97544, 1.97542, 1.9754,
		1.97538, 1.97536, 1.97534, 1.97532, 1.9753, 1.97528, 1.97526, 1.97524, 1.97522, 1.9752,
		1.97518, 1.97516, 1.97514, 1.97512, 1.9751, 1.97508, 1.97502, 1.975, 1.97506, 1.97504,
		1.97498, 1.97496, 1.97494, 1.97492, 1.9749, 1.97488, 1.97486, 1.97484, 1.97482, 1.9748,
		1.97478, 1.97476, 1.97474, 1.97472, 1.9747, 1.97468, 1.97466, 1.97464, 1.97462, 1.9746,
		1.97458, 1.97456, 1.97454, 1.97452, 1.9745, 1.97448, 1.97446, 1.97444, 1.97442, 1.9744,
		1.97438, 1.97436, 1.97434, 1.97432, 1.9743, 1.97428, 1.97426, 1.97424, 1.97422, 1.9742,
		1.97418, 1.97416, 1.97414, 1.97412, 1.9741, 1.97408, 1.97406, 1.97404, 1.97402, 1.974,
		1.97398, 1.97396, 1.97394, 1.97392, 1.9739, 1.97388, 1.97386, 1.97384, 1.97382, 1.9738,
		1.97378, 1.97376, 1.97374, 1.97372, 1.9737, 1.97368, 1.97366, 1.97364, 1.97362, 1.9736,
		1.97358, 1.97356, 1.97354, 1.97352, 1.9735, 1.97348, 1.97346, 1.97344, 1.97342, 1.9734,
		1.97338, 1.97336, 1.97334, 1.97332, 1.9733, 1.97328, 1.97326, 1.97324, 1.97322, 1.9732,
		1.97318, 1.97316, 1.97314, 1.97312, 1.9731, 1.97308, 1.97306, 1.97304, 1.97302, 1.973,
		1.97298, 1.97296, 1.97294, 1.97292, 1.9729, 1.97288, 1.97286, 1.97284, 1.97282, 1.9728,
		1.97278, 1.97276, 1.97274, 1.97272, 1.9727, 1.97268, 1.97266, 1.97264, 1.97262, 1.9726,
		1.97258, 1.97256, 1.97254, 1.97252, 1.9725, 1.97248, 1.97246, 1.97244, 1.97242, 1.9724,
		1.97238, 1.97236, 1.97234, 1.97232, 1.9723, 1.97228, 1.97226, 1.97224, 1.97222, 1.9722,
		1.97218, 1.97216, 1.97214, 1.97212, 1.9721, 1.97208, 1.97206, 1.97204, 1.97202, 1.972,
		1.97198, 1.97196, 1.97194, 1.97192, 1.9719, 1.97188, 1.97186, 1.97184, 1.97182, 1.9718,
		1.97178, 1.97176, 1.97174, 1.97172, 1.9717, 1.97168, 1.97166, 1.97164, 1.97162, 1.9716,
		1.97158, 1.97156, 1.97154, 1.97152, 1.9715, 1.97148, 1.97146, 1.97144, 1.97142, 1.9714,
		1.97138, 1.97136, 1.97134, 1.97132, 1.9713, 1.97128, 1.97126, 1.97124, 1.97122, 1.9712,
		1.97118, 1.97116, 1.97114, 1.97112, 1.9711, 1.97108, 1.97106, 1.97104, 1.97102, 1.971,
		1.97098, 1.97096, 1.97094, 1.97092, 1.9709, 1.97088, 1.97086, 1.97084, 1.97082, 1.9708,
		1.97078, 1.97076, 1.97074, 1.97072, 1.9707, 1.97068, 1.97066, 1.97064, 1.97062, 1.9706,
		1.97058, 1.97056, 1.97054, 1.97052, 1.9705, 1.97048, 1.97046, 1.97044, 1.97042, 1.9704,
		1.97038, 1.97036, 1.97034, 1.97032, 1.9703, 1.97028, 1.97026, 1.97024, 1.97022, 1.9702,
		1.97018, 1.97016, 1.97014, 1.97012, 1.9701, 1.97008, 1.97006, 1.97004, 1.97002, 1.97,
		1.96998, 1.96996, 1.96994, 1.96992, 1.9699, 1.96988, 1.96986, 1.96984, 1.96982, 1.9698,
		1.96978, 1.96976, 1.96974, 1.96972, 1.9697, 1.96968, 1.96966, 1.96964, 1.96962, 1.9696,
		1.96958, 1.96956, 1.96954, 1.96952, 1.9695, 1.96948, 1.96946, 1.96944, 1.96942, 1.9694,
		1.96938, 1.96936, 1.96934, 1.96932, 1.9693, 1.96928, 1.96926, 1.96924, 1.96922, 1.9692,
		1.96918, 1.96916, 1.96914, 1.96912, 1.9691, 1.96908, 1.96906, 1.96904, 1.96902, 1.969,
		1.96898, 1.96896, 1.96894, 1.96892, 1.9689, 1.96888, 1.96886, 1.96884, 1.96882, 1.9688,
		1.96878, 1.96876, 1.96874, 1.96872, 1.9687, 1.96868, 1.96866, 1.96864, 1.96862, 1.9686,
		1.96858, 1.96856, 1.96854, 1.96852, 1.9685, 1.96848, 1.96846, 1.96844, 1.96842, 1.9684,
		1.96838, 1.96836, 1.96834, 1.96832, 1.9683, 1.96828, 1.96826, 1.96824, 1.96822, 1.9682,
		1.96818, 1.96816, 1.96814, 1.96812, 1.9681, 1.96808, 1.96806, 1.96804, 1.96802, 1.968,
		1.96798, 1.96796, 1.96794, 1.96792, 1.9679, 1.96788, 1.96786, 1.96784, 1.96782, 1.9678,
		1.96778, 1.96776, 1.96774, 1.96772, 1.9677, 1.96768, 1.96766, 1.96764, 1.96762, 1.9676,
		1.96758, 1.96756, 1.96754, 1.96752, 1.9675, 1.96748, 1.96746, 1.96744, 1.96742, 1.9674,
		1.96738, 1.96736, 1.96734, 1.96732, 1.9673, 1.96728, 1.96726, 1.96724, 1.96722, 1.9672,
		1.96718, 1.96716, 1.96714, 1.96712, 1.9671, 1.96708, 1.96706, 1.96704, 1.96702, 1.967,
		1.96698, 1.96696, 1.96694, 1.96692, 1.9669, 1.96688, 1.96686, 1.96684, 1.96682, 1.9668,
		1.96678, 1.96676, 1.96674, 1.96672, 1.9667, 1.96668, 1.96666, 1.96664, 1.96662, 1.9666,
		1.96658, 1.96656, 1.96654, 1.96652, 1.9665, 1.96648, 1.96646, 1.96644, 1.96642, 1.9664,
		1.96638, 1.96636, 1.96634, 1.96632, 1.9663, 1.96628, 1.96626, 1.96624, 1.96622, 1.9662,
		1.96618, 1.96616, 1.96614, 1.96612, 1.9661, 1.96608, 1.96606, 1.96604, 1.96602, 1.966,
		1.96598, 1.96596, 1.96594, 1.96592, 1.9659, 1.96588, 1.96586, 1.96584, 1.96582, 1.9658,
		1.96578, 1.96576, 1.96574, 1.96572, 1.9657, 1.96568, 1.96566, 1.96564, 1.96562, 1.9656,
		1.96558, 1.96556, 1.96554, 1.96552, 1.9655, 1.96548, 1.96546, 1.96544, 1.96542, 1.9654
	};

	public int ColumnsCount => numColumns;

	public int RowsCount => numRows;

	public double this[int row, int col]
	{
		get
		{
			return elements[col + row * numColumns];
		}
		set
		{
			elements[col + row * numColumns] = value;
		}
	}

	public double Eps
	{
		get
		{
			return eps;
		}
		set
		{
			eps = value;
		}
	}

	public Matrix()
	{
		numColumns = 1;
		numRows = 1;
		Init(numRows, numColumns);
	}

	public Matrix(int nRows, int nCols)
	{
		numRows = nRows;
		numColumns = nCols;
		Init(numRows, numColumns);
	}

	public Matrix(double[,] value)
	{
		numRows = value.GetLength(0);
		numColumns = value.GetLength(1);
		double[] array = new double[numRows * numColumns];
		int num = 0;
		for (int i = 0; i < numRows; i++)
		{
			for (int j = 0; j < numColumns; j++)
			{
				array[num++] = value[i, j];
			}
		}
		Init(numRows, numColumns);
		SetData(array);
	}

	public Matrix(int nRows, int nCols, double[] value)
	{
		numRows = nRows;
		numColumns = nCols;
		Init(numRows, numColumns);
		SetData(value);
	}

	public Matrix(int nSize)
	{
		numRows = nSize;
		numColumns = nSize;
		Init(nSize, nSize);
	}

	public Matrix(int nSize, double[] value)
	{
		numRows = nSize;
		numColumns = nSize;
		Init(nSize, nSize);
		SetData(value);
	}

	public Matrix(Matrix other)
	{
		numColumns = other.GetNumColumns();
		numRows = other.GetNumRows();
		Init(numRows, numColumns);
		SetData(other.elements);
	}

	public bool Init(int nRows, int nCols)
	{
		numRows = nRows;
		numColumns = nCols;
		int num = nCols * nRows;
		if (num < 0)
		{
			return false;
		}
		elements = new double[num];
		return true;
	}

	public void SetEps(double newEps)
	{
		eps = newEps;
	}

	public double GetEps()
	{
		return eps;
	}

	public static Matrix operator +(Matrix m1, Matrix m2)
	{
		return m1.Add(m2);
	}

	public static Matrix operator -(Matrix m1, Matrix m2)
	{
		return m1.Subtract(m2);
	}

	public static Matrix operator *(Matrix m1, Matrix m2)
	{
		return m1.Multiply(m2);
	}

	public static Matrix operator *(Matrix m1, double m2)
	{
		return m1.Multiply(m2);
	}

	public static implicit operator double[](Matrix m)
	{
		return m.elements;
	}

	public bool MakeUnitMatrix(int nSize)
	{
		if (!Init(nSize, nSize))
		{
			return false;
		}
		for (int i = 0; i < nSize; i++)
		{
			for (int j = 0; j < nSize; j++)
			{
				if (i == j)
				{
					SetElement(i, j, 1.0);
				}
			}
		}
		return true;
	}

	public override string ToString()
	{
		return ToString(",", bLineBreak: true);
	}

	public string ToString(string sDelim, bool bLineBreak)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < numRows; i++)
		{
			for (int j = 0; j < numColumns; j++)
			{
				string value = GetElement(i, j).ToString("F8");
				stringBuilder.Append(value);
				if (bLineBreak)
				{
					if (j != numColumns - 1)
					{
						stringBuilder.Append(sDelim);
					}
				}
				else if (i != numRows - 1 || j != numColumns - 1)
				{
					stringBuilder.Append(sDelim);
				}
			}
			if (bLineBreak && i != numRows - 1)
			{
				stringBuilder.Append("\r\n");
			}
		}
		return stringBuilder.ToString();
	}

	public string ToStringRow(int nRow, string sDelim)
	{
		string text = "";
		if (nRow >= numRows)
		{
			return text;
		}
		for (int i = 0; i < numColumns; i++)
		{
			string text2 = GetElement(nRow, i).ToString("F");
			text += text2;
			if (i != numColumns - 1)
			{
				text += sDelim;
			}
		}
		return text;
	}

	public string ToStringCol(int nCol, string sDelim)
	{
		string text = "";
		if (nCol >= numColumns)
		{
			return text;
		}
		for (int i = 0; i < numRows; i++)
		{
			string text2 = GetElement(i, nCol).ToString("F");
			text += text2;
			if (i != numRows - 1)
			{
				text += sDelim;
			}
		}
		return text;
	}

	public void SetData(double[] value)
	{
		elements = (double[])value.Clone();
	}

	public bool SetElement(int nRow, int nCol, double value)
	{
		if (nCol < 0 || nCol >= numColumns || nRow < 0 || nRow >= numRows)
		{
			return false;
		}
		elements[nCol + nRow * numColumns] = value;
		return true;
	}

	public double GetElement(int nRow, int nCol)
	{
		return elements[nCol + nRow * numColumns];
	}

	public int GetNumColumns()
	{
		return numColumns;
	}

	public int GetNumRows()
	{
		return numRows;
	}

	public double[] GetData()
	{
		return elements;
	}

	public double[,] GetArrayData()
	{
		double[,] array = new double[numRows, numColumns];
		for (int i = 0; i < numRows; i++)
		{
			for (int j = 0; j < numColumns; j++)
			{
				array[i, j] = elements[j + i * numColumns];
			}
		}
		return array;
	}

	public int GetRowVector(int nRow, double[] pVector)
	{
		for (int i = 0; i < numColumns; i++)
		{
			pVector[i] = GetElement(nRow, i);
		}
		return numColumns;
	}

	public int GetColVector(int nCol, double[] pVector)
	{
		for (int i = 0; i < numRows; i++)
		{
			pVector[i] = GetElement(i, nCol);
		}
		return numRows;
	}

	public Matrix SetValue(Matrix other)
	{
		if (other != this)
		{
			Init(other.GetNumRows(), other.GetNumColumns());
			SetData(other.elements);
		}
		return this;
	}

	public override bool Equals(object other)
	{
		if (!(other is Matrix matrix))
		{
			return false;
		}
		if (numColumns != matrix.GetNumColumns() || numRows != matrix.GetNumRows())
		{
			return false;
		}
		for (int i = 0; i < numRows; i++)
		{
			for (int j = 0; j < numColumns; j++)
			{
				if (Math.Abs(GetElement(i, j) - matrix.GetElement(i, j)) > eps)
				{
					return false;
				}
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		double num = 0.0;
		for (int i = 0; i < numRows; i++)
		{
			for (int j = 0; j < numColumns; j++)
			{
				num += Math.Abs(GetElement(i, j));
			}
		}
		return (int)Math.Sqrt(num);
	}

	public Matrix Add(Matrix other)
	{
		Matrix matrix = new Matrix(this);
		if (other == null)
		{
			return matrix;
		}
		if (numColumns != other.GetNumColumns() || numRows != other.GetNumRows())
		{
			throw new Exception("矩阵的行/列数不匹配。");
		}
		for (int i = 0; i < numRows; i++)
		{
			for (int j = 0; j < numColumns; j++)
			{
				matrix.SetElement(i, j, matrix.GetElement(i, j) + other.GetElement(i, j));
			}
		}
		return matrix;
	}

	public Matrix Subtract(Matrix other)
	{
		if (numColumns != other.GetNumColumns() || numRows != other.GetNumRows())
		{
			throw new Exception("矩阵的行/列数不匹配。");
		}
		Matrix matrix = new Matrix(this);
		for (int i = 0; i < numRows; i++)
		{
			for (int j = 0; j < numColumns; j++)
			{
				matrix.SetElement(i, j, matrix.GetElement(i, j) - other.GetElement(i, j));
			}
		}
		return matrix;
	}

	public Matrix Multiply(double value)
	{
		Matrix matrix = new Matrix(this);
		for (int i = 0; i < numRows; i++)
		{
			for (int j = 0; j < numColumns; j++)
			{
				matrix.SetElement(i, j, matrix.GetElement(i, j) * value);
			}
		}
		return matrix;
	}

	public Matrix Multiply(Matrix other)
	{
		if (numColumns != other.GetNumRows())
		{
			throw new Exception("矩阵的行/列数不匹配。");
		}
		Matrix matrix = new Matrix(numRows, other.GetNumColumns());
		for (int i = 0; i < matrix.GetNumRows(); i++)
		{
			for (int j = 0; j < other.GetNumColumns(); j++)
			{
				double num = 0.0;
				for (int k = 0; k < numColumns; k++)
				{
					num += GetElement(i, k) * other.GetElement(k, j);
				}
				matrix.SetElement(i, j, num);
			}
		}
		return matrix;
	}

	public bool Multiply(Matrix AR, Matrix AI, Matrix BR, Matrix BI, Matrix CR, Matrix CI)
	{
		if (AR.GetNumColumns() != AI.GetNumColumns() || AR.GetNumRows() != AI.GetNumRows() || BR.GetNumColumns() != BI.GetNumColumns() || BR.GetNumRows() != BI.GetNumRows() || AR.GetNumColumns() != BR.GetNumRows())
		{
			return false;
		}
		Matrix matrix = new Matrix(AR.GetNumRows(), BR.GetNumColumns());
		Matrix matrix2 = new Matrix(AR.GetNumRows(), BR.GetNumColumns());
		for (int i = 0; i < AR.GetNumRows(); i++)
		{
			for (int j = 0; j < BR.GetNumColumns(); j++)
			{
				double num = 0.0;
				double num2 = 0.0;
				for (int k = 0; k < AR.GetNumColumns(); k++)
				{
					double num3 = AR.GetElement(i, k) * BR.GetElement(k, j);
					double num4 = AI.GetElement(i, k) * BI.GetElement(k, j);
					double num5 = (AR.GetElement(i, k) + AI.GetElement(i, k)) * (BR.GetElement(k, j) + BI.GetElement(k, j));
					num += num3 - num4;
					num2 += num5 - num3 - num4;
				}
				matrix.SetElement(i, j, num);
				matrix2.SetElement(i, j, num2);
			}
		}
		CR = matrix;
		CI = matrix2;
		return true;
	}

	public Matrix Transpose()
	{
		Matrix matrix = new Matrix(numColumns, numRows);
		for (int i = 0; i < numRows; i++)
		{
			for (int j = 0; j < numColumns; j++)
			{
				matrix.SetElement(j, i, GetElement(i, j));
			}
		}
		return matrix;
	}

	public Matrix Norm()
	{
		Matrix matrix = new Matrix(1, numColumns);
		for (int i = 0; i < numColumns; i++)
		{
			double num = 0.0;
			for (int j = 0; j < numRows; j++)
			{
				num += Math.Pow(GetElement(j, i), 2.0);
			}
			matrix.SetElement(0, i, Math.Sqrt(num));
		}
		return matrix;
	}

	public bool InvertGaussJordan()
	{
		double num = 0.0;
		double num2 = 0.0;
		int[] array = new int[numColumns];
		int[] array2 = new int[numColumns];
		for (int i = 0; i <= numColumns - 1; i++)
		{
			num = 0.0;
			int num3;
			for (int j = i; j <= numColumns - 1; j++)
			{
				for (int k = i; k <= numColumns - 1; k++)
				{
					num3 = j * numColumns + k;
					num2 = Math.Abs(elements[num3]);
					if (num2 > num)
					{
						num = num2;
						array[i] = j;
						array2[i] = k;
					}
				}
			}
			if (num == 0.0)
			{
				return false;
			}
			if (array[i] != i)
			{
				for (int k = 0; k <= numColumns - 1; k++)
				{
					int num4 = i * numColumns + k;
					int num5 = array[i] * numColumns + k;
					num2 = elements[num4];
					elements[num4] = elements[num5];
					elements[num5] = num2;
				}
			}
			if (array2[i] != i)
			{
				for (int j = 0; j <= numColumns - 1; j++)
				{
					int num4 = j * numColumns + i;
					int num5 = j * numColumns + array2[i];
					num2 = elements[num4];
					elements[num4] = elements[num5];
					elements[num5] = num2;
				}
			}
			num3 = i * numColumns + i;
			elements[num3] = 1.0 / elements[num3];
			for (int k = 0; k <= numColumns - 1; k++)
			{
				if (k != i)
				{
					int num4 = i * numColumns + k;
					elements[num4] *= elements[num3];
				}
			}
			for (int j = 0; j <= numColumns - 1; j++)
			{
				if (j == i)
				{
					continue;
				}
				for (int k = 0; k <= numColumns - 1; k++)
				{
					if (k != i)
					{
						int num4 = j * numColumns + k;
						elements[num4] -= elements[j * numColumns + i] * elements[i * numColumns + k];
					}
				}
			}
			for (int j = 0; j <= numColumns - 1; j++)
			{
				if (j != i)
				{
					int num4 = j * numColumns + i;
					elements[num4] = (0.0 - elements[num4]) * elements[num3];
				}
			}
		}
		for (int i = numColumns - 1; i >= 0; i--)
		{
			if (array2[i] != i)
			{
				for (int k = 0; k <= numColumns - 1; k++)
				{
					int num4 = i * numColumns + k;
					int num5 = array2[i] * numColumns + k;
					num2 = elements[num4];
					elements[num4] = elements[num5];
					elements[num5] = num2;
				}
			}
			if (array[i] != i)
			{
				for (int j = 0; j <= numColumns - 1; j++)
				{
					int num4 = j * numColumns + i;
					int num5 = j * numColumns + array[i];
					num2 = elements[num4];
					elements[num4] = elements[num5];
					elements[num5] = num2;
				}
			}
		}
		return true;
	}

	public bool InvertGaussJordan(Matrix mtxImag)
	{
		int[] array = new int[numColumns];
		int[] array2 = new int[numColumns];
		for (int i = 0; i <= numColumns - 1; i++)
		{
			double num = 0.0;
			for (int j = i; j <= numColumns - 1; j++)
			{
				for (int k = i; k <= numColumns - 1; k++)
				{
					int num2 = j * numColumns + k;
					double num3 = elements[num2] * elements[num2] + mtxImag.elements[num2] * mtxImag.elements[num2];
					if (num3 > num)
					{
						num = num3;
						array[i] = j;
						array2[i] = k;
					}
				}
			}
			if (num == 0.0)
			{
				return false;
			}
			if (array[i] != i)
			{
				for (int k = 0; k <= numColumns - 1; k++)
				{
					int num2 = i * numColumns + k;
					int num4 = array[i] * numColumns + k;
					double num5 = elements[num2];
					elements[num2] = elements[num4];
					elements[num4] = num5;
					num5 = mtxImag.elements[num2];
					mtxImag.elements[num2] = mtxImag.elements[num4];
					mtxImag.elements[num4] = num5;
				}
			}
			if (array2[i] != i)
			{
				for (int j = 0; j <= numColumns - 1; j++)
				{
					int num2 = j * numColumns + i;
					int num4 = j * numColumns + array2[i];
					double num5 = elements[num2];
					elements[num2] = elements[num4];
					elements[num4] = num5;
					num5 = mtxImag.elements[num2];
					mtxImag.elements[num2] = mtxImag.elements[num4];
					mtxImag.elements[num4] = num5;
				}
			}
			int num6 = i * numColumns + i;
			elements[num6] /= num;
			mtxImag.elements[num6] = (0.0 - mtxImag.elements[num6]) / num;
			for (int k = 0; k <= numColumns - 1; k++)
			{
				if (k != i)
				{
					int num2 = i * numColumns + k;
					double num3 = elements[num2] * elements[num6];
					double num7 = mtxImag.elements[num2] * mtxImag.elements[num6];
					double num8 = (elements[num2] + mtxImag.elements[num2]) * (elements[num6] + mtxImag.elements[num6]);
					elements[num2] = num3 - num7;
					mtxImag.elements[num2] = num8 - num3 - num7;
				}
			}
			for (int j = 0; j <= numColumns - 1; j++)
			{
				if (j == i)
				{
					continue;
				}
				int num4 = j * numColumns + i;
				for (int k = 0; k <= numColumns - 1; k++)
				{
					if (k != i)
					{
						int num2 = i * numColumns + k;
						int num9 = j * numColumns + k;
						double num3 = elements[num2] * elements[num4];
						double num7 = mtxImag.elements[num2] * mtxImag.elements[num4];
						double num8 = (elements[num2] + mtxImag.elements[num2]) * (elements[num4] + mtxImag.elements[num4]);
						double num5 = num3 - num7;
						double num10 = num8 - num3 - num7;
						elements[num9] -= num5;
						mtxImag.elements[num9] = mtxImag.elements[num9] - num10;
					}
				}
			}
			for (int j = 0; j <= numColumns - 1; j++)
			{
				if (j != i)
				{
					int num2 = j * numColumns + i;
					double num3 = elements[num2] * elements[num6];
					double num7 = mtxImag.elements[num2] * mtxImag.elements[num6];
					double num8 = (elements[num2] + mtxImag.elements[num2]) * (elements[num6] + mtxImag.elements[num6]);
					elements[num2] = num7 - num3;
					mtxImag.elements[num2] = num3 + num7 - num8;
				}
			}
		}
		for (int i = numColumns - 1; i >= 0; i--)
		{
			if (array2[i] != i)
			{
				for (int k = 0; k <= numColumns - 1; k++)
				{
					int num2 = i * numColumns + k;
					int num4 = array2[i] * numColumns + k;
					double num5 = elements[num2];
					elements[num2] = elements[num4];
					elements[num4] = num5;
					num5 = mtxImag.elements[num2];
					mtxImag.elements[num2] = mtxImag.elements[num4];
					mtxImag.elements[num4] = num5;
				}
			}
			if (array[i] != i)
			{
				for (int j = 0; j <= numColumns - 1; j++)
				{
					int num2 = j * numColumns + i;
					int num4 = j * numColumns + array[i];
					double num5 = elements[num2];
					elements[num2] = elements[num4];
					elements[num4] = num5;
					num5 = mtxImag.elements[num2];
					mtxImag.elements[num2] = mtxImag.elements[num4];
					mtxImag.elements[num4] = num5;
				}
			}
		}
		return true;
	}

	public bool InvertSsgj()
	{
		double[] array = new double[numColumns];
		for (int i = 0; i <= numColumns - 1; i++)
		{
			double num = elements[0];
			if (num == 0.0)
			{
				return false;
			}
			int num2 = numColumns - i - 1;
			for (int j = 1; j <= numColumns - 1; j++)
			{
				double num3 = elements[j * numColumns];
				array[j] = num3 / num;
				if (j <= num2)
				{
					array[j] = 0.0 - array[j];
				}
				for (int k = 1; k <= j; k++)
				{
					elements[(j - 1) * numColumns + k - 1] = elements[j * numColumns + k] + num3 * array[k];
				}
			}
			elements[numColumns * numColumns - 1] = 1.0 / num;
			for (int j = 1; j <= numColumns - 1; j++)
			{
				elements[(numColumns - 1) * numColumns + j - 1] = array[j];
			}
		}
		for (int j = 0; j <= numColumns - 2; j++)
		{
			for (int k = j + 1; k <= numColumns - 1; k++)
			{
				elements[j * numColumns + k] = elements[k * numColumns + j];
			}
		}
		return true;
	}

	public bool InvertTrench()
	{
		double[] array = new double[numColumns];
		double[] array2 = new double[numColumns];
		for (int i = 0; i < numColumns; i++)
		{
			array[i] = GetElement(0, i);
			array2[i] = GetElement(i, 0);
		}
		double[] array3 = new double[numColumns];
		double[] array4 = new double[numColumns];
		double[] array5 = new double[numColumns];
		if (array[0] == 0.0)
		{
			return false;
		}
		double num = array[0];
		array3[0] = array2[1] / array[0];
		array4[0] = array[1] / array[0];
		for (int j = 0; j <= numColumns - 3; j++)
		{
			double num2 = 0.0;
			for (int k = 1; k <= j + 1; k++)
			{
				num2 += array3[j + 1 - k] * array2[k];
			}
			num2 = (num2 - array2[j + 2]) / num;
			for (int i = 0; i <= j; i++)
			{
				array5[i] = array3[i] + num2 * array4[j - i];
			}
			array3[j + 1] = 0.0 - num2;
			num2 = 0.0;
			for (int k = 1; k <= j + 1; k++)
			{
				num2 += array4[j + 1 - k] * array[k];
			}
			num2 = (num2 - array[j + 2]) / num;
			for (int i = 0; i <= j; i++)
			{
				array4[i] += num2 * array3[j - i];
				array3[j - i] = array5[j - i];
			}
			array4[j + 1] = 0.0 - num2;
			num = 0.0;
			for (int k = 1; k <= j + 2; k++)
			{
				num += array[k] * array3[k - 1];
			}
			num = array[0] - num;
			if (num == 0.0)
			{
				return false;
			}
		}
		elements[0] = 1.0 / num;
		for (int i = 0; i <= numColumns - 2; i++)
		{
			int j = i + 1;
			int k = (i + 1) * numColumns;
			elements[j] = (0.0 - array4[i]) / num;
			elements[k] = (0.0 - array3[i]) / num;
		}
		for (int i = 0; i <= numColumns - 2; i++)
		{
			for (int k = 0; k <= numColumns - 2; k++)
			{
				int j = (i + 1) * numColumns + k + 1;
				elements[j] = elements[i * numColumns + k] - array3[i] * elements[k + 1];
				elements[j] += array3[numColumns - k - 2] * elements[numColumns - i - 1];
			}
		}
		return true;
	}

	public double ComputeDetGauss()
	{
		int num = 0;
		int num2 = 0;
		double num3 = 1.0;
		double num4 = 1.0;
		for (int i = 0; i <= numColumns - 2; i++)
		{
			double num5 = 0.0;
			int num6;
			for (int j = i; j <= numColumns - 1; j++)
			{
				for (int k = i; k <= numColumns - 1; k++)
				{
					num6 = j * numColumns + k;
					double num7 = Math.Abs(elements[num6]);
					if (num7 > num5)
					{
						num5 = num7;
						num = j;
						num2 = k;
					}
				}
			}
			if (num5 == 0.0)
			{
				return 0.0;
			}
			if (num != i)
			{
				num3 = 0.0 - num3;
				for (int k = i; k <= numColumns - 1; k++)
				{
					int num8 = i * numColumns + k;
					int num9 = num * numColumns + k;
					double num7 = elements[num8];
					elements[num8] = elements[num9];
					elements[num9] = num7;
				}
			}
			if (num2 != i)
			{
				num3 = 0.0 - num3;
				for (int j = i; j <= numColumns - 1; j++)
				{
					int num8 = j * numColumns + num2;
					int num9 = j * numColumns + i;
					double num7 = elements[num8];
					elements[num8] = elements[num9];
					elements[num9] = num7;
				}
			}
			num6 = i * numColumns + i;
			num4 *= elements[num6];
			for (int j = i + 1; j <= numColumns - 1; j++)
			{
				double num7 = elements[j * numColumns + i] / elements[num6];
				for (int k = i + 1; k <= numColumns - 1; k++)
				{
					int num8 = j * numColumns + k;
					elements[num8] -= num7 * elements[i * numColumns + k];
				}
			}
		}
		return num3 * num4 * elements[numColumns * numColumns - 1];
	}

	public int ComputeRankGauss()
	{
		int num = 0;
		int num2 = 0;
		int num3 = numRows;
		if (numRows >= numColumns)
		{
			num3 = numColumns;
		}
		int num4 = 0;
		for (int i = 0; i <= num3 - 1; i++)
		{
			double num5 = 0.0;
			int num6;
			for (int j = i; j <= numRows - 1; j++)
			{
				for (int k = i; k <= numColumns - 1; k++)
				{
					num6 = j * numColumns + k;
					double num7 = Math.Abs(elements[num6]);
					if (num7 > num5)
					{
						num5 = num7;
						num = j;
						num2 = k;
					}
				}
			}
			if (num5 == 0.0)
			{
				return num4;
			}
			num4++;
			if (num != i)
			{
				for (int k = i; k <= numColumns - 1; k++)
				{
					int num8 = i * numColumns + k;
					int num9 = num * numColumns + k;
					double num7 = elements[num8];
					elements[num8] = elements[num9];
					elements[num9] = num7;
				}
			}
			if (num2 != i)
			{
				for (int j = i; j <= numRows - 1; j++)
				{
					int num8 = j * numColumns + num2;
					int num9 = j * numColumns + i;
					double num7 = elements[num8];
					elements[num8] = elements[num9];
					elements[num9] = num7;
				}
			}
			num6 = i * numColumns + i;
			for (int j = i + 1; j <= numColumns - 1; j++)
			{
				double num7 = elements[j * numColumns + i] / elements[num6];
				for (int k = i + 1; k <= numColumns - 1; k++)
				{
					int num8 = j * numColumns + k;
					elements[num8] -= num7 * elements[i * numColumns + k];
				}
			}
		}
		return num4;
	}

	public bool ComputeDetCholesky(ref double realDetValue)
	{
		if (elements[0] <= 0.0)
		{
			return false;
		}
		elements[0] = Math.Sqrt(elements[0]);
		double num = elements[0];
		for (int i = 1; i <= numColumns - 1; i++)
		{
			int num2 = i * numColumns;
			elements[num2] /= elements[0];
		}
		for (int j = 1; j <= numColumns - 1; j++)
		{
			int num3 = j * numColumns + j;
			for (int k = 0; k <= j - 1; k++)
			{
				int num2 = j * numColumns + k;
				elements[num3] -= elements[num2] * elements[num2];
			}
			if (elements[num3] <= 0.0)
			{
				return false;
			}
			elements[num3] = Math.Sqrt(elements[num3]);
			num *= elements[num3];
			for (int i = j + 1; i <= numColumns - 1; i++)
			{
				int num2 = i * numColumns + j;
				for (int k = 0; k <= j - 1; k++)
				{
					elements[num2] -= elements[i * numColumns + k] * elements[j * numColumns + k];
				}
				elements[num2] /= elements[num3];
			}
		}
		realDetValue = num * num;
		for (int i = 0; i <= numColumns - 2; i++)
		{
			for (int j = i + 1; j <= numColumns - 1; j++)
			{
				elements[i * numColumns + j] = 0.0;
			}
		}
		return true;
	}

	public bool SplitLU(Matrix mtxL, Matrix mtxU)
	{
		if (!mtxL.Init(numColumns, numColumns) || !mtxU.Init(numColumns, numColumns))
		{
			return false;
		}
		for (int i = 0; i <= numColumns - 2; i++)
		{
			int num = i * numColumns + i;
			if (elements[num] == 0.0)
			{
				return false;
			}
			for (int j = i + 1; j <= numColumns - 1; j++)
			{
				int num2 = j * numColumns + i;
				elements[num2] /= elements[num];
			}
			for (int j = i + 1; j <= numColumns - 1; j++)
			{
				int num2 = j * numColumns + i;
				for (int k = i + 1; k <= numColumns - 1; k++)
				{
					int num3 = j * numColumns + k;
					elements[num3] -= elements[num2] * elements[i * numColumns + k];
				}
			}
		}
		for (int j = 0; j <= numColumns - 1; j++)
		{
			int num2;
			for (int k = 0; k < j; k++)
			{
				num2 = j * numColumns + k;
				mtxL.elements[num2] = elements[num2];
				mtxU.elements[num2] = 0.0;
			}
			num2 = j * numColumns + j;
			mtxL.elements[num2] = 1.0;
			mtxU.elements[num2] = elements[num2];
			for (int k = j + 1; k <= numColumns - 1; k++)
			{
				num2 = j * numColumns + k;
				mtxL.elements[num2] = 0.0;
				mtxU.elements[num2] = elements[num2];
			}
		}
		return true;
	}

	public bool SplitQR(Matrix mtxQ)
	{
		if (numRows < numColumns)
		{
			return false;
		}
		if (!mtxQ.Init(numRows, numRows))
		{
			return false;
		}
		for (int i = 0; i <= numRows - 1; i++)
		{
			for (int j = 0; j <= numRows - 1; j++)
			{
				int num = i * numRows + j;
				mtxQ.elements[num] = 0.0;
				if (i == j)
				{
					mtxQ.elements[num] = 1.0;
				}
			}
		}
		int num2 = numColumns;
		if (numRows == numColumns)
		{
			num2 = numRows - 1;
		}
		for (int k = 0; k <= num2 - 1; k++)
		{
			double num3 = 0.0;
			int num = k * numColumns + k;
			for (int i = k; i <= numRows - 1; i++)
			{
				double num4 = Math.Abs(elements[i * numColumns + k]);
				if (num4 > num3)
				{
					num3 = num4;
				}
			}
			double num5 = 0.0;
			for (int i = k; i <= numRows - 1; i++)
			{
				double num6 = elements[i * numColumns + k] / num3;
				num5 += num6 * num6;
			}
			if (elements[num] > 0.0)
			{
				num3 = 0.0 - num3;
			}
			num5 = num3 * Math.Sqrt(num5);
			if (num5 == 0.0)
			{
				return false;
			}
			num3 = Math.Sqrt(2.0 * num5 * (num5 - elements[num]));
			if (num3 + 1.0 == 1.0)
			{
				continue;
			}
			elements[num] = (elements[num] - num5) / num3;
			for (int i = k + 1; i <= numRows - 1; i++)
			{
				int num7 = i * numColumns + k;
				elements[num7] /= num3;
			}
			for (int j = 0; j <= numRows - 1; j++)
			{
				double num6 = 0.0;
				for (int l = k; l <= numRows - 1; l++)
				{
					num6 += elements[l * numColumns + k] * mtxQ.elements[l * numRows + j];
				}
				for (int i = k; i <= numRows - 1; i++)
				{
					int num7 = i * numRows + j;
					mtxQ.elements[num7] = mtxQ.elements[num7] - 2.0 * num6 * elements[i * numColumns + k];
				}
			}
			for (int j = k + 1; j <= numColumns - 1; j++)
			{
				double num6 = 0.0;
				for (int l = k; l <= numRows - 1; l++)
				{
					num6 += elements[l * numColumns + k] * elements[l * numColumns + j];
				}
				for (int i = k; i <= numRows - 1; i++)
				{
					int num7 = i * numColumns + j;
					elements[num7] -= 2.0 * num6 * elements[i * numColumns + k];
				}
			}
			elements[num] = num5;
			for (int i = k + 1; i <= numRows - 1; i++)
			{
				elements[i * numColumns + k] = 0.0;
			}
		}
		for (int i = 0; i <= numRows - 2; i++)
		{
			for (int j = i + 1; j <= numRows - 1; j++)
			{
				int num7 = i * numRows + j;
				int num = j * numRows + i;
				double num6 = mtxQ.elements[num7];
				mtxQ.elements[num7] = mtxQ.elements[num];
				mtxQ.elements[num] = num6;
			}
		}
		return true;
	}

	public bool SplitUV(Matrix mtxU, Matrix mtxV, double eps)
	{
		double[] array = new double[2];
		double[] array2 = new double[2];
		int num = numRows;
		int num2 = numColumns;
		if (!mtxU.Init(num, num) || !mtxV.Init(num2, num2))
		{
			return false;
		}
		int num3 = Math.Max(num, num2) + 1;
		double[] array3 = new double[num3];
		double[] array4 = new double[num3];
		double[] array5 = new double[num3];
		int num4 = 60;
		int num5 = num2;
		if (num - 1 < num2)
		{
			num5 = num - 1;
		}
		int num6 = num;
		if (num2 - 2 < num)
		{
			num6 = num2 - 2;
		}
		if (num6 < 0)
		{
			num6 = 0;
		}
		int num7 = num5;
		if (num6 > num5)
		{
			num7 = num6;
		}
		if (num7 >= 1)
		{
			for (int i = 1; i <= num7; i++)
			{
				double num8;
				if (i <= num5)
				{
					num8 = 0.0;
					for (int j = i; j <= num; j++)
					{
						int num9 = (j - 1) * num2 + i - 1;
						num8 += elements[num9] * elements[num9];
					}
					array3[i - 1] = Math.Sqrt(num8);
					if (array3[i - 1] != 0.0)
					{
						int num9 = (i - 1) * num2 + i - 1;
						if (elements[num9] != 0.0)
						{
							array3[i - 1] = Math.Abs(array3[i - 1]);
							if (elements[num9] < 0.0)
							{
								array3[i - 1] = 0.0 - array3[i - 1];
							}
						}
						for (int j = i; j <= num; j++)
						{
							int num10 = (j - 1) * num2 + i - 1;
							elements[num10] /= array3[i - 1];
						}
						elements[num9] = 1.0 + elements[num9];
					}
					array3[i - 1] = 0.0 - array3[i - 1];
				}
				if (num2 >= i + 1)
				{
					for (int k = i + 1; k <= num2; k++)
					{
						if (i <= num5 && array3[i - 1] != 0.0)
						{
							num8 = 0.0;
							for (int j = i; j <= num; j++)
							{
								int num9 = (j - 1) * num2 + i - 1;
								int num10 = (j - 1) * num2 + k - 1;
								num8 += elements[num9] * elements[num10];
							}
							num8 = (0.0 - num8) / elements[(i - 1) * num2 + i - 1];
							for (int j = i; j <= num; j++)
							{
								int num9 = (j - 1) * num2 + k - 1;
								int num10 = (j - 1) * num2 + i - 1;
								elements[num9] += num8 * elements[num10];
							}
						}
						array4[k - 1] = elements[(i - 1) * num2 + k - 1];
					}
				}
				if (i <= num5)
				{
					for (int j = i; j <= num; j++)
					{
						int num9 = (j - 1) * num + i - 1;
						int num10 = (j - 1) * num2 + i - 1;
						mtxU.elements[num9] = elements[num10];
					}
				}
				if (i > num6)
				{
					continue;
				}
				num8 = 0.0;
				for (int j = i + 1; j <= num2; j++)
				{
					num8 += array4[j - 1] * array4[j - 1];
				}
				array4[i - 1] = Math.Sqrt(num8);
				if (array4[i - 1] != 0.0)
				{
					if (array4[i] != 0.0)
					{
						array4[i - 1] = Math.Abs(array4[i - 1]);
						if (array4[i] < 0.0)
						{
							array4[i - 1] = 0.0 - array4[i - 1];
						}
					}
					for (int j = i + 1; j <= num2; j++)
					{
						array4[j - 1] /= array4[i - 1];
					}
					array4[i] = 1.0 + array4[i];
				}
				array4[i - 1] = 0.0 - array4[i - 1];
				if (i + 1 <= num && array4[i - 1] != 0.0)
				{
					for (int j = i + 1; j <= num; j++)
					{
						array5[j - 1] = 0.0;
					}
					for (int k = i + 1; k <= num2; k++)
					{
						for (int j = i + 1; j <= num; j++)
						{
							array5[j - 1] += array4[k - 1] * elements[(j - 1) * num2 + k - 1];
						}
					}
					for (int k = i + 1; k <= num2; k++)
					{
						for (int j = i + 1; j <= num; j++)
						{
							int num9 = (j - 1) * num2 + k - 1;
							elements[num9] -= array5[j - 1] * array4[k - 1] / array4[i];
						}
					}
				}
				for (int j = i + 1; j <= num2; j++)
				{
					mtxV.elements[(j - 1) * num2 + i - 1] = array4[j - 1];
				}
			}
		}
		int num11 = num2;
		if (num + 1 < num2)
		{
			num11 = num + 1;
		}
		if (num5 < num2)
		{
			array3[num5] = elements[num5 * num2 + num5];
		}
		if (num < num11)
		{
			array3[num11 - 1] = 0.0;
		}
		if (num6 + 1 < num11)
		{
			array4[num6] = elements[num6 * num2 + num11 - 1];
		}
		array4[num11 - 1] = 0.0;
		int num12 = num;
		if (num > num2)
		{
			num12 = num2;
		}
		if (num12 >= num5 + 1)
		{
			for (int k = num5 + 1; k <= num12; k++)
			{
				for (int j = 1; j <= num; j++)
				{
					mtxU.elements[(j - 1) * num + k - 1] = 0.0;
				}
				mtxU.elements[(k - 1) * num + k - 1] = 1.0;
			}
		}
		if (num5 >= 1)
		{
			for (num7 = 1; num7 <= num5; num7++)
			{
				int i = num5 - num7 + 1;
				int num13 = (i - 1) * num + i - 1;
				if (array3[i - 1] != 0.0)
				{
					if (num12 >= i + 1)
					{
						for (int k = i + 1; k <= num12; k++)
						{
							double num8 = 0.0;
							for (int j = i; j <= num; j++)
							{
								int num9 = (j - 1) * num + i - 1;
								int num10 = (j - 1) * num + k - 1;
								num8 += mtxU.elements[num9] * mtxU.elements[num10] / mtxU.elements[num13];
							}
							num8 = 0.0 - num8;
							for (int j = i; j <= num; j++)
							{
								int num9 = (j - 1) * num + k - 1;
								int num10 = (j - 1) * num + i - 1;
								mtxU.elements[num9] = mtxU.elements[num9] + num8 * mtxU.elements[num10];
							}
						}
					}
					for (int j = i; j <= num; j++)
					{
						int num9 = (j - 1) * num + i - 1;
						mtxU.elements[num9] = 0.0 - mtxU.elements[num9];
					}
					mtxU.elements[num13] = 1.0 + mtxU.elements[num13];
					if (i - 1 >= 1)
					{
						for (int j = 1; j <= i - 1; j++)
						{
							mtxU.elements[(j - 1) * num + i - 1] = 0.0;
						}
					}
				}
				else
				{
					for (int j = 1; j <= num; j++)
					{
						mtxU.elements[(j - 1) * num + i - 1] = 0.0;
					}
					mtxU.elements[(i - 1) * num + i - 1] = 1.0;
				}
			}
		}
		for (num7 = 1; num7 <= num2; num7++)
		{
			int i = num2 - num7 + 1;
			int num13 = i * num2 + i - 1;
			if (i <= num6 && array4[i - 1] != 0.0)
			{
				for (int k = i + 1; k <= num2; k++)
				{
					double num8 = 0.0;
					for (int j = i + 1; j <= num2; j++)
					{
						int num9 = (j - 1) * num2 + i - 1;
						int num10 = (j - 1) * num2 + k - 1;
						num8 += mtxV.elements[num9] * mtxV.elements[num10] / mtxV.elements[num13];
					}
					num8 = 0.0 - num8;
					for (int j = i + 1; j <= num2; j++)
					{
						int num9 = (j - 1) * num2 + k - 1;
						int num10 = (j - 1) * num2 + i - 1;
						mtxV.elements[num9] = mtxV.elements[num9] + num8 * mtxV.elements[num10];
					}
				}
			}
			for (int j = 1; j <= num2; j++)
			{
				mtxV.elements[(j - 1) * num2 + i - 1] = 0.0;
			}
			mtxV.elements[num13 - num2] = 1.0;
		}
		for (int j = 1; j <= num; j++)
		{
			for (int k = 1; k <= num2; k++)
			{
				elements[(j - 1) * num2 + k - 1] = 0.0;
			}
		}
		int num14 = num11;
		num4 = 60;
		while (true)
		{
			if (num11 == 0)
			{
				ppp(elements, array4, array3, mtxV.elements, num, num2);
				return true;
			}
			if (num4 == 0)
			{
				break;
			}
			int i = num11 - 1;
			while (i != 0 && Math.Abs(array4[i - 1]) != 0.0)
			{
				double num8 = Math.Abs(array3[i - 1]) + Math.Abs(array3[i]);
				double num15 = Math.Abs(array4[i - 1]);
				if (num15 > eps * num8)
				{
					i--;
				}
				else
				{
					array4[i - 1] = 0.0;
				}
			}
			if (i == num11 - 1)
			{
				i++;
				if (array3[i - 1] < 0.0)
				{
					array3[i - 1] = 0.0 - array3[i - 1];
					for (int j = 1; j <= num2; j++)
					{
						int num9 = (j - 1) * num2 + i - 1;
						mtxV.elements[num9] = 0.0 - mtxV.elements[num9];
					}
				}
				for (; i != num14 && array3[i - 1] < array3[i]; i++)
				{
					double num8 = array3[i - 1];
					array3[i - 1] = array3[i];
					array3[i] = num8;
					if (i < num2)
					{
						for (int j = 1; j <= num2; j++)
						{
							int num9 = (j - 1) * num2 + i - 1;
							int num10 = (j - 1) * num2 + i;
							num8 = mtxV.elements[num9];
							mtxV.elements[num9] = mtxV.elements[num10];
							mtxV.elements[num10] = num8;
						}
					}
					if (i < num)
					{
						for (int j = 1; j <= num; j++)
						{
							int num9 = (j - 1) * num + i - 1;
							int num10 = (j - 1) * num + i;
							num8 = mtxU.elements[num9];
							mtxU.elements[num9] = mtxU.elements[num10];
							mtxU.elements[num10] = num8;
						}
					}
				}
				num4 = 60;
				num11--;
				continue;
			}
			int num16 = num11;
			while (num16 > i && Math.Abs(array3[num16 - 1]) != 0.0)
			{
				double num8 = 0.0;
				if (num16 != num11)
				{
					num8 += Math.Abs(array4[num16 - 1]);
				}
				if (num16 != i + 1)
				{
					num8 += Math.Abs(array4[num16 - 2]);
				}
				double num15 = Math.Abs(array3[num16 - 1]);
				if (num15 > eps * num8)
				{
					num16--;
				}
				else
				{
					array3[num16 - 1] = 0.0;
				}
			}
			if (num16 == i)
			{
				i++;
				double num8 = Math.Abs(array3[num11 - 1]);
				double num17 = Math.Abs(array3[num11 - 2]);
				if (num17 > num8)
				{
					num8 = num17;
				}
				num17 = Math.Abs(array4[num11 - 2]);
				if (num17 > num8)
				{
					num8 = num17;
				}
				num17 = Math.Abs(array3[i - 1]);
				if (num17 > num8)
				{
					num8 = num17;
				}
				num17 = Math.Abs(array4[i - 1]);
				if (num17 > num8)
				{
					num8 = num17;
				}
				double num18 = array3[num11 - 1] / num8;
				double num19 = array3[num11 - 2] / num8;
				double num20 = array4[num11 - 2] / num8;
				double num21 = array3[i - 1] / num8;
				double num22 = array4[i - 1] / num8;
				double num23 = ((num19 + num18) * (num19 - num18) + num20 * num20) / 2.0;
				double num24 = num18 * num20;
				num24 *= num24;
				double num25 = 0.0;
				if (num23 != 0.0 || num24 != 0.0)
				{
					num25 = Math.Sqrt(num23 * num23 + num24);
					if (num23 < 0.0)
					{
						num25 = 0.0 - num25;
					}
					num25 = num24 / (num23 + num25);
				}
				array[0] = (num21 + num18) * (num21 - num18) - num25;
				array[1] = num21 * num22;
				for (int j = i; j <= num11 - 1; j++)
				{
					sss(array, array2);
					if (j != i)
					{
						array4[j - 2] = array[0];
					}
					array[0] = array2[0] * array3[j - 1] + array2[1] * array4[j - 1];
					array4[j - 1] = array2[0] * array4[j - 1] - array2[1] * array3[j - 1];
					array[1] = array2[1] * array3[j];
					array3[j] = array2[0] * array3[j];
					if (array2[0] != 1.0 || array2[1] != 0.0)
					{
						for (int k = 1; k <= num2; k++)
						{
							int num9 = (k - 1) * num2 + j - 1;
							int num10 = (k - 1) * num2 + j;
							num8 = array2[0] * mtxV.elements[num9] + array2[1] * mtxV.elements[num10];
							mtxV.elements[num10] = (0.0 - array2[1]) * mtxV.elements[num9] + array2[0] * mtxV.elements[num10];
							mtxV.elements[num9] = num8;
						}
					}
					sss(array, array2);
					array3[j - 1] = array[0];
					array[0] = array2[0] * array4[j - 1] + array2[1] * array3[j];
					array3[j] = (0.0 - array2[1]) * array4[j - 1] + array2[0] * array3[j];
					array[1] = array2[1] * array4[j];
					array4[j] = array2[0] * array4[j];
					if (j < num && (array2[0] != 1.0 || array2[1] != 0.0))
					{
						for (int k = 1; k <= num; k++)
						{
							int num9 = (k - 1) * num + j - 1;
							int num10 = (k - 1) * num + j;
							num8 = array2[0] * mtxU.elements[num9] + array2[1] * mtxU.elements[num10];
							mtxU.elements[num10] = (0.0 - array2[1]) * mtxU.elements[num9] + array2[0] * mtxU.elements[num10];
							mtxU.elements[num9] = num8;
						}
					}
				}
				array4[num11 - 2] = array[0];
				num4--;
				continue;
			}
			if (num16 == num11)
			{
				i++;
				array[1] = array4[num11 - 2];
				array4[num11 - 2] = 0.0;
				for (num7 = i; num7 <= num11 - 1; num7++)
				{
					int j = num11 + i - num7 - 1;
					array[0] = array3[j - 1];
					sss(array, array2);
					array3[j - 1] = array[0];
					if (j != i)
					{
						array[1] = (0.0 - array2[1]) * array4[j - 2];
						array4[j - 2] = array2[0] * array4[j - 2];
					}
					if (array2[0] != 1.0 || array2[1] != 0.0)
					{
						for (int k = 1; k <= num2; k++)
						{
							int num9 = (k - 1) * num2 + j - 1;
							int num10 = (k - 1) * num2 + num11 - 1;
							double num8 = array2[0] * mtxV.elements[num9] + array2[1] * mtxV.elements[num10];
							mtxV.elements[num10] = (0.0 - array2[1]) * mtxV.elements[num9] + array2[0] * mtxV.elements[num10];
							mtxV.elements[num9] = num8;
						}
					}
				}
				continue;
			}
			i = num16 + 1;
			array[1] = array4[i - 2];
			array4[i - 2] = 0.0;
			for (int j = i; j <= num11; j++)
			{
				array[0] = array3[j - 1];
				sss(array, array2);
				array3[j - 1] = array[0];
				array[1] = (0.0 - array2[1]) * array4[j - 1];
				array4[j - 1] = array2[0] * array4[j - 1];
				if (array2[0] != 1.0 || array2[1] != 0.0)
				{
					for (int k = 1; k <= num; k++)
					{
						int num9 = (k - 1) * num + j - 1;
						int num10 = (k - 1) * num + i - 2;
						double num8 = array2[0] * mtxU.elements[num9] + array2[1] * mtxU.elements[num10];
						mtxU.elements[num10] = (0.0 - array2[1]) * mtxU.elements[num9] + array2[0] * mtxU.elements[num10];
						mtxU.elements[num9] = num8;
					}
				}
			}
		}
		ppp(elements, array4, array3, mtxV.elements, num, num2);
		return false;
	}

	private void ppp(double[] a, double[] e, double[] s, double[] v, int m, int n)
	{
		int num = ((m < n) ? m : n);
		for (int i = 1; i <= num - 1; i++)
		{
			a[(i - 1) * n + i - 1] = s[i - 1];
			a[(i - 1) * n + i] = e[i - 1];
		}
		a[(num - 1) * n + num - 1] = s[num - 1];
		if (m < n)
		{
			a[(num - 1) * n + num] = e[num - 1];
		}
		for (num = 1; num <= n - 1; num++)
		{
			for (int i = num + 1; i <= n; i++)
			{
				int num2 = (num - 1) * n + i - 1;
				int num3 = (i - 1) * n + num - 1;
				double num4 = v[num2];
				v[num2] = v[num3];
				v[num3] = num4;
			}
		}
	}

	private void sss(double[] fg, double[] cs)
	{
		double num;
		if (Math.Abs(fg[0]) + Math.Abs(fg[1]) == 0.0)
		{
			cs[0] = 1.0;
			cs[1] = 0.0;
			num = 0.0;
		}
		else
		{
			num = Math.Sqrt(fg[0] * fg[0] + fg[1] * fg[1]);
			if (Math.Abs(fg[0]) > Math.Abs(fg[1]))
			{
				num = Math.Abs(num);
				if (fg[0] < 0.0)
				{
					num = 0.0 - num;
				}
			}
			if (Math.Abs(fg[1]) >= Math.Abs(fg[0]))
			{
				num = Math.Abs(num);
				if (fg[1] < 0.0)
				{
					num = 0.0 - num;
				}
			}
			cs[0] = fg[0] / num;
			cs[1] = fg[1] / num;
		}
		double num2 = 1.0;
		if (Math.Abs(fg[0]) > Math.Abs(fg[1]))
		{
			num2 = cs[1];
		}
		else if (cs[0] != 0.0)
		{
			num2 = 1.0 / cs[0];
		}
		fg[0] = num;
		fg[1] = num2;
	}

	public bool InvertUV(Matrix mtxAP, Matrix mtxU, Matrix mtxV, double eps)
	{
		if (!SplitUV(mtxU, mtxV, eps))
		{
			return false;
		}
		int num = numRows;
		int num2 = numColumns;
		if (!mtxAP.Init(num2, num))
		{
			return false;
		}
		int num3 = num2;
		if (num < num2)
		{
			num3 = num;
		}
		num3--;
		int i;
		for (i = 0; i <= num3 && elements[i * num2 + i] != 0.0; i++)
		{
		}
		i--;
		for (int j = 0; j <= num2 - 1; j++)
		{
			for (num3 = 0; num3 <= num - 1; num3++)
			{
				int num4 = j * num + num3;
				mtxAP.elements[num4] = 0.0;
				for (int k = 0; k <= i; k++)
				{
					int num5 = k * num2 + j;
					int num6 = num3 * num + k;
					int num7 = k * num2 + k;
					mtxAP.elements[num4] = mtxAP.elements[num4] + mtxV.elements[num5] * mtxU.elements[num6] / elements[num7];
				}
			}
		}
		return true;
	}

	public bool MakeSymTri(Matrix mtxQ, Matrix mtxT, double[] dblB, double[] dblC)
	{
		if (!mtxQ.Init(numColumns, numColumns) || !mtxT.Init(numColumns, numColumns))
		{
			return false;
		}
		if (dblB == null || dblC == null)
		{
			return false;
		}
		for (int i = 0; i <= numColumns - 1; i++)
		{
			for (int j = 0; j <= numColumns - 1; j++)
			{
				int num = i * numColumns + j;
				mtxQ.elements[num] = elements[num];
			}
		}
		for (int i = numColumns - 1; i >= 1; i--)
		{
			double num2 = 0.0;
			if (i > 1)
			{
				for (int k = 0; k <= i - 1; k++)
				{
					int num = i * numColumns + k;
					num2 += mtxQ.elements[num] * mtxQ.elements[num];
				}
			}
			if (num2 == 0.0)
			{
				dblC[i] = 0.0;
				if (i == 1)
				{
					dblC[i] = mtxQ.elements[i * numColumns + i - 1];
				}
				dblB[i] = 0.0;
			}
			else
			{
				dblC[i] = Math.Sqrt(num2);
				int num = i * numColumns + i - 1;
				if (mtxQ.elements[num] > 0.0)
				{
					dblC[i] = 0.0 - dblC[i];
				}
				num2 -= mtxQ.elements[num] * dblC[i];
				mtxQ.elements[num] = mtxQ.elements[num] - dblC[i];
				double num3 = 0.0;
				for (int j = 0; j <= i - 1; j++)
				{
					mtxQ.elements[j * numColumns + i] = mtxQ.elements[i * numColumns + j] / num2;
					double num4 = 0.0;
					for (int k = 0; k <= j; k++)
					{
						num4 += mtxQ.elements[j * numColumns + k] * mtxQ.elements[i * numColumns + k];
					}
					if (j + 1 <= i - 1)
					{
						for (int k = j + 1; k <= i - 1; k++)
						{
							num4 += mtxQ.elements[k * numColumns + j] * mtxQ.elements[i * numColumns + k];
						}
					}
					dblC[j] = num4 / num2;
					num3 += num4 * mtxQ.elements[j * numColumns + i];
				}
				double num5 = num3 / (num2 + num2);
				for (int j = 0; j <= i - 1; j++)
				{
					num3 = mtxQ.elements[i * numColumns + j];
					double num4 = (dblC[j] -= num5 * num3);
					for (int k = 0; k <= j; k++)
					{
						num = j * numColumns + k;
						mtxQ.elements[num] = mtxQ.elements[num] - num3 * dblC[k] - num4 * mtxQ.elements[i * numColumns + k];
					}
				}
				dblB[i] = num2;
			}
		}
		for (int i = 0; i <= numColumns - 2; i++)
		{
			dblC[i] = dblC[i + 1];
		}
		dblC[numColumns - 1] = 0.0;
		dblB[0] = 0.0;
		for (int i = 0; i <= numColumns - 1; i++)
		{
			int num;
			if (dblB[i] != 0.0 && i - 1 >= 0)
			{
				for (int j = 0; j <= i - 1; j++)
				{
					double num4 = 0.0;
					for (int k = 0; k <= i - 1; k++)
					{
						num4 += mtxQ.elements[i * numColumns + k] * mtxQ.elements[k * numColumns + j];
					}
					for (int k = 0; k <= i - 1; k++)
					{
						num = k * numColumns + j;
						mtxQ.elements[num] = mtxQ.elements[num] - num4 * mtxQ.elements[k * numColumns + i];
					}
				}
			}
			num = i * numColumns + i;
			dblB[i] = mtxQ.elements[num];
			mtxQ.elements[num] = 1.0;
			if (i - 1 >= 0)
			{
				for (int j = 0; j <= i - 1; j++)
				{
					mtxQ.elements[i * numColumns + j] = 0.0;
					mtxQ.elements[j * numColumns + i] = 0.0;
				}
			}
		}
		for (int i = 0; i < numColumns; i++)
		{
			for (int j = 0; j < numColumns; j++)
			{
				mtxT.SetElement(i, j, 0.0);
				switch (i - j)
				{
				case 0:
					mtxT.SetElement(i, j, dblB[j]);
					break;
				case 1:
					mtxT.SetElement(i, j, dblC[j]);
					break;
				case -1:
					mtxT.SetElement(i, j, dblC[i]);
					break;
				}
			}
		}
		return true;
	}

	public bool ComputeEvSymTri(double[] dblB, double[] dblC, Matrix mtxQ, int nMaxIt, double eps)
	{
		int num = mtxQ.GetNumColumns();
		dblC[num - 1] = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		for (int i = 0; i <= num - 1; i++)
		{
			int num4 = 0;
			double num5 = eps * (Math.Abs(dblB[i]) + Math.Abs(dblC[i]));
			if (num5 > num2)
			{
				num2 = num5;
			}
			int j;
			for (j = i; j <= num - 1 && Math.Abs(dblC[j]) > num2; j++)
			{
			}
			if (j != i)
			{
				do
				{
					if (num4 == nMaxIt)
					{
						return false;
					}
					num4++;
					double num6 = dblB[i];
					double num7 = (dblB[i + 1] - num6) / (2.0 * dblC[i]);
					double num8 = Math.Sqrt(num7 * num7 + 1.0);
					if (num7 >= 0.0)
					{
						dblB[i] = dblC[i] / (num7 + num8);
					}
					else
					{
						dblB[i] = dblC[i] / (num7 - num8);
					}
					num5 = num6 - dblB[i];
					for (int k = i + 1; k <= num - 1; k++)
					{
						dblB[k] -= num5;
					}
					num3 += num5;
					num7 = dblB[j];
					double num9 = 1.0;
					double num10 = 0.0;
					for (int k = j - 1; k >= i; k--)
					{
						num6 = num9 * dblC[k];
						num5 = num9 * num7;
						if (Math.Abs(num7) >= Math.Abs(dblC[k]))
						{
							num9 = dblC[k] / num7;
							num8 = Math.Sqrt(num9 * num9 + 1.0);
							dblC[k + 1] = num10 * num7 * num8;
							num10 = num9 / num8;
							num9 = 1.0 / num8;
						}
						else
						{
							num9 = num7 / dblC[k];
							num8 = Math.Sqrt(num9 * num9 + 1.0);
							dblC[k + 1] = num10 * dblC[k] * num8;
							num10 = 1.0 / num8;
							num9 /= num8;
						}
						num7 = num9 * dblB[k] - num10 * num6;
						dblB[k + 1] = num5 + num10 * (num9 * num6 + num10 * dblB[k]);
						for (int l = 0; l <= num - 1; l++)
						{
							int num11 = l * num + k + 1;
							int num12 = num11 - 1;
							num5 = mtxQ.elements[num11];
							mtxQ.elements[num11] = num10 * mtxQ.elements[num12] + num9 * num5;
							mtxQ.elements[num12] = num9 * mtxQ.elements[num12] - num10 * num5;
						}
					}
					dblC[i] = num10 * num7;
					dblB[i] = num9 * num7;
				}
				while (Math.Abs(dblC[i]) > num2);
			}
			dblB[i] += num3;
		}
		for (int k = 0; k <= num - 1; k++)
		{
			int l = k;
			double num7 = dblB[k];
			if (k + 1 <= num - 1)
			{
				for (int i = k + 1; i <= num - 1 && dblB[i] <= num7; i++)
				{
					l = i;
					num7 = dblB[i];
				}
			}
			if (l != k)
			{
				dblB[l] = dblB[k];
				dblB[k] = num7;
				for (int i = 0; i <= num - 1; i++)
				{
					int num11 = i * num + k;
					int num12 = i * num + l;
					num7 = mtxQ.elements[num11];
					mtxQ.elements[num11] = mtxQ.elements[num12];
					mtxQ.elements[num12] = num7;
				}
			}
		}
		return true;
	}

	public void MakeHberg()
	{
		int i = 0;
		for (int j = 1; j <= numColumns - 2; j++)
		{
			double num = 0.0;
			for (int k = j; k <= numColumns - 1; k++)
			{
				int num2 = k * numColumns + j - 1;
				double num3 = elements[num2];
				if (Math.Abs(num3) > Math.Abs(num))
				{
					num = num3;
					i = k;
				}
			}
			if (num == 0.0)
			{
				continue;
			}
			if (i != j)
			{
				for (int k = j - 1; k <= numColumns - 1; k++)
				{
					int num2 = i * numColumns + k;
					int num4 = j * numColumns + k;
					double num3 = elements[num2];
					elements[num2] = elements[num4];
					elements[num4] = num3;
				}
				for (int k = 0; k <= numColumns - 1; k++)
				{
					int num2 = k * numColumns + i;
					int num4 = k * numColumns + j;
					double num3 = elements[num2];
					elements[num2] = elements[num4];
					elements[num4] = num3;
				}
			}
			for (i = j + 1; i <= numColumns - 1; i++)
			{
				int num2 = i * numColumns + j - 1;
				double num3 = elements[num2] / num;
				elements[num2] = 0.0;
				for (int k = j; k <= numColumns - 1; k++)
				{
					int num4 = i * numColumns + k;
					elements[num4] -= num3 * elements[j * numColumns + k];
				}
				for (int k = 0; k <= numColumns - 1; k++)
				{
					int num4 = k * numColumns + j;
					elements[num4] += num3 * elements[k * numColumns + i];
				}
			}
		}
	}

	public bool ComputeEvHBerg(double[] dblU, double[] dblV, int nMaxIt, double eps)
	{
		int num = numColumns;
		int num2 = 0;
		int num3 = num;
		while (num3 != 0)
		{
			int num4 = num3 - 1;
			while (num4 > 0 && Math.Abs(elements[num4 * num + num4 - 1]) > eps * (Math.Abs(elements[(num4 - 1) * num + num4 - 1]) + Math.Abs(elements[num4 * num + num4])))
			{
				num4--;
			}
			int num5 = (num3 - 1) * num + num3 - 1;
			int num6 = (num3 - 1) * num + num3 - 2;
			int num7 = (num3 - 2) * num + num3 - 1;
			int num8 = (num3 - 2) * num + num3 - 2;
			if (num4 == num3 - 1)
			{
				dblU[num3 - 1] = elements[(num3 - 1) * num + num3 - 1];
				dblV[num3 - 1] = 0.0;
				num3--;
				num2 = 0;
				continue;
			}
			if (num4 == num3 - 2)
			{
				double num9 = 0.0 - (elements[num5] + elements[num8]);
				double num10 = elements[num5] * elements[num8] - elements[num6] * elements[num7];
				double num11 = num9 * num9 - 4.0 * num10;
				double num12 = Math.Sqrt(Math.Abs(num11));
				if (num11 > 0.0)
				{
					double num13 = 1.0;
					if (num9 < 0.0)
					{
						num13 = -1.0;
					}
					dblU[num3 - 1] = (0.0 - num9 - num13 * num12) / 2.0;
					dblU[num3 - 2] = num10 / dblU[num3 - 1];
					dblV[num3 - 1] = 0.0;
					dblV[num3 - 2] = 0.0;
				}
				else
				{
					dblU[num3 - 1] = (0.0 - num9) / 2.0;
					dblU[num3 - 2] = dblU[num3 - 1];
					dblV[num3 - 1] = num12 / 2.0;
					dblV[num3 - 2] = 0.0 - dblV[num3 - 1];
				}
				num3 -= 2;
				num2 = 0;
				continue;
			}
			if (num2 >= nMaxIt)
			{
				return false;
			}
			num2++;
			for (int i = num4 + 2; i <= num3 - 1; i++)
			{
				elements[i * num + i - 2] = 0.0;
			}
			for (int i = num4 + 3; i <= num3 - 1; i++)
			{
				elements[i * num + i - 3] = 0.0;
			}
			for (int j = num4; j <= num3 - 2; j++)
			{
				double num17;
				double num12;
				double num14;
				double num15;
				double num16;
				if (j != num4)
				{
					num14 = elements[j * num + j - 1];
					num15 = elements[(j + 1) * num + j - 1];
					num16 = 0.0;
					if (j != num3 - 2)
					{
						num16 = elements[(j + 2) * num + j - 1];
					}
				}
				else
				{
					num17 = elements[num5] + elements[num8];
					num12 = elements[num8] * elements[num5] - elements[num7] * elements[num6];
					num5 = num4 * num + num4;
					num6 = num4 * num + num4 + 1;
					num7 = (num4 + 1) * num + num4;
					num8 = (num4 + 1) * num + num4 + 1;
					num14 = elements[num5] * (elements[num5] - num17) + elements[num6] * elements[num7] + num12;
					num15 = elements[num7] * (elements[num5] + elements[num8] - num17);
					num16 = elements[num7] * elements[(num4 + 2) * num + num4 + 1];
				}
				if (Math.Abs(num14) + Math.Abs(num15) + Math.Abs(num16) == 0.0)
				{
					continue;
				}
				double num13 = 1.0;
				if (num14 < 0.0)
				{
					num13 = -1.0;
				}
				double num18 = num13 * Math.Sqrt(num14 * num14 + num15 * num15 + num16 * num16);
				if (j != num4)
				{
					elements[j * num + j - 1] = 0.0 - num18;
				}
				double num19 = (0.0 - num15) / num18;
				double num20 = (0.0 - num16) / num18;
				num17 = (0.0 - num14) / num18;
				num12 = 0.0 - num17 - num20 * num16 / (num14 + num18);
				double num21 = num19 * num16 / (num14 + num18);
				double num22 = 0.0 - num17 - num19 * num15 / (num14 + num18);
				int i;
				for (i = j; i <= num3 - 1; i++)
				{
					num5 = j * num + i;
					num6 = (j + 1) * num + i;
					num14 = num17 * elements[num5] + num19 * elements[num6];
					num15 = num19 * elements[num5] + num12 * elements[num6];
					num16 = num20 * elements[num5] + num21 * elements[num6];
					if (j != num3 - 2)
					{
						num7 = (j + 2) * num + i;
						num14 += num20 * elements[num7];
						num15 += num21 * elements[num7];
						num16 += num22 * elements[num7];
						elements[num7] = num16;
					}
					elements[num6] = num15;
					elements[num5] = num14;
				}
				i = j + 3;
				if (i >= num3 - 1)
				{
					i = num3 - 1;
				}
				for (int k = num4; k <= i; k++)
				{
					num5 = k * num + j;
					num6 = k * num + j + 1;
					num14 = num17 * elements[num5] + num19 * elements[num6];
					num15 = num19 * elements[num5] + num12 * elements[num6];
					num16 = num20 * elements[num5] + num21 * elements[num6];
					if (j != num3 - 2)
					{
						num7 = k * num + j + 2;
						num14 += num20 * elements[num7];
						num15 += num21 * elements[num7];
						num16 += num22 * elements[num7];
						elements[num7] = num16;
					}
					elements[num6] = num15;
					elements[num5] = num14;
				}
			}
		}
		return true;
	}

	public bool ComputeEvJacobi(double[] dblEigenValue, Matrix mtxEigenVector, int nMaxIt, double eps)
	{
		int num = 0;
		int num2 = 0;
		if (!mtxEigenVector.Init(numColumns, numColumns))
		{
			return false;
		}
		int num3 = 1;
		for (int i = 0; i <= numColumns - 1; i++)
		{
			mtxEigenVector.elements[i * numColumns + i] = 1.0;
			for (int j = 0; j <= numColumns - 1; j++)
			{
				if (i != j)
				{
					mtxEigenVector.elements[i * numColumns + j] = 0.0;
				}
			}
		}
		while (true)
		{
			double num4 = 0.0;
			for (int i = 1; i <= numColumns - 1; i++)
			{
				for (int j = 0; j <= i - 1; j++)
				{
					double num5 = Math.Abs(elements[i * numColumns + j]);
					if (i != j && num5 > num4)
					{
						num4 = num5;
						num = i;
						num2 = j;
					}
				}
			}
			if (num4 < eps)
			{
				for (int i = 0; i < numColumns; i++)
				{
					dblEigenValue[i] = GetElement(i, i);
				}
				return true;
			}
			if (num3 > nMaxIt)
			{
				break;
			}
			num3++;
			int num6 = num * numColumns + num2;
			int num7 = num * numColumns + num;
			int num8 = num2 * numColumns + num;
			int num9 = num2 * numColumns + num2;
			double num10 = 0.0 - elements[num6];
			double num11 = (elements[num9] - elements[num7]) / 2.0;
			double num12 = num10 / Math.Sqrt(num10 * num10 + num11 * num11);
			if (num11 < 0.0)
			{
				num12 = 0.0 - num12;
			}
			double num13 = 1.0 + Math.Sqrt(1.0 - num12 * num12);
			num13 = num12 / Math.Sqrt(2.0 * num13);
			double num14 = Math.Sqrt(1.0 - num13 * num13);
			num4 = elements[num7];
			elements[num7] = num4 * num14 * num14 + elements[num9] * num13 * num13 + elements[num6] * num12;
			elements[num9] = num4 * num13 * num13 + elements[num9] * num14 * num14 - elements[num6] * num12;
			elements[num6] = 0.0;
			elements[num8] = 0.0;
			for (int j = 0; j <= numColumns - 1; j++)
			{
				if (j != num && j != num2)
				{
					num6 = num * numColumns + j;
					num7 = num2 * numColumns + j;
					num4 = elements[num6];
					elements[num6] = num4 * num14 + elements[num7] * num13;
					elements[num7] = (0.0 - num4) * num13 + elements[num7] * num14;
				}
			}
			for (int i = 0; i <= numColumns - 1; i++)
			{
				if (i != num && i != num2)
				{
					num6 = i * numColumns + num;
					num7 = i * numColumns + num2;
					num4 = elements[num6];
					elements[num6] = num4 * num14 + elements[num7] * num13;
					elements[num7] = (0.0 - num4) * num13 + elements[num7] * num14;
				}
			}
			for (int i = 0; i <= numColumns - 1; i++)
			{
				num6 = i * numColumns + num;
				num7 = i * numColumns + num2;
				num4 = mtxEigenVector.elements[num6];
				mtxEigenVector.elements[num6] = num4 * num14 + mtxEigenVector.elements[num7] * num13;
				mtxEigenVector.elements[num7] = (0.0 - num4) * num13 + mtxEigenVector.elements[num7] * num14;
			}
		}
		return false;
	}

	public bool ComputeEvJacobi(double[] dblEigenValue, Matrix mtxEigenVector, double eps)
	{
		if (!mtxEigenVector.Init(numColumns, numColumns))
		{
			return false;
		}
		for (int i = 0; i <= numColumns - 1; i++)
		{
			mtxEigenVector.elements[i * numColumns + i] = 1.0;
			for (int j = 0; j <= numColumns - 1; j++)
			{
				if (i != j)
				{
					mtxEigenVector.elements[i * numColumns + j] = 0.0;
				}
			}
		}
		double num = 0.0;
		for (int i = 1; i <= numColumns - 1; i++)
		{
			for (int j = 0; j <= i - 1; j++)
			{
				double num2 = elements[i * numColumns + j];
				num += num2 * num2;
			}
		}
		num = Math.Sqrt(2.0 * num);
		num /= 1.0 * (double)numColumns;
		bool flag = false;
		while (true)
		{
			for (int i = 1; i <= numColumns - 1; i++)
			{
				for (int j = 0; j <= i - 1; j++)
				{
					double num2 = Math.Abs(elements[i * numColumns + j]);
					if (!(num2 > num))
					{
						continue;
					}
					int num3 = i;
					int num4 = j;
					int num5 = num3 * numColumns + num4;
					int num6 = num3 * numColumns + num3;
					int num7 = num4 * numColumns + num3;
					int num8 = num4 * numColumns + num4;
					double num9 = 0.0 - elements[num5];
					double num10 = (elements[num8] - elements[num6]) / 2.0;
					double num11 = num9 / Math.Sqrt(num9 * num9 + num10 * num10);
					if (num10 < 0.0)
					{
						num11 = 0.0 - num11;
					}
					double num12 = 1.0 + Math.Sqrt(1.0 - num11 * num11);
					num12 = num11 / Math.Sqrt(2.0 * num12);
					double num13 = Math.Sqrt(1.0 - num12 * num12);
					double num14 = elements[num6];
					elements[num6] = num14 * num13 * num13 + elements[num8] * num12 * num12 + elements[num5] * num11;
					elements[num8] = num14 * num12 * num12 + elements[num8] * num13 * num13 - elements[num5] * num11;
					elements[num5] = 0.0;
					elements[num7] = 0.0;
					for (j = 0; j <= numColumns - 1; j++)
					{
						if (j != num3 && j != num4)
						{
							num5 = num3 * numColumns + j;
							num6 = num4 * numColumns + j;
							num14 = elements[num5];
							elements[num5] = num14 * num13 + elements[num6] * num12;
							elements[num6] = (0.0 - num14) * num12 + elements[num6] * num13;
						}
					}
					for (i = 0; i <= numColumns - 1; i++)
					{
						if (i != num3 && i != num4)
						{
							num5 = i * numColumns + num3;
							num6 = i * numColumns + num4;
							num14 = elements[num5];
							elements[num5] = num14 * num13 + elements[num6] * num12;
							elements[num6] = (0.0 - num14) * num12 + elements[num6] * num13;
						}
					}
					for (i = 0; i <= numColumns - 1; i++)
					{
						num5 = i * numColumns + num3;
						num6 = i * numColumns + num4;
						num14 = mtxEigenVector.elements[num5];
						mtxEigenVector.elements[num5] = num14 * num13 + mtxEigenVector.elements[num6] * num12;
						mtxEigenVector.elements[num6] = (0.0 - num14) * num12 + mtxEigenVector.elements[num6] * num13;
					}
					flag = true;
					break;
				}
				if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				flag = false;
				continue;
			}
			flag = false;
			if (num < eps)
			{
				break;
			}
			num /= 1.0 * (double)numColumns;
		}
		for (int i = 0; i < numColumns; i++)
		{
			dblEigenValue[i] = GetElement(i, i);
		}
		return true;
	}

	public static Matrix LoadFromTextFile(string fileName)
	{
		StreamReader streamReader = new StreamReader(fileName);
		if (streamReader == null)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		string value;
		while ((value = streamReader.ReadLine()) != null)
		{
			arrayList.Add(value);
		}
		streamReader.Close();
		int count = arrayList.Count;
		int num = 0;
		if (arrayList.Count > 0)
		{
			string[] array = arrayList[0].ToString().Split(',');
			num = array.Length;
			Matrix matrix = new Matrix(count, num);
			for (int i = 0; i < count; i++)
			{
				string[] array2 = arrayList[i].ToString().Split(',');
				for (int j = 0; j < num; j++)
				{
					if (i == 2143)
					{
					}
					matrix[i, j] = double.Parse(array2[j]);
				}
			}
			return matrix;
		}
		return null;
	}

	public void SaveToTextFile(string fileName)
	{
		StreamWriter streamWriter = new StreamWriter(fileName);
		streamWriter.Write(ToString());
		streamWriter.Close();
	}

	public Matrix GetSubMatrix(int subRow, int subCol)
	{
		if (subRow > numRows || subCol > numColumns)
		{
			throw new MatrixException("子矩阵行列数不能比母矩阵大。");
		}
		Matrix matrix = new Matrix(subRow, subCol);
		for (int i = 0; i < subRow; i++)
		{
			for (int j = 0; j < subCol; j++)
			{
				matrix[i, j] = this[i, j];
			}
		}
		return matrix;
	}

	public Matrix GetSubMatrix(int subRowCols)
	{
		if (subRowCols > numRows || subRowCols > numColumns)
		{
			throw new MatrixException("子矩阵行列数不能比母矩阵大。");
		}
		Matrix matrix = new Matrix(subRowCols, subRowCols);
		for (int i = 0; i < subRowCols; i++)
		{
			for (int j = 0; j < subRowCols; j++)
			{
				matrix[i, j] = this[i, j];
			}
		}
		return matrix;
	}

	public Matrix DeleteColVector(int nCol)
	{
		if (nCol >= ColumnsCount || nCol < 0)
		{
			throw new MatrixException("删除列向量不正确。");
		}
		Matrix matrix = new Matrix(RowsCount, ColumnsCount - 1);
		for (int i = 0; i < RowsCount; i++)
		{
			for (int j = 0; j < ColumnsCount - 1; j++)
			{
				if (j < nCol)
				{
					matrix[i, j] = this[i, j];
				}
				else
				{
					matrix[i, j] = this[i, j + 1];
				}
			}
		}
		return matrix;
	}

	public Matrix DeleteColVector(Matrix nCols)
	{
		try
		{
			Matrix matrix = Clone() as Matrix;
			for (int num = nCols.ColumnsCount - 1; num >= 0; num--)
			{
				matrix = matrix.DeleteColVector((int)nCols[0, num]);
			}
			return matrix;
		}
		catch
		{
			throw new MatrixException("删除列向量不正确。");
		}
	}

	public Matrix DeleteRowVector(int nRow)
	{
		if (nRow >= RowsCount || nRow < 0)
		{
			throw new MatrixException("删除行向量不正确。");
		}
		Matrix matrix = new Matrix(RowsCount - 1, ColumnsCount);
		for (int i = 0; i < ColumnsCount; i++)
		{
			for (int j = 0; j < RowsCount - 1; j++)
			{
				if (j < nRow)
				{
					matrix[i, j] = this[i, j];
				}
				else
				{
					matrix[i, j] = this[i, j + 1];
				}
			}
		}
		return matrix;
	}

	public Matrix DeleteRowVector(Matrix nRows)
	{
		try
		{
			Matrix matrix = Clone() as Matrix;
			for (int num = nRows.ColumnsCount - 1; num >= 0; num--)
			{
				matrix = matrix.DeleteRowVector((int)nRows[0, num]);
			}
			return matrix;
		}
		catch
		{
			throw new MatrixException("删除行向量不正确。");
		}
	}

	public Matrix ReceiveColVector(int nCol)
	{
		if (nCol >= ColumnsCount || nCol < 0)
		{
			throw new MatrixException("获取列向量不正确。");
		}
		Matrix matrix = new Matrix(RowsCount, 1);
		for (int i = 0; i < RowsCount; i++)
		{
			matrix[i, 0] = this[i, nCol];
		}
		return matrix;
	}

	public Matrix ReceiveColVector(Matrix nCols)
	{
		Matrix matrix = new Matrix(RowsCount, nCols.ColumnsCount);
		for (int i = 0; i < nCols.ColumnsCount; i++)
		{
			Matrix matrix2 = ReceiveColVector((int)nCols[0, i]);
			for (int j = 0; j < matrix.RowsCount; j++)
			{
				matrix[j, i] = matrix2[j, 0];
			}
		}
		return matrix;
	}

	public Matrix ReceiveRowVector(int nRow)
	{
		if (nRow >= RowsCount || nRow < 0)
		{
			throw new MatrixException("获取行向量不正确。");
		}
		Matrix matrix = new Matrix(1, ColumnsCount);
		for (int i = 0; i < ColumnsCount; i++)
		{
			matrix[0, i] = this[nRow, i];
		}
		return matrix;
	}

	public Matrix ReceiveRowVector(Matrix nRows)
	{
		Matrix matrix = new Matrix(nRows.ColumnsCount, ColumnsCount);
		for (int i = 0; i < nRows.ColumnsCount; i++)
		{
			Matrix matrix2 = ReceiveRowVector((int)nRows[0, i]);
			for (int j = 0; j < matrix.ColumnsCount; j++)
			{
				matrix[i, j] = matrix2[0, j];
			}
		}
		return matrix;
	}

	public double MaxValue()
	{
		double num = double.MinValue;
		for (int i = 0; i < RowsCount; i++)
		{
			for (int j = 0; j < ColumnsCount; j++)
			{
				if (num < this[i, j])
				{
					num = this[i, j];
				}
			}
		}
		return num;
	}

	public int MaxValuePosition()
	{
		double num = this[0, 0];
		int result = 0;
		for (int i = 0; i < RowsCount; i++)
		{
			for (int j = 0; j < ColumnsCount; j++)
			{
				if (num < this[i, j])
				{
					num = this[i, j];
					result = i * ColumnsCount + j;
				}
			}
		}
		return result;
	}

	public int MinValuePosition()
	{
		double num = this[0, 0];
		int result = 0;
		for (int i = 0; i < RowsCount; i++)
		{
			for (int j = 0; j < ColumnsCount; j++)
			{
				if (num > this[i, j])
				{
					num = this[i, j];
					result = i * ColumnsCount + j;
				}
			}
		}
		return result;
	}

	public double MinValue()
	{
		double num = double.MaxValue;
		for (int i = 0; i < RowsCount; i++)
		{
			for (int j = 0; j < ColumnsCount; j++)
			{
				if (num > this[i, j])
				{
					num = this[i, j];
				}
			}
		}
		return num;
	}

	public void SetAllElementsValue(double value)
	{
		for (int i = 0; i < RowsCount; i++)
		{
			for (int j = 0; j < ColumnsCount; j++)
			{
				this[i, j] = value;
			}
		}
	}

	public static Matrix GetEye(int rows)
	{
		Matrix matrix = new Matrix(rows, rows);
		for (int i = 0; i < rows; i++)
		{
			for (int j = 0; j < rows; j++)
			{
				if (i == j)
				{
					matrix[i, j] = 1.0;
				}
				else
				{
					matrix[i, j] = 0.0;
				}
			}
		}
		return matrix;
	}

	public double GetSquareSum()
	{
		if (elements == null)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = 0; i < ColumnsCount * RowsCount; i++)
		{
			num += elements[i] * elements[i];
		}
		return num;
	}

	public Matrix GetColumnsSum()
	{
		Matrix matrix = new Matrix(1, ColumnsCount);
		for (int i = 0; i < ColumnsCount; i++)
		{
			for (int j = 0; j < RowsCount; j++)
			{
				matrix[0, i] += this[j, i];
			}
		}
		return matrix;
	}

	public Matrix GetColumnsPowSum()
	{
		Matrix matrix = new Matrix(1, ColumnsCount);
		for (int i = 0; i < ColumnsCount; i++)
		{
			for (int j = 0; j < RowsCount; j++)
			{
				matrix[0, i] += this[j, i] * this[j, i];
			}
		}
		return matrix;
	}

	public object Clone()
	{
		return new Matrix(this);
	}
}
