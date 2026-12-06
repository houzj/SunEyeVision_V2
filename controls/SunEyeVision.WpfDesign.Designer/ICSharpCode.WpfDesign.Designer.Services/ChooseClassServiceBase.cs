using System;
using System.Collections.Generic;
using System.Reflection;

namespace ICSharpCode.WpfDesign.Designer.Services;

public abstract class ChooseClassServiceBase
{
	public Type ChooseClass()
	{
		ChooseClass chooseClass = new ChooseClass(GetAssemblies());
		ChooseClassDialog chooseClassDialog = new ChooseClassDialog(chooseClass);
		if (chooseClassDialog.ShowDialog().Value)
		{
			return chooseClass.CurrentClass;
		}
		return null;
	}

	public abstract IEnumerable<Assembly> GetAssemblies();
}
