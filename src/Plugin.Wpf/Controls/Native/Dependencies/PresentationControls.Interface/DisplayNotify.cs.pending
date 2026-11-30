using System.ComponentModel;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public class DisplayNotify : INotifyPropertyChanged
{
	private string _displayNameA;

	private bool isUndoStack = true;

	public string DisplayNameA
	{
		get
		{
			return _displayNameA;
		}
		set
		{
			if (_displayNameA != value)
			{
				_displayNameA = value;
				OnPropertyChanged("DisplayNameA");
			}
		}
	}

	public bool IsUndoStack
	{
		get
		{
			return isUndoStack;
		}
		set
		{
			isUndoStack = value;
			OnPropertyChanged("IsUndoStack");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
