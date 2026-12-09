using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Data;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.Utility;
using SunEyeVision.XmlParser;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 模块公共方法（原厂 <c>VM.ModuleControl.ModuleCommonMethodMgr</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → ModuleCommonMethodMgr.cs:1-398。
///
/// 本类按原厂逐方法迁移，**不保留返回空值的占位**：
/// - 参数页条目：<see cref="GetItemSource"/> / <see cref="GetParamItem"/> 走本仓
///   <see cref="AlgorithmTabRoot"/> 参数树（原厂 Apps.XmlParser.ParamTab 的等价设施）；
/// - 图像缓存：<see cref="GetCurImage"/> / <see cref="GetCacheImageList"/> 按模块
///   <c>Display.xml</c> 取显示项，缓冲缺失时用 <see cref="Byte2ImageSource.GetImageBufferByFileName"/>
///   从图像缓存文件回读（原厂同一调用链）；
/// - 图像指针：<see cref="GetImagePtr"/> 由缩略图构建 <c>[w][h][gray]</c> 缓冲并 AllocHGlobal，
///   与 <see cref="GetMono8ImageData"/> 成对使用；
/// - ROI：<see cref="GetRoiBuffer"/>（带条数头）/ <see cref="GetOneRoiBuffer"/>（单框）/
///   <see cref="IsOverstep"/> / <see cref="RoiToRect"/> / <see cref="BoxToRect"/> 全部按原厂公式。
///
/// 改名映射（rule-026）：原厂 <c>HikCoverRoiParameter</c> → <see cref="SevCoverRoiParameter"/>；
/// 原厂 <c>Apps.Data.ShapeDefine.Rect</c> → <see cref="SunEyeVision.Data.ShapeDefine.Rect"/>；
/// 原厂 <c>IVmModule</c> / <c>IParamsConfig</c> → <see cref="ISevModule"/> / <see cref="IParamsConfig"/>。
/// </summary>
public class ModuleCommonMethodMgr
{
	private static readonly ModuleCommonMethodMgr instance;

	private static Byte2ImageSource _imageTool;

	public IParamsConfig Param { get; set; }

	public static ModuleCommonMethodMgr Instance => instance;

	public static Byte2ImageSource ImageTool => _imageTool;

	static ModuleCommonMethodMgr()
	{
		_imageTool = new Byte2ImageSource();
		instance = new ModuleCommonMethodMgr();
	}

	private ModuleCommonMethodMgr()
	{
	}

	/// <summary>原厂 ModuleCommonMethodMgr.cs:43-64：按页签名/分组名从参数树取条目集合。</summary>
	public IEnumerable GetItemSource(string tabname, string categoryname)
	{
		if (Param == null)
		{
			return null;
		}
		AlgorithmTabRoot algorithmTabRoot = new AlgorithmTabRoot(Param);
		Tab tab = algorithmTabRoot.Tabs.OfType<Tab>().FirstOrDefault((Tab p) => p.NameA == tabname);
		if (tab != null)
		{
			SunEyeVision.XmlParser.ParamTab.Category category = tab.Categorys.OfType<SunEyeVision.XmlParser.ParamTab.Category>()
				.FirstOrDefault((SunEyeVision.XmlParser.ParamTab.Category p) => p.Name == categoryname);
			if (category != null)
			{
				foreach (NameValueItem item in category.ItemsA.OfType<NameValueItem>())
				{
					item.GetParamUnit();
				}
				return category.ItemsA;
			}
		}
		return null;
	}

	/// <summary>原厂 ModuleCommonMethodMgr.cs:66-95：取模块当前输入图（Display.xml 中第一个 image/pixelinfoimage）。</summary>
	public ImageData GetCurImage(ISevModule module)
	{
		if (module == null)
		{
			return null;
		}
		string path = Path.GetDirectoryName(module.Params.XmlPath) + $"\\{module.ModuleTypeName}Display.xml";
		ParamRoot paramRoot = new ParamRoot(path);
		paramRoot.Owner = module;
		IList<object> displayList = paramRoot.GetDisplayList();
		ImageData imageData = null;
		foreach (SunEyeVision.XmlParser.Object item in displayList)
		{
			if (!(item.TypeA == "image") && !(item.TypeA == "pixelinfoimage"))
			{
				continue;
			}
			imageData = (ImageData)item.GetValue(uint.MaxValue);
			if (imageData != null && imageData.ImageBuffer == null)
			{
				imageData.ImageBuffer = Byte2ImageSource.GetImageBufferByFileName(imageData.MemoryAddress, imageData.Width, imageData.Height, imageData.PixelFormat);
				if (imageData.ImageBuffer == null)
				{
					imageData = null;
				}
			}
			break;
		}
		return imageData;
	}

