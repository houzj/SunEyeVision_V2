using System.Collections;
using System.Linq;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Core;

public abstract class SevFrameTreeBase : ModelBase, ISevFrameBase, IParent, ISevFullPath
{
	protected string name = "";

	protected string guid = "";

	protected const string USER_VAR = "[UserVar]";

	public virtual object Parent { get; set; }

	public virtual string Name
	{
		get
		{
			return name;
		}
		set
		{
			this.SetProperty(ref name, value, "Name");
		}
	}

	public virtual string GUID
	{
		get
		{
			return guid;
		}
		set
		{
			this.SetProperty(ref guid, value, "GUID");
		}
	}

	public virtual string UniqueName { get; }

	public virtual string FullName
	{
		get
		{
			string text = "";
			SevFrameTreeBase sevFrameTreeBase = this;
			while (sevFrameTreeBase != null && !string.IsNullOrEmpty(sevFrameTreeBase.Name))
			{
				if (sevFrameTreeBase is SevIO)
				{
					text = ((sevFrameTreeBase.Parent != null) ? ("(" + sevFrameTreeBase.UniqueName + ")." + text) : (sevFrameTreeBase.UniqueName + "." + text));
					sevFrameTreeBase = (sevFrameTreeBase as SevIO).Root;
				}
				else
				{
					text = ((!(sevFrameTreeBase is ISevModule { ModuleType: 25u })) ? (sevFrameTreeBase.UniqueName + "." + text) : ("[UserVar]." + text));
					sevFrameTreeBase = sevFrameTreeBase.Parent as SevFrameTreeBase;
				}
			}
			if (text.Contains('.'))
			{
				text = text.Remove(text.LastIndexOf('.'));
			}
			return text;
		}
	}

	public virtual string UniqueGUID { get; }

	public virtual string FullGUID
	{
		get
		{
			string text = "";
			SevFrameTreeBase sevFrameTreeBase = this;
			while (sevFrameTreeBase != null && !string.IsNullOrEmpty(sevFrameTreeBase.guid))
			{
				if (sevFrameTreeBase is SevIO)
				{
					text = ((sevFrameTreeBase.Parent != null) ? ("(" + sevFrameTreeBase.UniqueGUID + ")." + text) : (sevFrameTreeBase.UniqueGUID + "." + text));
					sevFrameTreeBase = (sevFrameTreeBase as SevIO).Root;
				}
				else
				{
					text = sevFrameTreeBase.UniqueGUID + "." + text;
					sevFrameTreeBase = sevFrameTreeBase.Parent as SevFrameTreeBase;
				}
			}
			if (text.Contains('.'))
			{
				text = text.Remove(text.LastIndexOf('.'));
			}
			return text;
		}
	}

	string ISevFullPath.FullPath => FullName;

	public virtual object this[string sub]
	{
		get
		{
			if (sub == null || sub.Length == 0)
			{
				return this;
			}
			string[] array = sub.Split('.');
			object obj = null;
			if (array[0].First() == '[' && array[0].Last() == ']' && this is ISevExternPath sevExternPath)
			{
				return sevExternPath.GetExternNode(sub);
			}
			obj = GetNode(array[0]);
			if (obj == null)
			{
				obj = GetNode("%" + array[0] + "%");
			}
			int num = sub.IndexOf('.') + 1;
			if (num != 0)
			{
				string text = sub.Substring(num);
				string[] nextSplit = text.Split('.');
				string sub2 = ((nextSplit.Length > 1) ? nextSplit[1] : null);
				if (obj is SevFrameTreeBase sevFrameTreeBase)
				{
					return sevFrameTreeBase[text];
				}
				if (obj is SevIOCollection sevIOCollection)
				{
					return sevIOCollection.GetIO(nextSplit[0])?[sub2];
				}
				if (obj is IList source)
				{
					return source.Cast<SevFrameTreeBase>().FirstOrDefault((SevFrameTreeBase p) => p.Name == nextSplit[0])?[sub2];
				}
			}
			return obj;
		}
	}

	/// <summary>
	/// 通过GUID路径获取对象,IO还是名字
	/// </summary>
	/// <returns></returns>
	public virtual object GetObjectByGUIDPath(string sub)
	{
		if (sub == null || sub.Length == 0)
		{
			return this;
		}
		string[] array = sub.Split('.');
		object obj = null;
		if (array[0].First() == '[' && array[0].Last() == ']' && this is ISevExternPath sevExternPath)
		{
			return sevExternPath.GetExternNode(sub);
		}
		obj = GetNode(array[0]);
		if (obj == null)
		{
			obj = GetNode("%" + array[0] + "%");
		}
		int num = sub.IndexOf('.') + 1;
		if (num != 0)
		{
			string text = sub.Substring(num);
			string[] nextSplit = text.Split('.');
			string sub2 = ((nextSplit.Length > 1) ? nextSplit[1] : null);
			if (obj is SevFrameTreeBase sevFrameTreeBase)
			{
				return sevFrameTreeBase.GetObjectByGUIDPath(text);
			}
			if (obj is SevIOCollection sevIOCollection)
			{
				return sevIOCollection.GetIO(nextSplit[0])?[sub2];
			}
			if (obj is IList source)
			{
				return source.Cast<SevFrameTreeBase>().FirstOrDefault((SevFrameTreeBase p) => p.Name == nextSplit[0]).GetObjectByGUIDPath(sub2);
			}
		}
		return obj;
	}

	public abstract object GetNode(string key);

	T ISevFrameBase.GetParent<T>()
	{
		if (!(this is T result))
		{
			if (Parent != null)
			{
				return (Parent as ISevFrameBase).GetParent<T>();
			}
			return null;
		}
		return result;
	}
}
