using System;

namespace SunEyeVision.ExternalCall.PatCreate;

/// <summary>
/// 特征建模原生库的托管壳（原厂 <c>HikExternalCall.PatCreate.PatCreateManager</c>，VM.ExternalCall.dll）。
/// 证据：decompiled/Managed/MVDSDK.VM.ExternalCall.Project/HikExternalCall.PatCreate/PatCreateManager.cs:1-135
/// （8 个 DllImport 到 myLibs/PatCreate.dll：CreatePat/CreateDipolePat/CreateFastPat/CreateGrayPat/
///  CreateMarkFindPat/FreePat/GetPatAlgorithmVersion）。
///
/// 本仓**未部署** PatCreate.dll（原厂在 Applications\myLibs\，属运行时原生件，未随本产品发布），
/// 所以这里不伪造建模结果：每个入口显式抛 <see cref="NotSupportedException"/> 并说明接入点。
/// 面板仍按原厂流程调用（训练页先建模型再校验），异常由面板既有的 try/catch 转成提示，
/// 不会静默产出空模型。接入原生库时只需替换本类的 4 个方法体。
/// </summary>
public sealed class PatCreateManager
{
	private static readonly PatCreateManager instance = new PatCreateManager();

	private PatCreateManager()
	{
	}

	public static PatCreateManager GetInstance()
	{
		return instance;
	}

	/// <summary>通用建模（原厂 CreatePatE）。</summary>
	public int CreatePatE(ref CREATE_PAT_INPUT_INFO inputInfo, IntPtr outputInfo)
	{
		throw CreateNotSupported(nameof(CreatePatE));
	}

	/// <summary>快速建模（原厂 CreateFastPatE）。</summary>
	public int CreateFastPatE(ref CREATE_PAT_INPUT_INFO inputInfo, IntPtr outputInfo)
	{
		throw CreateNotSupported(nameof(CreateFastPatE));
	}

	/// <summary>偶极子建模（原厂 CreateDipolePatE）。字符/标记缺陷检测的定位模型走这条。</summary>
	public int CreateDipolePatE(ref CREATE_PAT_INPUT_INFO inputInfo, IntPtr outputInfo)
	{
		throw CreateNotSupported(nameof(CreateDipolePatE));
	}

	/// <summary>灰度建模（原厂 CreateGrayPatE）。</summary>
	public int CreateGrayPatE(ref CREATE_PAT_INPUT_INFO inputInfo, IntPtr outputInfo)
	{
		throw CreateNotSupported(nameof(CreateGrayPatE));
	}

	/// <summary>标记查找建模（原厂 CreateMarkFindPatE，入参按指针透传）。</summary>
	public int CreateMarkFindPatE(IntPtr inputInfo, IntPtr outputInfo)
	{
		throw CreateNotSupported(nameof(CreateMarkFindPatE));
	}

	/// <summary>释放模型内存（原厂 FreePatE；未建过模型时调用应为空操作）。</summary>
	public void FreePatE(IntPtr modelData)
	{
	}

	/// <summary>建模算法版本（原厂 GetPatAlgorithmVersionE；未接入原生库时返回 0）。</summary>
	public int GetPatAlgorithmVersionE()
	{
		return 0;
	}

	private static NotSupportedException CreateNotSupported(string entry)
	{
		return new NotSupportedException(
			$"特征建模原生库 PatCreate.dll 未部署，{entry} 不可用。" +
			"本仓运行期算法不依赖该原生库；如需在原厂面板里生成定位模型，请在 " +
			"SunEyeVision.ControlCompat 的 PatCreateManager 中接入原生库或改用本方训练器。");
	}
}
