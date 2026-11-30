namespace SunEyeVision.SourceModel.Model;

public class Relation
{
	public RelationType Type;

	public string Source;

	public string Target;

	public bool Equals(Relation relation)
	{
		if (relation.Type == Type && relation.Source == Source && relation.Target == Target)
		{
			return true;
		}
		return false;
	}
}
