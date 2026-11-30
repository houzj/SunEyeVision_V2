namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class AddressDataSetA : AddressDataSetBase
{
	public new double AddressHeight = 390.0;

	public override double BaseHeight => 390.0;

	public override double AddressHeightA
	{
		get
		{
			return AddressHeight;
		}
		set
		{
			AddressHeight = value;
			OnPropertyChanged("AddressHeightA");
		}
	}
}
