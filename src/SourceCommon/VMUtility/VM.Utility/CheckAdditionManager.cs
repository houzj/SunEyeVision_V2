using System.ComponentModel;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.VMUtility;

public class CheckAdditionManager : INotifyPropertyChanged
{
	private static object syncObj = new object();

	public static CheckAdditionManager instance = null;

	public static CheckAdditionManager Instance => GetInstance();

	public bool IsExistAddition => CheckAdditionExist.IsExistAddition;

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public static CheckAdditionManager GetInstance()
	{
		if (instance == null)
		{
			lock (syncObj)
			{
				if (instance == null)
				{
					instance = new CheckAdditionManager();
				}
			}
		}
		return instance;
	}
}
