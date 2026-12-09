using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SunEyeVision.Tool.MarkInsp;

/// <summary>字符缺陷检测的两个原厂变体：旧版 IMVSMarkInspModu 与 VA 版 IMVSMarkInspModuVA。</summary>
public enum MarkInspKind
{
	Legacy = 0,
	VA = 1
}

/// <summary>
/// 字符/标记缺陷检测的模型容器（本方算法私有格式）。
///
/// 原厂模型由模块 Cs 侧训练命令（<c>TrainCurImage</c> / <c>CharExtract</c> / <c>ExactMatchTrain</c>）
/// 生成，训练面板只负责下发图像与命令、读回 <c>GetModelImage</c> / <c>GetMarkStatus</c>
/// （证据：decompiled/ModuleControls/IMVSMarkInspModuControl/IMVSMarkInspModuControl/OCRStatisticsTrainPage.xaml.cs:1375-1429、
/// OCRDefectPanel.xaml.cs:348-372）。本容器在相同命令上生成，供运行期算法读取。
/// </summary>
public sealed class MarkInspModel
{
	public const uint Magic = 0x4B4D4553; // "SEMK"

	public const int CurrentVersion = 1;

	public MarkInspKind Kind { get; set; }

	public int Version { get; set; } = CurrentVersion;

	public int ImageWidth { get; set; }

	public int ImageHeight { get; set; }

	/// <summary>训练 ROI（像素，左上角 + 宽高 + 角度；角度当前固定 0）。</summary>
	public double RoiX { get; set; }

	public double RoiY { get; set; }

	public double RoiWidth { get; set; }

	public double RoiHeight { get; set; }

	public double RoiAngle { get; set; }

	/// <summary>训练 ROI 的灰度参考图（宽 × 高，逐行）。用于粗定位与亮度/方差比较。</summary>
	public byte[] ReferenceGray { get; set; } = Array.Empty<byte>();

	public int ReferenceWidth { get; set; }

	public int ReferenceHeight { get; set; }

	public double BaselineMean { get; set; }

	public double BaselineStd { get; set; }

	public List<MarkInspBlockStat> Blocks { get; } = new List<MarkInspBlockStat>();

	public List<MarkInspCharModel> Characters { get; } = new List<MarkInspCharModel>();

