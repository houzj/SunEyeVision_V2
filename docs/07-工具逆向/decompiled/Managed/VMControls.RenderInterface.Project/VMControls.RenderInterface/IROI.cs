using System.ComponentModel;
using System.Windows.Input;

namespace VMControls.RenderInterface;

public interface IROI : INotifyPropertyChanged
{
	ICommand DataChangedCommand { get; set; }
}
