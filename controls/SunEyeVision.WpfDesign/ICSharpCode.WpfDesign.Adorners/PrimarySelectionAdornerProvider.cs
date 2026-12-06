using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Adorners;

/// <summary>
/// An adorner extension that is attached to the primary selection.
/// </summary>
[ExtensionServer(typeof(PrimarySelectionExtensionServer))]
public abstract class PrimarySelectionAdornerProvider : AdornerProvider
{
}
