using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Data.Common;

namespace SunEyeVision.Tool.SaveImage;

/// <summary>
/// 输出图像模块（原厂 Collection/SaveImage）。
///
/// 端口与参数声明沿用原厂包（SaveImage.xml / SaveImageAlgorithm.xml / SaveImageAlgorithmTab.xml / SaveImageDisplay.xml）。
/// 已迁移：本地保存链——条件存图（ALL/OK/NG/NONE）、OK/NG/基础三段目录、按日期生成子目录、
/// 名称段与后缀（序号/时间两档）、扩展名（BMP/JPEG/PNG）、JPEG 压缩率、渲染图叠加（订阅模块图形 + 本文文字）、
/// 保存前磁盘空间检查（ImageSaveType=NoSave）、输出回写（ModuStatus 与四个路径/名称端口）。
/// 未迁移：FTP 传输（原厂交共享库 SIL_IO_SetFtpInfo，本方无该运行时）、BigFile 通道（SIL_GetSaveBigFile 未接入）、
/// 调试信息（InDebugInfo/DebugInfoSave/CodingFormat 无执行链消费证据）、按天清理与缓存释放（原点仅注册参数）。
/// 执行到未迁移分支时报错或如实空实现，不静默降级。
///
/// 执行侧证据：原生 SaveImage.dll（SHA256 42c78862…）
///   Process             @0x1800336b0  参数校验后 ModuStatus=1（:145），取输入/处理失败置 0（:341）
///   GetProcessInput     @0x180037540  OutputEnable/RenderImgEnable 时采集文字与图形（:70-96）
///   GetProcessText      @0x180038df0  TextContent/TextPositionX/TextPositionY 与坐标钳制
///   GetProcessGraphic   @0x180037d80  GraphRateType 缩放、CharacterSize/TextColor、text 渲染指令
///   Prepare             @0x180039da0  条件判定与路径槽位（:113-158）；GenerateDir 追加 YYYYMM\YYYYMMDD（:236-252、:546-558）；
///                                     原图名称 = 名称基+段+后缀+扩展名（:351-368）；渲染图同构（:522-558）
///   PrepareImageSuffix  @0x18003b0d0  后缀类型 0=序号（"_"+递增计数，按 原图|渲染 × OK/NG/基础 独立）、1=时间、其他=空
///   SaveImage           @0x18003d440  ImageSaveType=NoSave 时按 DiskFreespace/DiskUnit 校验剩余空间（:37-66）
///   GetSaveImageParam   @0x1800393d0  名称基取自输入端口 InOriginImageName（:120-130）/InRenderImageName
///   SetProcessOutput    @0x180039740  ModuStatus==1 时回写 OriginImageSavePath/OriginImageName/RenderImageSavePath/RenderImageName
///   常量：0x357c1c="_"、0x35866c="_OK"、0x358670="_NG"、0x358674=".jpg"、0x35867c=".bmp"、0x358684=".png"、0x355c54="\"
///   写盘与编码在共享库 PublicFile/x64/SaveImageTool.dll（SIL_*）；本模块只组装路径与名称，落盘调本方 ImageSaveOpenCvHelper。
/// </summary>
public class SaveImageModule : SevModule
{
	/// <summary>序号后缀的计数器：按「原图|渲染 × 路径槽位」各自独立累加（原厂 0x18003b0d0:89-90 按路径参数键取计数）。</summary>
	private readonly Dictionary<string, int> _sequenceCounters = new Dictionary<string, int>();

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public SaveImageModule(object param)
		: base(param, "SaveImage")
	{
	}

