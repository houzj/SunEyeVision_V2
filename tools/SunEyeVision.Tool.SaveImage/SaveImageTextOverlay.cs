using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.SaveImage;

/// <summary>
/// 渲染图上的文字叠加（原厂 SaveImage.dll 的 GetProcessText @0x180038df0 与 GetProcessGraphic @0x180037d80 的 text 指令）。
///
/// 原厂把输入端口 TextContent / TextPositionX / TextPositionY 收成文本与坐标，
/// 用 CharacterSize × 纵向缩放算字号、TextColor 取颜色，拼成 "text;x,y,flag,content,size,color"
/// 追加到平台渲染指令队列（0x180037d80:262 的 FUN_18002a530），由共享库画到渲染图。
/// 本方无该渲染通道，改为产出 IMultiText，交给 ImageSaveOpenCvHelper 的 DrawShape 绘制。
///
/// 证据（原生 SaveImage.dll，SHA256 42c78862…）：
///   0x180038df0:85-99   TextContent 按 VM_M_GetString 索引逐个取，得到文本序列
///   0x180038df0:165-190  TextPositionX：小于 1.192093e-07f 归 0，大于图宽归 图宽-20
///   0x180038df0:205-230  TextPositionY：同规则，边界为图高
///   0x180037d80:85-88    仅 RenderImgEnable / OutputEnable / SynchronousStorage 任一为真才处理
///   0x180037d80:93-118   GraphRateType：0=1、1=图宽/500、2=自定义比例（纵向取 FontSizeRate），均下限 1
///   0x180037d80:158-160  字号 = (int)(CharacterSize × 纵向缩放)
///   0x180037d80:214      TextColor 取色（默认 #66ff00）
///   0x180037d80:222      "%.3f,%.3f,%d,%s,%d,%s" → text;x,y,flag,content,size,color
///   0x180037d80:238      位置数组短于文本数时 flag=1，所有文本共用位置[0]
/// </summary>
internal static class SaveImageTextOverlay
{
	/// <summary>TextColor 的声明格式：参数页 ColorConfigEx 固定写 "#"+6 位十六进制（ColorConfigEx.cs:29-30）。</summary>
	private static readonly Regex TextColorPattern = new Regex("^#[0-9a-fA-F]{6}$", RegexOptions.CultureInvariant);

	/// <summary>
	/// 采集本文模块自身输入端口上的文字，返回可直接叠加的图形列表；无文本时返回空列表。
	/// </summary>
	public static List<object> Collect(
		SevModule owner,
		int imageWidth,
		int imageHeight,
		float characterSize,
		int graphRateType,
		float fontSizeRate,
		string textColor)
	{
		List<object> shapes = new List<object>();
		List<string> contents = ReadStringArray(owner, "TextContent");
		if (contents.Count == 0)
		{
			return shapes;
		}
		if (!TextColorPattern.IsMatch(textColor ?? string.Empty))
		{
			// 颜色最终在后台绘制线程解析，非法值会被任务异常吞掉导致文字静默缺失，故在前台直接报错。
			throw new InvalidOperationException(
				$"输出图像 TextColor 取值非法：{textColor}（期望 #RRGGBB，参数页 ColorConfigEx 写出格式）");
		}

		List<float> positionsX = ReadFloatArray(owner, "TextPositionX");
		List<float> positionsY = ReadFloatArray(owner, "TextPositionY");
		bool perIndex = positionsX.Count >= contents.Count && positionsY.Count >= contents.Count;
		int fontSize = SaveImageNaming.ResolveTextFontSize(characterSize, graphRateType, imageWidth, fontSizeRate);

		List<IText> texts = new List<IText>(contents.Count);
		for (int i = 0; i < contents.Count; i++)
		{
			float x = SaveImageNaming.ClampTextPosition(perIndex ? positionsX[i] : FirstOrZero(positionsX), imageWidth);
			float y = SaveImageNaming.ClampTextPosition(perIndex ? positionsY[i] : FirstOrZero(positionsY), imageHeight);
			texts.Add(new SaveImageText
			{
				Content = contents[i],
				Position = new Point(x, y),
				FontSize = fontSize,
				Stroke = textColor
			});
		}

		shapes.Add(new SaveImageMultiText(texts));
		return shapes;
	}

	private static float FirstOrZero(List<float> values)
	{
		return values.Count > 0 ? values[0] : 0f;
	}

	/// <summary>读取可选输入端口为字符串数组；未连接返回空列表（IsForce=false）。</summary>
	private static List<string> ReadStringArray(SevModule owner, string portName)
	{
		List<string> values = new List<string>();
		SevIO io = owner.Inputs[portName];
		if (io == null)
		{
			return values;
		}
		int count = io.GetCurValueCount();
		if (count <= 0)
		{
			object single = io.GetValue(owner.ExecuteCount, 0);
			if (single != null)
			{
				values.Add(single as string ?? single.ToString());
			}
			return values;
		}
		for (int i = 0; i < count; i++)
		{
			object value = io.GetValue(owner.ExecuteCount, i);
			if (value == null)
			{
				throw new InvalidOperationException($"输出图像文字输入 {portName} 第 {i} 个数据在本次执行无值");
			}
			values.Add(value as string ?? value.ToString());
		}
		return values;
	}

	/// <summary>读取可选输入端口为浮点数组；未连接返回空列表（IsForce=false）。</summary>
	private static List<float> ReadFloatArray(SevModule owner, string portName)
	{
		List<float> values = new List<float>();
		SevIO io = owner.Inputs[portName];
		if (io == null)
		{
			return values;
		}
		int count = io.GetCurValueCount();
		if (count <= 0)
		{
			object single = io.GetValue(owner.ExecuteCount, 0);
			if (single != null)
			{
				values.Add((float)Convert.ToDouble(single, CultureInfo.InvariantCulture));
			}
			return values;
		}
		for (int i = 0; i < count; i++)
		{
			object value = io.GetValue(owner.ExecuteCount, i);
			if (value == null)
			{
				throw new InvalidOperationException($"输出图像文字位置输入 {portName} 第 {i} 个数据在本次执行无值");
			}
			values.Add((float)Convert.ToDouble(value, CultureInfo.InvariantCulture));
		}
		return values;
	}

	/// <summary>文字集合容器：ImageSaveOpenCvHelper.DrawShape 按 IMultiText 分组逐条绘制。</summary>
	private sealed class SaveImageMultiText : IMultiText
	{
		private readonly List<IText> _texts;

		public SaveImageMultiText(List<IText> texts)
		{
			_texts = texts;
		}

		public List<IText> Texts => _texts;

		public double Opacity => 1.0;

		public string Stroke => string.Empty;

		public string Fill => string.Empty;

		public double StrokeThickness => 0.0;

		public string ToolTip => null;
	}

	/// <summary>单条文字：内容、坐标、像素字号与颜色由 DrawText 消费。</summary>
	private sealed class SaveImageText : IText
	{
		public string Content { get; set; }

		public Point Position { get; set; }

		public int FontSize { get; set; }

		public double Opacity => 1.0;

		public string Stroke { get; set; }
	}
}
