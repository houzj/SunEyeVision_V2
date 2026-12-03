using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Localization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser;

public class DynamicObject : Object, IObjectCollection
{
	public const string PrefixKeyName = "DynamicObject_";

	public const string KeyName = "DynamicObject";

	public const string SuffixKeyName = "_[Child]";

	private SevIO relateIO;

	private bool isLoadedRelateIO = false;

	private const string ExternInfoKeyName = "ObjectExternInfos";

	public override string NameA
	{
		get
		{
			if (!string.IsNullOrEmpty(Name) && Name.First() != '%')
			{
				Name = AppLocalizationService.UnDoTranslate(Name);
			}
			return Name;
		}
		set
		{
			if (Name != AppLocalizationService.UnDoTranslate(value))
			{
				string moduleName = ((ISevFullPath)this)?.FullPath;
				string nameA = NameA;
				Name = AppLocalizationService.UnDoTranslate(value);
				OnPropertyChanged("NameA");
				OnNameChanged(nameA);
				if (!string.IsNullOrWhiteSpace(moduleName) && !string.IsNullOrWhiteSpace(((ISevFullPath)this)?.FullPath))
				{
					((ISevSolution)SevSolution.Instance).OnModuleActionChanged("ReName", moduleName, ((ISevFullPath)this)?.FullPath);
				}
			}
		}
	}

	private IList CollectionParent { get; set; }

	internal bool IsLoading { get; set; }

	public SevIO RelateIO
	{
		get
		{
			if (!isLoadedRelateIO)
			{
				isLoadedRelateIO = true;
				string text = LoadExternInfo("RelateIO");
				if (text != null)
				{
					relateIO = (Owner as SevModule).GetIO(text);
					PropertyChangedEventManager.AddHandler(relateIO, RelateIO_PropertyChanged, "Name");
				}
			}
			return relateIO;
		}
		set
		{
			if (value != relateIO)
			{
				PropertyChangedEventManager.RemoveHandler(relateIO, RelateIO_PropertyChanged, "Name");
				relateIO = value;
				SaveExternInfo("RelateIO", relateIO.Name);
				PropertyChangedEventManager.AddHandler(relateIO, RelateIO_PropertyChanged, "Name");
			}
		}
	}

	public event EventHandler MappingChanged;

	protected override void OnNameChanged(string oldName)
	{
		base.OnNameChanged(oldName);
		if (Owner is SevModule sevModule)
		{
			ReNameInfo(sevModule, oldName, NameA);
		}
	}

