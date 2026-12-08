using System;
using System.Collections.Generic;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageBuffer;

/// <summary>
/// 图像缓存模块（原厂 Collection/ImageBufferModule）。
///
/// 端口与参数声明沿用原厂包（ImageBufferModule.xml / …Algorithm.xml / …AlgorithmTab.xml / …Display.xml）。
/// 执行链：输入图像 →（RefreshFlag=1 时）入队并按 BufferCount 裁剪 → 按位置发布 OutImage0..N。
/// 参数键与原生 dll 字符串一致：BufferCount（0..15，缺省 15）、RefreshFlag（1=刷新，缺省 1）；
/// 参数页 <c>CacheEnable</c> 通过 <c>SetFilterSourceOperation</c> 写入 <c>RefreshFlag</c>
/// （ImageBufferModuleAlgorithmTab.xml 中 Setter 的 OperationParams）。
/// 语义与取值域见 <see cref="ImageBufferAlgorithm"/> 上的地址级注释（Process @0x18000de30）。
/// ModuStatus / ModuRunTime 由执行引擎统一上报，模块不重复发布。
/// </summary>
public class ImageBufferModule : SevModule
{
	private readonly ImageBufferState _state = new ImageBufferState();

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ImageBufferModule(object param)
		: base(param, "ImageBufferModule")
	{
	}

	public override void ExecuteModule()
	{
		int bufferCount = ImageBufferAlgorithm.ParseIntOrDefault(Params["BufferCount"], ImageBufferLimits.DefaultBufferCount);
		int refreshFlag = ImageBufferAlgorithm.ParseIntOrDefault(Params["RefreshFlag"], ImageBufferLimits.DefaultRefreshFlag);
		ImageBufferAlgorithm.ValidateBufferCount(bufferCount);

		if (ImageBufferAlgorithm.ShouldAppend(refreshFlag))
		{
			SevIO inputPort = Inputs["InputImage"] ?? throw new InvalidOperationException(
				"图像缓存缺少输入端口 InputImage（检查 ImageBufferModule.xml 声明）");
			ImageData input = inputPort.GetValue(ExecuteCount, 0) as ImageData;
			if (input?.ImageBuffer == null)
			{
				throw new InvalidOperationException(
					"图像缓存未取到输入图像（InputImage.InImage；原厂 GetInImage 0x18000e540 失败即返回错误码）");
			}
			ImageBufferAlgorithm.Run(_state, input, bufferCount, refreshFlag);
		}

		IReadOnlyList<ImageData> frames = _state.Snapshot();
		for (int i = 0; i < frames.Count; i++)
		{
			PublishFrame(i, frames[i]);
		}
	}

	/// <summary>
	/// 按原厂遍历顺序发布第 <paramref name="index"/> 帧：索引 0 = 最早保留帧（Process 0x18000de30 中
	/// 从头遍历链表、用 <c>sprintf_s("%lld")</c> 拼 <c>OutImage{index}</c> 后调 SetOutImage 0x18000e760）。
	/// 链表未覆盖的输出端口保持不发布——原厂同样只发布已存在节点。
	/// </summary>
	private void PublishFrame(int index, ImageData frame)
	{
		string portName = "OutImage" + index.ToString();
		SevIO port = Outputs[portName] ?? throw new InvalidOperationException(
			$"图像缓存缺少输出端口 {portName}（检查 ImageBufferModule.xml 声明，原厂固定 15 个输出）");
		PublishOutputValue(port.Children[portName + "Image"], new object[] { frame });
		PublishOutputValue(port.Children[portName + "Width"], new object[] { frame.Width });
		PublishOutputValue(port.Children[portName + "Height"], new object[] { frame.Height });
		PublishOutputValue(port.Children[portName + "PixelFormat"], new object[] { frame.DetailedPixelFormat });
	}
}
