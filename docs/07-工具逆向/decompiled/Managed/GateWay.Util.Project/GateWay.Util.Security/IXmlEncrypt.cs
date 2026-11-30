using GateWay.Util.Interfaces;

namespace GateWay.Util.Security;

public interface IXmlEncrypt : IEncrypt, INaming
{
	string NodeNameplate { get; }

	string Encrypt(string text);

	string Decrypt(string text);
}
