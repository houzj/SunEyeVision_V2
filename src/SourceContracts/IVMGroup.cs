using System;

namespace SunEyeVision.SourceContracts;

public interface IVMGroup : IVmModuleSet, IVmFrameBase, IParent, IChildren, IDisposable, IVmModule
{
	void SetIoParams();
}