	public override void ExecuteModule()
	{
		EnsureUnsupportedFeaturesIdle();
		ImageData image = ReadInputImage();
		int trigger = ReadIntInput("InImageSaveTriggerName");
		string originNameBase = ReadStringInput("InOriginImageName");
		string renderNameBase = ReadStringInput("InRenderImageName");

		bool conditionPass = SaveImageNaming.ResolveCondition(
			ReadBool("ImageSaveTrigger"),
			ReadInt("ImageSaveCondition"),
			trigger,
			out int slot);

		bool totalEnable = ReadBool("SaveImageEnable");
		bool saveOrigin = conditionPass && totalEnable && ReadBool("OriginImgEnable");
		bool saveRender = conditionPass && totalEnable && ReadBool("RenderImgEnable");

		bool generateDir = ReadBool("GenerateDir");
		string extension = SaveImageNaming.BuildExtension(ReadInt("ImageType"));
		DateTime now = DateTime.Now;

		try
		{
			if (saveOrigin)
			{
				string suffix = NextSuffix("OriginImgSuffix", "OriginImgSuffixFormat", slot, isOrigin: true, now);
				SaveToDirectory(
					ReadParam(SaveImageNaming.SelectPathKey(slot, "OriginImgPath", "OriginOKPath", "OriginNGPath")),
					SaveImageNaming.BuildFileName(originNameBase, slot, suffix, extension),
					image,
					generateDir,
					extension,
					now,
					"OriginImageSavePath",
					"OriginImageName",
					null);
			}

			if (saveRender)
			{
				string suffix = NextSuffix("RenderImgSuffix", "RenderImgSuffixFormat", slot, isOrigin: false, now);
				List<object> shapes = SaveImageRenderOverlay.Collect(Root, ReadOptionalParam("InfoConfig"), ReadOptionalParam("SetSaveStatus"));
				shapes.AddRange(SaveImageTextOverlay.Collect(
					this,
					image.Width,
					image.Height,
					ReadFloat("CharacterSize"),
					ReadInt("GraphRateType"),
					ReadFloat("FontSizeRate"),
					ReadParam("TextColor")));
				SaveToDirectory(
					ReadParam(SaveImageNaming.SelectPathKey(slot, "RenderImgPath", "RenderOKPath", "RenderNGPath")),
					SaveImageNaming.BuildFileName(renderNameBase, slot, suffix, extension),
					image,
					generateDir,
					extension,
					now,
					"RenderImageSavePath",
					"RenderImageName",
					shapes);
			}

			PublishImage(image);
			PublishInt("ModuStatus", 1);
		}
		catch
		{
			PublishInt("ModuStatus", 0);
			throw;
		}
	}

	/// <summary>
	/// 未迁移能力的前置拦截：FTP 传输依赖原厂共享库运行时（SIL_IO_SetFtpInfo），本运行时没有对应实现，
	/// 用户一旦启用就直接报错，避免"本地存盘成功但文件没有上传"的静默降级。
	/// 证据：FTP 调用点 save/18003dc60:1040（SIL_SetParam 分支内，参数键命中后交 SIL_IO_SetFtpInfo）。
	/// </summary>
	private void EnsureUnsupportedFeaturesIdle()
	{
		if (ReadBool("FTPEnable"))
		{
			throw new NotSupportedException(
				"输出图像 FTP 传输依赖原厂共享库运行时 SIL_IO_SetFtpInfo，本运行时未接入；请关闭 FTPEnable");
		}
		if (ReadBool("ConnectEnable"))
		{
			throw new NotSupportedException(
				"输出图像 FTP 连接依赖原厂共享库运行时，本运行时未接入；请关闭 ConnectEnable");
		}
	}

	/// <summary>按「原图|渲染 × 路径槽位」取下一个序号并生成后缀（原厂 PrepareImageSuffix 0x18003b0d0）。</summary>
	private string NextSuffix(string suffixKey, string formatKey, int slot, bool isOrigin, DateTime now)
	{
		int suffixType = ReadInt(suffixKey);
		int sequence = 0;
		if (suffixType == SaveImageNaming.SuffixIndex)
		{
			string counterKey = (isOrigin ? "Origin" : "Render") + "|" + slot.ToString(CultureInfo.InvariantCulture);
			_sequenceCounters.TryGetValue(counterKey, out sequence);
			sequence++;
			_sequenceCounters[counterKey] = sequence;
		}
		return SaveImageNaming.BuildSuffix(suffixType, ReadInt(formatKey), sequence, now);
	}

	/// <summary>
	/// 组装目录并落盘：GenerateDir=True 时追加 YYYYMM\YYYYMMDD（原厂 strftime 0x18003c070:40-50，
	/// 拼接与建目录 0x180039da0:236-252、310），保存后回写目录与文件名两个输出端口。
	/// shapes 非空时按图形叠加保存（渲染图），否则保存原图。
	/// </summary>
	private void SaveToDirectory(
		string baseDirectory,
		string fileName,
		ImageData image,
		bool generateDir,
		string extension,
		DateTime now,
		string savePathPort,
		string saveNamePort,
		List<object> shapes)
	{
		string directory = SaveImageNaming.BuildDirectory(baseDirectory, generateDir, now);
		Directory.CreateDirectory(directory);
		EnsureDiskSpace(directory);
		string fullPath = Path.Combine(directory, fileName);
		int jpgQuality = string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase)
			? ReadInt("ImageCompressionRation")
			: 0;
		if (shapes != null && shapes.Count > 0)
		{
			ImageSaveOpenCvHelper.SaveRoiImageSyn(fullPath, image, shapes, null, jpgQuality);
		}
		else
		{
			ImageSaveOpenCvHelper.SaveRawImageSyn(fullPath, image, jpgQuality);
		}

