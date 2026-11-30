using System.Collections.Generic;
using System.ComponentModel.Design;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public interface IExtensionProvidePanel
{
	ICollection<AdornerPanel> Adorners { get; }

	AdornerLayer AdornerLayer { get; }

	ServiceContainer Services { get; }
}
