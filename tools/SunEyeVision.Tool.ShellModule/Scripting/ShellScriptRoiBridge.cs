using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.ShellModule.Scripting;

/// <summary>
/// 脚本 ROI 变量与模块组合端口之间的转换（原厂 Script.Methods 的 ROI 标量/数组语义）。
///
/// 取证：
/// - 原厂 <c>GenerateUserPropertyCs</c>（Script.Support.decompiled.cs:664-806）：属性类型映射
///   <c>roibox → RoiboxData</c>（标量）、<c>roibox[] → RoiboxData[]</c>、
///   <c>roiannulus → AnnulusData[]</c>、<c>roipolygon → PolygonData[]</c>、<c>point → PointData[]</c>、
///   <c>line → LineData[]</c>、<c>fixture → FixtureData[]</c>、<c>rect → RectData[]</c>、<c>ellipse → EllipseData[]</c>；
///   属性 getter/setter 走 <c>GetXxxArrayValue/SetXxxArrayValue</c>。
/// - 字段顺序按 <c>modules/Combination.xml</c> 的组合样式叶子顺序（与 VariableManager.SetVarPolygon 一致）。
/// - 多边形端口的 pointnumber 是「每个多边形的顶点数」，X/Y 是全部顶点拼接（VariableManager.cs:2769-2790）。
/// </summary>
internal static class ShellScriptRoiBridge
{
	private sealed class RoiSpec
	{
		internal Type DataType;

		internal bool IsScalar;

		internal (string Field, string Leaf)[] Fields;
	}

	private static readonly Dictionary<string, RoiSpec> Specs = new Dictionary<string, RoiSpec>(StringComparer.Ordinal)
	{
		["ROIBOX"] = new RoiSpec
		{
			DataType = typeof(RoiboxData),
			IsScalar = true,
			Fields = new[]
			{
				("CenterX", "roicenterx"),
				("CenterY", "roicentery"),
				("Width", "roiwidth"),
				("Height", "roiheight"),
				("Angle", "roiangle")
			}
		},
		["ANNULUS"] = new RoiSpec
		{
			DataType = typeof(AnnulusData),
			IsScalar = false,
			Fields = new[]
			{
				("CenterX", "DetectAnnulusCenterX"),
				("CenterY", "DetectAnnulusCenterY"),
				("InnerRadius", "DetectAnnulusInnerRadius"),
				("OuterRadius", "DetectAnnulusOuterRadius"),
				("StartAngle", "DetectAnnulusStartAngle"),
				("AngleExtend", "DetectAnnulusAngleExtend")
			}
		},
		["POINT"] = new RoiSpec
		{
			DataType = typeof(PointData),
			IsScalar = false,
			Fields = new[] { ("PointX", "pointx"), ("PointY", "pointy") }
		},
		["LINE"] = new RoiSpec
		{
			DataType = typeof(LineData),
			IsScalar = false,
			Fields = new[]
			{
				("StartPointX", "LineStartPointX"),
				("StartPointY", "LineStartPointY"),
				("EndPointX", "LineEndPointX"),
				("EndPointY", "LineEndPointY")
			}
		},
		["FIXTURE"] = new RoiSpec
		{
			DataType = typeof(FixtureData),
			IsScalar = false,
			Fields = new[]
			{
				("InitPointX", "initpointx"),
				("InitPointY", "initpointy"),
				("InitAngle", "initangle"),
				("InitScaleX", "initscalex"),
				("InitScaleY", "initscaley"),
				("RunPointX", "runpointx"),
				("RunPointY", "runpointy"),
				("RunAngle", "runalgle"),
				("RunScaleX", "runscalex"),
				("RunScaleY", "runscaley")
			}
		},
		["RECT"] = new RoiSpec
		{
			DataType = typeof(RectData),
			IsScalar = false,
			Fields = new[]
			{
				("CenterX", "rectx"),
				("CenterY", "recty"),
				("Width", "width"),
				("Height", "height")
			}
		},
		["ELLIPSE"] = new RoiSpec
		{
			DataType = typeof(EllipseData),
			IsScalar = false,
			Fields = new[]
			{
				("CenterX", "centerx"),
				("CenterY", "centery"),
				("MajorRadius", "majorradius"),
				("MinorRadius", "minorradius"),
				("Angle", "angle")
			}
		},
		["POLYGON"] = new RoiSpec
		{
			DataType = typeof(PolygonData),
			IsScalar = false,
			Fields = new (string, string)[0]
		}
	};

