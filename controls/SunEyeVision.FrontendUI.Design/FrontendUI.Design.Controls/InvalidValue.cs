using System;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class InvalidValue
{
	public InvalidStatus InvalidStatus { get; internal set; }

	public override string ToString()
	{
		return InvalidStatus switch
		{
			InvalidStatus.Filter => "-", 
			InvalidStatus.Unknown => "-", 
			InvalidStatus.Module => "-", 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
