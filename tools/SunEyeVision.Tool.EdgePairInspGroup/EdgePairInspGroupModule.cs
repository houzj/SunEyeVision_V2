using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;
using CircleEdgePairInspTypes = SunEyeVision.Tool.CircleEdgePairInsp;
using LineEdgePairInspTypes = SunEyeVision.Tool.LineEdgePairInsp;

namespace SunEyeVision.Tool.EdgePairInspGroup;

/// <summary>
/// 边缘对组合缺陷检测（原厂 DefectDetection/IMVSEdgePairInspGroupModu）。
///
/// 定性：原厂托管类 <c>IMVSEdgePairInspGroupModuTool : VmModule</c>（反编译 IMVSEdgePairInspGroupModuCs:80），
/// 不是 <c>VmModuleSet</c>；<c>IsContainsModel/IsDynamicModu/IsImportProcess</c> 全为 true（:109-113）。
/// 参数页用 <c>AddList_EdgeInspGroup</c>（AlgorithmTab.xml:35）承载两类子项：
/// <c>LinePairIns</c>（:39，直线对边缘检测）/ <c>CirclePairIns</c>（:1257，圆弧对边缘检测）。
/// 组级参数只有 <c>MidPointEnable</c>（Algorithm.xml:1-6，AlgorithmTab.xml:22-30，默认 False）。
/// 执行时逐子项复用已交付的 IMVSLineEdgePairInspModu / IMVSCircleEdgePairInspModu 算法，按列表顺序合并输出。
/// 模型：原厂直接存取二进制参数 <c>ModelData</c>（Cs:145-170），本类沿用同一键名做原样往返。
/// </summary>
public class EdgePairInspGroupModule : SevModule
{
	public EdgePairInspGroupModule(object param)
		: base(param, "IMVSEdgePairInspGroupModu")
	{
	}

	/// <summary>原厂 <c>IsContainsModel = true</c>（Cs:109）。</summary>
	public override bool IsContainsModel => true;

	/// <summary>原厂 <c>IsDynamicModu = true</c>（Cs:111）。</summary>
	public override bool IsDynamicModu => true;

	/// <summary>原厂 <c>IsImportProcess = true</c>（Cs:113）。</summary>
	public override bool IsImportProcess => true;

	/// <summary>
	/// 原厂 <c>ImportProcess</c>（Cs:175-196）把圆弧子项的 <c>InputCircle</c> 输入改名成 <c>InputAnnulus</c>。
	/// 本仓参数页按 <c>ModuleParamRoot</c> 直接建 <c>InputAnnulus</c>（AlgorithmTab.xml:2385-2434），无改名对象；
	/// 保留空实现以对齐接口。
	/// </summary>
	public override void ImportProcess()
	{
	}

	/// <summary>参数页列表命令 → 字符串表规范化（同 EdgeInspGroupModule.OnBinaryParamChanged）。</summary>
	protected override void OnBinaryParamChanged(string key)
	{
		if (!string.Equals(key, EdgePairInspGroupParam.GroupListKey, StringComparison.Ordinal))
		{
			return;
		}
		if (!TryGetBinaryParam(key, out byte[] data) || data == null || data.Length == 0)
		{
			return;
		}
		string command = DecodeText(data);
		if (string.IsNullOrWhiteSpace(command))
		{
			return;
		}
		string current = TryGetParamOrNull(EdgePairInspGroupParam.GroupListKey) ?? string.Empty;
		List<string> names = EdgePairInspGroupParam.ApplyListCommand(current, command);
		string normalized = string.Join(" ", names);
		SetParamValue(EdgePairInspGroupParam.GroupListKey, normalized);
		SetBinaryParamValue(EdgePairInspGroupParam.GroupListKey, EncodeText(normalized));
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		string listValue = ReadGroupListValue();
		List<EdgePairInspGroupSubItemRef> references = EdgePairInspGroupParam.RequireSubItems(listValue);
		bool midPointEnable = EdgePairInspGroupParam.ReadMidPointEnable(TryGetParamOrNull);

		var outcomes = new List<EdgePairInspGroupItemOutcome>(references.Count);
		foreach (EdgePairInspGroupSubItemRef reference in references)
		{
			EdgePairInspGroupItem item = EdgePairInspGroupParam.ReadItem(reference, TryGetParamOrNull,
				TryGetBinaryParamOrNull, ReadPortDouble, image.Width, image.Height);
			if (reference.Template == EdgePairInspGroupTemplate.LinePairIns)
			{
				LineEdgePairInspTypes.LineEdgePairInspResultData result = LineEdgePairInspTypes.LineEdgePairInspAlgorithm.Run(
					image, item.StandardLine1, item.StandardLine2, item.Roi, item.LineOptions);
				outcomes.Add(EdgePairInspGroupAggregator.FromLine(reference, result, midPointEnable));
			}
			else
			{
				CircleEdgePairInspTypes.CircleEdgePairInspResultData result = CircleEdgePairInspTypes.CircleEdgePairInspAlgorithm.Run(
					image, item.StandardAnnulus1, item.StandardAnnulus2, item.RoiAnnulus, item.CircleOptions);
				outcomes.Add(EdgePairInspGroupAggregator.FromCircle(reference, result, midPointEnable));
			}
		}
		EdgePairInspGroupAggregate aggregate = EdgePairInspGroupAggregator.Merge(outcomes);

		PublishResult(aggregate);
	}

