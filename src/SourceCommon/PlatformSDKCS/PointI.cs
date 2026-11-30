namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 整型点
/// </summary>
public class PointI
{
	/// <param name="X">X</param>
	public int X { get; set; }

	/// <param name="Y">Y</param>
	public int Y { get; set; }

	public PointI()
	{
		X = 0;
		Y = 0;
	}

	public PointI(int x, int y)
	{
		X = x;
		Y = y;
	}

	/// <summary>
	/// 该数据类型不支持该互换接口
	/// </summary>
	public byte[] GetDataForMVDConvert()
	{
		return null;
	}

	/// <summary>
	/// 该数据类型不支持该互换接口
	/// </summary>
	public void SetDataForMVDConvert(byte[] inputPointICommon)
	{
	}
}
