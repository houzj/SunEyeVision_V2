using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Services;

internal class DesignerKeyBindings : IKeyBindingService
{
	private readonly DesignSurface _surface;

	private Collection<KeyBinding> _bindings;

	public object Owner => _surface;

	public DesignerKeyBindings(DesignSurface surface)
	{
		_surface = surface;
		_bindings = new Collection<KeyBinding>();
	}

	public void RegisterBinding(KeyBinding binding)
	{
		if (binding != null)
		{
			_surface.InputBindings.Add(binding);
			_bindings.Add(binding);
		}
	}

	public void DeregisterBinding(KeyBinding binding)
	{
		if (_bindings.Contains(binding))
		{
			_surface.InputBindings.Remove(binding);
			_bindings.Remove(binding);
		}
	}

	public KeyBinding GetBinding(KeyGesture gesture)
	{
		return _bindings.FirstOrDefault((KeyBinding binding) => binding.Key == gesture.Key && binding.Modifiers == gesture.Modifiers);
	}
}
