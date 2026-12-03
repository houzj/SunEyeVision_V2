using System.ComponentModel;
using System.Windows.Input;

namespace SunEyeVision.SourceContracts;

public interface IROI : INotifyPropertyChanged
{
	ICommand DataChangedCommand { get; set; }
}
