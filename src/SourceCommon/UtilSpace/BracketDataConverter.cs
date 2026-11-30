using System;
using System.Text;

namespace SunEyeVision.SourceCommon.UtilSpace.Converter;

public class BracketDataConverter : IDataConvertable
{
	private static object syncObj = new object();

	private static BracketDataConverter instance = null;

	private const double MILLION_E_6 = 1E-06;

	private const double MILLION_E_12 = 1E-12;

	private const double MILLION_E_18 = 1E-18;

	private const double MILLION_E_24 = 1E-24;

	private const double MILLION_E_30 = 1E-30;

	private const double MILLION_E_31 = 1E-31;

	private const double MILLION_E_32 = 1E-32;

	private const double MILLION_E6 = 1000000.0;

	private const double MILLION_E12 = 1000000000000.0;

	private const double MILLION_E18 = 1E+18;

	private const double MILLION_E24 = 1E+24;

	private const double MILLION_E30 = 1E+30;

	private const double MILLION_E31 = 1E+31;

	private const double MILLION_E32 = 1E+32;

	private const double MILLION_E36 = 1E+36;

	public static IDataConvertable GetInstance()
	{
		lock (syncObj)
		{
			if (instance == null)
			{
				instance = new BracketDataConverter();
			}
		}
		return instance;
	}

	public int GetTypeLength(string typeName)
	{
		return typeName switch
		{
			"bit" => -1, 
			"string" => 1, 
			"byte" => 1, 
			"uint" => 2, 
			"ulong" => 4, 
			"int" => 2, 
			"long" => 4, 
			"float" => 4, 
			_ => throw new NotSupportedException(typeName + " not suported in bracket data converter。"), 
		};
	}

	public byte[] GetBytes(string value)
	{
		return Encoding.ASCII.GetBytes(value);
	}

