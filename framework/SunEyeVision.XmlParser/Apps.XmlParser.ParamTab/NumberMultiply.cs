using System;
using System.Xml;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 图像拼接标定的「拼接方式」控件：两个数字框用 X 连接，表示 mXn（m 行、n 列）。
///
/// 原厂：<c>Apps.XmlParser.ParamTab.NumberMultiply</c>
/// （artifacts/decomp/stitch/control/Apps.XmlParser.ParamTab/NumberMultiply.cs:7-233）。
/// 行列乘积 = 模型拼接的图片数：乘积超出 [2,100] 时红框提示（TBorderThicknessA=1），
/// 且修改行列后把乘积回写给 ImageNum（NumberMultiply.cs:188-215）。
/// 本方没有对应的原生算子证据，这里只迁移参数页语义，不改动取值规则。
/// </summary>
public class NumberMultiply : NameValueItem
{
	private const int MVBSTITCH_MIN_IMG_NUM = 2;

	private const int MVBSTITCH_MAX_IMG_NUM = 100;

	public string CurValue;

	public string DefaultValue;

	public int LeftValue;

	public int RightValue;

	private int TBorderThickness;

	public int MinValue = 1;

	public int MaxValue = 100;

	public int IncValue = 1;

	/// <summary>
	/// 是否允许把乘积回写 ImageNum。ImageNum 自己回写 ImageMatrix 时先置 false 再置 true，
	/// 避免两边互相覆盖（原厂 NumberMultiply.cs:29、ImgStitchInteger.cs:69-75）。
	/// </summary>
	internal bool needUpdateImageNumber = true;

	private bool isGettingParam = false;

	public string CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			if (CurValue != value || !CheckValueChanged(LeftValue, RightValue))
			{
				CurValue = value;
				if (!isGettingParam)
				{
					SetParamUnit();
				}
				if (!string.IsNullOrEmpty(CurValue))
				{
					string[] array = CurValue.Split('X');
					if (array.Length == 2)
					{
						LeftValueA = int.Parse(array[0]);
						RightValueA = int.Parse(array[1]);
					}
				}
				OnPropertyChanged("CurValueA");
			}
		}
	}

	public override string Value
	{
		get
		{
			return CurValueA;
		}
		set
		{
			CurValueA = value;
		}
	}

	public int LeftValueA
	{
		get
		{
			return LeftValue;
		}
		set
		{
			if (LeftValue != value)
			{
				LeftValue = value;
				OnPropertyChanged("LeftValueA");
				if (CheckValueChanged(value, RightValueA) && !isGettingParam)
				{
					UpdateImageNumber();
					CurValueA = LeftValueA + "X" + RightValueA;
				}
			}
		}
	}

	public int RightValueA
	{
		get
		{
			return RightValue;
		}
		set
		{
			if (RightValue != value)
			{
				RightValue = value;
				OnPropertyChanged("RightValueA");
				if (CheckValueChanged(LeftValueA, value) && !isGettingParam)
				{
					UpdateImageNumber();
					CurValueA = LeftValueA + "X" + RightValueA;
				}
			}
		}
	}

	public int Product => LeftValueA * RightValueA;

	public int TBorderThicknessA
	{
		get
		{
			return TBorderThickness;
		}
		set
		{
			if (TBorderThickness != value)
			{
				TBorderThickness = value;
				OnPropertyChanged("TBorderThicknessA");
			}
		}
	}

	public int MinValueA
	{
		get
		{
			return MinValue;
		}
		set
		{
			if (MinValue != value)
			{
				MinValue = value;
				OnPropertyChanged("MinValueA");
			}
		}
	}

	public int MaxValueA
	{
		get
		{
			return MaxValue;
		}
		set
		{
			if (MaxValue != value)
			{
				MaxValue = value;
				OnPropertyChanged("MaxValueA");
			}
		}
	}

	public int IncValueA
	{
		get
		{
			return IncValue;
		}
		set
		{
			if (IncValue != value)
			{
				IncValue = value;
				OnPropertyChanged("IncValueA");
			}
		}
	}

	public override BaseNode Init(XmlNode node)
	{
		base.Init(node);
		CheckValueChanged(LeftValue, RightValue);
		return this;
	}

	/// <summary>乘积必须落在 [2,100]，否则红框提示（原厂 NumberMultiply.cs:188-198）。</summary>
	private bool CheckValueChanged(int left, int right)
	{
		int num = left * right;
		if (num < MVBSTITCH_MIN_IMG_NUM || num > MVBSTITCH_MAX_IMG_NUM)
		{
			TBorderThicknessA = 1;
			return false;
		}
		TBorderThicknessA = 0;
		return true;
	}

	public void UpdateImageNumber()
	{
		if (!needUpdateImageNumber || !(GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot)
			|| !(algorithmTabRoot.FindBaseNodeByName("ImageNum") is Integer integer))
		{
			return;
		}
		integer.CurValueA = Product;
		integer.SetParamUnit();
	}

	/// <summary>
	/// 原厂逻辑：空 AccessMode 或不含 r 直接算取值失败（返回 -2）；
	/// 当前行列乘积非法时回退到上次成功读到的 OldValue（NumberMultiply.cs:217-233）。
	/// </summary>
	public override int GetParamUnit()
	{
		isGettingParam = true;
		if (string.IsNullOrEmpty(AccessMode) || !AccessMode.ToLower().Contains("r"))
		{
			OnGetValueCompleted(success: false);
			isGettingParam = false;
			return -2;
		}
		if (OldValue != null && !CheckValueChanged(LeftValue, RightValue))
		{
			CurValueA = OldValue;
		}
		int paramUnitByZmq = GetParamUnitByZmq();
		isGettingParam = false;
		return paramUnitByZmq;
	}
}
