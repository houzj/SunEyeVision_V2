using System;
using System.IO;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.ControlCompat;

/// <summary>
/// 模型文件加解密（原厂 <c>ModelCommonHelper.EncryptionAndDecryptionHelper</c>，
/// Applications\Module(sp)\x64\.CommonControl\ModelCommonHelper.dll，该程序集只有这一个类型）。
/// 证据：ilspycmd ModelCommonHelper.dll → EncryptionAndDecryptionHelper（GetLibFile / WriteLibFile /
/// GetDecryptedData / GetEncryptedData 四个静态方法）。
///
/// 语义：有加密狗时用狗内密钥加解密（模型文件 .emxml/.epmxml），无狗时原样读写。
/// 与 T168 前 XmlUi 内 ModelLibCrypto 的旧实现同源（该副本与 MarkInspVAUI 的旧副本已删除）；
/// 差异：本类保留原厂类型名与 4 个方法名，
/// 面板 code-behind 的调用点不用改名，只需把 using 从 ModelCommonHelper 换成 SunEyeVision.ControlCompat。
/// </summary>
public static class EncryptionAndDecryptionHelper
{
	/// <summary>读模型文件并解密（原厂 GetLibFile）。</summary>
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

	/// <summary>写模型文件（原厂 WriteLibFile）：有狗时加密；写失败时删除半截文件。</summary>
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

	/// <summary>按加密狗状态解密数据（原厂 GetDecryptedData）：无狗或未加密时原样返回。</summary>
	public static byte[] GetDecryptedData(byte[] source)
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

	/// <summary>按加密狗状态加密数据（原厂 GetEncryptedData）：无狗时原样返回。</summary>
	public static byte[] GetEncryptedData(byte[] source)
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