	public byte[] GetBytes(float value)
	{
		byte[] array = new byte[4];
		float num = value;
		byte b = 0;
		sbyte b2 = 0;
		if ((double)value > -1E-31 && (double)value < 1E-31)
		{
			array[0] = 0;
			array[1] = 0;
			array[2] = 0;
			array[3] = 0;
			return array;
		}
		if ((double)value <= -9.999995E+31 || (double)value >= 9.999995E+31)
		{
			array[0] = byte.MaxValue;
			array[1] = byte.MaxValue;
			array[2] = byte.MaxValue;
			array[3] = byte.MaxValue;
			return array;
		}
		if ((double)value < 0.0)
		{
			num = 0f - value;
			b = 128;
		}
		float num2 = num;
		ulong num3;
		if (num2 < 1f)
		{
			if ((double)num2 >= 1E-06)
			{
				if ((double)num2 >= 0.001)
				{
					if ((double)num2 >= 0.1)
					{
						b2 = -1;
						num3 = (ulong)((double)num2 * 1000000.0 + 0.5);
					}
					else if ((double)num2 >= 0.01)
					{
						b2 = -2;
						num3 = (ulong)((double)num2 * 10000000.0 + 0.5);
					}
					else
					{
						b2 = -3;
						num3 = (ulong)((double)num2 * 100000000.0 + 0.5);
					}
				}
				else if ((double)num2 >= 0.0001)
				{
					b2 = -4;
					num3 = (ulong)((double)num2 * 1000000000.0 + 0.5);
				}
				else if ((double)num2 >= 1E-05)
				{
					b2 = -5;
					num3 = (ulong)((double)num2 * 10000000000.0 + 0.5);
				}
				else
				{
					b2 = -6;
					num3 = (ulong)((double)num2 * 100000000000.0 + 0.5);
				}
			}
			else if ((double)num2 >= 1E-12)
			{
				if ((double)num2 >= 1E-09)
				{
					if ((double)num2 >= 1E-07)
					{
						b2 = -7;
						num3 = (ulong)((double)num2 * 1000000000000.0 + 0.5);
					}
					else if ((double)num2 >= 1E-08)
					{
						b2 = -8;
						num3 = (ulong)((double)num2 * 10000000000000.0 + 0.5);
					}
					else
					{
						b2 = -9;
						num3 = (ulong)((double)num2 * 100000000000000.0 + 0.5);
					}
				}
				else if ((double)num2 >= 1E-10)
				{
					b2 = -10;
					num3 = (ulong)((double)num2 * 1000000000000000.0 + 0.5);
				}
				else if ((double)num2 >= 1E-11)
				{
					b2 = -11;
					num3 = (ulong)((double)num2 * 10000000000000000.0 + 0.5);
				}
				else
				{
					b2 = -12;
					num3 = (ulong)((double)num2 * 1E+17 + 0.5);
				}
			}
			else if ((double)num2 >= 1E-18)
			{
				if ((double)num2 >= 1E-15)
				{
					if ((double)num2 >= 1E-13)
					{
						b2 = -13;
						num3 = (ulong)((double)num2 * 1E+18 + 0.5);
					}
					else if ((double)num2 >= 1E-14)
					{
						b2 = -14;
						num3 = (ulong)((double)num2 * 1E+19 + 0.5);
					}
					else
					{
						b2 = -15;
						num3 = (ulong)((double)num2 * 1E+20 + 0.5);
					}
				}
				else if ((double)num2 >= 1E-16)
				{
					b2 = -16;
					num3 = (ulong)((double)num2 * 1E+21 + 0.5);
				}
				else if ((double)num2 >= 1E-17)
				{
					b2 = -17;
					num3 = (ulong)((double)num2 * 1E+22 + 0.5);
				}
				else
				{
					b2 = -18;
					num3 = (ulong)((double)num2 * 1E+23 + 0.5);
				}
			}
			else if ((double)num2 >= 1E-24)
			{
				if ((double)num2 >= 1E-21)
				{
					if ((double)num2 >= 1E-19)
					{
						b2 = -19;
						num3 = (ulong)((double)num2 * 1E+24 + 0.5);
					}
					else if ((double)num2 >= 1E-20)
					{
						b2 = -20;
						num3 = (ulong)((double)num2 * 1E+25 + 0.5);
					}
					else
					{
						b2 = -21;
						num3 = (ulong)((double)num2 * 1E+26 + 0.5);
					}
				}
				else if ((double)num2 >= 1E-22)
				{
					b2 = -22;
					num3 = (ulong)((double)num2 * 1E+27 + 0.5);
				}
				else if ((double)num2 >= 1E-23)
				{
					b2 = -23;
					num3 = (ulong)((double)num2 * 1E+28 + 0.5);
				}
				else
				{
					b2 = -24;
					num3 = (ulong)((double)num2 * 1E+29 + 0.5);
				}
			}
			else if ((double)num2 >= 1E-30)
			{
				if ((double)num2 >= 1E-27)
				{
					if ((double)num2 >= 1E-25)
					{
						b2 = -25;
						num3 = (ulong)((double)num2 * 1E+30 + 0.5);
					}
					else if ((double)num2 >= 1E-26)
					{
						b2 = -26;
						num3 = (ulong)((double)num2 * 1E+31 + 0.5);
					}
					else
					{
						b2 = -27;
						num3 = (ulong)((double)num2 * 1E+32 + 0.5);
					}
				}
				else if ((double)num2 >= 1E-28)
				{
					b2 = -28;
					num3 = (ulong)((double)num2 * 1E+33 + 0.5);
				}
				else if ((double)num2 >= 1E-29)
				{
					b2 = -29;
					num3 = (ulong)((double)num2 * 1E+34 + 0.5);
				}
				else
				{
					b2 = -30;
					num3 = (ulong)((double)num2 * 1E+35 + 0.5);
				}
			}
			else
			{
				b2 = -31;
				num3 = (ulong)((double)num2 * 1E+36 + 0.5);
			}
		}
		else if ((double)num2 < 1000000.0)
		{
			if ((double)num2 < 1000.0)
			{
				if ((double)num2 < 10.0)
				{
					b2 = 0;
					num3 = (ulong)((double)num2 * 100000.0 + 0.5);
				}
				else if ((double)num2 < 100.0)
				{
					b2 = 1;
					num3 = (ulong)((double)num2 * 10000.0 + 0.5);
				}
				else
				{
					b2 = 2;
					num3 = (ulong)((double)num2 * 1000.0 + 0.5);
				}
			}
			else if ((double)num2 < 10000.0)
			{
				b2 = 3;
				num3 = (ulong)((double)num2 * 100.0 + 0.5);
			}
			else if ((double)num2 < 100000.0)
			{
				b2 = 4;
				num3 = (ulong)((double)num2 * 10.0 + 0.5);
			}
			else
			{
				b2 = 5;
				num3 = (ulong)((double)num2 + 0.5);
			}
		}
		else if ((double)num2 < 1000000000000.0)
		{
			if ((double)num2 < 1000000000.0)
			{
				if ((double)num2 < 10000000.0)
				{
					b2 = 6;
					num3 = (ulong)((double)num2 * 0.1 + 0.5);
				}
				else if ((double)num2 < 100000000.0)
				{
					b2 = 7;
					num3 = (ulong)((double)num2 * 0.01 + 0.5);
				}
				else
				{
					b2 = 8;
					num3 = (ulong)((double)num2 * 0.001 + 0.5);
				}
			}
			else if ((double)num2 < 10000000000.0)
			{
				b2 = 9;
				num3 = (ulong)((double)num2 * 0.0001 + 0.5);
			}
			else if ((double)num2 < 100000000000.0)
			{
				b2 = 10;
				num3 = (ulong)((double)num2 * 1E-05 + 0.5);
			}
			else
			{
				b2 = 11;
				num3 = (ulong)((double)num2 * 1E-06 + 0.5);
			}
		}
		else if ((double)num2 < 1E+18)
		{
			if ((double)num2 < 1000000000000000.0)
			{
				if ((double)num2 < 10000000000000.0)
				{
					b2 = 12;
					num3 = (ulong)((double)num2 * 1E-07 + 0.5);
				}
				else if ((double)num2 < 100000000000000.0)
				{
					b2 = 13;
					num3 = (ulong)((double)num2 * 1E-08 + 0.5);
				}
				else
				{
					b2 = 14;
					num3 = (ulong)((double)num2 * 1E-09 + 0.5);
				}
			}
			else if ((double)num2 < 10000000000000000.0)
			{
				b2 = 15;
				num3 = (ulong)((double)num2 * 1E-10 + 0.5);
			}
			else if ((double)num2 < 1E+17)
			{
				b2 = 16;
				num3 = (ulong)((double)num2 * 1E-11 + 0.5);
			}
			else
			{
				b2 = 17;
				num3 = (ulong)((double)num2 * 1E-12 + 0.5);
			}
		}
		else if ((double)num2 < 1E+24)
		{
			if ((double)num2 < 1E+21)
			{
				if ((double)num2 < 1E+19)
				{
					b2 = 18;
					num3 = (ulong)((double)num2 * 1E-13 + 0.5);
				}
				else if ((double)num2 < 1E+20)
				{
					b2 = 19;
					num3 = (ulong)((double)num2 * 1E-14 + 0.5);
				}
				else
				{
					b2 = 20;
					num3 = (ulong)((double)num2 * 1E-15 + 0.5);
				}
			}
			else if ((double)num2 < 1E+22)
			{
				b2 = 21;
				num3 = (ulong)((double)num2 * 1E-16 + 0.5);
			}
			else if ((double)num2 < 1E+23)
			{
				b2 = 22;
				num3 = (ulong)((double)num2 * 1E-17 + 0.5);
			}
			else
			{
				b2 = 23;
				num3 = (ulong)((double)num2 * 1E-18 + 0.5);
			}
		}
		else if ((double)num2 < 1E+30)
		{
			if ((double)num2 < 1E+27)
			{
				if ((double)num2 < 1E+25)
				{
					b2 = 24;
					num3 = (ulong)((double)num2 * 1E-19 + 0.5);
				}
				else if ((double)num2 < 1E+26)
				{
					b2 = 25;
					num3 = (ulong)((double)num2 * 1E-20 + 0.5);
				}
				else
				{
					b2 = 26;
					num3 = (ulong)((double)num2 * 1E-21 + 0.5);
				}
			}
			else if ((double)num2 < 1E+28)
			{
				b2 = 27;
				num3 = (ulong)((double)num2 * 1E-22 + 0.5);
			}
			else if ((double)num2 < 1E+29)
			{
				b2 = 28;
				num3 = (ulong)((double)num2 * 1E-23 + 0.5);
			}
			else
			{
				b2 = 29;
				num3 = (ulong)((double)num2 * 1E-24 + 0.5);
			}
		}
		else if ((double)num2 < 1E+31)
		{
			b2 = 30;
			num3 = (ulong)((double)num2 * 1E-25 + 0.5);
		}
		else
		{
			b2 = 31;
			num3 = (ulong)((double)num2 * 1E-26 + 0.5);
		}
		if (num3 > 999999)
		{
			num3 /= 10;
			b2++;
		}
		b2++;
		array[2] = (byte)(num3 % 100);
		num3 /= 100;
		array[1] = (byte)(num3 % 100);
		num3 /= 100;
		array[0] = (byte)(num3 % 100);
		if (b2 >= 0)
		{
			array[3] = (byte)(b | (byte)b2);
		}
		else
		{
			b2 = (sbyte)(-b2);
			array[3] = (byte)(b | (byte)b2 | 0x40);
		}
		array[3] = (byte)(array[3] & 0xDF);
		return array;
	}

