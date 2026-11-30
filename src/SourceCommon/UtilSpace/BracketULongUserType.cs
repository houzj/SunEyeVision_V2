using System;

namespace SunEyeVision.SourceCommon.UtilSpace.UserTypes.BracketUserTypes;

public class BracketULongUserType : ULongUserType
{
	public override int GetTyepLength()
	{
		return 4;
	}

	public override byte[] GetBytes(object val)
	{
		long num = (long)val;
		if (num < 0 || num > 99999999)
		{
			throw new OverflowException("长整型数据范围应在0~99999999之间！");
		}
		return new byte[4]
		{
			(byte)(num / 1000000),
			(byte)(num % 1000000 / 10000),
			(byte)(num % 10000 / 100),
			(byte)(num % 100)
		};
	}

	public override object ToValue(byte[] value, int startIndex)
	{
		return value[startIndex] * 1000000 + value[startIndex + 1] * 10000 + value[startIndex + 2] * 100 + value[startIndex + 3];
	}
}
