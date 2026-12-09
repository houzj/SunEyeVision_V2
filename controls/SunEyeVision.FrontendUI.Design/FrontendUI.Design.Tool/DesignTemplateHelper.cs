using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Forms;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class DesignTemplateHelper : DesignerSaveHelper, INotifyPropertyChanged
{
	private static readonly object synObject = new object();

	private static DesignTemplateHelper _instance = null;

	public const string DesignTemplateExtension = ".vmd";

	public const string DesignTemplateXml = ".xml";

	public const string DesignTemplateImageExtension = ".png";

	private readonly IEnumerable<int> _numList = Enumerable.Range(1, 51);

	private ObservableCollection<DesignTemplateData> _templateNoDesignDataList = new ObservableCollection<DesignTemplateData>();

	public static DesignTemplateHelper Instance
	{
		get
		{
			if (_instance == null)
			{
				lock (synObject)
				{
					if (_instance == null)
					{
						_instance = new DesignTemplateHelper();
					}
				}
			}
			return _instance;
		}
	}

	public ObservableCollection<DesignTemplateData> TemplateNoDesignDataList
	{
		get
		{
			return _templateNoDesignDataList;
		}
		set
		{
			_templateNoDesignDataList = value;
			OnPropertyChanged("TemplateNoDesignDataList");
		}
	}

	public static string SaveFolder
	{
		get
		{
			string startupPath = Application.StartupPath;
			return startupPath + $"\\ProjectParam\\Designer\\LaytoutTemplate\\{AppLocalizationService.GetLangType()}";
		}
	}

	public static string SaveFolderCache => SaveFolder + "Cache";

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	private DesignTemplateHelper()
	{
		UpateTemplateWithNoDesignData();
	}

	public void UpdateTemplateData(ref ObservableCollection<DesignTemplateData> templateList)
	{
		if (templateList == null)
		{
			return;
		}
		string saveFolder = SaveFolder;
		if (!Directory.Exists(saveFolder))
		{
			Directory.CreateDirectory(saveFolder);
		}
		foreach (DesignTemplateData template in templateList)
		{
			((IDisposable)template)?.Dispose();
		}
		templateList.Clear();
		DirectoryInfo directoryInfo = new DirectoryInfo(saveFolder);
		FileInfo[] files = directoryInfo.GetFiles();
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			if (!(fileInfo.Extension == ".vmd"))
			{
				continue;
			}
			string text;
			using (FileStream stream = new FileStream(fileInfo.FullName, FileMode.Open))
			{
				using StreamReader streamReader = new StreamReader(stream);
				text = streamReader.ReadToEnd();
			}
			if (!string.IsNullOrEmpty(text))
			{
				DesignTemplateData designTemplateData = new DesignTemplateData();
				designTemplateData.TemplateName = Path.GetFileNameWithoutExtension(fileInfo.Name);
				designTemplateData.FilePath = fileInfo.FullName;
				designTemplateData.StrRoot = text;
				templateList.Add(designTemplateData);
			}
		}
		FileInfo[] array2 = files;
		foreach (FileInfo fileInfo2 in array2)
		{
			if (!(fileInfo2.Extension == ".xml"))
			{
				continue;
			}
			DesignTemplateData xmlData = SerializationHelper.DeSerialization<DesignTemplateData>(fileInfo2.FullName);
			if (xmlData != null)
			{
				DesignTemplateData designTemplateData2 = templateList.FirstOrDefault((DesignTemplateData f) => f.TemplateName == xmlData.TemplateName);
				if (designTemplateData2 != null)
				{
					designTemplateData2.ID = xmlData.ID;
					designTemplateData2.CreatedBy = xmlData.CreatedBy;
					designTemplateData2.CreationTime = xmlData.CreationTime;
					designTemplateData2.Description = xmlData.Description;
					designTemplateData2.UsageScenarios = xmlData.UsageScenarios;
					designTemplateData2.TemplateXMLInfoFilePath = fileInfo2.FullName;
					designTemplateData2.TemplateImagePath = xmlData.TemplateImagePath;
					designTemplateData2.TemplateWidth = xmlData.TemplateWidth;
					designTemplateData2.TemplateHeight = xmlData.TemplateHeight;
					string sourcePath = $"{SaveFolder}\\{designTemplateData2.TemplateImagePath}";
					designTemplateData2.TemplateBitmapImage = designTemplateData2.LoadImageFromSourceAnsy(sourcePath);
				}
			}
		}
		try
		{
			templateList = new ObservableCollection<DesignTemplateData>(templateList.OrderBy((DesignTemplateData o) => System.Convert.ToDateTime(o.CreationTime)));
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	public void UpateTemplateWithNoDesignData()
	{
		string saveFolder = SaveFolder;
		if (!Directory.Exists(saveFolder))
		{
			Directory.CreateDirectory(saveFolder);
		}
		foreach (DesignTemplateData templateNoDesignData in TemplateNoDesignDataList)
		{
			((IDisposable)templateNoDesignData)?.Dispose();
		}
		TemplateNoDesignDataList.Clear();
		DirectoryInfo directoryInfo = new DirectoryInfo(saveFolder);
		FileInfo[] files = directoryInfo.GetFiles();
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			if (fileInfo.Extension == ".vmd")
			{
				DesignTemplateData item = new DesignTemplateData
				{
					TemplateName = Path.GetFileNameWithoutExtension(fileInfo.Name),
					FilePath = fileInfo.FullName
				};
				TemplateNoDesignDataList.Add(item);
			}
		}
		FileInfo[] array2 = files;
		foreach (FileInfo fileInfo2 in array2)
		{
			if (!(fileInfo2.Extension == ".xml"))
			{
				continue;
			}
			DesignTemplateData xmlData = SerializationHelper.DeSerialization<DesignTemplateData>(fileInfo2.FullName);
			if (xmlData != null)
			{
				DesignTemplateData designTemplateData = TemplateNoDesignDataList.FirstOrDefault((DesignTemplateData f) => f.TemplateName == xmlData.TemplateName);
				if (designTemplateData != null)
				{
					designTemplateData.ID = xmlData.ID;
					designTemplateData.CreatedBy = xmlData.CreatedBy;
					designTemplateData.CreationTime = xmlData.CreationTime;
					designTemplateData.Description = xmlData.Description;
					designTemplateData.UsageScenarios = xmlData.UsageScenarios;
					designTemplateData.TemplateXMLInfoFilePath = fileInfo2.FullName;
					designTemplateData.TemplateImagePath = xmlData.TemplateImagePath;
					designTemplateData.TemplateWidth = xmlData.TemplateWidth;
					designTemplateData.TemplateHeight = xmlData.TemplateHeight;
				}
			}
		}
		try
		{
			TemplateNoDesignDataList = new ObservableCollection<DesignTemplateData>(TemplateNoDesignDataList.OrderBy((DesignTemplateData o) => System.Convert.ToDateTime(o.CreationTime)));
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	public void SaveLayoutInofToFile(string strDeign, string strFilePath)
	{
		DesignerSaveHelper.SaveToFile(strFilePath, strDeign);
	}

	public void DeleteLayoutTemplate(DesignTemplateData designTemplateData)
	{
		TemplateNoDesignDataList.Remove(designTemplateData);
		if (File.Exists(designTemplateData.FilePath))
		{
			File.Delete(designTemplateData.FilePath);
		}
	}

	public bool CanUseLayoutTemplate(DesignContext dc)
	{
		List<DesignItem> allDesignItems = ModelTools.GetAllDesignItems(dc);
		if (allDesignItems == null)
		{
			return false;
		}
		return allDesignItems.FirstOrDefault((DesignItem t) => !(t.View is Grid)) == null;
	}

	public int GetNextNewItemID()
	{
		if (TemplateNoDesignDataList == null)
		{
			return 1;
		}
		int result = 1;
		List<int> second = TemplateNoDesignDataList.Select((DesignTemplateData s) => s.ID).ToList();
		try
		{
			IEnumerable<int> source = _numList.Except(second);
			result = source.First();
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
		return result;
	}
}
