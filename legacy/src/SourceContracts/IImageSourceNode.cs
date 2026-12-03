using System;

namespace SunEyeVision.SourceContracts;

public interface IImageSourceNode
{
	event EventHandler ModelChanged;
}
