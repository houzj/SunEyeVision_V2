using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using HalconDotNet;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.ContourMatch;

/// <summary>
/// 按原厂方案里保存的模板数据重建形状模型。
///
/// 原厂方案（实测 <c>3333.sev</c> 的 <c>UiParamData/_0+0+ContourMatch</c>）把一个模板拆成三条界面条目：
/// <list type="bullet">
/// <item><c>SolModelFile_{i}_BasicData</c>：UTF-8 XML，含模板图尺寸、模板 ROI（<c>_ItemsData</c> 里的
/// <c>SevCoverRoiParameter</c>：OriginPoint / _width / _height / _Angle）与建模参数（金字塔、阈值、链长）；</item>
/// <item><c>SolModelFile_{i}_CurImageData</c>：模板图像原始像素，长度 = Width × Height（Gray8）；</item>
/// <item><c>SolModelFile_{i}_PointsData</c>：模板轮廓点（float x、float y + 8 字节保留），只用于显示；</item>
/// </list>
/// 平台装载把这三条按原始字节写进引擎界面参数表（<c>SevSolutionFileStore.RestoreModule</c>：
/// <c>module.UIParams[key] = Convert.FromBase64String(value)</c>），模块用 <c>UserData[key]</c> 直读。
/// 因此执行期可用「模板图 + ROI + 建模参数」按原厂训练窗同一映射重建形状模型，
/// 供后续执行复用；不写回 <c>CandidateData</c>，方案文件保持原样。
/// </summary>
internal static class ContourTemplateModelRebuilder
{
	private const string UiKeyPrefix = "SolModelFile_";

	/// <summary>
	/// 取缓存或重建指定槽位的模型字节；界面里没有该槽位的模板数据时返回 null（由调用方按「没有模型数据」处理）。
	/// </summary>
	public static byte[] BuildOrGet(SevModule module, IDictionary<int, byte[]> cache, int slot, int polarity)
	{
		if (cache.TryGetValue(slot, out byte[] cached))
		{
			return cached;
		}
		byte[] model = Build(module, slot, polarity);
		if (model != null)
		{
			cache[slot] = model;
		}
		return model;
	}

	/// <summary>用方案里的模板图 + 模板 ROI 建标准形状模型；缺数据返回 null。</summary>
	public static byte[] Build(SevModule module, int slot, int polarity)
	{
		string basicKey = UiKeyPrefix + slot.ToString(CultureInfo.InvariantCulture) + "_BasicData";
		string imageKey = UiKeyPrefix + slot.ToString(CultureInfo.InvariantCulture) + "_CurImageData";
		string pointsKey = UiKeyPrefix + slot.ToString(CultureInfo.InvariantCulture) + "_PointsData";
		byte[] basicValue = module.UserData[basicKey];
		if (basicValue == null || basicValue.Length == 0)
		{
			return null;
		}
		byte[] basicBytes = NormalizeXml(basicValue, basicKey, imageKey);

		XElement root = XDocument.Load(new MemoryStream(basicBytes, writable: false)).Root;
		if (root == null)
		{
			throw new InvalidDataException($"模板数据 {basicKey} 不是有效的 XML");
		}
		XElement imageInfo = root.Element("CurImageData");
		if (imageInfo == null)
		{
			throw new InvalidDataException($"模板数据 {basicKey} 缺少 CurImageData（模板图尺寸）");
		}
		int width = ParseInt(imageInfo.Element("Width"), "Width", basicKey);
		int height = ParseInt(imageInfo.Element("Height"), "Height", basicKey);
		string pixelFormat = imageInfo.Element("PixelFormat")?.Value ?? string.Empty;
		if (!string.Equals(pixelFormat, "Gray8", StringComparison.OrdinalIgnoreCase))
		{
			throw new NotSupportedException(
				$"模板数据 {basicKey} 的模板图格式是 {pixelFormat}，当前只支持 Gray8；请重新训练该模板");
		}

		byte[] imageValue = module.UserData[imageKey];
		byte[] pixels = NormalizePixels(imageValue, width * height, imageKey, pointsKey);

		TemplateRect roi = ReadTemplateRoi(root.Element("_ItemsData"), width, height, basicKey);
		using (HObject template = BuildTemplateRegion(pixels, width, height, roi))
		{
			return ContourMatchAlgorithm.CreateShapeModelFromTemplate(template, polarity);
		}
	}