	/// <summary>输入图像：端口 <c>InputImage/InImage</c>（IMVSEdgePairInspGroupModu.xml:31-38）。</summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"边缘对组合缺陷检测缺少输入端口 InputImage（检查 IMVSEdgePairInspGroupModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"边缘对组合缺陷检测缺少输入端口 InputImage/InImage（检查 IMVSEdgePairInspGroupModu.xml 声明）");
		object raw = leaf.GetValue(ExecuteCount, 0);
		if (raw is ImageData direct && direct.ImageBuffer != null && direct.Width > 0 && direct.Height > 0)
		{
			return direct;
		}
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			byte[] buffer = chunk.GetData();
			int width = ReadLeafInt("InputImage", "InImageWidth");
			int height = ReadLeafInt("InputImage", "InImageHeight");
			int pixelFormat = ReadLeafInt("InputImage", "InImagePixelFormat");
			if (buffer == null || buffer.Length == 0 || width <= 0 || height <= 0)
			{
				throw new InvalidOperationException(
					$"边缘对组合缺陷检测未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
					$"尺寸={width}x{height}，像素格式={pixelFormat}");
			}
			return new ImageData
			{
				ImageBuffer = buffer,
				Size = buffer.Length,
				Width = width,
				Height = height,
				PixelFormat = ImageData.GetPixelFormatByProtocol((uint)pixelFormat),
				DetailedPixelFormat = (uint)pixelFormat
			};
		}
		throw new InvalidOperationException(
			$"边缘对组合缺陷检测未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private string TryGetParamOrNull(string key)
	{
		return TryGetParam(key, out string value) ? value : null;
	}

	private byte[] TryGetBinaryParamOrNull(string key)
	{
		return TryGetBinaryParam(key, out byte[] value) ? value : null;
	}

	/// <summary>
	/// 动态输入端口值（AddList_EdgeInspGroup.AddIo:221-239 建的 <c>&lt;参数名&gt;_&lt;Hash&gt;</c>）。
	/// 只读已连上游的端口（<c>RelateIO != null</c>，与 LineFindGroupModule.ReadInheritedRoi:172-179 同口径）；
	/// 端口存在但未连接时值是 0，直接取会把参数页填写的 ROI 覆盖成 0。
	/// </summary>
	private double? ReadPortDouble(string key)
	{
		SevIO port = Inputs[key];
		if (port == null || port.RelateIO == null)
		{
			return null;
		}
		object value = port.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return null;
		}
		try
		{
			return Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private string ReadGroupListValue()
	{
		string text = TryGetParamOrNull(EdgePairInspGroupParam.GroupListKey);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		if (TryGetBinaryParam(EdgePairInspGroupParam.GroupListKey, out byte[] data) && data != null && data.Length > 0)
		{
			string binaryText = DecodeText(data);
			if (!binaryText.StartsWith("Add:", StringComparison.Ordinal)
				&& !binaryText.StartsWith("Delete:", StringComparison.Ordinal))
			{
				return binaryText;
			}
		}
		return null;
	}

	private static string DecodeText(byte[] data)
	{
		return Encoding.UTF8.GetString(data).TrimEnd('\0');
	}

	private static byte[] EncodeText(string value)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		byte[] padded = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, padded, 0, bytes.Length);
		return padded;
	}

	/// <summary>按 IMVSEdgePairInspGroupModu.xml:63-236 的输出逐项回填（ModuStatus/ModuRunTime 由执行引擎统一上报）。</summary>
	private void PublishResult(EdgePairInspGroupAggregate aggregate)
	{
		PublishOutputValue(RequireOutput("FlawNum"), new object[] { aggregate.Defects.Count });

		SevIO flawRect = RequireOutput("FlawRect");
		PublishOutputValue(Child(flawRect, "FlawCenterX"), Floats(aggregate.Defects, defect => defect.CenterX));
		PublishOutputValue(Child(flawRect, "FlawCenterY"), Floats(aggregate.Defects, defect => defect.CenterY));
		PublishOutputValue(Child(flawRect, "FlawWidth"), Floats(aggregate.Defects, defect => defect.Width));
		PublishOutputValue(Child(flawRect, "FlawHeight"), Floats(aggregate.Defects, defect => defect.Height));
		PublishOutputValue(Child(flawRect, "FlawAngle"), Floats(aggregate.Defects, defect => defect.AngleDeg));

		PublishOutputValue(RequireOutput("DefectSize"), Floats(aggregate.Defects, defect => defect.Length));
		PublishOutputValue(RequireOutput("DefectArea"), Floats(aggregate.Defects, defect => defect.Area));
		PublishOutputValue(RequireOutput("CaliperStart"), Ints(aggregate.Defects, defect => defect.CaliperStart));
		PublishOutputValue(RequireOutput("CaliperEnd"), Ints(aggregate.Defects, defect => defect.CaliperEnd));
		PublishOutputValue(RequireOutput("DefectType"), Ints(aggregate.Defects, defect => defect.DefectType));

		SevIO edge0 = RequireOutput("Edge0Point");
		PublishOutputValue(Child(edge0, "Edge0PointX"), Floats(aggregate.Edges, edge => edge.X0));
		PublishOutputValue(Child(edge0, "Edge0PointY"), Floats(aggregate.Edges, edge => edge.Y0));
		PublishOutputValue(RequireOutput("Edge0PointStatus"), Ints(aggregate.Edges, edge => edge.Status0));
		PublishOutputValue(RequireOutput("Edge0PointNum"), new object[] { aggregate.Edges.Count });

		SevIO edge1 = RequireOutput("Edge1Point");
		PublishOutputValue(Child(edge1, "Edge1PointX"), Floats(aggregate.Edges, edge => edge.X1));
		PublishOutputValue(Child(edge1, "Edge1PointY"), Floats(aggregate.Edges, edge => edge.Y1));
		PublishOutputValue(RequireOutput("Edge1PointStatus"), Ints(aggregate.Edges, edge => edge.Status1));
		PublishOutputValue(RequireOutput("Edge1PointNum"), new object[] { aggregate.Edges.Count });

		SevIO middlePoint = RequireOutput("EdgeMiddlePoint");
		PublishOutputValue(Child(middlePoint, "EdgeMiddlePointX"), Floats(aggregate.MiddlePoints, point => point.X));
		PublishOutputValue(Child(middlePoint, "EdgeMiddlePointY"), Floats(aggregate.MiddlePoints, point => point.Y));
		PublishOutputValue(RequireOutput("EdgeMiddlePointStatus"), Ints(aggregate.MiddlePoints, point => point.Status));
		PublishOutputValue(RequireOutput("EdgeMidPointNum"), new object[] { aggregate.MiddlePoints.Count });

		SevIO caliperPoint = RequireOutput("Caliper Point");
		PublishOutputValue(Child(caliperPoint, "CalipIdeaPointX"),
			Floats(aggregate.CaliperPoints, point => point.X));
		PublishOutputValue(Child(caliperPoint, "CalipIdeaPointY"),
			Floats(aggregate.CaliperPoints, point => point.Y));
		PublishOutputValue(RequireOutput("CalipIdeaPointStatus"),
			Ints(aggregate.CaliperPoints, point => point.Status));
		PublishOutputValue(RequireOutput("CalipIdeaPointNum"), new object[] { aggregate.CaliperPoints.Count });

		SevIO standardCircle = RequireOutput("StandardCircle");
		PublishOutputValue(Child(standardCircle, "StandardCircleRadius"),
			Floats(aggregate.Circles, circle => circle.Radius));
		PublishOutputValue(Child(standardCircle, "StandardCircleCenterX"),
			Floats(aggregate.Circles, circle => circle.CenterX));
		PublishOutputValue(Child(standardCircle, "StandardCircleCenterY"),
			Floats(aggregate.Circles, circle => circle.CenterY));

		SevIO standardAnnulus = RequireOutput("StandardAnnulus");
		PublishOutputValue(Child(standardAnnulus, "StandardAnnulusCenterX"),
			Floats(aggregate.Annuli, annulus => annulus.CenterX));
		PublishOutputValue(Child(standardAnnulus, "StandardAnnulusCenterY"),
			Floats(aggregate.Annuli, annulus => annulus.CenterY));
		PublishOutputValue(Child(standardAnnulus, "StandardAnnulusInnerRadius"),
			Floats(aggregate.Annuli, annulus => annulus.InnerRadius));
		PublishOutputValue(Child(standardAnnulus, "StandardAnnulusOuterRadius"),
			Floats(aggregate.Annuli, annulus => annulus.OuterRadius));
		PublishOutputValue(Child(standardAnnulus, "StandardAnnulusStartAngle"),
			Floats(aggregate.Annuli, annulus => annulus.StartAngleDeg));
		PublishOutputValue(Child(standardAnnulus, "StandardAnnulusAngleExtend"),
			Floats(aggregate.Annuli, annulus => annulus.AngleExtentDeg));

		SevIO standardLine = RequireOutput("StandardLine");
		PublishOutputValue(Child(standardLine, "StandardLinePointStartX"), Floats(aggregate.Lines, line => line.StartX));
		PublishOutputValue(Child(standardLine, "StandardLinePointStartY"), Floats(aggregate.Lines, line => line.StartY));
		PublishOutputValue(Child(standardLine, "StandardLinePointEndX"), Floats(aggregate.Lines, line => line.EndX));
		PublishOutputValue(Child(standardLine, "StandardLinePointEndY"), Floats(aggregate.Lines, line => line.EndY));
		PublishOutputValue(RequireOutput("StandardLineAngle"), Floats(aggregate.Lines, line => line.AngleDeg));

		SevIO generalInfo = RequireOutput("DefectGeneralInfo");
		PublishOutputValue(Child(generalInfo, "MinWidth"), Floats(aggregate.Statistics, item => item.MinWidth));
		PublishOutputValue(Child(generalInfo, "MaxWidth"), Floats(aggregate.Statistics, item => item.MaxWidth));
		PublishOutputValue(Child(generalInfo, "AverageWidth"), Floats(aggregate.Statistics, item => item.AverageWidth));
		PublishOutputValue(Child(generalInfo, "ApproximateArea"),
			Floats(aggregate.Statistics, item => item.ApproximateArea));
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"边缘对组合缺陷检测缺少输出端口 {portName}（检查 IMVSEdgePairInspGroupModu.xml 声明）");
	}

	/// <summary>取输出端口的叶子节点（名字索引走模块级 allIos 平表，见 SevIOCollection.GetIO:68-89）。</summary>
	private SevIO Child(SevIO parent, string leafName)
	{
		return parent.Children[leafName] ?? throw new InvalidOperationException(
			$"边缘对组合缺陷检测输出端口 {parent.Name} 缺少叶子 {leafName}（检查 IMVSEdgePairInspGroupModu.xml 声明）");
	}

	private static object[] Floats<T>(IReadOnlyList<T> values, Func<T, double> selector)
	{
		var payload = new object[values.Count];
		for (int index = 0; index < values.Count; index++)
		{
			payload[index] = (float)selector(values[index]);
		}
		return payload;
	}

	private static object[] Ints<T>(IReadOnlyList<T> values, Func<T, int> selector)
	{
		var payload = new object[values.Count];
		for (int index = 0; index < values.Count; index++)
		{
			payload[index] = selector(values[index]);
		}
		return payload;
	}
}
