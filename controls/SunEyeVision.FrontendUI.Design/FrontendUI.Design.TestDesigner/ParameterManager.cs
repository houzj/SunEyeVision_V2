using System.Collections.Generic;
using SunEyeVision.DesignerModifyDataSource;

namespace SunEyeVision.FrontendUI.Design.TestDesigner;

public class ParameterManager : SingletonBase<ParameterManager>
{
	public int _a = 56;

	private byte _bt = 23;

	private float _d;

	private double _e;

	private string _b;

	public List<ParameterClassA> _ParamList = new List<ParameterClassA>();

	[ShowInDesignerAsDataSource("参数A(int)")]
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

	[ShowInDesignerAsDataSource("参数Bt(Byte)")]
	public byte Bt
	{
		get
		{
			return _bt;
		}
		set
		{
			_bt = value;
			OnPropertyChanged("Bt");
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

	[ShowInDesignerAsDataSource("参数b1(string)")]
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

	public int C { get; set; }

	[ShowInDesignerAsDataSource("参数列表1")]
	public List<ParameterClassA> ParamList
	{
		get
		{
			return _ParamList;
		}
		set
		{
			_ParamList = value;
		}
	}

	private ParameterManager()
	{
		ParamList.Add(new ParameterClassA
		{
			B = "1",
			C = 2,
			DisplayNameA = "DN",
			BA = true
		});
		ParamList.Add(new ParameterClassA
		{
			B = "1",
			C = 2,
			DisplayNameA = "DN1"
		});
	}

	public void SaveToFile(string strFilePath)
	{
		Save(strFilePath);
	}
}