	internal static bool IsRoi(string valueType)
	{
		return !string.IsNullOrEmpty(valueType) && Specs.ContainsKey(valueType);
	}

	/// <summary>读 ROI 输入：标量返回数据类实例，数组返回数据类数组。</summary>
	internal static object Read(SevIO port, string valueType, uint executeCount)
	{
		if (string.Equals(valueType, "POLYGON", StringComparison.Ordinal))
		{
			return ReadPolygonArray(port, executeCount);
		}
		RoiSpec spec = Specs[valueType];
		List<SevIO> leaves = port.GetAllLeafIO();
		EnsureLeafCount(port, spec, leaves);
		if (spec.IsScalar)
		{
			return ReadElement(spec, leaves, executeCount, 0);
		}
		int count = leaves[0].GetValueCount();
		Array result = Array.CreateInstance(spec.DataType, count);
		for (int i = 0; i < count; i++)
		{
			result.SetValue(ReadElement(spec, leaves, executeCount, i), i);
		}
		return result;
	}

	/// <summary>写 ROI 输出：标量写单组叶子，数组按元素逐组写。</summary>
	internal static void Write(SevIO port, string valueType, object value, Action<SevIO, object[]> publish)
	{
		if (string.Equals(valueType, "POLYGON", StringComparison.Ordinal))
		{
			WritePolygonArray(port, value, publish);
			return;
		}
		RoiSpec spec = Specs[valueType];
		List<SevIO> leaves = port.GetAllLeafIO();
		EnsureLeafCount(port, spec, leaves);
		if (spec.IsScalar)
		{
			if (value is not Array)
			{
				WriteElement(spec, leaves, value, publish);
				return;
			}
			throw new InvalidOperationException($"ROI 端口 {port.Name}（{valueType}）收到数组值，但该类型是标量");
		}
		if (value is not Array array)
		{
			throw new InvalidOperationException($"ROI 端口 {port.Name}（{valueType}）需要数组值，实际 {value?.GetType().Name ?? "null"}");
		}
		for (int i = 0; i < array.Length; i++)
		{
			WriteElement(spec, leaves, array.GetValue(i), publish);
		}
	}

	private static object ReadElement(RoiSpec spec, List<SevIO> leaves, uint executeCount, int index)
	{
		object data = Activator.CreateInstance(spec.DataType);
		for (int i = 0; i < spec.Fields.Length; i++)
		{
			object raw = leaves[i].GetValue(executeCount, index);
			if (raw is null)
			{
				continue;
			}
			PropertyInfo property = spec.DataType.GetProperty(spec.Fields[i].Field);
			property.SetValue(data, Convert.ChangeType(raw, property.PropertyType, CultureInfo.InvariantCulture));
		}
		return data;
	}

	private static void WriteElement(RoiSpec spec, List<SevIO> leaves, object data, Action<SevIO, object[]> publish)
	{
		if (data is null)
		{
			throw new InvalidOperationException($"ROI 端口 {spec.DataType.Name} 收到空元素");
		}
		for (int i = 0; i < spec.Fields.Length; i++)
		{
			PropertyInfo property = spec.DataType.GetProperty(spec.Fields[i].Field);
			object raw = property.GetValue(data);
			publish(leaves[i], new[] { raw });
		}
	}

