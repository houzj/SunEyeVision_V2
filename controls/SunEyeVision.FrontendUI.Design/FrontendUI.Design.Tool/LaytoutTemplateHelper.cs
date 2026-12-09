using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;

namespace SunEyeVision.FrontendUI.Design.Tool;

internal class LaytoutTemplateHelper : DesignerSaveHelper, INotifyPropertyChanged
{
	private static readonly object synObject = new object();

	private static LaytoutTemplateHelper _instance = null;

	public static readonly string LayoutTemplateExtension = ".layout";

	private ObservableCollection<LaytoutTemplateData> _templateList = new ObservableCollection<LaytoutTemplateData>();

	public static LaytoutTemplateHelper Instance
	{
		get
		{
			if (_instance == null)
			{
				lock (synObject)
				{
					if (_instance == null)
					{
						_instance = new LaytoutTemplateHelper();
					}
				}
			}
			return _instance;
		}
	}

	public ObservableCollection<LaytoutTemplateData> TemplateListA
	{
		get
		{
			return _templateList;
		}
		set
		{
			_templateList = value;
		}
	}

	public static string SaveFolder
	{
		get
		{
			string startupPath = System.Windows.Forms.Application.StartupPath;
			return startupPath + "\\ProjectParam\\Designer\\LaytoutTemplate";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private LaytoutTemplateHelper()
	{
		UpateTemplate();
	}

	public void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public void UpateTemplate()
	{
		string saveFolder = SaveFolder;
		if (!Directory.Exists(saveFolder))
		{
			Directory.CreateDirectory(saveFolder);
		}
		TemplateListA.Clear();
		DirectoryInfo directoryInfo = new DirectoryInfo(saveFolder);
		FileInfo[] files = directoryInfo.GetFiles();
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			if (!(fileInfo.Extension == LayoutTemplateExtension))
			{
				continue;
			}
			string text = DesignerSaveHelper.ReadFromFile(fileInfo.FullName);
			if (!string.IsNullOrEmpty(text))
			{
				FrameworkElement frameworkElement = (FrameworkElement)XamlReader.Parse(text);
				if (frameworkElement != null)
				{
					frameworkElement.VerticalAlignment = VerticalAlignment.Stretch;
					frameworkElement.HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch;
					frameworkElement.Height = double.NaN;
					frameworkElement.Width = double.NaN;
					LaytoutTemplateData laytoutTemplateData = new LaytoutTemplateData();
					laytoutTemplateData.NameA = Path.GetFileNameWithoutExtension(fileInfo.Name);
					laytoutTemplateData.LaytoutGridA = frameworkElement;
					laytoutTemplateData.FilePathA = fileInfo.FullName;
					TemplateListA.Add(laytoutTemplateData);
				}
			}
		}
	}

	public void SaveLayoutInofToFile(string strDeign, string strFilePath)
	{
		string layoutXaml = ParseXamlHelper.Instance.GetLayoutXaml(strDeign);
		DesignerSaveHelper.SaveToFile(strFilePath, layoutXaml);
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

	public void DeleteLayoutTemplate(LaytoutTemplateData layoutTemplateData)
	{
		TemplateListA.Remove(layoutTemplateData);
		if (File.Exists(layoutTemplateData.FilePathA))
		{
			File.Delete(layoutTemplateData.FilePathA);
		}
	}
}
