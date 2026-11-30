using System;

namespace VMControls.Interface;

public interface IVMGroup : IVmModuleSet, IVmFrameBase, IParent, IChildren, IDisposable, IVmModule
{
	void SetIoParams();
}