	public byte[] GetBytes(uint value)
	{
		if (value < 0 || value > 9999)
		{
			throw new OverflowException("整型数据范围应在0~9999之间！");
		}
		return new byte[2]
		{
			(byte)(value / 100),
			(byte)(value % 100)
		};
	}

	public byte[] GetBytes(ulong value)
	{
		if (value < 0 || value > 99999999)
		{
			throw new OverflowException("长整型数据范围应在0~99999999之间！");
		}
		return new byte[4]
		{
			(byte)(value / 1000000),
			(byte)(value % 1000000 / 10000),
			(byte)(value % 10000 / 100),
			(byte)(value % 100)
		};
	}

	public byte[] GetBytes(int value)
	{
		return GetBytes((uint)value);
	}

	public byte[] GetBytes(long value)
	{
		return GetBytes((ulong)value);
	}

	public string ToString(byte[] value, int startIndex, int length)
	{
		for (int num = startIndex + length - 1; num >= startIndex; num--)
		{
			if (value[num] != 0)
			{
				length = num + 1 - startIndex;
				break;
			}
		}
		return Encoding.UTF8.GetString(value, startIndex, length);
	}

	public float ToSingle(byte[] value, int startIndex)
	{
		byte b = 0;
		sbyte b2 = 1;
		float num;
		if (value[startIndex] != byte.MaxValue)
		{
			if ((value[startIndex + 3] & 0x80) == 128)
			{
				b = 10;
			}
			if ((value[startIndex + 3] & 0x40) == 64)
			{
				b2 = -1;
			}
			num = 0f;
			for (byte b3 = 0; b3 < 3; b3++)
			{
				uint num2 = value[startIndex + b3];
				num = num * 100f + (float)num2;
			}
			num /= 1000000f;
			byte b4 = (byte)(value[startIndex + 3] & 0x3F);
			if (b2 > 0)
			{
				for (byte b3 = 0; b3 < b4; b3++)
				{
					num *= 10f;
				}
			}
			if (b2 < 0)
			{
				for (byte b3 = 0; b3 < b4; b3++)
				{
					num /= 10f;
				}
			}
			if (b == 10)
			{
				num = 0f - num;
			}
		}
		else
		{
			num = -1000f;
		}
		return num;
	}

	public uint ToUInt32(byte[] value, int startIndex)
	{
		return (uint)(value[startIndex] * 100 + value[startIndex + 1]);
	}

	public ulong ToUInt64(byte[] value, int startIndex)
	{
		return (ulong)(value[startIndex] * 1000000 + value[startIndex + 1] * 10000 + value[startIndex + 2] * 100 + value[startIndex + 3]);
	}

	public int ToInt32(byte[] value, int startIndex)
	{
		return (int)ToUInt32(value, startIndex);
	}

	public long ToInt64(byte[] value, int startIndex)
	{
		return (long)ToUInt64(value, startIndex);
	}
}
