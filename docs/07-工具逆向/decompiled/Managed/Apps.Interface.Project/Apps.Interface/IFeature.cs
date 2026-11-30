using System;

namespace Apps.Interface;

public interface IFeature
{
	string NameA { get; }

	string MappingA { get; }

	bool ArrayMatchA { get; }

	string ValueA { get; }

	string MapValueA { get; }

	bool GetValueByMapping { get; }

	event EventHandler MatchContentChanged;
}
