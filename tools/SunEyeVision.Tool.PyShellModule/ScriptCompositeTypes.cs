using System;
using System.Collections.Generic;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.PyShellModule;

/// <summary>
/// 脚本组合类型变量的字段桥（Python 数据类字段 ↔ 模块端口叶子参数）。
///
/// 叶子名取自原厂 <c>Logic/PyShellModule/libShTool.pyd</c> 内置的字段表（同一份字符串表同时用于
/// 模块变量与全局变量），顺序即原厂结构顺序：
///
///     IMAGE      Image / ImageWidth / ImageHeight / ImagePixelFormat
///     ROIBOX     roicenterx / roicentery / roiwidth / roiheight / roiangle
///     CIRCLE     radius / centerx / centery
///     POINT      pointx / pointy
///     LINE       LineStartPointX / LineStartPointY / LineEndPointX / LineEndPointY
///     ROIANNULUS DetectAnnulusCenterX / ...CenterY / ...InnerRadius / ...OuterRadius / ...StartAngle / ...AngleExtend
///     RECT       rectx / recty / width / height
///     ELLIPSE    centerx / centery / majorradius / minorradius / angle
///     FIXTURE    initpointx / initpointy / initangle / initscalex / initscaley /
///                runpointx / runpointy / runalgle（原厂拼写）/ runscalex / runscaley
///
/// 说明：坐标为像素值，与原厂工具读 ROI 叶子（如 roicenterx / roiwidth）的口径一致，不做归一化换算。
/// </summary>
internal static class ScriptCompositeTypes
{
	/// <summary>圆环字段：原厂 ROIANNULUS 与 ANNULUS 共用同一组叶子名。</summary>
	private static readonly (string Field, string Leaf)[] AnnulusFields = new[]
	{
		("center_x", "DetectAnnulusCenterX"),
		("center_y", "DetectAnnulusCenterY"),
		("inner_radius", "DetectAnnulusInnerRadius"),
		("outer_radius", "DetectAnnulusOuterRadius"),
		("start_angle", "DetectAnnulusStartAngle"),
		("angle_extend", "DetectAnnulusAngleExtend")
	};

	/// <summary>Python 数据类字段名 → 模块端口叶子名。</summary>
	private static readonly Dictionary<string, (string Field, string Leaf)[]> FieldMap =
		new Dictionary<string, (string, string)[]>(StringComparer.Ordinal)
		{
			["ROIBOX"] = new[]
			{
				("center_x", "roicenterx"),
				("center_y", "roicentery"),
				("width", "roiwidth"),
				("height", "roiheight"),
				("angle", "roiangle")
			},
			["CIRCLE"] = new[]
			{
				("radius", "radius"),
				("center_x", "centerx"),
				("center_y", "centery")
			},
			["POINT"] = new[]
			{
				("point_x", "pointx"),
				("point_y", "pointy")
			},
			["LINE"] = new[]
			{
				("start_point_x", "LineStartPointX"),
				("start_point_y", "LineStartPointY"),
				("end_point_x", "LineEndPointX"),
				("end_point_y", "LineEndPointY")
			},
			["ROIANNULUS"] = AnnulusFields,
			["ANNULUS"] = AnnulusFields,
			["RECT"] = new[]
			{
				("rect_x", "rectx"),
				("rect_y", "recty"),
				("width", "width"),
				("height", "height")
			},
			["ELLIPSE"] = new[]
			{
				("center_x", "centerx"),
				("center_y", "centery"),
				("major_radius", "majorradius"),
				("minor_radius", "minorradius"),
				("angle", "angle")
			},
			["FIXTURE"] = new[]
			{
				("init_point_x", "initpointx"),
				("init_point_y", "initpointy"),
				("init_angle", "initangle"),
				("init_scale_x", "initscalex"),
				("init_scale_y", "initscaley"),
				("run_point_x", "runpointx"),
				("run_point_y", "runpointy"),
				("run_angle", "runalgle"),
				("run_scale_x", "runscalex"),
				("run_scale_y", "runscaley")
			}
		};

