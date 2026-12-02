using System;

namespace SunEyeVision.PlatformSDKCS;

public class ImageBaseData_V2 : ImageBaseData_Base
{
	/// <summary>
	/// 隐式转换引用外部的图像对象 避免GC导致ImageData失效后崩溃 只写属性
	/// </summary>
	private ImageBaseData imageDataRef;

	/// <summary>
	/// 图像像素格式
	/// </summary>
	public SevPixelFormat Pixelformat { get; set; }

	/// <summary>
	/// 图像数据
	/// </summary>
	/// <remarks>指针使用完成前，需要利用GC.KeepAlive()保证ImageBaseData_V2不被回收，避免指向的内存释放</remarks>
	public IntPtr ImageData { get; set; }

	internal ImageBaseData ImageDataRef
	{
		set
		{
			imageDataRef = value;
		}
	}

	public ImageBaseData_V2()
	{
		ImageData = IntPtr.Zero;
		Pixelformat = SevPixelFormat.Sev_PIXEL_MONO_08;
	}

	public ImageBaseData_V2(IntPtr imageData, uint dataLen, int width, int height, SevPixelFormat pixelformat)
	{
		ImageData = imageData;
		DataLen = dataLen;
		Width = width;
		Height = height;
		Pixelformat = pixelformat;
	}

	/// <summary>
	/// ImageBaseData转ImageBaseData_V2
	/// </summary>
	/// <param name="imageBaseData"></param>
	public static implicit operator ImageBaseData_V2(ImageBaseData imageBaseData)
	{
		if (imageBaseData == null)
		{
			return null;
		}
		ImageBaseData_V2 imageBaseData_V = new ImageBaseData_V2(imageBaseData.ImageDataPtr, imageBaseData.DataLen, imageBaseData.Width, imageBaseData.Height, (SevPixelFormat)imageBaseData.Pixelformat);
		imageBaseData_V.ImageDataRef = imageBaseData;
		return imageBaseData_V;
	}

	/// <summary>
	/// 该数据类型不支持该互换接口
	/// </summary>
	public new byte[] GetDataForMVDConvert()
	{
		return null;
	}

	/// <summary>
	/// 该数据类型不支持该互换接口
	/// </summary>
	public new void SetDataForMVDConvert(byte[] inputImageCommon)
	{
	}
}
