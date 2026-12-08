using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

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

	/// <summary>多边形字段：顶点数 + X/Y 顶点数组（原厂 RoiPolygon 同序）。</summary>
	private static readonly (string Field, string Leaf)[] PolygonFields = new[]
	{
		("point_num", "pointnumber"),
		("point_x", "pointx"),
		("point_y", "pointy")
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
			},
			// 原厂 组合数据类型字段定义.py:90-94 —— RoiPolygon(point_num, point_x, point_y)；
			// 端口按 Combination.xml 的 ROIPOLYGON 样式建三个叶子（顶点数 int + POINT 下的 X/Y float 数组），
			// 顺序与该定义一致（libShTool.pyd 0x180014610 同序写 pointnumber/pointx/pointy）。
			["POLYGON"] = PolygonFields,
			["ROIPOLYGON"] = PolygonFields,
			// 原厂 组合数据类型字段定义.py:67-70 —— PointSet(buffer, dataLen)，端口本身是 pointset 叶子类型。
			["pointset"] = new[]
			{
				("buffer", "buffer"),
				("dataLen", "dataLen")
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

	/// <summary>
	/// 读组合类型端口字段，键为 Python 数据类字段名。
	/// 叶子按端口 <c>GetAllLeafIO()</c> 顺序取值（与原厂 ioHelper 用参数行叶子列的顺序一致），
	/// 不再按硬编码叶子名查找，组合端口的叶子名随 Combination.xml 定义变化也成立。
	/// </summary>
	internal static IReadOnlyDictionary<string, object> Read(SevIO port, string valueType, uint executeCount)
	{
		(string Field, string Leaf)[] map = FieldMap[valueType];
		List<SevIO> leaves = port.GetAllLeafIO();
		if (leaves.Count != map.Length)
		{
			throw new InvalidOperationException(
				$"组合类型端口 {port.Name}（{valueType}）的叶子数量与字段表不一致：端口 {leaves.Count}、字段表 {map.Length}");
		}
		Dictionary<string, object> fields = new Dictionary<string, object>(StringComparer.Ordinal);
		for (int i = 0; i < map.Length; i++)
		{
			object value = leaves[i].GetValue(executeCount, 0);
			fields[map[i].Field] = value is null ? null : Convert.ToDouble(value, System.Globalization.CultureInfo.InvariantCulture);
		}
		return fields;
	}

	/// <summary>把 Python 数据类的字段写回组合类型端口的叶子参数（按端口叶子顺序）。</summary>
	internal static void Write(
		SevIO port,
		string valueType,
		IReadOnlyDictionary<string, object> fields,
		Action<SevIO, object[]> publish)
	{
		(string Field, string Leaf)[] map = FieldMap[valueType];
		List<SevIO> leaves = port.GetAllLeafIO();
		if (leaves.Count != map.Length)
		{
			throw new InvalidOperationException(
				$"组合类型端口 {port.Name}（{valueType}）的叶子数量与字段表不一致：端口 {leaves.Count}、字段表 {map.Length}");
		}
		for (int i = 0; i < map.Length; i++)
		{
			if (!fields.TryGetValue(map[i].Field, out object value) || value is null)
			{
				continue;
			}
			publish(leaves[i], ToPortValues(value));
		}
	}

	/// <summary>标量保持单元素，数组按元素展开（多边形 X/Y、数组型端口叶子）。</summary>
	private static object[] ToPortValues(object value)
	{
		if (value is object[] values)
		{
			return values;
		}
		if (value is System.Collections.IEnumerable enumerable && value is not string)
		{
			List<object> list = new List<object>();
			foreach (object item in enumerable)
			{
				list.Add(item);
			}
			return list.ToArray();
		}
		return new object[1] { value };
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

	/// <summary>
	/// 读 pointset 输入变量：原厂 <c>GetPointSetValue</c> 把点集块填进 PointSet.data 与 dataLen
	/// （组合数据类型字段定义.py:67-70）。本侧点集端口的承载是 chunk（工具侧发布形态）。
	/// </summary>
	internal static IReadOnlyDictionary<string, object> ReadPointSet(SevIO port, uint executeCount)
	{
		Dictionary<string, object> fields = new Dictionary<string, object>(StringComparer.Ordinal);
		object raw = port.GetValue(executeCount, 0);
		byte[] buffer;
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			buffer = chunk.GetData() ?? Array.Empty<byte>();
		}
		else if (raw is byte[] bytes)
		{
			buffer = bytes;
		}
		else if (raw is null)
		{
			buffer = Array.Empty<byte>();
		}
		else
		{
			throw new NotSupportedException($"点集输入变量 {port.Name} 的值类型不受支持：{raw.GetType().Name}");
		}
		fields["buffer"] = buffer;
		fields["dataLen"] = buffer.Length;
		return fields;
	}

	/// <summary>
	/// 写 IMAGE 输出变量。原厂 <c>SetImageDataValue</c> 把脚本侧 ImageData 回传到 image 端口
	/// （组合数据类型字段定义.py:44-50：width/height/pixel_format/buffer/dataLen）；
	/// 端口按 Combination.xml 的 IMAGE 样式有四个叶子：Image / ImageWidth / ImageHeight / ImagePixelFormat。
	/// 像素字节数必须与宽高、格式自洽；不自洽直接报错，不改写成其它格式。
	/// </summary>
	internal static void WriteImage(SevIO port, IReadOnlyDictionary<string, object> fields, Action<SevIO, object[]> publish)
	{
		int width = ToInt32(fields, "width");
		int height = ToInt32(fields, "height");
		int pixelFormat = ToInt32(fields, "pixel_format");
		byte[] buffer = ToBytes(fields, "buffer");
		if (width <= 0 || height <= 0)
		{
			throw new InvalidOperationException($"图像输出变量 {port.Name} 的宽高非法：{width}x{height}");
		}
		if (buffer.Length == 0)
		{
			throw new InvalidOperationException($"图像输出变量 {port.Name} 的像素数据为空");
		}
		MPixelFormat format = ResolvePixelFormat(pixelFormat, width, height, buffer.Length);
		string pixFormatName = format == MPixelFormat.Gray8 ? "Gray8" : "Rgb24";
		ImageData image = new ImageData(width, height, buffer, pixFormatName);
		image.DetailedPixelFormat = pixelFormat != 0
			? (uint)pixelFormat
			: ImageData.GetPixelFormatProtocolCode(image.PixelFormat);
		List<SevIO> leaves = port.GetAllLeafIO();
		if (leaves.Count != 4)
		{
			throw new InvalidOperationException($"图像输出端口 {port.Name} 应有 4 个叶子（Image/ImageWidth/ImageHeight/ImagePixelFormat），实际 {leaves.Count}");
		}
		publish(leaves[0], new object[] { image });
		publish(leaves[1], new object[] { width });
		publish(leaves[2], new object[] { height });
		publish(leaves[3], new object[] { (int)image.DetailedPixelFormat });
	}

	/// <summary>
	/// 写 pointset 输出变量。原厂 <c>SetPointSetValue</c> 把 PointSet.buffer/dataLen 作为点集块回传
	/// （组合数据类型字段定义.py:67-70）。pointset 是叶子端口类型，值承载为 chunk
	/// （与工具 <c>MatchOutline</c> 同形态）。返回非托管缓冲指针，由调用方在结果上报后释放。
	/// </summary>
	internal static IntPtr WritePointSet(SevIO port, IReadOnlyDictionary<string, object> fields, Action<SevIO, object[]> publish)
	{
		byte[] buffer = ToBytes(fields, "buffer");
		int dataLen = ToInt32(fields, "dataLen");
		if (dataLen != buffer.Length)
		{
			throw new InvalidOperationException($"点集输出变量 {port.Name} 的 dataLen={dataLen} 与 buffer 长度 {buffer.Length} 不一致");
		}
		if (buffer.Length == 0)
		{
			throw new InvalidOperationException($"点集输出变量 {port.Name} 的缓冲为空");
		}
		IntPtr pointer = Marshal.AllocHGlobal(buffer.Length);
		Marshal.Copy(buffer, 0, pointer, buffer.Length);
		ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data();
		// 与工具侧发布点集一致：先按公开入口绑定指针（内部置 IsMemory=true），
		// 再置回 false 让 GetData 直接按指针复制；跨进程由结果通道搬进命名共享内存。
		chunk.SetSharedMemoryReference(null, pointer, buffer.Length);
		chunk.IsMemory = false;
		publish(port, new object[] { chunk });
		return pointer;
	}

	private static MPixelFormat ResolvePixelFormat(int pixelFormat, int width, int height, int length)
	{
		MPixelFormat format;
		switch (pixelFormat)
		{
			case 0:
				format = length == width * height * 3 ? MPixelFormat.Rgb24 : MPixelFormat.Gray8;
				break;
			case 17301505:
				format = MPixelFormat.Gray8;
				break;
			case 35127316:
				format = MPixelFormat.Rgb24;
				break;
			case 35127329:
				format = MPixelFormat.Rgb24_P3;
				break;
			default:
				throw new NotSupportedException($"图像输出变量 {width}x{height} 的像素格式码不受支持：{pixelFormat}");
		}
		int expected = format == MPixelFormat.Gray8 ? width * height : width * height * 3;
		if (length != expected)
		{
			throw new InvalidOperationException($"图像像素字节数 {length} 与 {width}x{height}/{format} 不一致（应为 {expected}）");
		}
		return format;
	}

	private static int ToInt32(IReadOnlyDictionary<string, object> fields, string field)
	{
		if (!fields.TryGetValue(field, out object value) || value is null)
		{
			throw new InvalidOperationException($"脚本图像/点集字段 {field} 未赋值");
		}
		return Convert.ToInt32(value, System.Globalization.CultureInfo.InvariantCulture);
	}

	private static byte[] ToBytes(IReadOnlyDictionary<string, object> fields, string field)
	{
		if (!fields.TryGetValue(field, out object value) || value is null)
		{
			throw new InvalidOperationException($"脚本图像/点集字段 {field} 未赋值");
		}
		if (value is byte[] buffer)
		{
			return buffer;
		}
		if (value is object[] items)
		{
			byte[] bytes = new byte[items.Length];
			for (int i = 0; i < items.Length; i++)
			{
				bytes[i] = Convert.ToByte(items[i], System.Globalization.CultureInfo.InvariantCulture);
			}
			return bytes;
		}
		throw new InvalidOperationException($"脚本图像/点集字段 {field} 的值类型不受支持：{value.GetType().Name}");
	}
}
