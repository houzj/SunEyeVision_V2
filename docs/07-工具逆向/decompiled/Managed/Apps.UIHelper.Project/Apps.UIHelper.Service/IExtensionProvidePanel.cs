using System.Collections.Generic;
using System.ComponentModel.Design;

namespace Apps.UIHelper.Service;

public interface IExtensionProvidePanel
{
	ICollection<AdornerPanel> Adorners { get; }

	AdornerLayer AdornerLayer { get; }

	ServiceContainer Services { get; }
}
