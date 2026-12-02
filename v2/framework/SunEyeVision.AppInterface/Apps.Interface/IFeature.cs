using System;

namespace SunEyeVision.AppInterface;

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
