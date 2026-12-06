using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xml;
using ICSharpCode.WpfDesign.Designer.OutlineView;
using ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.PropertyGrid;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Xaml;

/// <summary>
/// The design context implementation used when editing XAML.
/// </summary>
public sealed class XamlDesignContext : DesignContext
{
	private readonly XamlDocument _doc;

	private readonly XamlDesignItem _rootItem;

	private readonly XamlParserSettings _parserSettings;

	internal readonly XamlComponentService _componentService;

	private readonly XamlEditOperations _xamlEditOperations;

	public XamlEditOperations XamlEditAction => _xamlEditOperations;

	internal XamlDocument Document => _doc;

	/// <summary>
	/// Gets/Sets the value of the "x:class" property on the root item.
	/// </summary>
	public string ClassName => _doc.RootElement.GetXamlAttribute("Class");

	/// <summary>
	/// Gets the root item being designed.
	/// </summary>
	public override DesignItem RootItem => _rootItem;

	/// <summary>
	/// Gets the parser Settings being used
	/// </summary>
	public XamlParserSettings ParserSettings => _parserSettings;

	/// <summary>
	/// Creates a new XamlDesignContext instance.
	/// </summary>
	public XamlDesignContext(XmlReader xamlReader, XamlLoadSettings loadSettings)
	{
		if (xamlReader == null)
		{
			throw new ArgumentNullException("xamlReader");
		}
		if (loadSettings == null)
		{
			throw new ArgumentNullException("loadSettings");
		}
		Services.AddService(typeof(ISelectionService), new DefaultSelectionService());
		Services.AddService(typeof(IDragMulSelctionService), new DefaultDragMulSelectionServer());
		Services.AddService(typeof(IGridPositionChangedService), new GridPositionChangedService());
		Services.AddService(typeof(IComponentPropertyService), new ComponentPropertyService());
		Services.AddService(typeof(IToolService), new DefaultToolService(this));
		Services.AddService(typeof(UndoService), new UndoService());
		Services.AddService(typeof(IErrorService), new DefaultErrorService(this));
		Services.AddService(typeof(IOutlineNodeNameService), new OutlineNodeNameService());
		Services.AddService(typeof(ViewService), new DefaultViewService(this));
		Services.AddService(typeof(OptionService), new OptionService());
		XamlErrorService xamlErrorService = new XamlErrorService();
		Services.AddService(typeof(XamlErrorService), xamlErrorService);
		Services.AddService(typeof(IXamlErrorSink), xamlErrorService);
		_componentService = new XamlComponentService(this);
		Services.AddService(typeof(IComponentService), _componentService);
		foreach (Action<XamlDesignContext> customServiceRegisterFunction in loadSettings.CustomServiceRegisterFunctions)
		{
			customServiceRegisterFunction(this);
		}
		if (Services.GetService(typeof(ITopLevelWindowService)) == null)
		{
			Services.AddService(typeof(ITopLevelWindowService), new WpfTopLevelWindowService());
		}
		EditorManager.SetDefaultTextBoxEditorType(typeof(TextBoxEditor));
		EditorManager.SetDefaultComboBoxEditorType(typeof(ComboBoxEditor));
		foreach (Assembly designerAssembly in loadSettings.DesignerAssemblies)
		{
			Services.ExtensionManager.RegisterAssembly(designerAssembly);
			EditorManager.RegisterAssembly(designerAssembly);
		}
		_parserSettings = new XamlParserSettings();
		_parserSettings.TypeFinder = loadSettings.TypeFinder;
		_parserSettings.CurrentProjectAssemblyName = loadSettings.CurrentProjectAssemblyName;
		_parserSettings.CreateInstanceCallback = Services.ExtensionManager.CreateInstanceWithCustomInstanceFactory;
		_parserSettings.ServiceProvider = Services;
		_doc = XamlParser.Parse(xamlReader, _parserSettings);
		loadSettings.ReportErrors(xamlErrorService);
		if (_doc == null)
		{
			throw new XamlLoadException((xamlErrorService.Errors.Count > 0) ? xamlErrorService.Errors[0].Message : "Could not load document.");
		}
		XamlDesignItem rootItem = _componentService.RegisterXamlComponentRecursive(_doc.RootElement);
		_rootItem = rootItem;
		if (_rootItem != null)
		{
			RootItemBehavior rootItemBehavior = new RootItemBehavior();
			rootItemBehavior.Intialize(this);
		}
		_xamlEditOperations = new XamlEditOperations(this, _parserSettings);
	}

	/// <summary>
	/// Saves the XAML DOM into the XML writer.
	/// </summary>
	public override void Save(XmlWriter writer)
	{
		_doc.Save(writer);
	}

	/// <summary>
	/// Opens a new change group used to batch several changes.
	/// ChangeGroups work as transactions and are used to support the Undo/Redo system.
	/// </summary>
	public override ChangeGroup OpenGroup(string changeGroupTitle, ICollection<DesignItem> affectedItems)
	{
		if (affectedItems == null)
		{
			throw new ArgumentNullException("affectedItems");
		}
		UndoService requiredService = Services.GetRequiredService<UndoService>();
		UndoTransaction undoTransaction = requiredService.StartTransaction(affectedItems);
		undoTransaction.Title = changeGroupTitle;
		return undoTransaction;
	}
}
