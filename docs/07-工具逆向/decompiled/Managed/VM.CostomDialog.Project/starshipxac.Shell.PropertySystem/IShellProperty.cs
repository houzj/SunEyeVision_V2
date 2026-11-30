using System;
using starshipxac.Shell.Resources;

namespace starshipxac.Shell.PropertySystem;

public interface IShellProperty
{
	ShellPropertyKey PropertyKey { get; }

	ShellPropertyDescription Description { get; }

	string CanonicalName { get; }

	object ValueAsObject { get; }

	Type ValueType { get; }

	IconReference IconReference { get; }

	void ClearValue();

	string GetDisplayText(PropertyDescriptionFormatFlags formatFlags);
}
