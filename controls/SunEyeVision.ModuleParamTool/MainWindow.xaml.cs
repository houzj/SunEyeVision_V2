using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.Localization;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Controls;
using SunEyeVision.Controls.Utility;
using SunEyeVision.Core;
using SunEyeVision.Utility;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.WpfCustomPlot;

namespace SunEyeVision.ModuleParamTool;

public partial class MainWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	public Dictionary<SevModule, Dictionary<string, string>> ModuleTabNameValueItemLst = new Dictionary<SevModule, Dictionary<string, string>>();

	public string xmlPath = AppDomain.CurrentDomain.BaseDirectory + "\\Resources\\RelatioData.xaml";

	private RelationXmlData relationData;

	private DelegateCommand _openHelpCommand;

	public DelegateCommand OpenHelpCommand
	{
		get
		{
			if (_openHelpCommand == null)
			{
				_openHelpCommand = new DelegateCommand(ExecuteOpenHelp);
			}
			return _openHelpCommand;
		}
	}

	public MainWindow()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		XmlSerializerManager.DeSerializer<RelationXmlData>(xmlPath, out relationData);
		GetSevProcedure();
	}

	private void mw_Closed(object sender, EventArgs e)
	{
		MainWindowData.Instance.ClearData();
	}

	public void Refresh()
	{
		SevModuleCollection<SevModule> modules = SevSolution.Instance.Modules;
		List<SevModule> list = new List<SevModule>();
		List<Procedure> list2 = new List<Procedure>();
		foreach (SevModule pro in modules)
		{
			if (pro is SevProcedure && !MainWindowData.Instance.Procedures.Any((Procedure c) => c.ID == pro.ID))
			{
				list.Add(pro);
			}
		}
		foreach (Procedure item in MainWindowData.Instance.Procedures)
		{
			if (!modules.Any((SevModule c) => c.ID == item.ID))
			{
				list2.Add(item);
			}
		}
		foreach (Procedure item2 in list2)
		{
			MainWindowData.Instance.Procedures.Remove(item2);
		}
		foreach (SevModule item3 in list)
		{
			Procedure procedure = new Procedure();
			procedure.ProcedureName = item3.Name;
			procedure.ID = item3.ID;
			MainWindowData.Instance.Procedures.Add(procedure);
		}
		MainWindowData.Instance.ModuleTree.Clear();
		MainWindowData.Instance.InputTree.Clear();
		if (cb_Procedure.SelectedItem is Procedure pro2)
		{
			GetSevModule(pro2);
		}
		if (tv_vmModule.SelectedItem is SevModuleTreeNode mod)
		{
			GetSevModuleParam(mod);
		}
	}

	private void Refresh(object sender, RoutedEventArgs e)
	{
		Refresh();
	}

	public void GetSevProcedure()
	{
		SevModuleCollection<SevModule> modules = SevSolution.Instance.Modules;
		MainWindowData.Instance.Procedures.Clear();
		foreach (SevModule item in modules)
		{
			if (item is SevProcedure)
			{
				Procedure procedure = new Procedure();
				procedure.ProcedureName = item.Name;
				procedure.ID = item.ID;
				MainWindowData.Instance.Procedures.Add(procedure);
			}
		}
		if (MainWindowData.Instance.Procedures.Count > 0)
		{
			cb_Procedure.SelectedIndex = 0;
		}
	}

	public void GetSevModule(Procedure pro)
	{
		SevModule vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule c) => c.ID == pro.ID);
		if (!(vmModule is SevProcedure vmProcedure))
		{
			return;
		}
		MainWindowData.Instance.ModuleTree.Clear();
		foreach (SevModule module in vmProcedure.Modules)
		{
			SevModuleTreeNode vmModuleTreeNode = new SevModuleTreeNode();
			vmModuleTreeNode.ModuleName = module.Name;
			vmModuleTreeNode.ModuleFullName = module.FullName;
			vmModuleTreeNode.ProcedureID = pro.ID;
			vmModuleTreeNode.ModuleID = module.ID;
			MainWindowData.Instance.ModuleTree.Add(vmModuleTreeNode);
			if (module is IMVSGroup groupModule)
			{
				GetSevModuleTreeFormGroup(groupModule, vmModuleTreeNode, pro.ID);
			}
		}
	}

	public void GetSevModuleTreeFormGroup(SevModule groupModule, SevModuleTreeNode parentTree, uint proID)
	{
		IMVSGroup iMVSGroup = groupModule as IMVSGroup;
		foreach (SevModule module in iMVSGroup.Modules)
		{
			SevModuleTreeNode vmModuleTreeNode = new SevModuleTreeNode();
			vmModuleTreeNode.ModuleName = module.Name;
			vmModuleTreeNode.ModuleFullName = module.FullName;
			vmModuleTreeNode.ProcedureID = proID;
			vmModuleTreeNode.ModuleID = module.ID;
			vmModuleTreeNode.ParentNode = parentTree;
			parentTree.ChildrenNodes.Add(vmModuleTreeNode);
			if (module is IMVSGroup groupModule2)
			{
				GetSevModuleTreeFormGroup(groupModule2, vmModuleTreeNode, proID);
			}
		}
	}

	public SevModule GetSevModuleFromGroupByModuleID(SevModule groupModule, uint moduleID)
	{
		IMVSGroup iMVSGroup = groupModule as IMVSGroup;
		foreach (SevModule module in iMVSGroup.Modules)
		{
			if (module is IMVSGroup)
			{
				SevModule vmModuleFromGroupByModuleID = GetSevModuleFromGroupByModuleID(module, moduleID);
				if (vmModuleFromGroupByModuleID != null)
				{
					return vmModuleFromGroupByModuleID;
				}
			}
			else if (moduleID == module.ID)
			{
				return module;
			}
		}
		return null;
	}

	public void GetSevModuleParam(SevModuleTreeNode mod)
	{
		if (!(SevSolution.Instance[mod.ModuleFullName] is SevModule vmModule))
		{
			return;
		}
		if (!ModuleTabNameValueItemLst.ContainsKey(vmModule))
		{
			GetAllTabNameValueItemByModule(vmModule);
		}
		MainWindowData.Instance.InputTree.Clear();
		InitSevIOTree(vmModule, vmModule.Inputs, AppLocalizationService.GetLang("Input Params"), out var moduleInputTree);
		MainWindowData.Instance.InputTree.Add(moduleInputTree);
		MainWindowData.Instance.OutputTree.Clear();
		InitSevIOTree(vmModule, vmModule.Outputs, AppLocalizationService.GetLang("Lang_OutputParam"), out var moduleInputTree2);
		MainWindowData.Instance.InputTree.Add(moduleInputTree2);
		string fullName = SevSolution.Instance[$"{vmModule.FullName}"].GetType().FullName;
		SevIoTreeNode vmIoTreeNode = new SevIoTreeNode();
		vmIoTreeNode.CurName = AppLocalizationService.GetLang("Tab_Run Params");
		vmIoTreeNode.ObjectValue = "";
		vmIoTreeNode.ParamExpression = $"(SevSolution.Instance[\"{vmModule.FullName}\"] as {fullName}).ModuParams;";
		vmIoTreeNode.SevModuleClassName = fullName;
		MainWindowData.Instance.InputTree.Add(vmIoTreeNode);
		PropertyInfo property = vmModule.GetType().GetProperty("ModuParams");
		if (!(property != null))
		{
			return;
		}
		object value = property.GetValue(vmModule);
		PropertyInfo[] properties = value.GetType().GetProperties();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			try
			{
				if (!propertyInfo.CanRead || !propertyInfo.PropertyType.IsValueType)
				{
					continue;
				}
				SevIoTreeNode vmIoTreeNode2 = new SevIoTreeNode();
				vmIoTreeNode2.CurName = propertyInfo.Name;
				string displayName = GetDisplayName(vmModule, propertyInfo.Name);
				if (displayName != null)
				{
					vmIoTreeNode2.CurShowName = AppLocalizationService.GetLang(displayName);
				}
				try
				{
					object value2 = propertyInfo.GetValue(value);
					if (value2 != null)
					{
						vmIoTreeNode2.CurValue = value2.ToString();
					}
				}
				catch
				{
				}
				vmIoTreeNode2.ParamExpression = $"(SevSolution.Instance[\"{vmModule.FullName}\"] as {fullName}).ModuParams.{propertyInfo.Name};";
				vmIoTreeNode2.SevModuleClassName = fullName;
				vmIoTreeNode2.ParentNode = vmIoTreeNode;
				vmIoTreeNode2.AlgorithmParamValue = GetAlgorithmParamName(vmModule.GetType().Name.ToString(), vmIoTreeNode2.CurName);
				vmIoTreeNode.ChildrenNodes.Add(vmIoTreeNode2);
			}
			catch (Exception)
			{
			}
		}
	}

	public void InitSevIOTree(SevModule vmModule, SevIOCollection ioCollection, string curName, out SevIoTreeNode moduleInputTree)
	{
		moduleInputTree = new SevIoTreeNode();
		moduleInputTree.CurName = curName;
		moduleInputTree.ObjectValue = vmModule;
		moduleInputTree.ParamExpression = $"SevSolution.Instance[\"{vmModule.FullName}\"]";
		moduleInputTree.SevModuleClassName = "";
		foreach (SevIO item in ioCollection)
		{
			if (item.Visible)
			{
				SevIoTreeNode vmIoTreeNode = new SevIoTreeNode();
				vmIoTreeNode.CurName = item.Name;
				vmIoTreeNode.ObjectValue = item;
				vmIoTreeNode.CurValue = GetVmIoValue(item.Value);
				vmIoTreeNode.ParamExpression = $"SevSolution.Instance[\"{item.FullName}\"]";
				vmIoTreeNode.SevModuleClassName = "";
				vmIoTreeNode.ParentNode = moduleInputTree;
				vmIoTreeNode.CurShowName = AppLocalizationService.GetLang(vmIoTreeNode.CurName);
				if (item.Children.Count > 0)
				{
					InitTreeNode(vmIoTreeNode, vmModule);
				}
				moduleInputTree.ChildrenNodes.Add(vmIoTreeNode);
			}
		}
	}

	private void InitTreeNode(SevIoTreeNode parentTreeNode, SevModule vmModule)
	{
		if (!(parentTreeNode.ObjectValue is SevIO vmIO) || vmIO.Children.Count <= 0)
		{
			return;
		}
		foreach (SevIO child in vmIO.Children)
		{
			SevIoTreeNode vmIoTreeNode = new SevIoTreeNode();
			vmIoTreeNode.CurName = child.Name;
			vmIoTreeNode.CurValue = GetVmIoValue(child.Value);
			vmIoTreeNode.ObjectValue = child;
			vmIoTreeNode.ParamExpression = $"SevSolution.Instance[\"{child.FullName}\"]";
			vmIoTreeNode.SevModuleClassName = "";
			vmIoTreeNode.ParentNode = parentTreeNode;
			vmIoTreeNode.CurShowName = AppLocalizationService.GetLang(vmIoTreeNode.CurName);
			if (child.Children.Count > 0)
			{
				InitTreeNode(vmIoTreeNode, vmModule);
			}
			parentTreeNode.ChildrenNodes.Add(vmIoTreeNode);
		}
	}

	public string GetVmIoValue(object IoValue)
	{
		string text = string.Empty;
		if (IoValue == null)
		{
			return text;
		}
		if (IoValue is int?[] array && array.Count() > 0)
		{
			for (int i = 0; i < array.Count(); i++)
			{
				text = ((i != array.Count() - 1) ? (text + array[i] + ",") : (text + array[i]));
			}
		}
		else if (IoValue is float?[] array2 && array2.Count() > 0)
		{
			for (int j = 0; j < array2.Count(); j++)
			{
				text = ((j != array2.Count() - 1) ? (text + array2[j] + ",") : (text + array2[j]));
			}
		}
		else
		{
			text = "";
		}
		return text;
	}

	public string GetDisplayName(SevModule vm, string key)
	{
		string result = "";
		if (ModuleTabNameValueItemLst.ContainsKey(vm))
		{
			Dictionary<string, string> dictionary = ModuleTabNameValueItemLst[vm];
			if (dictionary.ContainsKey(key))
			{
				result = dictionary[key];
			}
		}
		return result;
	}

	public void GetAllTabNameValueItemByModule(SevModule vmModule)
	{
		if (vmModule.Params.Data == null)
		{
			vmModule.Params.Data = new AlgorithmTabRoot(vmModule.Params);
		}
		if (!(vmModule.Params.Data is AlgorithmTabRoot algorithmTabRoot))
		{
			return;
		}
		foreach (object tab2 in algorithmTabRoot.Tabs)
		{
			if (!(tab2 is Tab tab))
			{
				continue;
			}
			foreach (object item in tab.Collection)
			{
				if (item is IntegerBettween)
				{
					IntegerBettween integerBettween = item as IntegerBettween;
					foreach (object integer2 in integerBettween.Integers)
					{
						if (integer2 is Integer integer)
						{
							AddTabNVIItem(vmModule, integer.Name, integer.DisplayName);
						}
					}
				}
				if (item is NameValueItem nameValueItem)
				{
					AddTabNVIItem(vmModule, nameValueItem.Name, nameValueItem.DisplayName);
				}
			}
		}
	}

	public void AddTabNVIItem(SevModule vm, string key, string value)
	{
		if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
		{
			if (!ModuleTabNameValueItemLst.ContainsKey(vm))
			{
				ModuleTabNameValueItemLst.Add(vm, new Dictionary<string, string>());
			}
			Dictionary<string, string> dictionary = ModuleTabNameValueItemLst[vm];
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, value);
			}
		}
	}

	public NameValueItem GetNameValueItemByName(SevModule vmModule, string name)
	{
		if (vmModule.Params.Data == null)
		{
			vmModule.Params.Data = new AlgorithmTabRoot(vmModule.Params);
		}
		if (vmModule.Params.Data is AlgorithmTabRoot algorithmTabRoot)
		{
			foreach (object tab2 in algorithmTabRoot.Tabs)
			{
				if (!(tab2 is Tab { Name: "Tab_Run Params" } tab))
				{
					continue;
				}
				foreach (object item in tab.Collection)
				{
					if (item is NameValueItem nameValueItem)
					{
						if (nameValueItem.Name == name)
						{
							return nameValueItem;
						}
						NameValueItem nameValueItemByName = GetNameValueItemByName(nameValueItem, name);
						if (nameValueItemByName != null)
						{
							return nameValueItemByName;
						}
					}
				}
			}
		}
		return null;
	}

	public NameValueItem GetNameValueItemByName(NameValueItem CurItem, string name)
	{
		PropertyInfo[] properties = ((object)CurItem).GetType().GetProperties();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			object obj = null;
			try
			{
				obj = propertyInfo.GetValue(CurItem);
			}
			catch (Exception)
			{
			}
			if (obj is NameValueItem nameValueItem)
			{
				if (nameValueItem.Name == name)
				{
					return nameValueItem;
				}
			}
			else
			{
				if (!(obj is List<object> list))
				{
					continue;
				}
				foreach (object item in list)
				{
					if (item is NameValueItem nameValueItem2)
					{
						if (nameValueItem2.Name == name)
						{
							return nameValueItem2;
						}
						return GetNameValueItemByName(nameValueItem2, name);
					}
				}
			}
		}
		return null;
	}

	private void cb_Procedure_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (cb_Procedure.SelectedItem is Procedure pro)
		{
			GetSevModule(pro);
		}
	}

	private void tv_vmModule_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (e.NewValue is SevModuleTreeNode mod)
		{
			GetSevModuleParam(mod);
		}
	}

	private void tv_input_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (e.NewValue is SevIoTreeNode vmIoTreeNode)
		{
			lb_road.Text = vmIoTreeNode.ParamExpression;
			lb_algorithmRoad.Text = vmIoTreeNode.ParamAlgorithmGetExpression;
		}
	}

	public string GetAlgorithmParamName(string moduleName, string paramName)
	{
		if (relationData == null)
		{
			XmlSerializerManager.DeSerializer<RelationXmlData>(xmlPath, out relationData);
		}
		if (relationData?.RelationItems != null)
		{
			RelationItem relationItem = relationData.RelationItems.FirstOrDefault((RelationItem c) => c.SevModuleName == moduleName && c.SevParamName == paramName);
			if (relationItem != null)
			{
				return relationItem.AlgorithmParmName;
			}
		}
		return "";
	}

	private void XmlSave(object sender, RoutedEventArgs e)
	{
		if (relationData != null)
		{
			XmlSerializerManager.Serializer(xmlPath, relationData);
		}
	}

	private void XmlLoad(object sender, RoutedEventArgs e)
	{
		XmlSerializerManager.DeSerializer<RelationXmlData>(xmlPath, out relationData);
	}

	private void SaveXmlItem(object sender, RoutedEventArgs e)
	{
		if (tv_vmModule.SelectedItem is SevModuleTreeNode vmModuleTreeNode)
		{
			SevModule vmModule = SevSolution.Instance[vmModuleTreeNode.ModuleFullName] as SevModule;
			Button button = sender as Button;
			SevIoTreeNode vmIoTreeNode = button.Tag as SevIoTreeNode;
			string algorithmParamValue = vmIoTreeNode.AlgorithmParamValue;
			string paramname = vmIoTreeNode.CurName;
			string vmName = vmModule.StrModuleName + "Tool";
			RelationItem relationItem = relationData.RelationItems.FirstOrDefault((RelationItem c) => c.SevModuleName == vmName && c.SevParamName == paramname);
			if (relationItem != null)
			{
				relationItem.AlgorithmParmName = algorithmParamValue;
			}
			else if (!string.IsNullOrEmpty(algorithmParamValue))
			{
				RelationItem relationItem2 = new RelationItem();
				relationItem2.SevModuleName = vmName;
				relationItem2.SevParamName = paramname;
				relationItem2.AlgorithmParmName = algorithmParamValue;
				relationData.RelationItems.Add(relationItem2);
			}
			XmlSerializerManager.Serializer(xmlPath, relationData);
			lb_road.Text = DateTime.Now.ToString("hh:mm:ss") + ":保存成功";
		}
	}

	private void ExecuteOpenHelp()
	{
		string toolItemInfoPath = $"{CurrentPathHelper.Instance.GetCurrentPath()}\\\\Resources\\ModuleParamTool\\ToolItemInfo.xml";
		HelpDocumentUtil.OpenHelpDocument(toolItemInfoPath);
	}

	private void SearchText_TextChanged(object sender, TextChangedEventArgs e)
	{
	}

	private void SearchItem_OnClick(object sender, RoutedEventArgs e)
	{
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		WCPGraph wCPGraph = wx.wCustomPolt.AddGraph();
		wCPGraph.AddData(1.0, 1.0);
		wCPGraph.AddData(2.0, 2.0);
		wCPGraph.AddData(3.0, 3.0);
		wCPGraph.AddData(4.0, 4.0);
		wCPGraph.AddData(5.0, 5.0);
		wCPGraph.AddData(6.0, 4.0);
		wCPGraph.AddData(7.0, 3.0);
		wCPGraph.AddData(8.0, 2.0);
		wCPGraph.AddData(9.0, 1.0);
		wCPGraph.AddData(10.0, 2.0);
		wCPGraph.AddData(11.0, 3.0);
		wCPGraph.AddData(12.0, 4.0);
		wCPGraph.SetIsLimit(isLimit: true);
		wCPGraph.SetWeightColor(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF")));
		wCPGraph.SetUpper(4.0);
		wCPGraph.SetLower(2.0);
		wx.Draw();
	}

	private void TextBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is TextBox reference)
		{
			DependencyObject parent = VisualTreeHelper.GetParent(reference);
			int num = 0;
			while (parent != null && !(parent is TreeViewItem) && num <= 15)
			{
				parent = VisualTreeHelper.GetParent(parent);
				num++;
			}
			if (parent is TreeViewItem treeViewItem)
			{
				treeViewItem.Focus();
			}
		}
	}
}
