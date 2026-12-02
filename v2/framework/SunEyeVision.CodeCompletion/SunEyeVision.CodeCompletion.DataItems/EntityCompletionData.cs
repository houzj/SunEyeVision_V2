using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using ICSharpCode.NRefactory.CSharp;
using ICSharpCode.NRefactory.Completion;
using ICSharpCode.NRefactory.Documentation;
using ICSharpCode.NRefactory.TypeSystem;

namespace SunEyeVision.CodeCompletion.DataItems;

internal class EntityCompletionData : CompletionData, IEntityCompletionData, ICompletionData
{
	private readonly IEntity entity;

	private static readonly CSharpAmbience csharpAmbience = new CSharpAmbience();

	private string description;

	public IEntity Entity => entity;

	public override string Description
	{
		get
		{
			if (description == null)
			{
				description = GetText(Entity);
				if (HasOverloads)
				{
					description = description + " (+" + OverloadedData.Count() + " overloads)";
				}
				description = description + Environment.NewLine + XmlDocumentationToText(Entity.Documentation?.ToString() ?? string.Empty);
			}
			return description;
		}
		set
		{
			description = value;
		}
	}

	public EntityCompletionData(IEntity entity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		this.entity = entity;
		IAmbience val = (IAmbience)new CSharpAmbience();
		val.ConversionFlags = (ConversionFlags)((entity is ITypeDefinition) ? 256 : 0);
		DisplayText = entity.Name;
		CompletionText = val.ConvertSymbol((ISymbol)(object)entity);
		val.ConversionFlags = (ConversionFlags)879;
		if (entity is ITypeDefinition)
		{
			val.ConversionFlags = (ConversionFlags)(val.ConversionFlags | (ConversionFlags)0x80);
		}
		Image = CompletionImage.GetImage(entity);
	}

	/// <summary>
	/// Converts a member to text.
	/// Returns the declaration of the member as C# or VB code, e.g.
	/// "public void MemberName(string parameter)"
	/// </summary>
	private static string GetText(IEntity entity)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		IAmbience val = (IAmbience)(object)csharpAmbience;
		val.ConversionFlags = (ConversionFlags)879;
		if (entity is ITypeDefinition)
		{
			val.ConversionFlags = (ConversionFlags)(val.ConversionFlags | (ConversionFlags)0x80);
		}
		if (entity is IMethod)
		{
			IMethod reducedFrom = ((IMethod)entity).ReducedFrom;
			if (reducedFrom != null)
			{
				entity = (IEntity)(object)reducedFrom;
			}
		}
		return val.ConvertSymbol((ISymbol)(object)entity);
	}

	public static string XmlDocumentationToText(string xmlDoc)
	{
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<root>" + xmlDoc + "</root>")))
			{
				xmlTextReader.XmlResolver = null;
				while (xmlTextReader.Read())
				{
					switch (xmlTextReader.NodeType)
					{
					case XmlNodeType.Text:
						stringBuilder.Append(xmlTextReader.Value);
						break;
					case XmlNodeType.Element:
						switch (xmlTextReader.Name)
						{
						case "filterpriority":
							xmlTextReader.Skip();
							break;
						case "returns":
							stringBuilder.AppendLine();
							stringBuilder.Append("Returns: ");
							break;
						case "param":
							stringBuilder.AppendLine();
							stringBuilder.Append(xmlTextReader.GetAttribute("name") + ": ");
							break;
						case "remarks":
							stringBuilder.AppendLine();
							stringBuilder.Append("Remarks: ");
							break;
						case "see":
							if (xmlTextReader.IsEmptyElement)
							{
								stringBuilder.Append(xmlTextReader.GetAttribute("cref"));
								break;
							}
							xmlTextReader.MoveToContent();
							if (xmlTextReader.HasValue)
							{
								stringBuilder.Append(xmlTextReader.Value);
							}
							else
							{
								stringBuilder.Append(xmlTextReader.GetAttribute("cref"));
							}
							break;
						}
						break;
					}
				}
			}
			return stringBuilder.ToString();
		}
		catch (XmlException)
		{
			return xmlDoc;
		}
	}

	static EntityCompletionData()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
	}
}
