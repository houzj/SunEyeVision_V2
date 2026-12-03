namespace SunEyeVision.SourceContracts;

public interface IVmExternPath
{
	object GetExternNode(string key);

	void InitNode(object datas = null);

	void PasteNode(object datas = null);
}
