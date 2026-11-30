using System.Collections;
using System.Linq;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public abstract class VmFrameTreeBase : ModelBase, IVmFrameBase, IParent, IVmFullPath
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
			VmFrameTreeBase vmFrameTreeBase = this;
			while (vmFrameTreeBase != null && !string.IsNullOrEmpty(vmFrameTreeBase.Name))
			{
				if (vmFrameTreeBase is VmIO)
				{
					text = ((vmFrameTreeBase.Parent != null) ? ("(" + vmFrameTreeBase.UniqueName + ")." + text) : (vmFrameTreeBase.UniqueName + "." + text));
					vmFrameTreeBase = (vmFrameTreeBase as VmIO).Root;
				}
				else
				{
					text = ((!(vmFrameTreeBase is IVmModule { ModuleType: 25u })) ? (vmFrameTreeBase.UniqueName + "." + text) : ("[UserVar]." + text));
					vmFrameTreeBase = vmFrameTreeBase.Parent as VmFrameTreeBase;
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
			VmFrameTreeBase vmFrameTreeBase = this;
			while (vmFrameTreeBase != null && !string.IsNullOrEmpty(vmFrameTreeBase.guid))
			{
				if (vmFrameTreeBase is VmIO)
				{
					text = ((vmFrameTreeBase.Parent != null) ? ("(" + vmFrameTreeBase.UniqueGUID + ")." + text) : (vmFrameTreeBase.UniqueGUID + "." + text));
					vmFrameTreeBase = (vmFrameTreeBase as VmIO).Root;
				}
				else
				{
					text = vmFrameTreeBase.UniqueGUID + "." + text;
					vmFrameTreeBase = vmFrameTreeBase.Parent as VmFrameTreeBase;
				}
			}
			if (text.Contains('.'))
			{
				text = text.Remove(text.LastIndexOf('.'));
			}
			return text;
		}
	}

	string IVmFullPath.FullPath => FullName;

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
			if (array[0].First() == '[' && array[0].Last() == ']' && this is IVmExternPath vmExternPath)
			{
				return vmExternPath.GetExternNode(sub);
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
				if (obj is VmFrameTreeBase vmFrameTreeBase)
				{
					return vmFrameTreeBase[text];
				}
				if (obj is VmIOCollection vmIOCollection)
				{
					return vmIOCollection.GetIO(nextSplit[0])?[sub2];
				}
				if (obj is IList source)
				{
					return source.Cast<VmFrameTreeBase>().FirstOrDefault((VmFrameTreeBase p) => p.Name == nextSplit[0])?[sub2];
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
		if (array[0].First() == '[' && array[0].Last() == ']' && this is IVmExternPath vmExternPath)
		{
			return vmExternPath.GetExternNode(sub);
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
			if (obj is VmFrameTreeBase vmFrameTreeBase)
			{
				return vmFrameTreeBase.GetObjectByGUIDPath(text);
			}
			if (obj is VmIOCollection vmIOCollection)
			{
				return vmIOCollection.GetIO(nextSplit[0])?[sub2];
			}
			if (obj is IList source)
			{
				return source.Cast<VmFrameTreeBase>().FirstOrDefault((VmFrameTreeBase p) => p.Name == nextSplit[0]).GetObjectByGUIDPath(sub2);
			}
		}
		return obj;
	}

	public abstract object GetNode(string key);

	T IVmFrameBase.GetParent<T>()
	{
		if (!(this is T result))
		{
			if (Parent != null)
			{
				return (Parent as IVmFrameBase).GetParent<T>();
			}
			return null;
		}
		return result;
	}
}
