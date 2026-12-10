using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SunEyeVision.CodeBuild;

public class AddInTreeNode
{
	private readonly object lockObj = new object();

	private Dictionary<string, AddInTreeNode> childNodes = new Dictionary<string, AddInTreeNode>();

	private ReadOnlyCollection<Codon> codons;

	private List<IEnumerable<Codon>> codonInput;

	public Dictionary<string, AddInTreeNode> ChildNodes => childNodes;

	public ReadOnlyCollection<Codon> Codons
	{
		get
		{
			lock (lockObj)
			{
				if (codons == null)
				{
					if (codonInput == null)
					{
						codons = new ReadOnlyCollection<Codon>(new Codon[0]);
					}
					else
					{
						codons = TopologicalSort.Sort(codonInput).AsReadOnly();
						codonInput = null;
					}
				}
				return codons;
			}
		}
	}

	public void AddCodons(IEnumerable<Codon> newCodons)
	{
		if (newCodons == null)
		{
			throw new ArgumentNullException("newCodons");
		}
		lock (lockObj)
		{
			if (codonInput == null)
			{
				codonInput = new List<IEnumerable<Codon>>();
				if (codons != null)
				{
					codonInput.Add(codons);
				}
			}
			codonInput.Add(newCodons);
		}
	}

	public List<T> BuildChildItems<T>(object parameter, IEnumerable<ICondition> additionalConditions = null)
	{
		ReadOnlyCollection<Codon> readOnlyCollection = Codons;
		List<T> list = new List<T>(readOnlyCollection.Count);
		foreach (Codon item in readOnlyCollection)
		{
			object obj = BuildChildItem(item, parameter, additionalConditions);
			if (obj == null)
			{
				continue;
			}
			if (obj is IBuildItemsModifier buildItemsModifier)
			{
				buildItemsModifier.Apply(list);
				continue;
			}
			if (obj is T)
			{
				list.Add((T)obj);
				continue;
			}
			throw new InvalidCastException("The AddInTreeNode <" + item.Name + " id='" + item.Id + "'> returned an instance of " + obj.GetType().FullName + " but the type " + typeof(T).FullName + " is expected.");
		}
		return list;
	}

	public object BuildChildItem(Codon codon, object parameter, IEnumerable<ICondition> additionalConditions = null)
	{
		if (codon == null)
		{
			throw new ArgumentNullException("codon");
		}
		childNodes.TryGetValue(codon.Id, out var value);
		IReadOnlyCollection<ICondition> conditions;
		if (additionalConditions == null)
		{
			conditions = codon.Conditions;
		}
		else
		{
			conditions = ((codon.Conditions != null) ? additionalConditions.Concat(codon.Conditions).ToList() : additionalConditions.ToList());
		}
		return codon.BuildItem(new BuildItemArgs(parameter, codon, conditions, value));
	}

	public object BuildChildItem(string childItemID, object parameter, IEnumerable<ICondition> additionalConditions = null)
	{
		foreach (Codon codon in Codons)
		{
			if (codon.Id == childItemID)
			{
				return BuildChildItem(codon, parameter, additionalConditions);
			}
		}
		throw new TreePathNotFoundException(childItemID);
	}
}
