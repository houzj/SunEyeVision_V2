using System;

namespace SunEyeVision.Controls.Interface;

public interface IVmIO : IVmFrameBase, IParent, ITypeName, IVmOwner
{
	string CustomName { get; set; }

	string DisplayValue { get; }

	object Tag { get; set; }

	event VmIOEventHandler ValueChanged;

	event EventHandler RelatedIOChanged;

	string UnBindingGlobalVariable();

	void OnVarIOChanged(ValueEventArgs obj);
}