	/// <summary>原厂 ModuleCommonMethodMgr.cs:97-128：<c>[w][h][gray]</c> 原生缓冲 → Gray8 ImageData。</summary>
	public unsafe ImageData GetMono8ImageData(IntPtr dataPtr)
	{
		if (dataPtr == IntPtr.Zero)
		{
			return null;
		}
		ImageData imageData = null;
		try
		{
			byte* ptr = (byte*)dataPtr.ToPointer();
			int num = 0;
			int num2 = *(int*)(ptr + num);
			num += 4;
			int num3 = *(int*)(ptr + num);
			num += 4;
			int num4 = num2 * num3;
			if (num4 > 0)
			{
				imageData = new ImageData();
				imageData.ImageBuffer = new byte[num4];
				Marshal.Copy(dataPtr + num, imageData.ImageBuffer, 0, num4);
				imageData.Height = num3;
				imageData.Width = num2;
				imageData.PixelFormat = PixelFormats.Gray8;
			}
		}
		catch
		{
			return null;
		}
		return imageData;
	}

	/// <summary>原厂 ModuleCommonMethodMgr.cs:130-137：按名称取参数条目。</summary>
	public NameValueItem GetParamItem(IEnumerable itemsSource, string paramname)
	{
		if (itemsSource == null)
		{
			return null;
		}
		return itemsSource.OfType<NameValueItem>().FirstOrDefault((NameValueItem p) => p.Name == paramname);
	}

	/// <summary>原厂 ModuleCommonMethodMgr.cs:139-183：取模块前级 ImageBufferModule 的图像缓存列表。</summary>
	public List<ImageData> GetCacheImageList(ISevModule module)
	{
		if (module == null)
		{
			return null;
		}
		List<ImageData> list = new List<ImageData>();
		foreach (object frontModule in module.FrontModules)
		{
			if (!(frontModule is ISevModule { ModuleTypeName: "ImageBufferModule" } vmModule))
			{
				continue;
			}
			string path = Path.GetDirectoryName(vmModule.Params.XmlPath) + $"\\{vmModule.ModuleTypeName}Display.xml";
			ParamRoot paramRoot = new ParamRoot(path);
			paramRoot.Owner = vmModule;
			if (paramRoot == null)
			{
				continue;
			}
			IList<object> displayList = paramRoot.GetDisplayList();
			ImageData imageData = null;
			foreach (SunEyeVision.XmlParser.Object item in displayList)
			{
				if (!(item.TypeA == "image") || !(item.Name != "InImage"))
				{
					continue;
				}
				imageData = (ImageData)item.GetValue(uint.MaxValue);
				if (imageData != null && imageData.ImageBuffer == null)
				{
					imageData.ImageBuffer = Byte2ImageSource.GetImageBufferByFileName(imageData.MemoryAddress, imageData.Width, imageData.Height, imageData.PixelFormat);
					if (imageData.ImageBuffer == null)
					{
						imageData = null;
					}
				}
				if (imageData != null)
				{
					list.Add(imageData);
				}
			}
		}
		return list;
	}

