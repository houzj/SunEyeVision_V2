using System.Threading.Tasks;
using System.Windows;
using SunEyeVision.Controls.Wpf;

namespace SunEyeVision.ModuleControl;

public class ParamsTabControl4FeatureMatch : TabWinBase
{
	public delegate void SaveBeforeClosing();

	public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register("Progress", typeof(double), typeof(ParamsTabControl4FeatureMatch), new PropertyMetadata(0.0));

	public static readonly DependencyProperty MaskMessageProperty = DependencyProperty.Register("MaskMessage", typeof(string), typeof(ParamsTabControl4FeatureMatch), new PropertyMetadata(null));

	public double Progress
	{
		get
		{
			return (double)GetValue(ProgressProperty);
		}
		set
		{
			SetValue(ProgressProperty, value);
		}
	}

	public virtual bool IsShowProgressMask { get; set; }

	public string MaskMessage
	{
		get
		{
			return (string)GetValue(MaskMessageProperty);
		}
		set
		{
			SetValue(MaskMessageProperty, value);
		}
	}

	public event SaveBeforeClosing BeforeClosing;

	public override void Close()
	{
		CloseWindow();
	}

	private async void CloseWindow()
	{
		IsEnabled = false;
		Task closeTask = Task.Factory.StartNew(() =>
		{
			BeforeClosing?.Invoke();
		});
		await closeTask;
		base.Close();
	}
}
