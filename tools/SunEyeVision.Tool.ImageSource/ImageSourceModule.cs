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

	/// <summary>勾选执行（画面列表里打勾）的图片，顺序即主列表顺序。</summary>
	private readonly System.Collections.Generic.List<string> selectedImages = new System.Collections.Generic.List<string>();

	/// <summary>
	/// 主列表游标（原厂 <c>CMyAlgorithmManager</c> 主列表游标 +0x248c8，构造时 -1）。
	/// 原厂的 CurrentImagePath 参数是按游标计算出来的值，不是独立字符串；本产品没有服务端，
	/// 在这里保持同一「列表 + 游标」状态。
	/// </summary>
	private int imageCursor = -1;

	/// <summary>勾选列表游标（原厂 +0x24878，构造时 -1）。</summary>
	private int selectedCursor = -1;

	/// <summary>
	/// 手动切图标志（原厂 <c>this[0x25a66]</c>）：NextImage/LastImage 置位，下一次执行沿用当前游标、
	/// 不再自动前进；每次执行结束清 0（原厂 <c>Process</c> 末尾置 0）。
	/// </summary>
	private bool manualSwitch;

	/// <summary>
	/// SN 计数（原厂 <c>+0x3b0</c>）：初值取 InitialSN，每取一张图加 1，上限 100000
	/// （原厂 SetParam/GetParam 的 InitialSN 分支都按该上限截断）。
	/// </summary>
	private int snCode;

	/// <summary>两个列表是否已按参数恢复过（重开方案后第一次触碰列表前恢复一次）。</summary>
	private bool listsRestored;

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
		// GetAllExecutePic 同理：勾选为空时原件由服务端返回空串；本产品参数表里没有该键时
		// Params[key] 会抛 ParamNotExist（0xE0000001「参数错误」），面板一添加图片就弹这个错。
		Params["GetAllExecutePic"] = "";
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
		// 列表类动作前先按参数恢复一次：重开方案后 AddImage / 勾选 / 删除都要作用在方案里已保存的列表上，
		// 否则会拿空列表覆盖掉已保存的图片和勾选。
		if (key != "ImageNumber" && key != "GetAllExecutePic")
		{
			EnsureListsRestored();
		}
		switch (key)
		{
		case "AddImage":
		case "AddImageCheck":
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
			// 原厂删除时主列表与勾选列表同时移除，并把剩余勾选项的显示序号重排（GetAllExecutePic 由勾选列表实时生成）。
			selectedImages.Remove(value);
			if (imagePaths.Remove(value))
			{
				PublishImageList();
			}
			PublishSelectedImages();
			break;
		case "ClearImage":
			// 原厂清空两列表并把两个游标置 -1。
			imagePaths.Clear();
			selectedImages.Clear();
			imageCursor = -1;
			selectedCursor = -1;
			PublishImageList();
			PublishSelectedImages();
			break;
		case "DelAllExecutePic":
			selectedImages.Clear();
			selectedCursor = -1;
			PublishSelectedImages();
			break;
		case "SelectExecutePic":
			SelectImage(value);
			break;
		case "CancelExecutePic":
			if (!string.IsNullOrEmpty(value) && selectedImages.Remove(value))
			{
				PublishSelectedImages();
			}
			break;
		case "CurrentImagePath":
			// 原厂把「当前图像」写成两个游标（各自列表里该路径的位置），不是字符串参数。
			if (imagePaths.Count > 0)
			{
				imageCursor = imagePaths.IndexOf(value);
			}
			selectedCursor = selectedImages.IndexOf(value);
			break;
		case "ExecuteType":
			// 原厂切换「运行全部/运行选中」时按当前游标指的那张图换算另一列表的游标。
			SyncCursorOnExecuteTypeChanged(value);
			break;
		case "NextImage":
			// 原厂 SetParam 的 NextImage 分支：活动列表游标前进一张（末尾回 0），并置手动切图标志。
			MoveCursor(1);
			manualSwitch = true;
			break;
		case "LastImage":
			// 原厂 SetParam 的 LastImage 分支：活动列表游标后退一张（开头回到末张），并置手动切图标志。
			MoveCursor(-1);
			manualSwitch = true;
			break;
		case "FirstImage":
			// 原厂 SetParam 的 FirstImage 分支：活动列表游标置 0；不置手动标志
			// （因此 AutoPlay 打开时下一次执行仍会前进一张）。
			MoveCursorToFirst();
			break;
		case "InitialSN":
			// 原厂 SetParam 的 InitialSN 分支：写 SN 计数并被上限截断。
			if (int.TryParse(value, out int initialSn))
			{
				snCode = Math.Min(initialSn, 100000);
			}
			break;
		default:
			// ImageNumber / ImagePath{i} / GetAllExecutePic 是回写结果，不再处理，避免自我递归。
			break;
		}
	}

	/// <summary>
	/// 勾选一张执行图。原厂 <c>SelectExecutePic</c> 按主列表顺序插入勾选列表，
	/// 因此这里按主列表位置找到插入点，保证 <c>GetAllExecutePic</c> 与列表显示顺序一致。
	/// </summary>
	private void SelectImage(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		int imageIndex = imagePaths.IndexOf(path);
		if (imageIndex < 0 || selectedImages.Contains(path))
		{
			return;
		}
		int insertIndex = selectedImages.Count;
		for (int i = 0; i < selectedImages.Count; i++)
		{
			if (imagePaths.IndexOf(selectedImages[i]) > imageIndex)
			{
				insertIndex = i;
				break;
			}
		}
		selectedImages.Insert(insertIndex, path);
		PublishSelectedImages();
	}

	/// <summary>
	/// 运行模式切换时的游标换算（原厂 SetParam 的 ExecuteType 分支）：
	/// 转「运行全部」时主游标 = 勾选游标所指那张在主列表的位置；
	/// 转「运行选中」时勾选游标 = 主游标那张在勾选列表中的位置（找不到为 -1）。
	/// </summary>
	private void SyncCursorOnExecuteTypeChanged(string value)
	{
		bool selectMode = string.Equals(value, "2", StringComparison.Ordinal);
		if (selectMode)
		{
			selectedCursor = imageCursor >= 0 && imageCursor < imagePaths.Count
				? selectedImages.IndexOf(imagePaths[imageCursor])
				: -1;
			return;
		}
		if (selectedCursor >= 0 && selectedCursor < selectedImages.Count)
		{
			imageCursor = imagePaths.IndexOf(selectedImages[selectedCursor]);
		}
	}

	/// <summary>运行模式：ExecuteType==2 为「运行选中」，其余为「运行全部」（原厂 Algorithm.xml 默认 1）。</summary>
	private bool IsSelectMode => string.Equals(Params["ExecuteType"], "2", StringComparison.Ordinal);

	/// <summary>活动列表（原厂 <c>Process</c> 按 ExecuteType 选主列表或勾选列表）。</summary>
	private System.Collections.Generic.List<string> ActiveImages => IsSelectMode ? selectedImages : imagePaths;

	/// <summary>
	/// 原厂 NextImage/LastImage 的游标移动：只动活动列表的游标，两端回卷
	/// （前进 <c>cursor+1</c> 到末尾归 0；后退 <c>cursor-1</c> 到开头回末张；-1 后退得末张）。
	/// </summary>
	private void MoveCursor(int step)
	{
		System.Collections.Generic.List<string> images = ActiveImages;
		if (images.Count == 0)
		{
			return;
		}
		int cursor = IsSelectMode ? selectedCursor : imageCursor;
		int next = cursor + step;
		if (next < 0)
		{
			next = images.Count - 1;
		}
		else if (next >= images.Count)
		{
			next = 0;
		}
		SetActiveCursor(next);
	}

	/// <summary>原厂 FirstImage 分支：活动列表游标置 0，列表为空时不动。</summary>
	private void MoveCursorToFirst()
	{
		if (ActiveImages.Count == 0)
		{
			return;
		}
		SetActiveCursor(0);
	}

	private void SetActiveCursor(int cursor)
	{
		if (IsSelectMode)
		{
			selectedCursor = cursor;
		}
		else
		{
			imageCursor = cursor;
		}
	}

	/// <summary>
	/// 懒恢复：重开方案后模块内存里的两个列表是空的，而方案参数里有
	/// ImageNumber/ImagePath{i} 与 GetAllExecutePic。第一次触碰列表前恢复一次，
	/// 避免「添加图片/勾选」拿空列表把已保存的内容覆盖掉。
	/// </summary>
	private void EnsureListsRestored()
	{
		if (listsRestored)
		{
			return;
		}
		listsRestored = true;
		RestoreFromParams();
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
	/// 从已保存的参数重建主列表与勾选列表。
	///
	/// 主列表来自 ImageNumber + ImagePath{i}（原厂 GetModelData/SetModelData 的等价持久化）；
	/// 勾选列表来自 GetAllExecutePic（原厂该参数就是勾选列表按主列表顺序用 '|' 拼接的结果，
	/// 界面 GetModuleSelectMode 也按它回读勾选状态）。游标不恢复：原厂每次装载两游标都从 -1 开始。
	/// </summary>
	private void RestoreFromParams()
	{
		if (imagePaths.Count == 0 && int.TryParse(Params["ImageNumber"], out int count) && count > 0)
		{
			for (int i = 0; i < count; i++)
			{
				AddImagePath(Params["ImagePath" + i]);
			}
		}
		if (selectedImages.Count > 0)
		{
			return;
		}
		string all = Params["GetAllExecutePic"];
		if (string.IsNullOrEmpty(all))
		{
			return;
		}
		string[] checkedPaths = all.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		// 按主列表顺序重建，保持原厂「勾选列表按主列表顺序排列」的语义。
		foreach (string path in imagePaths)
		{
			if (System.Array.IndexOf(checkedPaths, path) >= 0)
			{
				selectedImages.Add(path);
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

		// 主列表与勾选列表在内存里；重新打开方案时为空，需要按已保存的参数重建，
		// 否则「自动切换/运行选中」都会退化成只用一条路径。
		EnsureListsRestored();

		// 取图列表：ExecuteType==2（运行选中）用勾选列表，否则用全部图片（原厂 SetParam/Process 的 ExecuteType 分支）。
		bool selectMode = IsSelectMode;
		System.Collections.Generic.List<string> activeImages = ActiveImages;
		if (activeImages.Count == 0)
		{
			throw new InvalidOperationException(selectMode ? "运行选中模式下没有勾选的图像" : "图像源没有已添加的本地图像");
		}

		// 原厂 Process：AutoPlay 为真且没有手动切图（NextImage/LastImage）时先前进一张再取图
		// （末尾回 0、-1 起于 0）；否则沿用当前游标，只有当前游标无效时才前进。
		int cursor = selectMode ? selectedCursor : imageCursor;
		bool autoPlay = string.Equals(Params["AutoPlay"], "True", StringComparison.OrdinalIgnoreCase);
		// 原厂 Process 在算完游标后把手动切图标志清 0（行 1140）：一次手动切换只影响紧接的这一次执行，
		// 下次执行恢复「AutoPlay 打开就前进一张」的自动轮换。
		bool manual = manualSwitch;
		manualSwitch = false;
		if ((autoPlay && !manual) || cursor < 0 || cursor >= activeImages.Count)
		{
			cursor = NextCursor(cursor, activeImages.Count);
		}
		if (selectMode)
		{
			selectedCursor = cursor;
		}
		else
		{
			imageCursor = cursor;
		}
		string path = activeImages[cursor];
		LogHelper.Info($"图像源执行: SourceType={sourceType}, 模式={(selectMode ? "运行选中" : "运行全部")}, AutoPlay={autoPlay}, 手动切图={manual}, 列表数={activeImages.Count}, 游标={cursor}, CurrentImagePath='{path}', 执行次数={ExecuteCount}");

		// 像素格式：1=MONO8 2=RGB24（原厂 PixelFormatEnum），默认值来自 ImageSourceAlgorithm.xml。
		int pixelFormat = int.Parse(Params["PixelFormat"]);
		ImageData image = ImageData.GetImageDataFromFileByWpf(path, 0, 0, pixelFormat == 1);
		if (image == null)
		{
			throw new InvalidOperationException($"读取图像失败或不是可解码图像:{path}");
		}
		// Mono8 输出端口只在 OutMono8 打开时才有值（原厂 Process 的每条取图分支都先判 OutMono8）。
		// 默认 OutMono8=False、且 PixelFormat=MONO8 时该开关在参数页被隐藏，下游应直接接 ImageData。
		bool outMono8 = string.Equals(Params["OutMono8"], "True", StringComparison.OrdinalIgnoreCase);
		// Mono8 通道：MONO8 模式主图本身即灰度，直接复用；RGB24 模式再解一次灰度图。
		ImageData mono8 = null;
		if (outMono8)
		{
			mono8 = pixelFormat == 1 ? image : ImageData.GetImageDataFromFileByWpf(path, 0, 0, true);
			if (mono8 == null)
			{
				throw new InvalidOperationException($"读取图像 Mono8 通道失败:{path}");
			}
		}

		SevIO imageDataPort = Outputs["ImageData"];
		if (imageDataPort == null)
		{
			throw new InvalidOperationException("模块缺少 ImageData 输出端口");
		}
		PublishOutputValue(imageDataPort.Children["Image"], new object[] { image });
		PublishOutputValue(imageDataPort.Children["Width"], new object[] { image.Width });
		PublishOutputValue(imageDataPort.Children["Height"], new object[] { image.Height });
		PublishOutputValue(imageDataPort.Children["PixelFormat"], new object[] { (int)image.DetailedPixelFormat });
		if (outMono8)
		{
			SevIO mono8Port = Outputs["ImageDataMono8"];
			if (mono8Port == null)
			{
				throw new InvalidOperationException("模块缺少 ImageDataMono8 输出端口");
			}
			PublishOutputValue(mono8Port.Children["ImageMono8"], new object[] { mono8 });
			PublishOutputValue(mono8Port.Children["WidthMono8"], new object[] { mono8.Width });
			PublishOutputValue(mono8Port.Children["HeightMono8"], new object[] { mono8.Height });
			PublishOutputValue(mono8Port.Children["PixelFormatMono8"], new object[] { (int)mono8.DetailedPixelFormat });
		}

		// 原厂 ImageSourceResult 的其余 6 项字段。本地图像模式每次执行算一帧，
		// 没有相机链路，丢帧/丢包/取图失败计数是本地模式的真实值（0），不是占位。
		// SNCode 原厂每取一张图自增 1，初值取 InitialSN（上限 100000），见 SetParam/Process 的 +0x3b0 分支。
		// CurImagePath / CurImageName 是 string 端口，按框架约定的 IMVS_MODULE_STRING_VALUE_EX 发布，
		// 显示层（图像列表选中索引、结果绑定）才读得到值。
		if (snCode == 0 && int.TryParse(Params["InitialSN"], out int initialSn))
		{
			snCode = initialSn;
		}
		snCode = Math.Min(snCode + 1, 100000);
		PublishStringOutputValue(Outputs["CurImagePath"], path);
		PublishStringOutputValue(Outputs["CurImageName"], Path.GetFileName(path));
		PublishOutputValue(Outputs["FrameNum"], new object[] { 1 });
		PublishOutputValue(Outputs["LostFrameCount"], new object[] { 0 });
		PublishOutputValue(Outputs["LostPacketCount"], new object[] { 0 });
		PublishOutputValue(Outputs["GetCameraFailCount"], new object[] { 0 });
		PublishOutputValue(Outputs["SNCode"], new object[] { snCode });

		lastResultSummary = $"{image.Width}x{image.Height} {Path.GetFileName(path)}";
	}

	/// <summary>
	/// 游标前进一张，到末尾回到 0（原厂前进函数：cursor+1，索引达到列表长度即归 0；-1 前进得 0）。
	/// </summary>
	private static int NextCursor(int cursor, int count)
	{
		int next = cursor + 1;
		return next >= count ? 0 : next;
	}

	/// <inheritdoc/>
	protected override string BuildResultSummary()
	{
		return lastResultSummary;
	}
}
