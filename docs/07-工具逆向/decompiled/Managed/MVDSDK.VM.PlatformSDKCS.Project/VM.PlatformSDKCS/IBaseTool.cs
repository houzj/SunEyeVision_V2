using System;

namespace VM.PlatformSDKCS;

public interface IBaseTool : IDisposable
{
	string Name { get; set; }
}
