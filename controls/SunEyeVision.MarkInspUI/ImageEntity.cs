using System.ComponentModel;
using System.Windows.Media;

namespace SunEyeVision.MarkInspUI;

/// <summary>
/// 训练页批量图片条目（原厂 <c>VMControls.WPF.ImageEntity</c> 的显示面）。
/// 本仓 Controls.Wpf 内的同名类只有缩略图字段，参数页需要 ImageWidth/ImageHeight、标定状态与勾选状态，
/// 因此按原厂 XAML/CS 实际使用面补本类；图片像素本身仍由 ImageData/CurImage 承载。
/// </summary>
public class ImageEntity : INotifyPropertyChanged
{
	private string imagePath;
	private ImageSource imageSource;
	private int imageWidth;
	private int imageHeight;
	private bool isCalibrated;
	private bool isOkCalibrated;
	private bool isChecked;

	public string ImagePath
	{
		get => imagePath;
		set
		{
			imagePath = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImagePath)));
		}
	}

	public string ImageName
	{
		get => imagePath;
		set => ImagePath = value;
	}

	public ImageSource ImageSource
	{
		get => imageSource;
		set
		{
			imageSource = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImageSource)));
		}
	}

	public int ImageWidth
	{
		get => imageWidth;
		set
		{
			imageWidth = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImageWidth)));
		}
	}

	public int ImageHeight
	{
		get => imageHeight;
		set
		{
			imageHeight = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImageHeight)));
		}
	}

	public bool IsCalibrated
	{
		get => isCalibrated;
		set
		{
			isCalibrated = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCalibrated)));
		}
	}

	public bool IsOKCalibrated
	{
		get => isOkCalibrated;
		set
		{
			isOkCalibrated = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsOKCalibrated)));
		}
	}

	public bool IsChecked
	{
		get => isChecked;
		set
		{
			isChecked = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsChecked)));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;
}