	private static object ReadPolygonArray(SevIO port, uint executeCount)
	{
		SevIO pointNumLeaf = RequireLeaf(port, "pointnumber");
		SevIO xLeaf = RequireLeaf(port, "pointx");
		SevIO yLeaf = RequireLeaf(port, "pointy");
		int count = pointNumLeaf.GetValueCount();
		PolygonData[] polygons = new PolygonData[count];
		int offset = 0;
		for (int i = 0; i < count; i++)
		{
			object rawNum = pointNumLeaf.GetValue(executeCount, i);
			int pointNum = rawNum is null ? 0 : Convert.ToInt32(rawNum, CultureInfo.InvariantCulture);
			if (pointNum <= 0)
			{
				throw new InvalidOperationException($"多边形端口 {port.Name} 的第 {i} 项顶点数为 {pointNum}，配置错误");
			}
			float[] xs = new float[pointNum];
			float[] ys = new float[pointNum];
			for (int k = 0; k < pointNum; k++)
			{
				xs[k] = ToSingle(xLeaf.GetValue(executeCount, offset + k));
				ys[k] = ToSingle(yLeaf.GetValue(executeCount, offset + k));
			}
			polygons[i] = new PolygonData
			{
				PointNum = pointNum,
				PointXArray = xs,
				PointYArray = ys
			};
			offset += pointNum;
		}
		return polygons;
	}

	private static void WritePolygonArray(SevIO port, object value, Action<SevIO, object[]> publish)
	{
		if (value is null)
		{
			throw new InvalidOperationException($"多边形端口 {port.Name} 没有可写值");
		}
		if (value is not Array array)
		{
			throw new InvalidOperationException($"多边形端口 {port.Name} 需要 PolygonData[]，实际 {value.GetType().Name}");
		}
		SevIO pointNumLeaf = RequireLeaf(port, "pointnumber");
		SevIO xLeaf = RequireLeaf(port, "pointx");
		SevIO yLeaf = RequireLeaf(port, "pointy");
		List<object> nums = new List<object>();
		List<object> xs = new List<object>();
		List<object> ys = new List<object>();
		for (int i = 0; i < array.Length; i++)
		{
			PolygonData polygon = array.GetValue(i) as PolygonData
				?? throw new InvalidOperationException($"多边形端口 {port.Name} 的第 {i} 项不是 PolygonData");
			int pointNum = polygon.PointNum;
			if (pointNum <= 0)
			{
				pointNum = polygon.PointXArray?.Length ?? 0;
			}
			if (polygon.PointXArray is null || polygon.PointYArray is null
				|| polygon.PointXArray.Length < pointNum || polygon.PointYArray.Length < pointNum)
			{
				throw new InvalidOperationException(
					$"多边形端口 {port.Name} 的第 {i} 项顶点数 {pointNum} 与 X/Y 数组长度不一致");
			}
			nums.Add(pointNum);
			for (int k = 0; k < pointNum; k++)
			{
				xs.Add(polygon.PointXArray[k]);
				ys.Add(polygon.PointYArray[k]);
			}
		}
		publish(pointNumLeaf, nums.ToArray());
		publish(xLeaf, xs.ToArray());
		publish(yLeaf, ys.ToArray());
	}

	private static SevIO RequireLeaf(SevIO port, string leaf)
	{
		foreach (SevIO candidate in port.GetAllLeafIO())
		{
			if (string.Equals(candidate.Name, leaf, StringComparison.Ordinal))
			{
				return candidate;
			}
		}
		throw new InvalidOperationException(
			$"多边形端口 {port.Name} 缺少叶子 {leaf}：实际叶子为 {string.Join(",", port.GetAllLeafIO().ConvertAll(p => p.Name))}");
	}

	private static void EnsureLeafCount(SevIO port, RoiSpec spec, List<SevIO> leaves)
	{
		if (leaves.Count != spec.Fields.Length)
		{
			throw new InvalidOperationException(
				$"ROI 端口 {port.Name}（{spec.DataType.Name}）叶子数量 {leaves.Count} 与字段表 {spec.Fields.Length} 不一致");
		}
	}

	private static float ToSingle(object raw)
	{
		return raw is null ? 0f : Convert.ToSingle(raw, CultureInfo.InvariantCulture);
	}
}
