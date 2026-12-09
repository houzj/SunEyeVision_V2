using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public class BuildItemArgs
{
	private object parameter;

	private Codon codon;

	private IReadOnlyCollection<ICondition> conditions;

	private AddInTreeNode subItemNode;

	public object Parameter => parameter;

	public Codon Codon => codon;

	public IReadOnlyCollection<ICondition> Conditions => conditions;

	public BuildItemArgs(object parameter, Codon codon, IReadOnlyCollection<ICondition> conditions, AddInTreeNode subItemNode)
	{
		this.parameter = parameter;
		this.codon = codon;
		this.conditions = conditions;
		this.subItemNode = subItemNode;
	}
}