	/// <summary>
	/// 界面参数值到 XML 字节：装载路径不同，值可能是 XML 原文，也可能是「原文 base64」。
	/// 文本形态的界面参数是把「键 + 四个点 + 无填充 base64 值」首尾相接，
	/// 因此值后面可能紧跟下一个键（<paramref name="nextKey"/>），先按已知键名裁掉再解码。
	/// 两种情况都认，其余按报错处理（不做猜测性解码）。
	/// </summary>
	private static byte[] NormalizeXml(byte[] value, string key, string nextKey)
	{
		byte[] text = StripUtf8Bom(value);
		if (text.Length > 0 && text[0] == (byte)'<')
		{
			return text;
		}
		string content = CutTrailingKey(Encoding.ASCII.GetString(text), nextKey);
		byte[] decoded = DecodeBase64(content, key);
		if (decoded.Length > 0 && StripUtf8Bom(decoded)[0] == (byte)'<')
		{
			return decoded;
		}
		throw new InvalidDataException(
			$"模板数据 {key} 既不是 XML 原文也不是 XML 的 base64（首字节 {text[0]:X2}，长度 {text.Length}）");
	}

	/// <summary>界面参数值到原始像素：可能是像素原文，也可能是像素 base64；长度必须正好等于 Width×Height。</summary>
	private static byte[] NormalizePixels(byte[] value, int expectedLength, string key, string nextKey)
	{
		if (value != null && value.Length == expectedLength)
		{
			return value;
		}
		if (value != null && value.Length > 0)
		{
			string content = CutTrailingKey(Encoding.ASCII.GetString(value), nextKey);
			byte[] decoded = DecodeBase64(content, key);
			if (decoded.Length == expectedLength)
			{
				return decoded;
			}
		}
		throw new InvalidDataException(
			$"模板数据 {key} 的像素长度不对：期望 {expectedLength}，实际 {(value == null ? 0 : value.Length)}（原文或 base64 均不匹配）");
	}

	/// <summary>
	/// 文本形态把值直接拼在下一个键前面（服务端回读时可能只带键名、也可能带键名后的四个点）；
	/// 按「已知下一个键名」裁掉尾部。值本身是 base64，不含该键名的可能性可忽略，
	/// 但为稳妥只裁「键名位于末尾，或键名后紧跟四个点」的位置。
	/// </summary>
	private static string CutTrailingKey(string content, string nextKey)
	{
		if (string.IsNullOrEmpty(nextKey))
		{
			return content;
		}
		int cut = content.IndexOf(nextKey, StringComparison.Ordinal);
		if (cut <= 0)
		{
			return content;
		}
		int after = cut + nextKey.Length;
		if (after == content.Length || content.Substring(after).StartsWith("....", StringComparison.Ordinal))
		{
			return content.Substring(0, cut);
		}
		return content;
	}

	/// <summary>无填充 base64 解码（文本形态存的值不带 '='）。</summary>
	private static byte[] DecodeBase64(string content, string key)
	{
		int pad = (4 - content.Length % 4) % 4;
		string padded = pad == 0 ? content : content + new string('=', pad);
		try
		{
			return Convert.FromBase64String(padded);
		}
		catch (FormatException ex)
		{
			throw new InvalidDataException(
				$"模板数据 {key} 不是有效的 base64（长度 {content.Length}，头 {Head(content)}，尾 {Tail(content)}）：{ex.Message}", ex);
		}
	}

	private static string Head(string content)
	{
		return content.Length <= 32 ? content : content.Substring(0, 32);
	}

	private static string Tail(string content)
	{
		return content.Length <= 32 ? content : content.Substring(content.Length - 32);
	}

	private static byte[] StripUtf8Bom(byte[] value)
	{
		if (value.Length >= 3 && value[0] == 0xEF && value[1] == 0xBB && value[2] == 0xBF)
		{
			byte[] result = new byte[value.Length - 3];
			Buffer.BlockCopy(value, 3, result, 0, result.Length);
			return result;
		}
		return value;
	}

