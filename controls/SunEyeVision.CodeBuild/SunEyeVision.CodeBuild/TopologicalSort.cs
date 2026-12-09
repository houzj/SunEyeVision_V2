using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

internal static class TopologicalSort
{
	private sealed class Node
	{
		internal Codon codon;

		internal bool visited;

		internal List<Node> previous = new List<Node>();

		internal void Visit(List<Codon> output)
		{
			if (visited)
			{
				return;
			}
			visited = true;
			foreach (Node previou in previous)
			{
				previou.Visit(output);
			}
			output.Add(codon);
		}
	}

	public static List<Codon> Sort(IEnumerable<IEnumerable<Codon>> codonInput)
	{
		Dictionary<string, Node> dictionary = new Dictionary<string, Node>();
		List<Node> list = new List<Node>();
		foreach (IEnumerable<Codon> item in codonInput)
		{
			Node node = null;
			foreach (Codon item2 in item)
			{
				Node node2 = new Node();
				node2.codon = item2;
				if (!string.IsNullOrEmpty(item2.Id))
				{
					dictionary[item2.Id] = node2;
				}
				if (node != null)
				{
					node2.previous.Add(node);
				}
				list.Add(node2);
				node = node2;
			}
		}
		foreach (Node item3 in list)
		{
			string[] array;
			if (!string.IsNullOrEmpty(item3.codon.InsertBefore))
			{
				array = item3.codon.InsertBefore.Split(',');
				foreach (string key in array)
				{
					if (dictionary.TryGetValue(key, out var value))
					{
						value.previous.Add(item3);
					}
				}
			}
			if (string.IsNullOrEmpty(item3.codon.InsertAfter))
			{
				continue;
			}
			array = item3.codon.InsertAfter.Split(',');
			foreach (string key2 in array)
			{
				if (dictionary.TryGetValue(key2, out var value2))
				{
					item3.previous.Add(value2);
				}
			}
		}
		List<Codon> list2 = new List<Codon>();
		foreach (Node item4 in list)
		{
			item4.Visit(list2);
		}
		return list2;
	}
}