	/// <summary>
	/// 原厂 ModuleCommonMethodMgr.cs:185-223：按图像路径生成 <c>[w][h][gray]</c> 原生缓冲（AllocHGlobal，
	/// 调用方负责 Marshal.FreeHGlobal）。原厂签名是 <c>out int len</c>，本仓面板按 <c>ref</c> 调用
	/// （IL 中 out/ref 同为 byref，行为一致）。
	/// </summary>
	public unsafe IntPtr GetImagePtr(string path, ref int len)
	{
		len = 0;
		if (!string.IsNullOrEmpty(path))
		{
			BitmapImage bitmapImage = ImageData.CreateThumbnail(path);
			if (bitmapImage == null)
			{
				return IntPtr.Zero;
			}
			if (bitmapImage.PixelWidth > 0)
			{
				WriteableBitmap writeableBitmap = new WriteableBitmap(bitmapImage);
				int num = 8;
				len = num + writeableBitmap.PixelWidth * writeableBitmap.PixelHeight;
				IntPtr result = Marshal.AllocHGlobal(len);
				byte* ptr = (byte*)writeableBitmap.BackBuffer.ToPointer();
				int backBufferStride = writeableBitmap.BackBufferStride;
				int num2 = writeableBitmap.Format.BitsPerPixel / 8;
				void* ptr2 = result.ToPointer();
				*(int*)ptr2 = writeableBitmap.PixelWidth;
				((int*)ptr2)[1] = writeableBitmap.PixelHeight;
				byte* ptr3 = (byte*)ptr2 + num;
				int pixelHeight = writeableBitmap.PixelHeight;
				int pixelWidth = writeableBitmap.PixelWidth;
				for (int i = 0; i < pixelHeight; i++)
				{
					byte* ptr4 = ptr + i * backBufferStride;
					for (int j = 0; j < pixelWidth; j++)
					{
						*ptr3 = ptr4[j * num2];
						ptr3++;
					}
				}
				return result;
			}
		}
		return IntPtr.Zero;
	}