	public byte[] Serialize()
	{
		using MemoryStream stream = new MemoryStream();
		using BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);
		writer.Write(Magic);
		writer.Write(CurrentVersion);
		writer.Write((int)Kind);
		writer.Write(ImageWidth);
		writer.Write(ImageHeight);
		writer.Write(RoiX);
		writer.Write(RoiY);
		writer.Write(RoiWidth);
		writer.Write(RoiHeight);
		writer.Write(RoiAngle);
		writer.Write(ReferenceWidth);
		writer.Write(ReferenceHeight);
		writer.Write(BaselineMean);
		writer.Write(BaselineStd);
		WriteBytes(writer, ReferenceGray);
		writer.Write(Blocks.Count);
		foreach (MarkInspBlockStat block in Blocks)
		{
			writer.Write(block.X);
			writer.Write(block.Y);
			writer.Write(block.Width);
			writer.Write(block.Height);
			writer.Write(block.Mean);
			writer.Write(block.StdDev);
		}
		writer.Write(Characters.Count);
		foreach (MarkInspCharModel character in Characters)
		{
			writer.Write(character.CenterX);
			writer.Write(character.CenterY);
			writer.Write(character.Width);
			writer.Write(character.Height);
			writer.Write(character.Mean);
			writer.Write(character.StdDev);
			writer.Write(character.Area);
			WriteBytes(writer, character.Gray);
			WriteBytes(writer, PackBits(character.Mask));
		}
		writer.Flush();
		return stream.ToArray();
	}

	public static MarkInspModel Deserialize(byte[] data, MarkInspKind expectedKind)
	{
		if (data == null || data.Length < 8)
		{
			throw new InvalidOperationException("字符缺陷检测模型为空或长度不足");
		}
		using MemoryStream stream = new MemoryStream(data, writable: false);
		using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
		uint magic = reader.ReadUInt32();
		if (magic != Magic)
		{
			throw new InvalidOperationException($"字符缺陷检测模型头不匹配：0x{magic:X8}，期望 0x{Magic:X8}");
		}
		int version = reader.ReadInt32();
		if (version != CurrentVersion)
		{
			throw new InvalidOperationException($"字符缺陷检测模型版本 {version} 不受支持（当前 {CurrentVersion}）");
		}
		MarkInspKind kind = (MarkInspKind)reader.ReadInt32();
		if (kind != expectedKind)
		{
			throw new InvalidOperationException($"字符缺陷检测模型变体不匹配：模型={kind}，模块={expectedKind}");
		}
		MarkInspModel model = new MarkInspModel
		{
			Kind = kind,
			Version = version,
			ImageWidth = reader.ReadInt32(),
			ImageHeight = reader.ReadInt32(),
			RoiX = reader.ReadDouble(),
			RoiY = reader.ReadDouble(),
			RoiWidth = reader.ReadDouble(),
			RoiHeight = reader.ReadDouble(),
			RoiAngle = reader.ReadDouble(),
			ReferenceWidth = reader.ReadInt32(),
			ReferenceHeight = reader.ReadInt32(),
			BaselineMean = reader.ReadDouble(),
			BaselineStd = reader.ReadDouble(),
			ReferenceGray = ReadBytes(reader)
		};
		int blockCount = reader.ReadInt32();
		for (int i = 0; i < blockCount; i++)
		{
			model.Blocks.Add(new MarkInspBlockStat
			{
				X = reader.ReadDouble(),
				Y = reader.ReadDouble(),
				Width = reader.ReadDouble(),
				Height = reader.ReadDouble(),
				Mean = reader.ReadDouble(),
				StdDev = reader.ReadDouble()
			});
		}
		int charCount = reader.ReadInt32();
		for (int i = 0; i < charCount; i++)
		{
			MarkInspCharModel character = new MarkInspCharModel
			{
				CenterX = reader.ReadDouble(),
				CenterY = reader.ReadDouble(),
				Width = reader.ReadDouble(),
				Height = reader.ReadDouble(),
				Mean = reader.ReadDouble(),
				StdDev = reader.ReadDouble(),
				Area = reader.ReadInt32()
			};
			character.Gray = ReadBytes(reader);
			character.Mask = UnpackBits(ReadBytes(reader), character.Gray.Length);
			model.Characters.Add(character);
		}
		return model;
	}

	private static void WriteBytes(BinaryWriter writer, byte[] data)
	{
		writer.Write(data?.Length ?? 0);
		if (data != null && data.Length > 0)
		{
			writer.Write(data);
		}
	}

	private static byte[] ReadBytes(BinaryReader reader)
	{
		int length = reader.ReadInt32();
		if (length < 0)
		{
			throw new InvalidOperationException("字符缺陷检测模型长度字段为负");
		}
		return length == 0 ? Array.Empty<byte>() : reader.ReadBytes(length);
	}

	private static byte[] PackBits(bool[] values)
	{
		if (values == null || values.Length == 0)
		{
			return Array.Empty<byte>();
		}
		byte[] data = new byte[(values.Length + 7) / 8];
		for (int i = 0; i < values.Length; i++)
		{
			if (values[i])
			{
				data[i >> 3] |= (byte)(1 << (i & 7));
			}
		}
		return data;
	}

	private static bool[] UnpackBits(byte[] data, int length)
	{
		bool[] values = new bool[length];
		for (int i = 0; i < length && i / 8 < data.Length; i++)
		{
			values[i] = (data[i >> 3] & (1 << (i & 7))) != 0;
		}
		return values;
	}
}

public sealed class MarkInspBlockStat
{
	public double X { get; set; }

	public double Y { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }

	public double Mean { get; set; }

	public double StdDev { get; set; }
}

public sealed class MarkInspCharModel
{
	/// <summary>字符中心相对训练 ROI 左上角的像素坐标。</summary>
	public double CenterX { get; set; }

	public double CenterY { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }

	public double Mean { get; set; }

	public double StdDev { get; set; }

	public int Area { get; set; }

	/// <summary>二值模板（前景 = true），长度 Width*Height 取整。</summary>
	public bool[] Mask { get; set; } = Array.Empty<bool>();

	/// <summary>灰度模板，长度与 Mask 相同。</summary>
	public byte[] Gray { get; set; } = Array.Empty<byte>();
}
