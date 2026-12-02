using System;

namespace SunEyeVision.Controls.Interface;

public interface IVMGroup : IVmModuleSet, IVmFrameBase, IParent, IChildren, IDisposable, IVmModule
{
	void SetIoParams();
}
