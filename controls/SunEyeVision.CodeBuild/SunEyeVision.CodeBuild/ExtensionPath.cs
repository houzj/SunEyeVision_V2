using System.Collections.Generic;
using System.Xml;
using SunEyeVision.CodeBuild.Define;

namespace SunEyeVision.CodeBuild;

public class ExtensionPath
{
	private string name;

	private AddIn addIn;

	private List<List<Codon>> codons = new List<List<Codon>>();

	public AddIn AddIn => addIn;

	public string Name => name;

	public IEnumerable<IEnumerable<Codon>> GroupedCodons => codons.AsReadOnly();

	public ExtensionPath(string name, AddIn addIn)
	{
		this.addIn = addIn;
		this.name = name;
	}

	public static void SetUp(ExtensionPath extensionPath, XmlReader reader, string endElement)
	{
		extensionPath.DoSetUp(reader, endElement, extensionPath.addIn);
	}

	private void DoSetUp(XmlReader reader, string endElement, AddIn addIn)
	{
		Stack<ICondition> stack = new Stack<ICondition>();
		List<Codon> list = new List<Codon>();
		while (reader.Read())
		{
			switch (reader.NodeType)
			{
			case XmlNodeType.EndElement:
				if (reader.LocalName == "Condition" || reader.LocalName == "ComplexCondition")
				{
					stack.Pop();
				}
				else if (reader.LocalName == endElement)
				{
					if (list.Count > 0)
					{
						codons.Add(list);
					}
					return;
				}
				break;
			case XmlNodeType.Element:
			{
				string localName = reader.LocalName;
				if (localName == "Condition")
				{
					stack.Push(Condition.Read(reader, addIn));
					break;
				}
				if (localName == "ComplexCondition")
				{
					stack.Push(Condition.ReadComplexCondition(reader, addIn));
					break;
				}
				Codon codon = new Codon(AddIn, localName, Properties.ReadFromAttributes(reader), stack.ToArray());
				list.Add(codon);
				if (!reader.IsEmptyElement)
				{
					AddIn.GetExtensionPath(Name + "/" + codon.Id).DoSetUp(reader, localName, addIn);
				}
				break;
			}
			}
		}
		if (list.Count > 0)
		{
			codons.Add(list);
		}
	}
}
