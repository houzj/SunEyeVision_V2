using System.Collections.ObjectModel;
using System.ComponentModel;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class LogBindingModel : INotifyPropertyChanged
{
	public ObservableCollection<LogContect> _logInfoShow = new LockObservableCollection<LogContect>();

	public ObservableCollection<LogContect> LogInfoShow
	{
		get
		{
			return _logInfoShow;
		}
		set
		{
			_logInfoShow = value;
			NotifyPropertyChanged("LogInfoShow");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
