namespace SunEyeVision.Frontend.Interface;

public interface IEncrypt
{
	byte[] Encrypt(byte[] data);

	byte[] Decrypt(byte[] data);
}
