using System.ComponentModel;
using System.IO;
using System.Windows.Media.Imaging;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 训练图条目（原厂 <c>VM.ModuleControl.ImageEntity</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → ImageEntity.cs:1-215。
/// 属性/字段名与变更通知行为按原厂保留（BatchTrainPage 的列表模板直接绑 ImageSource/IsCalibrated/ImageLabel…）。
/// 本仓 Controls.Wpf / MarkInspUI 里各有一份同名副本（命名空间不同），这里是**控件侧公共垫层**的正式位置。
/// </summary>
public class ImageEntity : INotifyPropertyChanged
{
	private BitmapImage imageSource;

	private bool isCalibrated;

	private bool isOKCalibrated;

	private bool isVerify;

	private bool isOKVerify;

	private int imageScore;

	private string imageLabel;

	private bool isVisible = true;

	public byte[] Buffer;

	public MVBI_BOX_F[] Boxes = null;

	public MVBI_BOX_F MatchBox;

	public byte[] ImageBuffer;

	public string ImagePath { get; set; }

	public string ImageName
	{
		get => Path.GetFileName(ImagePath);
		set { }
	}

	public int ImageWidth { get; set; }

	public int ImageHeight { get; set; }

	public int ImageSize { get; set; }

	public BitmapImage ImageSource
	{
		get => imageSource;
		set
		{
			if (imageSource != value)
			{
				imageSource = value;
				NotifyPropertyChanged(nameof(ImageSource));
			}
		}
	}

	public bool IsCalibrated
	{
		get => isCalibrated;
		set
		{
			if (isCalibrated != value)
			{
				isCalibrated = value;
				NotifyPropertyChanged(nameof(IsCalibrated));
			}
		}
	}

	public bool IsOKCalibrated
	{
		get => isOKCalibrated;
		set
		{
			if (isOKCalibrated != value)
			{
				isOKCalibrated = value;
				NotifyPropertyChanged(nameof(IsOKCalibrated));
			}
		}
	}

	public bool IsVerify
	{
		get => isVerify;
		set
		{
			if (value != isVerify)
			{
				isVerify = value;
				NotifyPropertyChanged(nameof(IsVerify));
			}
		}
	}

	public bool IsOKVerify
	{
		get => isOKVerify;
		set
		{
			if (value != isOKVerify)
			{
				isOKVerify = value;
				NotifyPropertyChanged(nameof(IsOKVerify));
			}
		}
	}

	public int ImageScore
	{
		get => imageScore;
		set
		{
			if (value != imageScore)
			{
				imageScore = value;
				NotifyPropertyChanged(nameof(ImageScore));
			}
		}
	}

	public string ImageLabel
	{
		get => imageLabel;
		set
		{
			if (value != imageLabel)
			{
				imageLabel = value;
				NotifyPropertyChanged(nameof(ImageLabel));
			}
		}
	}

	public bool IsVisible
	{
		get => isVisible;
		set
		{
			isVisible = value;
			NotifyPropertyChanged(nameof(IsVisible));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
