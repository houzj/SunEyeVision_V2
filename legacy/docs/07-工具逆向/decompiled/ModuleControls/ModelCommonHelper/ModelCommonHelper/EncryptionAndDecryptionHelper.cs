using System;
using System.IO;
using Apps.Log;
using VM.PlatformSDKCS;

namespace ModelCommonHelper;

public static class EncryptionAndDecryptionHelper
{
	public static byte[] GetDecryptedData(byte[] source)
	{
		byte[] array = source;
		if (array != null && array.Length != 0)
		{
			byte[] keyBuff = null;
			bool isEncrypted = false;
			byte[] dataOut = null;
			ServerSDKManager.serverSDKManager.mSolutionManager.CheckDataEncryptByDongle(array, ref isEncrypted);
			if (isEncrypted)
			{
				bool bIsContainKey = false;
				ServerSDKManager.serverSDKManager.mSolutionManager.GetEncryptionFromDongle(ref keyBuff, ref bIsContainKey);
				if (keyBuff != null)
				{
					int num = ServerSDKManager.serverSDKManager.mSolutionManager.DataDecryptByDongle(array, keyBuff, ref dataOut);
					if (num != 0)
					{
						throw new VmException(num);
					}
					array = dataOut;
				}
			}
		}
		return array;
	}

	public static byte[] GetLibFile(string path)
	{
		FileStream fileStream = null;
		BinaryReader binaryReader = null;
		try
		{
			fileStream = File.OpenRead(path);
			binaryReader = new BinaryReader(fileStream);
			return GetDecryptedData(binaryReader.ReadBytes((int)fileStream.Length));
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.Message);
			throw ex;
		}
		finally
		{
			binaryReader?.Close();
			fileStream?.Close();
		}
	}

	public static byte[] GetEncryptedData(byte[] source)
	{
		byte[] array = source;
		if (array != null && array.Length != 0)
		{
			byte[] keyBuff = null;
			bool bIsContainKey = false;
			byte[] dataOut = null;
			ServerSDKManager.serverSDKManager.mSolutionManager.GetEncryptionFromDongle(ref keyBuff, ref bIsContainKey);
			if (bIsContainKey)
			{
				int num = ServerSDKManager.serverSDKManager.mSolutionManager.DataEncryptByDongle(array, keyBuff, ref dataOut);
				if (num != 0)
				{
					throw new VmException(num);
				}
				array = dataOut;
			}
		}
		return array;
	}

	public static bool WriteLibFile(string path, byte[] libData)
	{
		FileStream fileStream = null;
		bool flag = false;
		try
		{
			byte[] encryptedData = GetEncryptedData(libData);
			if (encryptedData == null)
			{
				return false;
			}
			fileStream = new FileStream(path, FileMode.Create);
			fileStream.Write(encryptedData, 0, encryptedData.Length);
			fileStream.Close();
			return true;
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.Message);
			flag = true;
			throw ex;
		}
		finally
		{
			fileStream?.Close();
			if (File.Exists(path) & flag)
			{
				File.Delete(path);
			}
		}
	}
}
