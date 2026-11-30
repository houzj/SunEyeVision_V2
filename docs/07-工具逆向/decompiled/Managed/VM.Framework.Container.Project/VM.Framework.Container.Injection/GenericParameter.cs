using System.Diagnostics;

namespace VM.Framework.Container.Injection;

[DebuggerDisplay("GenericParameter: Type={ParameterTypeName}")]
public class GenericParameter : GenericBase
{
	public GenericParameter(string genericParameterName)
		: base(genericParameterName)
	{
	}

	public GenericParameter(string genericParameterName, string name)
		: base(genericParameterName, name)
	{
	}

	public override string ToString()
	{
		return $"GenericParameter: Type={ParameterTypeName}";
	}
}
