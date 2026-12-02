using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageSource;

/// <summary>
/// 图像源模块（原厂 Collection/ImageSourceModule）。
///
/// 职责：向流程提供图像输入。参数与显示声明沿用原厂
/// （包内 ImageSourceAlgorithmTab.xml / ImageSourceDisplay.xml / ImageSource.xml）。
///
/// 执行：原厂由原生模块 dll 的 Process 完成取图，本产品在 <see cref="ExecuteModule"/> 里实现，
/// 取到的图像按原厂输出端口声明写入 ImageData 组合端口，并驱动显示刷新。
/// </summary>
public class ImageSourceModule : SevModule, IImageSourceNode
{
	private const string LocalImage = "1";

	/// <summary>本地图片列表（顺序即导入顺序，与参数 ImagePath{i} 一一对应）。</summary>
	private readonly System.Collections.Generic.List<string> imagePaths = new System.Collections.Generic.List<string>();

	/// <summary>
	/// 图像模型变化通知。原厂由 ImageSourceModuleTool 实现 <c>IImageSourceNode</c> 提供，
	/// 显示层据此判定「这是图像源节点」并显示本地图片列表。
	/// </summary>
	public event EventHandler ModelChanged;

	/// <summary>通知图像模型变更（原厂在导入/切换图像模型后调用）。</summary>
	private void OnModelChanged()
	{
		ModelChanged?.Invoke(this, EventArgs.Empty);
	}

	public ImageSourceModule(object param, string typeName = null)
		: base(param, typeName ?? "ImageSource")
	{
		// 图片列表面板一加载就会读 ImageNumber 重建列表（原件由服务端保证该参数存在），
		// 这里在建节点时给初值，避免首次读取不到参数直接抛异常导致列表初始化失败。
		Params["ImageNumber"] = "0";
	}

	/// <summary>
	/// 接住图片列表相关的参数写入动作。
	///
	/// 原件这些动作只是写参数（AddImage / DeleteImage / ClearImage），由服务端把路径登记进图片列表，
	/// 再以 ImageNumber + ImagePath{i} 的形式供界面面板读回重建列表；本产品没有服务端，
	/// 在这里完成同一职责，参数命名与读取方式保持不变。
	/// </summary>
	protected override void OnParamChanged(string key, string value)
	{
		bool changed;
		switch (key)
		{
		case "AddImage":
			changed = AddImagePath(value);
			break;
		case "DeleteImage":
			changed = imagePaths.Remove(value);
			break;
		case "ClearImage":
			changed = imagePaths.Count > 0;
			if (changed)
			{
				imagePaths.Clear();
			}
			break;
		default:
			// ImageNumber / ImagePath{i} 是回写结果，不再处理，避免自我递归。
			return;
		}
		if (changed)
		{
			PublishImageList();
		}
	}

	private bool AddImagePath(string path)
	{
		if (string.IsNullOrEmpty(path) || imagePaths.Contains(path))
		{
			return false;
		}
		imagePaths.Add(path);
		return true;
	}

	/// <summary>把列表写回参数（ImageNumber + ImagePath{i}），界面面板据此重建缩略图列表。</summary>
	private void PublishImageList()
	{
		Params["ImageNumber"] = imagePaths.Count.ToString();
		for (int i = 0; i < imagePaths.Count; i++)
		{
			Params["ImagePath" + i] = imagePaths[i];
		}
	}

	/// <inheritdoc/>
	public override void ExecuteModule()
	{
		// 图像源类型：1=本地图像 2=相机 3=SDK（原厂 ImageSourceTypeEnum）。
		string sourceType = Params["ImageSourceType"];
		if (sourceType != LocalImage)
		{
			throw new NotSupportedException($"图像源类型 {sourceType} 尚未实现，当前仅支持本地图像");
		}

		string path = Params["CurrentImagePath"];
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new InvalidOperationException("未设置本地图像路径（参数 CurrentImagePath 为空）");
		}

		// 像素格式：1=MONO8 2=RGB24（原厂 PixelFormatEnum），默认值来自 ImageSourceAlgorithm.xml。
		int pixelFormat = int.Parse(Params["PixelFormat"]);
		ImageData image = LoadLocalImage(path, pixelFormat == 1);

		SevIO imageDataPort = Outputs["ImageData"];
		if (imageDataPort == null)
		{
			throw new InvalidOperationException("模块缺少 ImageData 输出端口");
		}
		PublishOutputValue(imageDataPort.Children["Image"], new object[] { image });
		PublishOutputValue(imageDataPort.Children["Width"], new object[] { image.Width });
		PublishOutputValue(imageDataPort.Children["Height"], new object[] { image.Height });
		PublishOutputValue(imageDataPort.Children["PixelFormat"], new object[] { (int)image.DetailedPixelFormat });
		PublishOutputValue(Outputs["CurImagePath"], new object[] { path });
		PublishOutputValue(Outputs["CurImageName"], new object[] { Path.GetFileName(path) });
	}

	/// <summary>
	/// 读本地图像为 <see cref="ImageData"/>。
	///
	/// 不用 <c>ImageData.GetImageDataFromFile</c>：那条路径依赖 MVD 原生 SDK（CMvdImage）且内部吞异常返回 null，
	/// 既需要额外部署原厂运行时、失败时也看不出原因。这里用 WPF 解码，像素格式与显示层约定保持一致：
	/// MONO8 → Gray8 / 17301505，RGB24 → Rgb24 / 35127316（同 ImageData.GetPixelFormatByProtocol）。
	/// </summary>
	private static ImageData LoadLocalImage(string path, bool mono)
	{
		if (!File.Exists(path))
		{
			throw new FileNotFoundException($"本地图像不存在:{path}", path);
		}
		using FileStream stream = File.OpenRead(path);
		BitmapFrame frame = BitmapFrame.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
		BitmapSource source = frame;
		PixelFormat target = mono ? PixelFormats.Gray8 : PixelFormats.Rgb24;
		if (source.Format != target)
		{
			FormatConvertedBitmap converted = new FormatConvertedBitmap(source, target, null, 0.0);
			converted.Freeze();
			source = converted;
		}
		int stride = (source.PixelWidth * source.Format.BitsPerPixel + 7) / 8;
		byte[] buffer = new byte[stride * source.PixelHeight];
		source.CopyPixels(buffer, stride, 0);
		return new ImageData
		{
			Width = source.PixelWidth,
			Height = source.PixelHeight,
			PixelFormat = target,
			DetailedPixelFormat = mono ? 17301505u : 35127316u,
			Buffer = buffer
		};
	}
}
