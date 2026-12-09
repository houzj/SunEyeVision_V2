using System.ComponentModel;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Xml;

namespace SunEyeVision.FrontendUI.Design.TestDesigner;

public class ParameterClassA : BaseNode, IDesignDataSourceDisplayName, INotifyPropertyChanged
{
	private string _b;

	private int _a;

	private bool _bA;

	private float _d;

	private double _e;

	[ShowInDesignerAsDataSource("参数b(string)")]
	public string B
	{
		get
		{
			return _b;
		}
		set
		{
			_b = value;
			OnPropertyChanged("B");
		}
	}

	[ShowInDesignerAsDataSource("参数a(int)")]
	public int A
	{
		get
		{
			return _a;
		}
		set
		{
			_a = value;
			OnPropertyChanged("A");
		}
	}

	[ShowInDesignerAsDataSource("参数BA(BOOL)")]
	public bool BA
	{
		get
		{
			return _bA;
		}
		set
		{
			_bA = value;
			OnPropertyChanged("BA");
		}
	}

	[ShowInDesignerAsDataSource("参数d(float)")]
	public float D
	{
		get
		{
			return _d;
		}
		set
		{
			_d = value;
			OnPropertyChanged("D");
		}
	}

	[ShowInDesignerAsDataSource("参数e(double)")]
	public double E
	{
		get
		{
			return _e;
		}
		set
		{
			_e = value;
			OnPropertyChanged("E");
		}
	}

	public double e { get; set; }

	public int C { get; set; }

	public string DisplayNameA { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
