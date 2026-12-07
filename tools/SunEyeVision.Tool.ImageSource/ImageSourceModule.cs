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

	/// <summary>
	/// 当前图片在列表中的下标；-1 表示未定位。
	/// 原厂以列表下标为当前图真源：<c>CurrentImagePath</c> 的取值按 <c>list[index]</c> 返回
	/// （ImageSourceModule/0x180012770:975-980），写入时按路径反查下标（0x1800145f0:543-570 → 0x18000b550）。
	/// </summary>
	private int currentIndex = -1;

	/// <summary>
	/// 本次执行前是否收到过 <c>NextImage</c>。原厂 NextImage 已经让下标前进，
	/// 并用模块内标志 0x25a66 抑制执行时的自动前进（0x1800145f0:335-367、0x18000d820:1116）。
	/// </summary>
	private bool nextImageRequested;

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
		// 原厂 ImageSourceModuleTool 构造只建 ImageSourceParam(ID)，不写任何参数；
		// 参数初值由服务端（本方为引擎侧）在建模块时给出。客户端写参数会被计为用户编辑，
		// 导致打开方案时误弹「是否保存已有方案?」，故此处不再写。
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
		case "NextImage":
			// 原厂 NextImage：列表下标前进一张并置「已前进」标志，执行时不再重复前进
			// （ImageSourceModule/0x1800145f0:335-367 → 0x18000b4c0；Process 0x18000d820:1116 读标志跳过自动前进）。
			AdvanceImageIndex();
			nextImageRequested = true;
			break;
		case "LastImage":
			// 原厂 LastImage 是「上一张」：下标减一、越界回末张，同样置抑制标志
			// （0x1800145f0:378-400 → 0x18000b510:19-27，标志在 :367 同一处置 1）。
			RetreatImageIndex();
			nextImageRequested = true;
			break;
		case "CurrentImagePath":
			// 原厂写入当前图时按路径反查下标（0x1800145f0:543-570 → 0x18000b550）。
			SyncImageIndex(value);
			break;
		default:
			// ImageNumber / ImagePath{i} / GetAllExecutePic 是回写结果，不再处理，避免自我递归。
			break;
		}
	}

	/// <summary>
	/// 列表下标前进一张（越界回到 0）。原厂 <c>FUN_18000b4c0</c>：
	/// 下标 +1，若超出元素个数则置 0（ImageSourceModule/functions/0x18000b4c0.c:15-24）。
	/// </summary>
	private void AdvanceImageIndex()
	{
		RestoreSelectedImagesFromParams();
		if (imagePaths.Count == 0)
		{
			currentIndex = -1;
			return;
		}
		if (currentIndex < 0 || currentIndex >= imagePaths.Count)
		{
			TryGetParam("CurrentImagePath", out string current);
			SyncImageIndex(current);
		}
		currentIndex = currentIndex < 0 ? 0 : (currentIndex + 1) % imagePaths.Count;
	}

	/// <summary>
	/// 列表下标后退一张（小于 0 时回到末张）。原厂 <c>FUN_18000b510</c>：
	/// 下标 -1，若小于 0 则置为元素个数 -1（ImageSourceModule/functions/0x18000b510.c:19-27）。
	/// </summary>
	private void RetreatImageIndex()
	{
		RestoreSelectedImagesFromParams();
		if (imagePaths.Count == 0)
		{
			currentIndex = -1;
			return;
		}
		if (currentIndex < 0 || currentIndex >= imagePaths.Count)
		{
			TryGetParam("CurrentImagePath", out string current);
			SyncImageIndex(current);
		}
		currentIndex--;
		if (currentIndex < 0)
		{
			currentIndex = imagePaths.Count - 1;
		}
	}

	/// <summary>按路径反查列表下标；找不到置 -1（原厂 0x18000b550 的同一语义）。</summary>
	private void SyncImageIndex(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			currentIndex = -1;
			return;
		}
		RestoreSelectedImagesFromParams();
		currentIndex = imagePaths.FindIndex(p => string.Equals(p, path, StringComparison.OrdinalIgnoreCase));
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

	/// <summary>
	/// 把列表写回参数（ImageNumber + ImagePath{i}），界面面板据此重建缩略图列表。
	/// 这是原厂客户端投影（ImageListPanelBase:448/467 读同一组参数），方案存盘时由
	/// SevSolutionPackageCodec 转成原厂的 ImageNameList / SelectedImageList + 包内附件。
	/// 收缩时必须清掉多余索引，否则删除图片后重开会把已删的图按旧索引读回来。
	/// </summary>
	private void PublishImageList()
	{
		Params["ImageNumber"] = imagePaths.Count.ToString();
		for (int i = 0; i < imagePaths.Count; i++)
		{
			Params["ImagePath" + i] = imagePaths[i];
		}
		for (int i = imagePaths.Count; TryGetParam("ImagePath" + i, out _); i++)
		{
			RemoveParam("ImagePath" + i);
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

		// 取图顺序照原厂 Process（ImageSourceModule/0x18000d820:1116-1130）：
		// AutoPlay 为 True 且本次不是 NextImage 驱动时，先在列表上前进一张，再按下标取图；
		// 当前图的取值本身就是 list[index]（0x180012770:975-980）。
		// 这也解释了两处界面写法：AutoPlay 开时点缩略图/回到首张都写「前一张/末一张」，
		// 由这里的前进一步补到目标图（ImageListPanelBase.cs:1321-1345、:1694-1716）。
		bool autoPlay = TryGetParam("AutoPlay", out string autoPlayValue)
			&& string.Equals(autoPlayValue, "True", StringComparison.OrdinalIgnoreCase);
		// 原厂语义（ImageListPanelBase.cs:1321-1363）：点击缩略图先把目标路径写进参数再触发 Run，
		// 服务端执行的就是参数里这张图。两进程下参数经命令通道同步到服务端（同一连接先于 Run 到达），
		// 因此执行开头必须先把下标对齐到参数路径，否则点击写入会被旧下标顶掉——
		// 表现为「轮廓是执行图的结果、背景图还是点击那张」两处错位。
		// AutoPlay 连跑时参数是上轮回写值，与当前下标一致，这里不改变推进节奏；
		// AutoPlay 下点击写「前一张」，对齐后由下面的 Advance 补偿到目标图（0x18000d820:1116-1130）。
		TryGetParam("CurrentImagePath", out string storedPath);
		if (imagePaths.Count > 0)
		{
			SyncImageIndex(storedPath);
		}
		if (autoPlay && !nextImageRequested)
		{
			AdvanceImageIndex();
		}
		nextImageRequested = false;
		bool hasIndex = currentIndex >= 0 && currentIndex < imagePaths.Count;
		string path = hasIndex
			? imagePaths[currentIndex]
			: (TryGetParam("CurrentImagePath", out string paramPath) ? paramPath : string.Empty);
		if (hasIndex)
		{
			// 下标是当前图真源，投影回参数供界面选择框与保存使用；运行态写回不标脏方案。
			SetRuntimeParamValue("CurrentImagePath", path);
		}
		LogHelper.Info($"图像源执行: SourceType={sourceType}, CurrentImagePath='{path}', 下标={currentIndex}/{imagePaths.Count}, AutoPlay={(autoPlay ? "True" : "False")}, 勾选数={selectedImages.Count}, 执行次数={ExecuteCount}");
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
		// 路径先于图像发布：客户端按结果项顺序处理，先更新 CurImagePath（缩略图选中项切到本轮），
		// 再写图像——显示仓库给图像打的 Tag 才是本轮选中名，交换渲染时 Tag 匹配得上；
		// 图像在前会让图像带着上一轮的 Tag 入库，表现为背景图滞后一轮。
		PublishOutputValue(Outputs["CurImagePath"], new object[] { path });
		PublishOutputValue(Outputs["CurImageName"], new object[] { Path.GetFileName(path) });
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
		PublishOutputValue(Outputs["FrameNum"], new object[] { 1 });
		PublishOutputValue(Outputs["LostFrameCount"], new object[] { 0 });
		PublishOutputValue(Outputs["LostPacketCount"], new object[] { 0 });
		PublishOutputValue(Outputs["GetCameraFailCount"], new object[] { 0 });
		PublishOutputValue(Outputs["SNCode"], new object[] { 0 });
	}
}
