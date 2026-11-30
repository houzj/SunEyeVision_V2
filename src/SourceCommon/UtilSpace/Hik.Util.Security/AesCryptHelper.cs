using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using SunEyeVision.SourceCommon.UtilSpace.Interfaces;

namespace SunEyeVision.SourceCommon.UtilSpace.Security;

public class AesCryptHelper : IXmlEncrypt, IEncrypt, INaming
{
	private static object syncObj = new object();

	private static AesCryptHelper instance = null;

	private static readonly byte[] MY_IV = new byte[16]
	{
		18, 52, 86, 120, 144, 171, 205, 239, 18, 52,
		86, 120, 144, 171, 205, 239
	};

	private const string publicKey = "hikhz.pcsoftdept";

	public string NodeNameplate => "HikXmlSecurityInfo_A1";

	public string FriendlyName => "AES算法";

	private AesCryptHelper()
	{
	}

	public static AesCryptHelper GetInstance()
	{
		lock (syncObj)
		{
			if (instance == null)
			{
				instance = new AesCryptHelper();
			}
		}
		return instance;
	}

	public string Encrypt(string text)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		bytes = Encrypt(bytes);
		return Convert.ToBase64String(bytes);
	}

	public string Decrypt(string text)
	{
		byte[] data = Convert.FromBase64String(text);
		data = Decrypt(data);
		string text2 = Encoding.UTF8.GetString(data);
		return text2.TrimEnd(default(char));
	}

	public byte[] Encrypt(byte[] data)
	{
		SymmetricAlgorithm symmetricAlgorithm = Rijndael.Create();
		symmetricAlgorithm.Key = Encoding.UTF8.GetBytes("hikhz.pcsoftdept");
		symmetricAlgorithm.IV = MY_IV;
		using MemoryStream memoryStream = new MemoryStream();
		using CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(data, 0, data.Length);
		cryptoStream.FlushFinalBlock();
		return memoryStream.ToArray();
	}

	public byte[] Decrypt(byte[] data)
	{
		SymmetricAlgorithm symmetricAlgorithm = Rijndael.Create();
		symmetricAlgorithm.Key = Encoding.UTF8.GetBytes("hikhz.pcsoftdept");
		symmetricAlgorithm.IV = MY_IV;
		byte[] array = new byte[data.Length];
		using (MemoryStream stream = new MemoryStream(data))
		{
			using CryptoStream cryptoStream = new CryptoStream(stream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Read);
			cryptoStream.Read(array, 0, array.Length);
		}
		return array;
	}
}
