namespace VMControls.BaseInterface;

public interface IParamsConfig : IUserStringData, IUserBytesData
{
	string XmlPath { get; set; }

	uint TimeOut { get; set; }
}