	private void RelateIO_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		SaveExternInfo("RelateIO", (sender as SevIO).Name);
	}

	void IObjectCollection.OnAddCollection(IList ls)
	{
		foreach (FeatureBase item in FeaturesB)
		{
			item.PropertyChanged += Feature_PropertyChanged;
		}
		CollectionParent = ls;
		if (IsLoading)
		{
			IsLoading = false;
		}
		else if (Owner is SevModule sevModule)
		{
			string key = "DynamicObject";
			sevModule.UserData[key] = StringUtil.UTF8GetBytesPadZero(string.Join(";", from p in ls.OfType<DynamicObject>()
				select p.NameA));
			sevModule.UserData["DynamicObject_" + NameA + "_[Child]"] = StringUtil.UTF8GetBytesPadZero(string.Join(";", FeaturesB.Select((FeatureBase p) => p.NameA)));
		}
	}

	public void RemoveSelf()
	{
		FeaturesB.ToList().ForEach((FeatureBase p) =>
		{
			p.DeInitSevIOs();
		});
		CollectionParent.Remove(this);
		ClearPropertyInfo();
		ClearExternInfo();
		((ISevSolution)SevSolution.Instance).OnModuleActionChanged("DeleteObject", ((ISevFullPath)this)?.FullPath, string.Empty);
	}

	private void ClearPropertyInfo()
	{
		foreach (FeatureBase item in FeaturesB)
		{
			item.ClearPropertyInfo();
		}
		okcolorA = null;
		ngcolorA = null;
		SaveOpacity(null, NameA);
		SaveIsDisplay(null, NameA);
		SaveIsFill(null, NameA);
		SaveStrokeThickness(null, NameA);
		TypeA = null;
	}

	private void Feature_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		Feature feature = sender as Feature;
		if (Owner is SevModule && e.PropertyName == "MappingA")
		{
			MappingChanged?.Invoke(this, null);
		}
	}

	void IObjectCollection.OnRemoveCollection()
	{
		IList collectionParent = CollectionParent;
		if (!(Owner is SevModule sevModule))
		{
			return;
		}
		sevModule.UserData["DynamicObject_" + NameA] = null;
		string key = "DynamicObject";
		sevModule.UserData[key] = StringUtil.UTF8GetBytesPadZero(string.Join(";", from p in CollectionParent.OfType<DynamicObject>()
			select p.Name));
		foreach (FeatureBase item in FeaturesB)
		{
			sevModule.UserData["DynamicObject_" + NameA + "_" + item.NameA] = null;
			item.RemoveOutputFilter();
		}
		sevModule.UserData["DynamicObject_" + NameA + "_[Child]"] = null;
	}

	private void ReNameInfo(SevModule sevModule, string oldName, string newName)
	{
		byte[] array = sevModule.UserData["DynamicObject_" + oldName];
		sevModule.UserData["DynamicObject_" + oldName] = null;
		sevModule.UserData["DynamicObject_" + newName] = array;
		string key = "DynamicObject";
		sevModule.UserData[key] = StringUtil.UTF8GetBytesPadZero(string.Join(";", from p in CollectionParent.OfType<DynamicObject>()
			select p.Name));
		foreach (FeatureBase item in FeaturesB)
		{
			item.ReNameInfo(oldName, newName);
		}
		sevModule.UserData["DynamicObject_" + NameA + "_[Child]"] = StringUtil.UTF8GetBytesPadZero(string.Join(";", FeaturesB.Select((FeatureBase p) => p.NameA)));
		List<string> list = new List<string>();
		string key2 = "ObjectExternInfos_" + oldName;
		string key3 = "ObjectExternInfos_" + newName;
		byte[] array2 = sevModule.UserData[key2];
		sevModule.UserData[key3] = array2;
		if (array2 != null)
		{
			list = StringUtil.UTF8GetString(array2).Split(';').ToList();
			list.ForEach((string p) =>
			{
				sevModule.UserData[p + "_" + newName] = sevModule.UserData[p + "_" + oldName];
				sevModule.UserData[p + "_" + oldName] = null;
			});
		}
		sevModule.InvokeOnModuleDisplayParamNameChanged(oldName, newName);
	}

	private void ClearExternInfo()
	{
		SevModule sevModule;
		if ((sevModule = Owner as SevModule) == null)
		{
			return;
		}
		List<string> list = new List<string>();
		string key = "ObjectExternInfos_" + Name;
		byte[] array = sevModule.UserData[key];
		if (array != null)
		{
			list = (from p in StringUtil.UTF8GetString(array).Split(';')
				where !string.IsNullOrEmpty(p)
				select p).ToList();
			list.ForEach((string p) =>
			{
				sevModule.UserData[p + "_" + Name] = null;
			});
			sevModule.UserData[key] = null;
		}
	}

	public void SaveExternInfo(string key, string value)
	{
		if (!(Owner is SevModule sevModule))
		{
			return;
		}
		string key2 = key + "_" + Name;
		List<string> list = new List<string>();
		string key3 = "ObjectExternInfos_" + Name;
		byte[] array = sevModule.UserData[key3];
		if (array != null)
		{
			list = StringUtil.UTF8GetString(array).Split(';').ToList();
		}
		sevModule.UserData[key2] = ((value == null) ? null : StringUtil.UTF8GetBytesPadZero(value));
		if (value == null)
		{
			if (list.Contains(key))
			{
				list.Remove(key);
				sevModule.UserData[key3] = StringUtil.UTF8GetBytesPadZero(string.Join(";", list));
			}
		}
		else if (!list.Contains(key))
		{
			list.Add(key);
			sevModule.UserData[key3] = StringUtil.UTF8GetBytesPadZero(string.Join(";", list));
		}
	}

	public string LoadExternInfo(string key)
	{
		if (Owner is SevModule sevModule)
		{
			string key2 = key + "_" + Name;
			byte[] array = sevModule.UserData[key2];
			if (array != null)
			{
				return StringUtil.UTF8GetString(array);
			}
		}
		return null;
	}
}
