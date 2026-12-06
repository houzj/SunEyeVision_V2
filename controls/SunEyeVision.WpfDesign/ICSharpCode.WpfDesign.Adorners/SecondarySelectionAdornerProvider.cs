using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Adorners;

/// <summary>
/// An adorner extension that is attached to the secondary selection.
/// </summary>
[ExtensionServer(typeof(SecondarySelectionExtensionServer))]
public abstract class SecondarySelectionAdornerProvider : AdornerProvider
{
}
