using System;

namespace SunEyeVision.Controls.Interface;

public interface ISevIO : ISevFrameBase, IParent, ITypeName, ISevOwner
{
	string CustomName { get; set; }

	string DisplayValue { get; }

	object Tag { get; set; }

	event SevIOEventHandler ValueChanged;

	event EventHandler RelatedIOChanged;

	string UnBindingGlobalVariable();

	void OnVarIOChanged(ValueEventArgs obj);
}
