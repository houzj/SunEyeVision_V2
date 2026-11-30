using System;

namespace SunEyeVision.SourceCommon.UtilSpace.UserTypes.BracketUserTypes;

public class BracketUIntUserType : UIntUserType
{
	public override int GetTyepLength()
	{
		return 2;
	}

	public override byte[] GetBytes(object val)
	{
		int num = (int)val;
		if (num < 0 || num > 9999)
		{
			throw new OverflowException("整型数据范围应在0~9999之间！");
		}
		return new byte[2]
		{
			(byte)(num / 100),
			(byte)(num % 100)
		};
	}

	public override object ToValue(byte[] value, int startIndex)
	{
		return value[startIndex] * 100 + value[startIndex + 1];
	}
}
