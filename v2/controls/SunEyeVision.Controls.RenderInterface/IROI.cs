using System.ComponentModel;
using System.Windows.Input;

namespace SunEyeVision.Controls.RenderInterface;

public interface IROI : INotifyPropertyChanged
{
	ICommand DataChangedCommand { get; set; }
}
