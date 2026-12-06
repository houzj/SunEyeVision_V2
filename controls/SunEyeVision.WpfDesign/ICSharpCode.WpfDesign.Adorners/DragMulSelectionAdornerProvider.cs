using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Adorners;

/// <summary>
/// An adorner extension that is attached to selected components.
/// </summary>
[ExtensionServer(typeof(DragMulSelectionExtensionServer))]
public abstract class DragMulSelectionAdornerProvider : AdornerProvider
{
}
