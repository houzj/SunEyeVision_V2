using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 图像基本数据
/// </summary>
public class ImageBaseData : ImageBaseData_Base, IImageData
{
	internal enum SetImageFlag
	{
		UnSet,
		SetByte,
		SetIntPtr,
		SetSharedMem
	}

	/// <summary>
	/// 图像数据 byte[]
	/// </summary>
	private byte[] imageData = null;

	/// <summary>
	/// 内部变量，用于同步byte和intptr，UnSet：未设置，SetByte：byte设置，SetIntPtr：intptr设置
	/// </summary>
	private SetImageFlag setImageDataFlag = SetImageFlag.UnSet;

	/// <summary>
	/// 图像数据 intptr
	/// </summary>
	private IntPtr imageDataPtr = IntPtr.Zero;

	/// <summary>
	/// GCHandle 用于获取托管数据 byte[]的数据地址
	/// </summary>
	private GCHandle imageGcHandle;

	/// <summary>
	/// 共享内存管理 用于二次开发浅拷贝模式 获取指针给ImageDataPtr
	/// </summary>
	private SharedMemoryItemSev sharedMemObj = null;

	int IImageData.Width => Width;

	int IImageData.Height => Height;

	byte[] IImageData.Buffer
	{
		get
		{
			return ImageData;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	string IImageData.MemoryAddress => null;

	string IImageData.PixelFormat
	{
		get
		{
			if (Pixelformat == 1 || Pixelformat == 17301505)
			{
				return "Gray8";
			}
			if (Pixelformat == 2 || Pixelformat == 201 || Pixelformat == 35127316)
			{
				return "Rgb24";
			}
			if (Pixelformat == 3 || Pixelformat == 200 || Pixelformat == 35127329)
			{
				return "Rgb24_P3";
			}
			return "";
		}
	}

	/// <summary>
	/// 图像像素格式
	/// 使用SevPixelFormat枚举,灰度图:SevPixelFormat.Sev_PIXEL_MONO_08,彩色图:SevPixelFormat.Sev_PIXEL_RGB24_C3
	/// </summary>
	public int Pixelformat { get; set; }

	/// <summary>
	/// 图像数据:byte[]数组
	/// </summary>
	public byte[] ImageData
	{
		get
		{
			if (setImageDataFlag == SetImageFlag.SetSharedMem)
			{
				SetDataPtrBySharedMem();
			}
			if (setImageDataFlag == SetImageFlag.SetIntPtr)
			{
				if (imageDataPtr != IntPtr.Zero)
				{
					imageData = new byte[DataLen];
					Marshal.Copy(imageDataPtr, imageData, 0, (int)DataLen);
					setImageDataFlag = SetImageFlag.UnSet;
					return imageData;
				}
				return null;
			}
			return imageData;
		}
		set
		{
			if (imageGcHandle.IsAllocated)
			{
				imageGcHandle.Free();
			}
			imageData = value;
			setImageDataFlag = SetImageFlag.SetByte;
		}
	}

	/// <summary>
	/// 图像数据:IntPtr
	/// </summary>
	/// <remarks>指针使用完成前，需要利用GC.KeepAlive()保证ImageBaseData不被回收，避免指向的内存释放</remarks>
	public IntPtr ImageDataPtr
	{
		get
		{
			if (setImageDataFlag == SetImageFlag.SetSharedMem)
			{
				SetDataPtrBySharedMem();
			}
			if (setImageDataFlag == SetImageFlag.SetByte)
			{
				if (imageData != null && imageData.Length != 0)
				{
					if (imageGcHandle.IsAllocated)
					{
						imageGcHandle.Free();
					}
					imageGcHandle = GCHandle.Alloc(imageData, GCHandleType.Pinned);
					imageDataPtr = imageGcHandle.AddrOfPinnedObject();
				}
				else
				{
					imageDataPtr = IntPtr.Zero;
				}
				setImageDataFlag = SetImageFlag.UnSet;
				return imageDataPtr;
			}
			return imageDataPtr;
		}
		set
		{
			if (imageGcHandle.IsAllocated)
			{
				imageGcHandle.Free();
			}
			imageDataPtr = value;
			setImageDataFlag = SetImageFlag.SetIntPtr;
		}
	}

	internal SharedMemoryItemSev SharedMemObj
	{
		get
		{
			return sharedMemObj;
		}
		set
		{
			sharedMemObj = value;
			setImageDataFlag = SetImageFlag.SetSharedMem;
		}
	}

	public ImageBaseData()
	{
		ImageData = null;
		Pixelformat = 17301505;
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="imageData">图像数据</param>
	/// <param name="dataLen">图像数据长度</param>
	/// <param name="width">宽度</param>
	/// <param name="height">高度</param>
	/// <param name="pixelformat">图像格式:使用SevPixelFormat枚举</param>
	public ImageBaseData(byte[] imageData, uint dataLen, int width, int height, int pixelformat)
	{
		ImageData = imageData;
		DataLen = dataLen;
		Width = width;
		Height = height;
		Pixelformat = pixelformat;
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="imageData">图像数据</param>
	/// <param name="dataLen">图像数据长度</param>
	/// <param name="width">宽度</param>
	/// <param name="height">高度</param>
	/// <param name="pixelformat">图像格式</param>
	public ImageBaseData(byte[] imageData, uint dataLen, int width, int height, SevPixelFormat pixelformat)
	{
		ImageData = imageData;
		DataLen = dataLen;
		Width = width;
		Height = height;
		Pixelformat = (int)pixelformat;
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="imageData">图像数据</param>
	/// <param name="dataLen">图像数据长度</param>
	/// <param name="width">宽度</param>
	/// <param name="height">高度</param>
	/// <param name="pixelformat">图像格式</param>
	public ImageBaseData(IntPtr imageData, uint dataLen, int width, int height, SevPixelFormat pixelformat)
	{
		ImageDataPtr = imageData;
		DataLen = dataLen;
		Width = width;
		Height = height;
		Pixelformat = (int)pixelformat;
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="bitmap">Bitmap图像，目前只支持Format8bppIndexed和Format24bppRgb两种格式</param>
	public ImageBaseData(Bitmap bitmap)
	{
		byte[] bytes = null;
		DataLen = BitmapToByte(bitmap, ref bytes);
		ImageData = bytes;
		Width = bitmap.Width;
		Height = bitmap.Height;
		if (bitmap.PixelFormat == PixelFormat.Format8bppIndexed)
		{
			Pixelformat = 17301505;
		}
		else if (bitmap.PixelFormat == PixelFormat.Format24bppRgb)
		{
			Pixelformat = 35127316;
		}
		else
		{
			Pixelformat = (int)bitmap.PixelFormat;
		}
	}

	/// <summary>
	/// 浅拷贝模式时 通过共享内存设置数据指针
	/// </summary>
	private void SetDataPtrBySharedMem()
	{
		if (imageGcHandle.IsAllocated)
		{
			imageGcHandle.Free();
		}
		if (sharedMemObj != null)
		{
			imageDataPtr = sharedMemObj.GetDataPtr();
			DataLen = (uint)sharedMemObj.DataLen;
		}
		else
		{
			imageDataPtr = IntPtr.Zero;
			DataLen = 0u;
		}
		setImageDataFlag = SetImageFlag.SetIntPtr;
	}

	/// <summary>
	/// 图像数据转Bitmap，目前只支持Format8bppIndexed和Format24bppRgb两种格式
	/// </summary>
	/// <returns>Bitmap图像</returns>
	public Bitmap ToBitmap()
	{
		PixelFormat bmpPixelFormat = PixelFormat.Undefined;
		if (Pixelformat == 17301505)
		{
			bmpPixelFormat = PixelFormat.Format8bppIndexed;
		}
		else if (Pixelformat == 35127316 || Pixelformat == 35127329)
		{
			bmpPixelFormat = PixelFormat.Format24bppRgb;
		}
		return ByteToBitmap(ImageDataPtr, Width, Height, bmpPixelFormat, Pixelformat);
	}

	/// <summary>
	/// 图像数组转Bitmap
	/// </summary>
	/// <param name="data">图像数据</param>
	/// <param name="width">图片的宽度</param>
	/// <param name="height">图片的高度</param>
	/// <param name="bmpPixelFormat">BMP图片的格式</param>
	/// <param name="sevPixelFormat">Sev 图片的格式</param>
	/// <returns>Bitmap图片</returns>
	private static Bitmap ByteToBitmap(IntPtr data, int width, int height, PixelFormat bmpPixelFormat, int sevPixelFormat)
	{
		if (PixelFormat.Format8bppIndexed == bmpPixelFormat)
		{
			return ByteToGrayBitmap(data, width, height);
		}
		if (PixelFormat.Format24bppRgb == bmpPixelFormat)
		{
			return ByteToRgbBitmap(data, width, height, sevPixelFormat);
		}
		throw new SevCoreException(-536870905);
	}

	/// <summary>
	/// 图像数组转Format8bppIndexed格式Bitmap
	/// </summary>
	/// <param name="data">图像数据</param>
	/// <param name="width">图片的宽度</param>
	/// <param name="height">图片的高度</param>
	/// <returns>Bitmap图片</returns>
	private static Bitmap ByteToGrayBitmap(IntPtr data, int width, int height)
	{
		Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format8bppIndexed);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);
		int stride = bitmapData.Stride;
		IntPtr intPtr = bitmapData.Scan0;
		if (width == stride)
		{
			MemoryHelper.MemCopy(intPtr, data, width * height);
		}
		else
		{
			IntPtr intPtr2 = data;
			for (int i = 0; i < height; i++)
			{
				MemoryHelper.MemCopy(intPtr, intPtr2, width);
				intPtr2 = IntPtr.Add(intPtr2, width);
				intPtr = IntPtr.Add(intPtr, stride);
			}
		}
		bitmap.UnlockBits(bitmapData);
		ColorPalette palette = bitmap.Palette;
		for (int j = 0; j < 256; j++)
		{
			palette.Entries[j] = Color.FromArgb(j, j, j);
		}
		bitmap.Palette = palette;
		return bitmap;
	}

	/// <summary>
	/// 图像数组转Format24bppRgb格式Bitmap
	/// </summary>
	/// <param name="data">图像数据</param>
	/// <param name="width">图片的宽度</param>
	/// <param name="height">图片的高度</param>
	/// <returns>Bitmap图片</returns>
	private unsafe static Bitmap ByteToRgbBitmap(IntPtr data, int width, int height, int sevPixelFormat)
	{
		Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
		int num = bitmapData.Stride - width * 3;
		byte* ptr = (byte*)data.ToPointer();
		byte* ptr2 = (byte*)bitmapData.Scan0.ToPointer();
		if (35127316 == sevPixelFormat)
		{
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					*ptr2 = ptr[2];
					ptr2[1] = ptr[1];
					ptr2[2] = *ptr;
					ptr2 += 3;
					ptr += 3;
				}
				ptr2 += num;
			}
		}
		else
		{
			uint num2 = (uint)(width * height);
			byte* ptr3 = ptr;
			byte* ptr4 = ptr + num2;
			byte* ptr5 = ptr + num2 * 2;
			for (int k = 0; k < height; k++)
			{
				for (int l = 0; l < width; l++)
				{
					*ptr2 = *ptr5;
					ptr2[1] = *ptr4;
					ptr2[2] = *ptr3;
					ptr2 += 3;
					ptr3++;
					ptr4++;
					ptr5++;
				}
				ptr2 += num;
			}
		}
		bitmap.UnlockBits(bitmapData);
		return bitmap;
	}

	/// <summary>
	/// Bitmap对象转byte数组
	/// </summary>
	/// <param name="bitmap">Bitmap对象</param>
	/// <param name="bytes">byte数组</param>
	/// <returns>图像数据长度，与图像格式有关</returns>
	private unsafe static uint BitmapToByte(Bitmap bitmap, ref byte[] bytes)
	{
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, bitmap.PixelFormat);
		uint num = 0u;
		if (bitmap.PixelFormat == PixelFormat.Format8bppIndexed)
		{
			num = (uint)(bitmapData.Width * bitmapData.Height);
			bytes = new byte[num];
			int stride = bitmapData.Stride;
			int width = bitmapData.Width;
			int height = bitmapData.Height;
			int num2 = stride - width;
			IntPtr scan = bitmapData.Scan0;
			int num3 = 256;
			byte[] array = new byte[num3];
			Color[] entries = bitmap.Palette.Entries;
			bool flag = false;
			if (num3 == entries.Length)
			{
				for (int i = 0; i < entries.Length; i++)
				{
					array[i] = (byte)(entries[i].R * 38 + entries[i].G * 75 + entries[i].B * 15 >> 7);
					if (i != array[i])
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				byte* ptr = (byte*)scan.ToPointer();
				fixed (byte* ptr2 = bytes)
				{
					byte* ptr3 = ptr2;
					for (int j = 0; j < height; j++)
					{
						for (int k = 0; k < width; k++)
						{
							*ptr3 = array[*ptr];
							ptr3++;
							ptr++;
						}
						ptr += num2;
					}
				}
			}
			else if (width == stride)
			{
				Marshal.Copy(scan, bytes, 0, (int)num);
			}
			else
			{
				int num4 = 0;
				for (int l = 0; l < bitmapData.Height; l++)
				{
					Marshal.Copy(scan, bytes, num4, width);
					num4 += width;
					scan += stride;
				}
			}
		}
		else
		{
			if (bitmap.PixelFormat != PixelFormat.Format24bppRgb)
			{
				bitmap.UnlockBits(bitmapData);
				throw new SevCoreException(-536870905);
			}
			int width2 = bitmapData.Width;
			int height2 = bitmapData.Height;
			int num5 = bitmapData.Stride - width2 * 3;
			num = (uint)(width2 * height2 * 3);
			bytes = new byte[num];
			byte* ptr4 = (byte*)bitmapData.Scan0.ToPointer();
			fixed (byte* ptr5 = bytes)
			{
				byte* ptr6 = ptr5;
				for (int m = 0; m < height2; m++)
				{
					for (int n = 0; n < width2; n++)
					{
						*ptr6 = ptr4[2];
						ptr6[1] = ptr4[1];
						ptr6[2] = *ptr4;
						ptr6 += 3;
						ptr4 += 3;
					}
					ptr4 += num5;
				}
			}
		}
		bitmap.UnlockBits(bitmapData);
		return num;
	}

	/// <summary>
	/// ImageBaseData_V2转ImageBaseData
	/// </summary>
	/// <param name="imageBaseData"></param>
	public static implicit operator ImageBaseData(ImageBaseData_V2 imageBaseData)
	{
		if (imageBaseData == null)
		{
			return null;
		}
		ImageBaseData imageBaseData2 = new ImageBaseData();
		imageBaseData2.Width = imageBaseData.Width;
		imageBaseData2.Height = imageBaseData.Height;
		imageBaseData2.DataLen = imageBaseData.DataLen;
		imageBaseData2.Pixelformat = (int)imageBaseData.Pixelformat;
		imageBaseData2.ImageDataPtr = imageBaseData.ImageData;
		return imageBaseData2;
	}

	/// <summary>
	/// 释放
	/// </summary>
	public void Dispose()
	{
		if (imageGcHandle.IsAllocated)
		{
			imageGcHandle.Free();
		}
	}

	/// <summary>
	/// 浅拷贝方式，注意使用过程中不能释放VM SDK图像数据
	/// </summary>
	public new byte[][] GetDataForMVDConvertSC()
	{
		int num = 4;
		int num2 = 4;
		DateTime now = DateTime.Now;
		MvdSdkResultCommon.ImageCommon imageCommon = new MvdSdkResultCommon.ImageCommon
		{
			ImageHead = 
			{
				DataLen = DataLen,
				Width = Width,
				Height = Height
			}
		};
		if (Pixelformat == 0)
		{
			imageCommon.ImageHead.Pixelformat = MvdSdkResultCommon.PixelFormatCommon.COMM_PIXEL_NULL;
		}
		if (17301505 == Pixelformat)
		{
			imageCommon.ImageHead.Pixelformat = MvdSdkResultCommon.PixelFormatCommon.COMM_PIXEL_MONO_08;
		}
		if (35127316 == Pixelformat)
		{
			imageCommon.ImageHead.Pixelformat = MvdSdkResultCommon.PixelFormatCommon.COMM_PIXEL_RGB24_C3;
		}
		if (35127329 == Pixelformat)
		{
			imageCommon.ImageHead.Pixelformat = MvdSdkResultCommon.PixelFormatCommon.COMM_PIXEL_RGB24_P3;
		}
		imageCommon.ImageData = ImageData;
		DateTime now2 = DateTime.Now;
		byte[][] array = new byte[3][]
		{
			new byte[3 * num],
			new byte[4 * num],
			new byte[imageCommon.ImageHead.DataLen]
		};
		int val = 0;
		int val2 = 1;
		int val3 = 1;
		for (int i = 0; i < 4; i++)
		{
			array[0][i] = DataTransf.IntToByte(val)[i];
			array[0][i + num] = DataTransf.IntToByte(val2)[i];
			array[0][i + num * 2] = DataTransf.IntToByte(val3)[i];
			array[1][i] = DataTransf.UIntToByte(imageCommon.ImageHead.DataLen)[i];
			array[1][i + num] = DataTransf.IntToByte(imageCommon.ImageHead.Width)[i];
			array[1][i + num * 2] = DataTransf.IntToByte(imageCommon.ImageHead.Height)[i];
			array[1][i + num * 3] = DataTransf.IntToByte((int)imageCommon.ImageHead.Pixelformat)[i];
		}
		array[2] = imageCommon.ImageData;
		return array;
	}

	/// <summary>
	/// 浅拷贝方式，注意使用过程中不能释放算子 SDK图像数据
	/// </summary>
	public new void SetDataForMVDConvertSC(byte[][] inputImageCommon)
	{
		int num = 4;
		int[] array = new int[3];
		Buffer.BlockCopy(inputImageCommon[0], 0, array, 0, 3 * num);
		int num2 = array[0];
		int num3 = array[1];
		int num4 = array[2];
		if (num2 == 0 && num3 == 0 && num4 == 1)
		{
			int num5 = 4;
			uint[] array2 = new uint[1];
			Buffer.BlockCopy(inputImageCommon[1], 0, array2, 0, num5);
			DataLen = array2[0];
			int num6 = checked((int)array2[0]);
			int[] array3 = new int[3];
			Buffer.BlockCopy(inputImageCommon[1], num5, array3, 0, 3 * num);
			Width = array3[0];
			Height = array3[1];
			int num7 = array3[2];
			if (num7 == 0)
			{
				Pixelformat = 0;
			}
			if (17301505 == num7)
			{
				Pixelformat = 17301505;
			}
			if (35127316 == num7)
			{
				Pixelformat = 35127316;
			}
			if (35127329 == num7)
			{
				Pixelformat = 35127329;
			}
			ImageData = inputImageCommon[2];
		}
	}

	/// <summary>
	/// 析构
	/// </summary>
	~ImageBaseData()
	{
		if (imageGcHandle.IsAllocated)
		{
			imageGcHandle.Free();
		}
	}
}
