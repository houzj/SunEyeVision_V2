using System;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 检测框（原厂 <c>VM.ModuleControl.MVBI_BOX_F</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → MVBI_BOX_F.cs:1-58、ModuleDefine.cs:7（RECT_ROI_SIZE = SizeOf(MVBI_BOX_F)）。
///
/// 字段顺序与原生结构一致（5×float，共 20 字节），面板用 Marshal.PtrToStructure 从结果字节流取单框。
/// 注意：本仓 XmlParser 里另有 EdgeflawAlgorithmDef 的**嵌套** MVBI_BOX_F（同名不同全名），
/// 面板引用的顶层类型由这里提供。
/// 与原厂的差异：原厂用 unsafe 指针整块拷贝，这里改为按字段读，语义等价（小端）。
/// </summary>
public struct MVBI_BOX_F
{
	public float center_x;

	public float center_y;

	public float width;

	public float height;

	public float angle;

	/// <summary>
	/// 字节流 → 框数组：前 4 字节是条数，随后按结构体顺序连续存放。
	/// 与原厂一致：入参为空时返回 null（不是空数组）。
	/// </summary>
	public static MVBI_BOX_F[] GetBoxesWithNum(byte[] libData)
	{
		if (libData == null || libData.Length == 0)
		{
			return null;
		}
		int count = BitConverter.ToInt32(libData, 0);
		if (count <= 0)
		{
			return new MVBI_BOX_F[0];
		}
		int size = ModuleDefine.RECT_ROI_SIZE;
		if (4 + count * size > libData.Length)
		{
			throw new ArgumentException(
				$"MVBI_BOX_F.GetBoxesWithNum: 声明 {count} 个框（{4 + count * size} 字节），实际只有 {libData.Length} 字节",
				nameof(libData));
		}
		MVBI_BOX_F[] boxes = new MVBI_BOX_F[count];
		for (int index = 0; index < count; index++)
		{
			boxes[index] = ReadOne(libData, 4 + index * size);
		}
		return boxes;
	}

	/// <summary>字节流 → 框数组（不带条数头）：按 <see cref="ModuleDefine.RECT_ROI_SIZE"/> 整除。</summary>
	public static MVBI_BOX_F[] GetBoxesWithoutNum(byte[] libData)
	{
		if (libData == null || libData.Length == 0)
		{
			return null;
		}
		int size = ModuleDefine.RECT_ROI_SIZE;
		int count = libData.Length / size;
		MVBI_BOX_F[] boxes = new MVBI_BOX_F[count];
		for (int index = 0; index < count; index++)
		{
			boxes[index] = ReadOne(libData, index * size);
		}
		return boxes;
	}

	private static MVBI_BOX_F ReadOne(byte[] data, int offset)
	{
		return new MVBI_BOX_F
		{
			center_x = BitConverter.ToSingle(data, offset),
			center_y = BitConverter.ToSingle(data, offset + 4),
			width = BitConverter.ToSingle(data, offset + 8),
			height = BitConverter.ToSingle(data, offset + 12),
			angle = BitConverter.ToSingle(data, offset + 16)
		};
	}
}
