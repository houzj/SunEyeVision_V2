using System;
using System.Windows;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Designer.ShowActiveArea;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Services;

/// <summary>
/// A tool that creates a component.
/// </summary>
public class CreateComponentTool : ITool
{
	public delegate void AfterCreateComponent(CreateComponentTool cct, DesignItem di);

	private static Cursor _cursor;

	private readonly Type componentType;

	private readonly object _componentParam;

	private MoveLogic moveLogic;

	private ChangeGroup changeGroup;

	private Point createPoint;

	private GridDragDropHelper gridDragDropHelper = new GridDragDropHelper();

	/// <summary>
	/// Gets the type of the component to be created.
	/// </summary>
	public Type ComponentType => componentType;

	public Cursor Cursor => Cursors.Cross;

	public event AfterCreateComponent AfterCreateComponentEvent;

	public void OnAfterCreateComponent(CreateComponentTool cct, DesignItem di)
	{
		if (AfterCreateComponentEvent != null)
		{
			AfterCreateComponentEvent(cct, di);
		}
	}

	/// <summary>
	/// Creates a new CreateComponentTool instance.
	/// </summary>
	public CreateComponentTool(Type componentType)
	{
		if (componentType == null)
		{
			throw new ArgumentNullException("componentType");
		}
		this.componentType = componentType;
	}

	public CreateComponentTool(Type componentType, object componentParam)
	{
		if (componentType == null)
		{
			throw new ArgumentNullException("componentType");
		}
		this.componentType = componentType;
		_componentParam = componentParam;
	}

	public void Activate(IDesignPanel designPanel)
	{
		designPanel.DragOver += gridDragDropHelper.designPanel_DragOver;
		designPanel.Drop += gridDragDropHelper.designPanel_Drop;
		gridDragDropHelper.OnDrop += designPanel_Drop;
		designPanel.DragLeave += gridDragDropHelper.designPanel_DragLeave;
	}

	public void Deactivate(IDesignPanel designPanel)
	{
		designPanel.DragOver -= gridDragDropHelper.designPanel_DragOver;
		designPanel.Drop -= gridDragDropHelper.designPanel_Drop;
		designPanel.DragLeave -= gridDragDropHelper.designPanel_DragLeave;
	}

	private void changeToolToPointer(IDesignPanel designPanel)
	{
		ServiceContainer services = designPanel.Context.Services;
		if (services.Tool.CurrentTool is CreateComponentTool)
		{
			services.Tool.CurrentTool = services.Tool.PointerTool;
		}
	}

	private void designPanel_Drop(object sender, object args)
	{
		DragEventArgs e = args as DragEventArgs;
		if (!(sender is IDesignPanel))
		{
			return;
		}
		IDesignPanel designPanel = (IDesignPanel)sender;
		DesignPanelHitTestResult designPanelHitTestResult = designPanel.HitTest(e.GetPosition(designPanel), testAdorners: false, testDesignSurface: true, HitTestType.Default);
		if (designPanelHitTestResult.ModelHit == null)
		{
			return;
		}
		IPlacementBehavior behavior = designPanelHitTestResult.ModelHit.GetBehavior<IPlacementBehavior>();
		if (behavior == null)
		{
			return;
		}
		DesignItem designItem = CreateItem(designPanel.Context);
		DesignItem controlContainerDesignItem = ModelTools.GetControlContainerDesignItem(designPanelHitTestResult.ModelHit);
		if (controlContainerDesignItem == null)
		{
			changeToolToPointer(designPanel);
			return;
		}
		AddItemWithDefaultSize(controlContainerDesignItem, designItem, e.GetPosition(controlContainerDesignItem.View));
		OnAfterCreateComponent(this, designItem);
		if (changeGroup != null)
		{
			changeGroup.Commit();
			changeGroup = null;
		}
		changeToolToPointer(designPanel);
	}

	public DesignItem AddControl(DesignItem container, Point pos)
	{
		if (container == null)
		{
			return null;
		}
		if (container.Context.Services.Component.GetDesignItem(container.View) == null)
		{
			return null;
		}
		DesignItem designItem = CreateItem(container.Context);
		AddItemWithDefaultSize(container, designItem, pos);
		OnAfterCreateComponent(this, designItem);
		if (changeGroup != null)
		{
			changeGroup.Commit();
			changeGroup = null;
		}
		return designItem;
	}

	/// <summary>
	/// Is called to create the item used by the CreateComponentTool.
	/// </summary>
	protected virtual DesignItem CreateItem(DesignContext context)
	{
		object component = context.Services.ExtensionManager.CreateInstanceWithCustomInstanceFactory(componentType, (_componentParam == null) ? null : new object[1] { _componentParam });
		DesignItem designItem = context.Services.Component.RegisterComponentForDesigner(component);
		changeGroup = designItem.OpenGroup("Drop Control");
		context.Services.Component.SetDefaultPropertyValues(designItem);
		context.Services.ExtensionManager.ApplyDefaultInitializers(designItem);
		return designItem;
	}

	public static bool AddItemWithCustomSizePosition(DesignItem container, Type createdItem, Size size, Point position)
	{
		CreateComponentTool createComponentTool = new CreateComponentTool(createdItem);
		return AddItemWithCustomSize(container, createComponentTool.CreateItem(container.Context), position, size);
	}

	public static bool AddItemWithDefaultSize(DesignItem container, Type createdItem, Size size)
	{
		CreateComponentTool createComponentTool = new CreateComponentTool(createdItem);
		return AddItemWithCustomSize(container, createComponentTool.CreateItem(container.Context), new Point(0.0, 0.0), size);
	}

	internal static bool AddItemWithDefaultSize(DesignItem container, DesignItem createdItem, Point position)
	{
		return AddItemWithCustomSize(container, createdItem, position, ModelTools.GetDefaultSize(createdItem));
	}

	public static bool AddItemWithCustomSize(DesignItem container, DesignItem createdItem, Point position, Size size)
	{
		PlacementOperation placementOperation = PlacementOperation.TryStartInsertNewComponents(container, new DesignItem[1] { createdItem }, new Rect[1] { new Rect(position, size).Round() }, PlacementType.AddItem);
		if (placementOperation != null)
		{
			if (!(createdItem.Component is IUnSelectable))
			{
				container.Services.Selection.SetSelectedComponents(new DesignItem[1] { createdItem });
			}
			placementOperation.Commit();
			return true;
		}
		return false;
	}
}
