using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Adorners;

/// <summary>
/// An adorner extension that is attached permanently.
/// </summary>
[ExtensionServer(typeof(DefaultExtensionServer.PermanentWithDesignPanel))]
public abstract class PermanentAdornerProvider : AdornerProvider
{
}
