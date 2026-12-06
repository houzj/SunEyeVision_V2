using System.ComponentModel;

namespace SunEyeVision.CommonData;

/// <summary>
/// 属性变更通知基类（原厂 VM.CommonData.NotifyPropertyChangedBase）。
/// </summary>
public class NotifyPropertyChangedBase : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
