using System.ComponentModel;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 进度提示数据（原厂 <c>VM.ModuleControl.ProgressDialogContext</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → ProgressDialogContext.cs:1-84。
/// 默认值与原厂一致：Msg="正在加载"、Percent=0、IsShowProgressBar=true；
/// 属性名是 Msg（不是 Message），面板的绑定路径按原厂写。
/// </summary>
public class ProgressDialogContext : INotifyPropertyChanged
{
	private string msg;

	private int percent;

	private bool isShowProgressBar;

	public ProgressDialogContext()
	{
		msg = "正在加载";
		percent = 0;
		isShowProgressBar = true;
	}

	public ProgressDialogContext(string msg)
	{
		this.msg = msg;
		percent = 0;
		isShowProgressBar = true;
	}

	public string Msg
	{
		get => msg;
		set
		{
			if (msg != value)
			{
				msg = value;
				OnPropertyChanged(nameof(Msg));
			}
		}
	}

	public int Percent
	{
		get => percent;
		set
		{
			if (percent != value)
			{
				percent = value;
				OnPropertyChanged(nameof(Percent));
			}
		}
	}

	public bool IsShowProgressBar
	{
		get => isShowProgressBar;
		set
		{
			if (isShowProgressBar != value)
			{
				isShowProgressBar = value;
				OnPropertyChanged(nameof(IsShowProgressBar));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
