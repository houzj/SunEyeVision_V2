using SunEyeVision.SourceCommon.UtilSpace.Interfaces;

namespace SunEyeVision.SourceCommon.UtilSpace.Security;

public interface IXmlEncrypt : IEncrypt, INaming
{
	string NodeNameplate { get; }

	string Encrypt(string text);

	string Decrypt(string text);
}
