namespace SunEyeVision.SourceCommon.GateWay.Util.Security;

public interface IEncrypt
{
	byte[] Encrypt(byte[] data);

	byte[] Decrypt(byte[] data);
}
