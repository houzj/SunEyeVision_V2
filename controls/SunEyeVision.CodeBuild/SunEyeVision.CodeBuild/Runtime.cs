using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using SunEyeVision.CodeBuild.Define;

namespace SunEyeVision.CodeBuild;

public class Runtime
{
	private string hintPath;

	private string assembly;

	private Assembly loadedAssembly;

	private List<LazyLoadDoozer> definedDoozers = new List<LazyLoadDoozer>();

	private List<LazyConditionEvaluator> definedConditionEvaluators = new List<LazyConditionEvaluator>();

	private ICondition[] conditions;

	private IAddInTree addInTree;

	private bool isActive = true;

	private bool isAssemblyLoaded;

	private readonly object lockObj = new object();

	public bool IsActive
	{
		get
		{
			lock (lockObj)
			{
				if (conditions != null)
				{
					isActive = Condition.GetFailedAction(conditions, this) == ConditionFailedAction.Nothing;
					conditions = null;
				}
				return isActive;
			}
		}
	}

	public bool IsHostApplicationAssembly
	{
		get
		{
			if (!string.IsNullOrEmpty(assembly))
			{
				return assembly[0] == ':';
			}
			return false;
		}
	}

	public Assembly LoadedAssembly
	{
		get
		{
			if (IsActive)
			{
				Load();
				return loadedAssembly;
			}
			return null;
		}
	}

	public IEnumerable<KeyValuePair<string, IDoozer>> DefinedDoozers => definedDoozers.Select((LazyLoadDoozer d) => new KeyValuePair<string, IDoozer>(d.Name, d));

	public Runtime(IAddInTree addInTree, string assembly, string hintPath)
	{
		if (addInTree == null)
		{
			throw new ArgumentNullException("addInTree");
		}
		if (assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
		this.addInTree = addInTree;
		this.assembly = assembly;
		this.hintPath = hintPath;
	}

	public void Load()
	{
		lock (lockObj)
		{
			if (isAssemblyLoaded)
			{
				return;
			}
			if (!IsActive)
			{
				throw new InvalidOperationException("Cannot load inactive AddIn runtime");
			}
			isAssemblyLoaded = true;
			try
			{
				if (assembly[0] != ':' && assembly[0] == '$')
				{
					assembly.IndexOf('/');
				}
			}
			catch (FileNotFoundException)
			{
			}
			catch (FileLoadException)
			{
			}
		}
	}

	public Type FindType(string className)
	{
		Assembly assembly = LoadedAssembly;
		if (assembly == null)
		{
			return null;
		}
		return assembly.GetType(className);
	}

	internal static List<Runtime> ReadSection(XmlReader reader, AddIn addIn, string hintPath)
	{
		List<Runtime> list = new List<Runtime>();
		Stack<ICondition> stack = new Stack<ICondition>();
		while (reader.Read())
		{
			switch (reader.NodeType)
			{
			case XmlNodeType.EndElement:
				if (reader.LocalName == "Condition" || reader.LocalName == "ComplexCondition")
				{
					stack.Pop();
				}
				else if (reader.LocalName == "Runtime")
				{
					return list;
				}
				break;
			case XmlNodeType.Element:
				switch (reader.LocalName)
				{
				case "Condition":
					stack.Push(Condition.Read(reader, addIn));
					break;
				case "ComplexCondition":
					stack.Push(Condition.ReadComplexCondition(reader, addIn));
					break;
				case "Import":
					list.Add(Read(addIn, reader, hintPath, stack));
					break;
				case "DisableAddIn":
					if (Condition.GetFailedAction(stack, addIn) == ConditionFailedAction.Nothing)
					{
						addIn.CustomErrorMessage = reader.GetAttribute("message");
					}
					break;
				}
				break;
			}
		}
		return list;
	}

	internal static Runtime Read(AddIn addIn, XmlReader reader, string hintPath, Stack<ICondition> conditionStack)
	{
		_ = reader.AttributeCount;
		_ = 1;
		Runtime runtime = new Runtime(addIn.AddInTree, reader.GetAttribute(0), hintPath);
		if (conditionStack.Count > 0)
		{
			runtime.conditions = conditionStack.ToArray();
		}
		if (!reader.IsEmptyElement)
		{
			while (reader.Read())
			{
				switch (reader.NodeType)
				{
				case XmlNodeType.EndElement:
					if (reader.LocalName == "Import")
					{
						return runtime;
					}
					break;
				case XmlNodeType.Element:
				{
					string localName = reader.LocalName;
					Properties properties = Properties.ReadFromAttributes(reader);
					if (!(localName == "Doozer"))
					{
						if (!(localName == "ConditionEvaluator"))
						{
							throw new AddInLoadException("Unknown node in Import section:" + localName);
						}
						if (!reader.IsEmptyElement)
						{
							throw new AddInLoadException("ConditionEvaluator nodes must be empty!");
						}
						runtime.definedConditionEvaluators.Add(new LazyConditionEvaluator(addIn, properties));
					}
					else
					{
						if (!reader.IsEmptyElement)
						{
							throw new AddInLoadException("Doozer nodes must be empty!");
						}
						runtime.definedDoozers.Add(new LazyLoadDoozer(addIn, properties));
					}
					break;
				}
				}
			}
		}
		return runtime;
	}
}