	/// <summary>原厂 ModuleCommonMethodMgr.cs:225-273：ROI 四角是否越出图像矩形。</summary>
	public bool IsOverstep(ImageData image, MVBI_BOX_F box)
	{
		if (image == null)
		{
			return false;
		}
		Rect rect = new Rect(0.0, 0.0, image.Width - 1, image.Height - 1);
		bool result = false;
		SevCoverRoiParameter hikCoverRoiParameter = new SevCoverRoiParameter
		{
			Width = box.width,
			Height = box.height,
			Angle = box.angle,
			CenterX = box.center_x,
			CenterY = box.center_y,
			ForceShowSelected = true
		};
		Rect rect2 = new Rect(hikCoverRoiParameter.OriginPoint.X, hikCoverRoiParameter.OriginPoint.Y, hikCoverRoiParameter.Width, hikCoverRoiParameter.Height);
		Matrix matrix = default(Matrix);
		matrix.RotateAt(hikCoverRoiParameter.Angle, hikCoverRoiParameter.CenterX, hikCoverRoiParameter.CenterY);
		rect2.Transform(matrix);
		Point[] array = rect2.RectToPoints();
		Point[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Point point = array2[i];
			if (Math.Round(point.X) < rect.Left)
			{
				result = true;
				break;
			}
			if (Math.Round(point.X) > rect.Right)
			{
				result = true;
				break;
			}
			if (Math.Round(point.Y) < rect.Top)
			{
				result = true;
				break;
			}
			if (Math.Round(point.Y) > rect.Bottom)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	/// <summary>原厂 ModuleCommonMethodMgr.cs:275-289：ROI → 绘制矩形。</summary>
	public SunEyeVision.Data.ShapeDefine.Rect RoiToRect(SevCoverRoiParameter rectRoi, string nColor)
	{
		if (rectRoi == null)
		{
			return null;
		}
		SunEyeVision.Data.ShapeDefine.Rect rect = new SunEyeVision.Data.ShapeDefine.Rect();
		rect.WidthA = (float)rectRoi.Width;
		rect.HeightA = (float)rectRoi.Height;
		rect.CenterXA = (float)rectRoi.CenterX;
		rect.CenterYA = (float)rectRoi.CenterY;
		rect.AngleA = (float)rectRoi.Angle;
		rect.ColorA = nColor;
		return rect;
	}

	/// <summary>原厂 ModuleCommonMethodMgr.cs:291-301：检测框 → 绘制矩形。</summary>
	public SunEyeVision.Data.ShapeDefine.Rect BoxToRect(MVBI_BOX_F box, string nColor)
	{
		SunEyeVision.Data.ShapeDefine.Rect rect = new SunEyeVision.Data.ShapeDefine.Rect();
		rect.WidthA = box.width;
		rect.HeightA = box.height;
		rect.CenterXA = box.center_x;
		rect.CenterYA = box.center_y;
		rect.AngleA = box.angle;
		rect.ColorA = nColor;
		return rect;
	}

	/// <summary>原厂 ModuleCommonMethodMgr.cs:303-319：生成指定长度的唯一文本（0-9/A-Z，35 进制折叠）。</summary>
	public string GenerateUniqueText(int num = 8)
	{
		string text = string.Empty;
		string text2 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
		char[] array = new char[num];
		byte[] array2 = Guid.NewGuid().ToByteArray();
		for (int i = 0; i < num; i++)
		{
			array[i] = text2[(array2[i] + array2[num + i]) % 35];
		}
		char[] array3 = array;
		foreach (char c in array3)
		{
			text += c;
		}
		return text;
	}

	/// <summary>
	/// 原厂 ModuleCommonMethodMgr.cs:321-343：ROI 批量载荷。原厂布局 = <c>[int32 条数=1]</c> +
	/// <c>MVBI_BOX_F</c> 原始字节（共 24 字节），缺陷检测的 SetROIData 键按该布局交给 SDK。
	/// </summary>
	public byte[] GetRoiBuffer(SevCoverRoiParameter roi, float imageWidth = 0f, float imageHeight = 0f)
	{
		MVBI_BOX_F rectRoi = GetRectRoi(roi, imageWidth, imageHeight);
		byte[] array = new byte[ModuleDefine.RECT_ROI_SIZE];
		IntPtr intPtr = Marshal.AllocHGlobal(ModuleDefine.RECT_ROI_SIZE);
		try
		{
			List<byte> list = new List<byte>();
			list.AddRange(BitConverter.GetBytes(1));
			Marshal.StructureToPtr(rectRoi, intPtr, fDeleteOld: false);
			Marshal.Copy(intPtr, array, 0, ModuleDefine.RECT_ROI_SIZE);
			list.AddRange(array);
			return list.ToArray();
		}
		catch (Exception ex)
		{
			throw new Exception("Error in GetRoiBuffer! " + ex.Message);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	/// <summary>原厂 ModuleCommonMethodMgr.cs:345-364：单框 ROI 载荷（20 字节，无条数头）。</summary>
	public byte[] GetOneRoiBuffer(SevCoverRoiParameter roi, float imageWidth = 0f, float imageHeight = 0f)
	{
		MVBI_BOX_F rectRoi = GetRectRoi(roi, imageWidth, imageHeight);
		byte[] array = new byte[ModuleDefine.RECT_ROI_SIZE];
		IntPtr intPtr = Marshal.AllocHGlobal(ModuleDefine.RECT_ROI_SIZE);
		try
		{
			Marshal.StructureToPtr(rectRoi, intPtr, fDeleteOld: false);
			Marshal.Copy(intPtr, array, 0, ModuleDefine.RECT_ROI_SIZE);
			return array;
		}
		catch (Exception ex)
		{
			throw new Exception("Error in GetOneRoiBuffer! " + ex.Message);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	/// <summary>原厂 ModuleCommonMethodMgr.cs:366-397：ROI 为空时按整幅图取训练区域。</summary>
	private MVBI_BOX_F GetRectRoi(SevCoverRoiParameter roi, float imageWidth, float imageHeight)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		if (roi != null)
		{
			num = (float)roi.CenterX;
			num2 = (float)roi.CenterY;
			num3 = (float)roi.Width;
			num4 = (float)roi.Height;
			num5 = (float)roi.Angle;
		}
		else
		{
			num = imageWidth / 2f;
			num2 = imageHeight / 2f;
			num3 = imageWidth;
			num4 = imageHeight;
			num5 = 0f;
		}
		return new MVBI_BOX_F
		{
			angle = num5,
			center_x = num,
			center_y = num2,
			height = num4,
			width = num3
		};
	}
}
