using System;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 工具基础接口
///  | 
/// Tool base interface
/// </summary>
public interface IBaseTool : IDisposable
{
	/// <summary>
	/// CH: 工具名称 | EN: Tool name
	/// </summary>
	string Name { get; set; }
}