		PublishString(savePathPort, directory);
		PublishString(saveNamePort, fileName);
	}

	/// <summary>
	/// 保存前的磁盘空间检查（原厂 SaveImageModule::SaveImage 0x18003d440:37-66）：
	/// ImageSaveType=NoSave(1) 时要求目标盘剩余空间不小于 DiskFreespace（按 DiskUnit 换算），
	/// 不足返回 0xE000020C；OverWrite(0) 不做检查。
	/// </summary>
	private void EnsureDiskSpace(string directory)
	{
		if (ReadInt("ImageSaveType") != SaveImageNaming.SaveTypeNoSave)
		{
			return;
		}
		long required = SaveImageNaming.RequiredFreeBytes(ReadInt("DiskFreespace"), ReadInt("DiskUnit"));
		string root = Path.GetPathRoot(Path.GetFullPath(directory));
		if (string.IsNullOrEmpty(root))
		{
			throw new InvalidOperationException($"输出图像无法确定保存目录所在磁盘：{directory}");
		}
		long available = new DriveInfo(root).AvailableFreeSpace;
		if (available < required)
		{
			throw new IOException(
				$"输出图像保存目录所在磁盘空间不足（0x{SaveImageNaming.DiskFullErrorCode:X8}）："
				+ $"目录={directory}，剩余={available} 字节，要求={required} 字节"
				+ "（ImageSaveType=NoSave 时按 DiskFreespace/DiskUnit 校验）");
		}
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"];
		SevIO imageItem = port?.Children["InImage"];
		if (imageItem == null)
		{
			throw new InvalidOperationException("输出图像缺少输入端口 InputImage.InImage（检查 SaveImage.xml 声明）");
		}
		ImageData image = imageItem.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("输出图像输入 InputImage.InImage 本次执行无值（先连好图像源或检查上游输出）");
		}
		return image;
	}

	/// <summary>可选输入端口取 int；未连接按 0（原厂 VM_M_GetInt 缺省 0，InImageSaveTriggerName IsForce=false）。</summary>
	private int ReadIntInput(string portName)
	{
		SevIO port = Inputs[portName];
		object value = port?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return 0;
		}
		return (int)Math.Round(Convert.ToDouble(value, CultureInfo.InvariantCulture));
	}

	/// <summary>可选输入端口取 string；未连接按空（InOriginImageName/InRenderImageName IsForce=false）。</summary>
	private string ReadStringInput(string portName)
	{
		SevIO port = Inputs[portName];
		object value = port?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return string.Empty;
		}
		return value as string ?? value.ToString();
	}

	private void PublishImage(ImageData image)
	{
		SevIO port = Outputs["OutputImage"];
		if (port == null)
		{
			throw new InvalidOperationException("输出图像缺少输出端口 OutputImage");
		}
		PublishOutputValue(port.Children["OutImage"], new object[] { image });
		PublishOutputValue(port.Children["OutImageWidth"], new object[] { image.Width });
		PublishOutputValue(port.Children["OutImageHeight"], new object[] { image.Height });
		PublishOutputValue(port.Children["OutImagePixelFormat"], new object[] { ReadInputPixelFormat() });
	}

	/// <summary>输出像素格式沿用输入 InputImage.InImagePixelFormat（原厂 SetProcessOutput 回写 OutImage*）。</summary>
	private int ReadInputPixelFormat()
	{
		SevIO item = Inputs["InputImage"]?.Children["InImagePixelFormat"];
		object value = item?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException("输出图像缺少输入 InputImage.InImagePixelFormat（检查 SaveImage.xml 的组合声明）");
		}
		return (int)Math.Round(Convert.ToDouble(value, CultureInfo.InvariantCulture));
	}

	private void PublishInt(string portName, int value)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"输出图像缺少输出端口 {portName}");
		}
		PublishOutputValue(port, new object[] { value });
	}

	private void PublishString(string portName, string value)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"输出图像缺少输出端口 {portName}");
		}
		PublishOutputValue(port, new object[] { value });
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ParseDouble(ReadParam(key), key));
	}

	private float ReadFloat(string key)
	{
		return (float)ParseDouble(ReadParam(key), key);
	}

	private bool ReadBool(string key)
	{
		string text = ReadParam(key);
		if (bool.TryParse(text, out bool value))
		{
			return value;
		}
		throw new InvalidOperationException($"输出图像参数 {key} 取值无法解析为布尔：{text}");
	}

	private string ReadParam(string key)
	{
		if (!TryGetParam(key, out string value) || string.IsNullOrWhiteSpace(value))
		{
			throw new InvalidOperationException($"输出图像缺少参数 {key}（检查 SaveImageAlgorithm.xml 声明）");
		}
		return value.Trim();
	}

	/// <summary>可选参数：未订阅任何模块时 InfoConfig 为空（参数页 AddList_SaveImage 不写值）。</summary>
	private string ReadOptionalParam(string key)
	{
		return TryGetParam(key, out string value) ? value : string.Empty;
	}

	private static double ParseDouble(string text, string key)
	{
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"输出图像参数 {key} 取值无法解析为数值：{text}");
		}
		return value;
	}
}
