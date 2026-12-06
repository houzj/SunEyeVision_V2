namespace SunEyeVision.DesignerModifyDataSource;

public class InfoBase<T> : IReflectionResult where T : class
{
	public object OwnerObjA { get; set; }

	public T TA { get; set; }

	public string DisplayNameA { get; set; }

	public string ValueDisplayNameA { get; set; }

	public string DataPathA { get; set; }

	public InfoBase(object ownerObj, T prop, string strDisplayName, string strDataPath, string strValueDisplayName)
	{
		DisplayNameA = strDisplayName;
		TA = prop;
		OwnerObjA = ownerObj;
		DataPathA = strDataPath;
		ValueDisplayNameA = strValueDisplayName;
	}

	public override string ToString()
	{
		return ValueDisplayNameA;
	}
}
