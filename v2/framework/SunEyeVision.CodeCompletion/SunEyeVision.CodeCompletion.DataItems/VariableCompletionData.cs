using System;
using ICSharpCode.NRefactory.CSharp;
using ICSharpCode.NRefactory.Completion;
using ICSharpCode.NRefactory.TypeSystem;

namespace SunEyeVision.CodeCompletion.DataItems;

internal class VariableCompletionData : CompletionData, IVariableCompletionData, ICompletionData
{
	public IVariable Variable { get; private set; }

	public VariableCompletionData(IVariable variable)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		if (variable == null)
		{
			throw new ArgumentNullException("variable");
		}
		Variable = variable;
		IAmbience val = (IAmbience)new CSharpAmbience();
		DisplayText = variable.Name;
		Description = val.ConvertVariable(variable);
		CompletionText = Variable.Name;
		Image = CompletionImage.Field.BaseImage;
	}
}
