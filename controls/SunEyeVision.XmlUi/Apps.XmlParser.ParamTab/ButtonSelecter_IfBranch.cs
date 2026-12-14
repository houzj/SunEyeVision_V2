namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 条件分支「判断条件」页的桥接控件（原厂 ButtonSelecter_IfBranch，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/IfBranchModuleControl/Apps.XmlParser.ParamTab/ButtonSelecter_IfBranch.cs）。
/// 只做一件事：页面初始化时把 DecimalDigits 传给条件表并触发 IfBranchText 回填（InitSource）。
/// </summary>
public class ButtonSelecter_IfBranch : BridgeItemBase
{
	private int _decimalDigits;

	public int DecimalDigits
	{
		get => _decimalDigits;
		set
		{
			if (_decimalDigits != value)
			{
				_decimalDigits = value;
				OnPropertyChanged("DecimalDigitsA");
			}
		}
	}

	/// <summary>绑定到 XAML 的 DecimalDigitsA（原厂同名属性，:29-40）。</summary>
	public int DecimalDigitsA
	{
		get => _decimalDigits;
		set => DecimalDigits = value;
	}

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		if (BridgeObjA is IfBranchModuleDynamicIO container)
		{
			container.InitSource(DecimalDigitsA);
		}
	}
}