	/// <summary>是否是本类接通的组合类型（IMAGE 另走图像分支）。</summary>
	internal static bool IsSupported(string valueType)
	{
		return !string.IsNullOrEmpty(valueType) && FieldMap.ContainsKey(valueType);
	}

	/// <summary>取该类型在模块端口上的叶子名（顺序与原厂 libShTool 内置字段表一致），供回归校验。</summary>
	internal static string[] GetLeafNames(string valueType)
	{
		if (string.Equals(valueType, "IMAGE", StringComparison.Ordinal))
		{
			return new[] { "Image", "ImageWidth", "ImageHeight", "ImagePixelFormat" };
		}
		if (!FieldMap.TryGetValue(valueType, out (string Field, string Leaf)[] map))
		{
			return new string[0];
		}
		string[] leaves = new string[map.Length];
		for (int i = 0; i < map.Length; i++)
		{
			leaves[i] = map[i].Leaf;
		}
		return leaves;
	}

	/// <summary>取该类型的 Python 数据类字段名，供回归校验。</summary>
	internal static string[] GetFieldNames(string valueType)
	{
		if (string.Equals(valueType, "IMAGE", StringComparison.Ordinal))
		{
			return new[] { "width", "height", "pixel_format", "buffer", "dataLen" };
		}
		if (!FieldMap.TryGetValue(valueType, out (string Field, string Leaf)[] map))
		{
			return new string[0];
		}
		string[] fields = new string[map.Length];
		for (int i = 0; i < map.Length; i++)
		{
			fields[i] = map[i].Field;
		}
		return fields;
	}

	/// <summary>读组合类型端口字段，键为 Python 数据类字段名。</summary>
	internal static IReadOnlyDictionary<string, object> Read(SevIO port, string valueType, uint executeCount)
	{
		Dictionary<string, object> fields = new Dictionary<string, object>(StringComparer.Ordinal);
		foreach ((string field, string leaf) in FieldMap[valueType])
		{
			object value = ReadLeaf(port, leaf, executeCount);
			fields[field] = value is null ? null : Convert.ToDouble(value, System.Globalization.CultureInfo.InvariantCulture);
		}
		return fields;
	}

	/// <summary>把 Python 数据类的字段写回组合类型端口的叶子参数。</summary>
	internal static void Write(
		SevIO port,
		string valueType,
		IReadOnlyDictionary<string, object> fields,
		Action<SevIO, object[]> publish)
	{
		foreach ((string field, string leaf) in FieldMap[valueType])
		{
			if (!fields.TryGetValue(field, out object value) || value is null)
			{
				continue;
			}
			SevIO child = port.Children[leaf];
			if (child is null)
			{
				throw new InvalidOperationException($"组合类型端口 {port.Name} 缺少叶子参数：{leaf}");
			}
			publish(child, new[] { value });
		}
	}

	/// <summary>读 IMAGE 变量：宽高/像素格式与像素数据。像素数据以托管 ImageData 承载，脚本侧按 buffer 访问。</summary>
	internal static IReadOnlyDictionary<string, object> ReadImage(SevIO port, uint executeCount)
	{
		Dictionary<string, object> fields = new Dictionary<string, object>(StringComparer.Ordinal);
		ImageData image = ReadLeaf(port, "Image", executeCount) as ImageData;
		if (image is null)
		{
			fields["width"] = 0;
			fields["height"] = 0;
			fields["pixel_format"] = 0;
			fields["buffer"] = Array.Empty<byte>();
			fields["dataLen"] = 0;
			return fields;
		}

		byte[] buffer = image.ImageBuffer ?? Array.Empty<byte>();
		fields["width"] = image.Width;
		fields["height"] = image.Height;
		fields["pixel_format"] = ReadLeaf(port, "ImagePixelFormat", executeCount) ?? (object)(int)image.PixelFormat.BitsPerPixel;
		fields["buffer"] = buffer;
		fields["dataLen"] = buffer.Length;
		return fields;
	}

	private static object ReadLeaf(SevIO port, string leaf, uint executeCount)
	{
		SevIO child = port.Children[leaf];
		return child?.GetValue(executeCount, 0);
	}
}
