using System.Windows.Input;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Service that handles all the key bindings in the designer.
/// </summary>
public interface IKeyBindingService
{
	/// <summary>
	/// Gets the object to which the bindings are being applied
	/// </summary>
	object Owner { get; }

	/// <summary>
	/// Register <paramref name="binding" /> with <see cref="P:ICSharpCode.WpfDesign.IKeyBindingService.Owner" />.
	/// </summary>
	/// <param name="binding">The binding to be applied.</param>
	void RegisterBinding(KeyBinding binding);

	/// <summary>
	/// De-register <paramref name="binding" /> with <see cref="P:ICSharpCode.WpfDesign.IKeyBindingService.Owner" />.
	/// </summary>
	/// <param name="binding">The binding to be applied.</param>
	void DeregisterBinding(KeyBinding binding);

	/// <summary>
	/// Gets binding for the corresponding gesture otherwise returns null.
	/// </summary>
	/// <param name="gesture">The keyboard gesture requested.</param>
	KeyBinding GetBinding(KeyGesture gesture);
}
