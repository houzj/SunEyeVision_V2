using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;

namespace SunEyeVision.XmlUi.ParamTab;

public partial class AddListControl : AddListControlBase, IComponentConnector
{
	public AddListControl()
	{
		InitializeComponent();
		DG = dg;
	}

}
