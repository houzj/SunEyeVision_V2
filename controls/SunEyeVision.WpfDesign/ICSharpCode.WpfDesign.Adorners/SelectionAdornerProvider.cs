using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Adorners;

/// <summary>
/// An adorner extension that is attached to selected components.
/// </summary>
[ExtensionServer(typeof(SelectionExtensionServer))]
public abstract class SelectionAdornerProvider : AdornerProvider
{
}
