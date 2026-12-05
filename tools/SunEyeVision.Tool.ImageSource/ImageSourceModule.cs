using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.Log;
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

	/// <summary>勾选执行（画面列表里打勾）的图片，顺序即勾选顺序。</summary>
	private readonly System.Collections.Generic.List<string> selectedImages = new System.Collections.Generic.List<string>();

	/// <summary>最近一次执行的结果摘要（历史结果表的「模块数据」列）。</summary>
	private string lastResultSummary = string.Empty;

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

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	// 模块名由基类写入（CreatModuleByInfo 另外再赋 StrModuleName），不要用可选参数，否则反射找不到构造。
	public ImageSourceModule(object param)
		: base(param, "ImageSource")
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
		switch (key)
		{
		case "AddImage":
			if (AddImagePath(value))
			{
				PublishImageList();
			}
			break;
		case "AddRpDir":
			if (AddImagesByDirectory(value))
			{
				PublishImageList();
			}
			break;
		case "DeleteImage":
			selectedImages.Remove(value);
			if (imagePaths.Remove(value))
			{
				PublishImageList();
			}
			break;
		case "ClearImage":
			selectedImages.Clear();
			if (imagePaths.Count > 0)
			{
				imagePaths.Clear();
				PublishImageList();
			}
			break;
		case "SelectExecutePic":
			if (!string.IsNullOrEmpty(value) && selectedImages.IndexOf(value) < 0)
			{
				selectedImages.Add(value);
				PublishSelectedImages();
			}
			break;
		case "CancelExecutePic":
			if (!string.IsNullOrEmpty(value) && selectedImages.Remove(value))
			{
				PublishSelectedImages();
			}
			break;
		default:
			// ImageNumber / ImagePath{i} / GetAllExecutePic 是回写结果，不再处理，避免自我递归。
			break;
		}
	}

	/// <summary>把目录下的图像文件按扩展名加入列表（对应原件 AddRpDir 的目录导入）。</summary>
	private bool AddImagesByDirectory(string directory)
	{
		if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
		{
			return false;
		}
		bool changed = false;
		// 扩展名与原件文件对话框过滤器一致：bmp/jpeg/jpg/png/tif/tiff。
		string[] patterns = { "*.bmp", "*.jpeg", "*.jpg", "*.png", "*.tif", "*.tiff" };
		foreach (string pattern in patterns)
		{
			foreach (string file in Directory.GetFiles(directory, pattern, SearchOption.TopDirectoryOnly))
			{
				if (AddImagePath(file))
				{
					changed = true;
				}
			}
		}
		return changed;
	}

	/// <summary>
	/// 从已保存的参数（ImageNumber + ImagePath{i}）重建勾选集合。
	/// 原厂由服务端保存图像列表、执行时按列表取图；本产品的列表是模块内存态，
	/// 重开方案后必须按参数恢复，否则只剩 CurrentImagePath 一条路径可用。
	/// </summary>
	private void RestoreSelectedImagesFromParams()
	{
		if (selectedImages.Count > 0)
		{
			return;
		}
		if (!int.TryParse(Params["ImageNumber"], out int count) || count <= 0)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			string path = Params["ImagePath" + i];
			if (!string.IsNullOrWhiteSpace(path) && !selectedImages.Contains(path))
			{
				selectedImages.Add(path);
				AddImagePath(path);
			}
		}
	}

	/// <summary>把勾选执行的图片集合写回 GetAllExecutePic（原厂用 '|' 分隔）。</summary>
	private void PublishSelectedImages()
	{
		Params["GetAllExecutePic"] = string.Join("|", selectedImages);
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

		// 勾选集合在内存里；重新打开方案时它为空，需要按已保存的 ImageNumber/ImagePath{i} 重建，
		// 否则「自动切换/运行全部」会退化成只用 CurrentImagePath（可能指向已失效的旧文件）。
		RestoreSelectedImagesFromParams();

		// 取图路径：AutoPlay 打开时按「当前图之后的那一张」推进（原件 SelectExecutePic/GetAllExecutePic 语义），
		// 否则用当前选中图（CurrentImagePath）。
		//
		// 关键约定在界面侧：ImageListPanelBase.lst_SelectionChanged 点缩略图时，
		// AutoPlay=True 会把 CurrentImagePath 写成「点击项的前一张」
		// （decompiled/WpfControls/VMControls.WPF/ImageListPanelBase.cs:1314-1336：
		//  flag ? list[num-1] : list[num]），随后直接 Run。
		// 也就是说「执行时前进一张」这件事由模块承担，点击项 = 前进后的那张。
		// 这里若按执行次数取模，就会与界面写入的前一张错位，表现为点任意缩略图都跳到别的图。
		string path = Params["CurrentImagePath"];
		LogHelper.Info($"图像源执行: SourceType={sourceType}, CurrentImagePath='{path}', AutoPlay={Params["AutoPlay"]}, 勾选数={selectedImages.Count}, 执行次数={ExecuteCount}");
		if (selectedImages.Count > 0 && string.Equals(Params["AutoPlay"], "True", StringComparison.OrdinalIgnoreCase))
		{
			int current = selectedImages.IndexOf(path);
			int next = current < 0 ? 0 : (current + 1) % selectedImages.Count;
			path = selectedImages[next];
			// 执行后把当前图推进到本轮实际执行的那张（原件由服务端回写同一语义，
			// 界面按输出端口 CurImagePath 刷新缩略图选中项）。
			Params["CurrentImagePath"] = path;
		}
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new InvalidOperationException("未设置本地图像路径（参数 CurrentImagePath 为空）");
		}

		// 像素格式：1=MONO8 2=RGB24（原厂 PixelFormatEnum），默认值来自 ImageSourceAlgorithm.xml。
		int pixelFormat = int.Parse(Params["PixelFormat"]);
		ImageData image = ImageData.GetImageDataFromFileByWpf(path, 0, 0, pixelFormat == 1);
		if (image == null)
		{
			throw new InvalidOperationException($"读取图像失败或不是可解码图像:{path}");
		}
		// Mono8 通道：MONO8 模式主图本身即灰度，直接复用；RGB24 模式再解一次灰度图。
		ImageData mono8 = pixelFormat == 1 ? image : ImageData.GetImageDataFromFileByWpf(path, 0, 0, true);
		if (mono8 == null)
		{
			throw new InvalidOperationException($"读取图像 Mono8 通道失败:{path}");
		}

		SevIO imageDataPort = Outputs["ImageData"];
		SevIO mono8Port = Outputs["ImageDataMono8"];
		if (imageDataPort == null || mono8Port == null)
		{
			throw new InvalidOperationException("模块缺少 ImageData / ImageDataMono8 输出端口");
		}
		PublishOutputValue(imageDataPort.Children["Image"], new object[] { image });
		PublishOutputValue(imageDataPort.Children["Width"], new object[] { image.Width });
		PublishOutputValue(imageDataPort.Children["Height"], new object[] { image.Height });
		PublishOutputValue(imageDataPort.Children["PixelFormat"], new object[] { (int)image.DetailedPixelFormat });
		PublishOutputValue(mono8Port.Children["ImageMono8"], new object[] { mono8 });
		PublishOutputValue(mono8Port.Children["WidthMono8"], new object[] { mono8.Width });
		PublishOutputValue(mono8Port.Children["HeightMono8"], new object[] { mono8.Height });
		PublishOutputValue(mono8Port.Children["PixelFormatMono8"], new object[] { (int)mono8.DetailedPixelFormat });

		// 原厂 ImageSourceResult 的其余 6 项字段。本地图像模式每次执行算一帧，
		// 没有相机链路，丢帧/丢包/取图失败计数与 SN 都是本地模式的真实值（0），不是占位。
		PublishOutputValue(Outputs["CurImagePath"], new object[] { path });
		PublishOutputValue(Outputs["CurImageName"], new object[] { Path.GetFileName(path) });
		PublishOutputValue(Outputs["FrameNum"], new object[] { 1 });
		PublishOutputValue(Outputs["LostFrameCount"], new object[] { 0 });
		PublishOutputValue(Outputs["LostPacketCount"], new object[] { 0 });
		PublishOutputValue(Outputs["GetCameraFailCount"], new object[] { 0 });
		PublishOutputValue(Outputs["SNCode"], new object[] { 0 });

		lastResultSummary = $"{image.Width}x{image.Height} {Path.GetFileName(path)}";
	}

	/// <inheritdoc/>
	protected override string BuildResultSummary()
	{
		return lastResultSummary;
	}
}
