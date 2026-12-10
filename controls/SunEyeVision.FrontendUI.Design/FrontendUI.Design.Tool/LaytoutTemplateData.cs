using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.FrontendUI.Design.Tool;

internal class LaytoutTemplateData : INotifyPropertyChanged
{
	private FrameworkElement _laytoutGrid;

	private string _strName;

	public FrameworkElement LaytoutGridA
	{
		get
		{
			return _laytoutGrid;
		}
		set
		{
			_laytoutGrid = value;
			OnPropertyChanged("LaytoutGridA");
		}
	}

	public string NameA
	{
		get
		{
			return _strName;
		}
		set
		{
			_strName = value;
			OnPropertyChanged("NameA");
		}
	}

	public string FilePathA { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
