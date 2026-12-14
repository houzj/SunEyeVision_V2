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
	/// 勾选执行列表（原厂 <c>this+0x24870</c>）的下标（原厂 <c>this+0x24878</c>）。
	/// 原厂两种执行模式各有一份列表与索引：模式 1 用全部图像列表 <c>0x248c0</c>/<c>0x248c8</c>，
	/// 模式 2 用勾选执行列表 <c>0x24870</c>/<c>0x24878</c>（native/ImageSourceModule/functions/0x180023190.c:118-138）。
	/// 两者互不影响，切换模式不重置对方。
	/// </summary>
	private int selectedIndex = -1;

	/// <summary>当前是否为勾选执行模式（原厂 <c>this+0x25ad0 == 2</c>，参数 <c>ExecuteType</c>）。</summary>
	private bool IsSelectExecuteMode
	{
		get
		{
			TryGetParam("ExecuteType", out string executeType);
			return int.TryParse(executeType, out int value) && value == 2;
		}
	}

	/// <summary>当前模式下参与取图的列表（模式 1 = 全部图像，模式 2 = 勾选执行列表）。</summary>
	private System.Collections.Generic.List<string> ActiveImagePaths =>
		IsSelectExecuteMode ? selectedImages : imagePaths;

	/// <summary>当前模式下的取图下标。</summary>
	private int ActiveImageIndex
	{
		get => IsSelectExecuteMode ? selectedIndex : currentIndex;
		set
		{
			if (IsSelectExecuteMode)
			{
				selectedIndex = value;
			}
			else
			{
				currentIndex = value;
			}
		}
	}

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
		: base(param, "ImageSourceModule")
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
				// 原厂删勾选后当前索引越界即置 -1（DelAllExecutePic 同一口径 0x1800145f0.c:849-861）。
				if (selectedIndex < 0 || selectedIndex >= selectedImages.Count)
				{
					selectedIndex = -1;
				}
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
		System.Collections.Generic.List<string> list = ActiveImagePaths;
		if (list.Count == 0)
		{
			ActiveImageIndex = -1;
			return;
		}
		// 原厂公式：index += 1；若 count <= index 则置 0（含 index=-1 → 0 的情形）。
		int index = ActiveImageIndex + 1;
		if (index < 0 || index >= list.Count)
		{
			index = 0;
		}
		ActiveImageIndex = index;
	}

	/// <summary>
	/// 列表下标后退一张（小于 0 时回到末张）。原厂 <c>FUN_18000b510</c>：
	/// 下标 -1，若小于 0 则置为元素个数 -1（ImageSourceModule/functions/0x18000b510.c:19-27）。
	/// </summary>
	private void RetreatImageIndex()
	{
		System.Collections.Generic.List<string> list = ActiveImagePaths;
		if (list.Count == 0)
		{
			ActiveImageIndex = -1;
			return;
		}
		// 原厂公式：index -= 1；小于 0 则置为 count-1。
		int index = ActiveImageIndex - 1;
		if (index < 0)
		{
			index = list.Count - 1;
		}
		ActiveImageIndex = index;
	}

	/// <summary>
	/// 按路径反查**当前模式列表**中的下标（原厂 <c>FUN_18000b550</c>：只扫传入的那一份列表并写该列表索引）。
	/// 找不到置 -1（同函数返回 0 的语义）。
	/// </summary>
	private void SyncImageIndex(string path)
	{
		bool selectMode = IsSelectExecuteMode;
		System.Collections.Generic.List<string> list = selectMode ? selectedImages : imagePaths;
		int index = string.IsNullOrEmpty(path)
			? -1
			: list.FindIndex(p => string.Equals(p, path, StringComparison.OrdinalIgnoreCase));
		if (selectMode)
		{
			selectedIndex = index;
		}
		else
		{
			currentIndex = index;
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
	/// <summary>
	/// 从方案保存的 <c>GetAllExecutePic</c> 恢复勾选执行列表。
	/// 原厂勾选列表 <c>this+0x24870</c> 只由 <c>SelectExecutePic</c>/<c>CancelExecutePic</c> 维护
	/// （native/ImageSourceModule/functions/0x1800145f0.c:787 / :847），不从「全部图像」按数量补齐；
	/// 此前按 ImageNumber 把全部图像塞进勾选列表，会让服务端勾选集合与界面显示的勾选项数量不一致，
	/// 点击缩略图时「写前一张」按界面的勾选列表算、执行按服务端的勾选列表取，落点必然错位。
	/// </summary>
	private void RestoreSelectedImagesFromParams()
	{
		if (selectedImages.Count > 0)
		{
			return;
		}
		if (!TryGetParam("GetAllExecutePic", out string stored) || string.IsNullOrWhiteSpace(stored))
		{
			return;
		}
		foreach (string path in stored.Split('|'))
		{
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
		// 原厂按 ExecuteType 选列表：模式 1 用全部图像列表（0x248c0/索引 0x248c8），
		// 模式 2 用勾选执行列表（0x24870/索引 0x24878）；两套列表与索引各自独立
		// （native/ImageSourceModule/functions/0x180023190.c:118-138、0x1800145f0.c:316-388）。
		RestoreSelectedImagesFromParams();
		bool selectMode = IsSelectExecuteMode;
		int executeType = selectMode ? 2 : 1;
		System.Collections.Generic.List<string> activeList = selectMode ? selectedImages : imagePaths;
		TryGetParam("CurrentImagePath", out string storedPath); // 仅作列表为空时的兜底路径
		// 【对照原厂·删除自研】执行开头不再 SyncImageIndex(storedPath)。
		// 原厂执行函数 0x18000d820 只有 autoPlay 前进(FUN_18000b4c0)/取项(FUN_18000b430)，
		// 没有路径反查 FUN_18000b550——反查只在参数写入 0x1800145f0(CurrentImagePath) 时做（本文件 case 已有）。
		// 这步自研对齐在 AutoPlay+左右箭头时把 LastImage 已后退的下标拉回当前图 → 左右都不切换。
		if (autoPlay && !nextImageRequested)
		{
			// 原厂：AutoPlay 命中时先推进当前模式的索引再取图（0x18000d820:1116 起两模式各一段）。
			AdvanceImageIndex();
		}
		else if (activeList.Count > 0
			&& ((selectMode ? selectedIndex : currentIndex) < 0
				|| (selectMode ? selectedIndex : currentIndex) >= activeList.Count))
		{
			// 原厂非自动前进分支：当前索引取不到列表项时同样前进一格补到 0
			// （0x18000d820:1120-1136：FUN_18000b430 取项为空 → FUN_18000b4c0 前进）。
			AdvanceImageIndex();
		}
		nextImageRequested = false;
		int activeIndex = selectMode ? selectedIndex : currentIndex;
		// 原厂取图路径来自当前模式列表的 list[index]（0x18000d820:1267-1300 / :1320-1350）；
		// 列表为空时退回上一次使用的路径（0x25988 缓存，:1194-1204）。
		string path = activeIndex >= 0 && activeIndex < activeList.Count
			? activeList[activeIndex]
			: storedPath;
		if (activeIndex >= 0 && activeIndex < activeList.Count)
		{
			// 下标是当前图真源，投影回参数供界面选择框与保存使用；运行态写回不标脏方案。
			SetRuntimeParamValue("CurrentImagePath", path);
		}
		LogHelper.Info($"图像源执行: SourceType={sourceType}, CurrentImagePath='{path}', 下标={activeIndex}/{activeList.Count}, ExecuteType={executeType}, AutoPlay={(autoPlay ? "True" : "False")}, 勾选数={selectedImages.Count}, 执行次数={ExecuteCount}");
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new InvalidOperationException("未设置本地图像路径（参数 CurrentImagePath 为空且图像列表为空）");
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
		// 【错位判据·临时】取证后删除：本轮发布的像素指纹（宽高 + 前 8 字节），
		// 与下游工具取用时的同一指纹对比，可判定「下游拿到的是不是本轮图像」。
		if (image.ImageBuffer != null && image.ImageBuffer.Length >= 8)
		{
			LogHelper.Info($"[像素] 发布 轮={ExecuteCount} 图={Path.GetFileName(path)} 尺寸={image.Width}x{image.Height} "
				+ $"头={image.ImageBuffer[0]:X2}{image.ImageBuffer[1]:X2}{image.ImageBuffer[2]:X2}{image.ImageBuffer[3]:X2}"
				+ $"{image.ImageBuffer[4]:X2}{image.ImageBuffer[5]:X2}{image.ImageBuffer[6]:X2}{image.ImageBuffer[7]:X2} "
				+ $"实例={System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(image)}");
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
		PublishOutputValue(Outputs["FrameNum"], new object[] { 1 });
		PublishOutputValue(Outputs["LostFrameCount"], new object[] { 0 });
		PublishOutputValue(Outputs["LostPacketCount"], new object[] { 0 });
		PublishOutputValue(Outputs["GetCameraFailCount"], new object[] { 0 });
		PublishOutputValue(Outputs["SNCode"], new object[] { 0 });
	}
}
