using System;
using System.IO;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.MarkInspVAUI;

/// <summary>
/// 模型文件加解密（原厂 .CommonControl/ModelCommonHelper.dll 的 EncryptionAndDecryptionHelper，
/// 该程序集仅此一个类型；来源 SHA256 见 legacy/docs/07-工具逆向/decompiled/ModuleControls/_sources.json）。
/// 有加密狗时按狗内密钥加解密模型文件（.emxml/.epmxml），无狗时原样返回。
/// </summary>
public static class EncryptionAndDecryptionHelper
{
	/// <summary>读取模型文件并解密；文件不存在时上抛原始异常。</summary>
	public static byte[] GetLibFile(string path)
	{
		FileStream stream = null;
		BinaryReader reader = null;
		try
		{
			stream = File.OpenRead(path);
			reader = new BinaryReader(stream);
			return GetDecryptedData(reader.ReadBytes((int)stream.Length));
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.Message);
			throw;
		}
		finally
		{
			reader?.Close();
			stream?.Close();
		}
	}

	/// <summary>写入模型文件（加密狗存在时加密）。失败时删除写了一半的文件。</summary>
	public static bool WriteLibFile(string path, byte[] libData)
	{
		FileStream stream = null;
		bool deleteOnFailure = false;
		try
		{
			byte[] data = GetEncryptedData(libData);
			if (data == null)
			{
				return false;
			}
			stream = new FileStream(path, FileMode.Create);
			stream.Write(data, 0, data.Length);
			stream.Close();
			return true;
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.Message);
			deleteOnFailure = true;
			throw;
		}
		finally
		{
			stream?.Close();
			if (File.Exists(path) & deleteOnFailure)
			{
				File.Delete(path);
			}
		}
	}

	private static byte[] GetDecryptedData(byte[] source)
	{
		byte[] data = source;
		if (data == null || data.Length == 0)
		{
			return data;
		}
		byte[] keyBuff = null;
		bool isEncrypted = false;
		byte[] dataOut = null;
		ServerSDKManager.serverSDKManager.mSolutionManager.CheckDataEncryptByDongle(data, ref isEncrypted);
		if (!isEncrypted)
		{
			return data;
		}
		bool containKey = false;
		ServerSDKManager.serverSDKManager.mSolutionManager.GetEncryptionFromDongle(ref keyBuff, ref containKey);
		if (keyBuff == null)
		{
			return data;
		}
		int error = ServerSDKManager.serverSDKManager.mSolutionManager.DataDecryptByDongle(data, keyBuff, ref dataOut);
		if (error != 0)
		{
			throw new SevCoreException(error);
		}
		return dataOut;
	}

	private static byte[] GetEncryptedData(byte[] source)
	{
		byte[] data = source;
		if (data == null || data.Length == 0)
		{
			return data;
		}
		byte[] keyBuff = null;
		bool containKey = false;
		byte[] dataOut = null;
		ServerSDKManager.serverSDKManager.mSolutionManager.GetEncryptionFromDongle(ref keyBuff, ref containKey);
		if (!containKey)
		{
			return data;
		}
		int error = ServerSDKManager.serverSDKManager.mSolutionManager.DataEncryptByDongle(data, keyBuff, ref dataOut);
		if (error != 0)
		{
			throw new SevCoreException(error);
		}
		return dataOut;
	}
}
