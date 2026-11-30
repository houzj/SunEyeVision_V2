namespace starshipxac.Shell.PropertySystem;

public enum PropertyConditionOperations
{
	Implicit,
	Equal,
	NotEqual,
	LessThan,
	GreaterThan,
	LessThanOrEqual,
	GreaterThanOrEqual,
	ValueStartsWith,
	ValueEndsWith,
	ValueContains,
	ValueNotContains,
	DOSWildCards,
	WordEqual,
	WordStartsWith,
	ApplicationSpecific
}
