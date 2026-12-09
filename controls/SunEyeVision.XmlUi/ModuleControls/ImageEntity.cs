using System.ComponentModel;
using System.IO;
using SunEyeVision.Data;
using SunEyeVision.ModuleControl;

namespace SunEyeVision.XmlUi.ModuleControls;

/// <summary>
/// 缩略图实体类
/// </summary>
public class ImageEntity : INotifyPropertyChanged
{
	private object _ImageSource;

	private bool isCheck;

	/// <summary>
	/// 图片
	/// </summary>
	public object ImageSource
	{
		get
		{
			return _ImageSource;
		}
		set
		{
			if (_ImageSource != value)
			{
				_ImageSource = value;
				OnPropertyChanged("ImageSource");
			}
		}
	}

	/// <summary>
	/// 索引
	/// </summary>
	public int ImageWidth { get; set; }

	public int ImageHeight { get; set; }

	public int ImageIndex { get; set; }

	/// <summary>
	/// 图片路径
	/// </summary>
	public string ImagePath { get; set; }

	public string ImageName
	{
		get
		{
			return Path.GetFileName(ImagePath);
		}
		set
		{
		}
	}

	/// <summary>缺陷检测训练图附加字段（原厂 ModelCommonHelper 版 ImageEntity 的检出面）：
	/// 标定/验证标记、分数、缺陷框、匹配框。占位保留字段，语义在 BatchTrainPage 的调用点。</summary>
	public bool IsCalibrated { get; set; }

	public bool IsOKCalibrated { get; set; }

	public bool IsVerify { get; set; }

	public bool IsOKVerify { get; set; }

	public double ImageScore { get; set; }

	public MVBI_BOX_F[] Boxes { get; set; }

	public MVBI_BOX_F MatchBox { get; set; }

	public bool IsCheck
	{
		get
		{
			return isCheck;
		}
		set
		{
			if (isCheck != value)
			{
				isCheck = value;
				OnPropertyChanged("IsCheck");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
