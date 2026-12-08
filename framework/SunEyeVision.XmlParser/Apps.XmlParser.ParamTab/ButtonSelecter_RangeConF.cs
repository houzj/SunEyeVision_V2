namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 条件检测「判断条件」页桥接控件（原厂 ButtonSelecter_RangeConF，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/IfModuleControl/Apps.XmlParser.ParamTab/ButtonSelecter_RangeConF.cs）。
/// 原厂还实现 ISubInfoCollection，把每行 Min/Max 子项暴露给订阅树；本平台参数页不需要该集合，
/// 这里只保留 DecimalDigits → InitSource 的主职责。
/// </summary>
public class ButtonSelecter_RangeConF : BridgeItemBase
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

	/// <summary>绑定到 XAML 的 DecimalDigitsA（原厂同名属性，:33-44）。</summary>
	public int DecimalDigitsA
	{
		get => _decimalDigits;
		set => DecimalDigits = value;
	}

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		if (BridgeObjA is IfModuleDynamicIO container)
		{
			container.InitSource(DecimalDigitsA);
		}
	}
}
