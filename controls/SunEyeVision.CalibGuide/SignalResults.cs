using System.ComponentModel;

namespace SunEyeVision.CalibGuide;

public class SignalResults : INotifyPropertyChanged
{
	private int index;

	private string signalContent;

	private string resultStatus;

	public int Index
	{
		get
		{
			return index;
		}
		set
		{
			if (index != value)
			{
				index = value;
				OnPropertyChanged("Index");
			}
		}
	}

	public string SignalContent
	{
		get
		{
			return signalContent;
		}
		set
		{
			if (signalContent != value)
			{
				signalContent = value;
				OnPropertyChanged("SignalContent");
			}
		}
	}

	public string ResultStatus
	{
		get
		{
			return resultStatus;
		}
		set
		{
			if (resultStatus != value)
			{
				resultStatus = value;
				OnPropertyChanged("ResultStatus");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}
}
