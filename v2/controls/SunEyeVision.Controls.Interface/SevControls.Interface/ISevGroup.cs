using System;

namespace SunEyeVision.Controls.Interface;

public interface ISevGroup : ISevModuleSet, ISevFrameBase, IParent, IChildren, IDisposable, ISevModule
{
	void SetIoParams();
}
