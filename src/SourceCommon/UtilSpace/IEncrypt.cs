namespace SunEyeVision.SourceCommon.UtilSpace.Security;

public interface IEncrypt
{
	byte[] Encrypt(byte[] data);

	byte[] Decrypt(byte[] data);
}
