namespace SunEyeVision.Frontend.Interface;

public interface IXmlEncrypt : IEncrypt, INaming
{
	string NodeNameplate { get; }

	string Encrypt(string text);

	string Decrypt(string text);
}
