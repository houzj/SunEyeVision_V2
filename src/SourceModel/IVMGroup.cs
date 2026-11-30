using System;

namespace SunEyeVision.SourceModel;

public interface IVMGroup : IVmModuleSet, IVmFrameBase, IParent, IChildren, IDisposable, IVmModule
{
	void SetIoParams();
}