	/// <summary>模板 ROI：界面里是 <c>SevCoverRoiParameter</c>（OriginPoint 左上角 + 宽高 + 角度）；缺省按整图。</summary>
	private static TemplateRect ReadTemplateRoi(XElement itemsData, int imageWidth, int imageHeight, string basicKey)
	{
		XElement cover = itemsData?.Elements().FirstOrDefault();
		if (cover == null)
		{
			return new TemplateRect { OriginX = 0, OriginY = 0, Width = imageWidth, Height = imageHeight, AngleDeg = 0 };
		}
		double originX = ParsePoint(cover.Element("_OriginPoint"), 0, basicKey);
		double originY = ParsePoint(cover.Element("_OriginPoint"), 1, basicKey);
		double width = ParseDouble(cover.Element("_width"), "_width", basicKey);
		double height = ParseDouble(cover.Element("_height"), "_height", basicKey);
		double angle = cover.Element("_Angle") == null ? 0 : ParseDouble(cover.Element("_Angle"), "_Angle", basicKey);
		if (width <= 0 || height <= 0 || originX < 0 || originY < 0
			|| originX + width > imageWidth + 0.5 || originY + height > imageHeight + 0.5)
		{
			throw new InvalidDataException(
				$"模板数据 {basicKey} 的模板 ROI 越界：origin=({originX},{originY}) size={width}×{height}，模板图 {imageWidth}×{imageHeight}");
		}
		return new TemplateRect { OriginX = originX, OriginY = originY, Width = width, Height = height, AngleDeg = angle };
	}

	/// <summary>模板图原始像素 → HALCON 图像，再按模板 ROI 裁剪出建模输入；调用方负责释放。</summary>
	private static HObject BuildTemplateRegion(byte[] pixels, int width, int height, TemplateRect roi)
	{
		System.Runtime.InteropServices.GCHandle handle = System.Runtime.InteropServices.GCHandle.Alloc(pixels, System.Runtime.InteropServices.GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject image, "byte", width, height, handle.AddrOfPinnedObject());
			HObject region = null;
			try
			{
				if (Math.Abs(roi.AngleDeg) < 1e-6
					&& Math.Abs(roi.OriginX) < 1e-6 && Math.Abs(roi.OriginY) < 1e-6
					&& Math.Abs(roi.Width - width) < 1e-6 && Math.Abs(roi.Height - height) < 1e-6)
				{
					return image;
				}
				double centerRow = roi.OriginY + roi.Height / 2.0;
				double centerColumn = roi.OriginX + roi.Width / 2.0;
				double phi = roi.AngleDeg * Math.PI / 180.0;
				HOperatorSet.GenRectangle2(out region, centerRow, centerColumn, phi, roi.Height / 2.0, roi.Width / 2.0);
				HOperatorSet.ReduceDomain(image, region, out HObject reduced);
				image.Dispose();
				return reduced;
			}
			finally
			{
				region?.Dispose();
			}
		}
		finally
		{
			handle.Free();
		}
	}

	private static double ParsePoint(XElement element, int index, string key)
	{
		if (element == null)
		{
			throw new InvalidDataException($"模板数据 {key} 缺少 _OriginPoint");
		}
		string[] parts = element.Value.Split(',');
		if (parts.Length < 2)
		{
			throw new InvalidDataException($"模板数据 {key} 的 _OriginPoint 格式无效：\"{element.Value}\"");
		}
		return double.Parse(parts[index], NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private static double ParseDouble(XElement element, string name, string key)
	{
		if (element == null)
		{
			throw new InvalidDataException($"模板数据 {key} 缺少 {name}");
		}
		return double.Parse(element.Value, NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private static int ParseInt(XElement element, string name, string key)
	{
		if (element == null)
		{
			throw new InvalidDataException($"模板数据 {key} 缺少 {name}");
		}
		return int.Parse(element.Value, NumberStyles.Integer, CultureInfo.InvariantCulture);
	}

	/// <summary>模板 ROI 的几何（图像坐标，度）。</summary>
	private struct TemplateRect
	{
		public double OriginX;
		public double OriginY;
		public double Width;
		public double Height;
		public double AngleDeg;
	}
}
