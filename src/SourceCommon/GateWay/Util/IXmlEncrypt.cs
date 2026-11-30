using SunEyeVision.SourceCommon.GateWay.Util.Interfaces;

namespace SunEyeVision.SourceCommon.GateWay.Util.Security;

public interface IXmlEncrypt : IEncrypt, INaming
{
	string NodeNameplate { get; }

	string Encrypt(string text);

	string Decrypt(string text);
}
