using System;
using System.Linq;
using System.Reflection;
using SunEyeVision.SourceCommon.UtilSpace;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public class VmProxyModule : VmModule, ISubjectModel
{
	private bool isSubLoaded = false;

	private VmModule _depositModule;

	public IVmModule DepositModule
	{
		get
		{
			if (!isSubLoaded)
			{
				isSubLoaded = true;
				Assembly assembly = VmModuleSet.LoadModuleDLL(StrModuleName);
				Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(VmModule).IsAssignableFrom(p));
				_depositModule = ActivatorWrap.CreateInstance(type, new object[1] { this }) as VmModule;
			}
			return _depositModule;
		}
	}

	private VmModule _targetModule => DepositModule as VmModule;

	public override VmIOCollection Outputs
	{
		get
		{
			IVmModule depositModule = DepositModule;
			return base.Outputs;
		}
	}

	public override VmIOCollection Inputs
	{
		get
		{
			IVmModule depositModule = DepositModule;
			return base.Inputs;
		}
	}

	public override bool IsContainsModel => _targetModule.IsContainsModel;

	public override bool IsDynamicModu => _targetModule.IsDynamicModu;

	public override bool IsConfigTriggerSaveModel => _targetModule.IsConfigTriggerSaveModel;

	public override bool NeedConfirm => _targetModule.NeedConfirm;

	public override bool NeedMergeValueInLoop => _targetModule.NeedMergeValueInLoop;

	public override bool ConfigCheck => _targetModule.ConfigCheck;

	protected internal override bool IsGression => _targetModule.IsGression;

	void ISubjectModel.InitLoad()
	{
		IVmModule depositModule = DepositModule;
	}

	public VmProxyModule(object param, string typeName = null)
		: base(param, typeName)
	{
	}

	protected override void ReloadModuleData()
	{
		_targetModule.ReloadModule();
	}

	protected override void PasteFinish(VmModule oldMode, object moduMap)
	{
		_targetModule.ToPasteFinish(oldMode, moduMap);
	}

	protected override void Paste(VmModule oldMode, object moduMap)
	{
		_targetModule.ToPaste(oldMode, moduMap);
	}

	protected internal override object Export()
	{
		return _targetModule.Export();
	}

	protected internal override void ModuleOperate(object objPram)
	{
		_targetModule.ModuleOperate(objPram);
	}

	protected internal override bool SpModuleCheck(object objPram)
	{
		return _targetModule.SpModuleCheck(objPram);
	}

	public override void ReFlashReadyState()
	{
		_targetModule.ReFlashReadyState();
	}

	public override void InitGlobalIo()
	{
		_targetModule.InitGlobalIo();
	}

	public override byte[] GetModel()
	{
		return _targetModule.GetModel();
	}

	public override void ImportModel(object model)
	{
		_targetModule.ImportModel(model);
	}

	public override void Dispose()
	{
		_targetModule.Dispose();
	}
}
