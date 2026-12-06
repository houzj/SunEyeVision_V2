using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.UIExtensions;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// The DesignItem connects a component with the service system and the designers.
/// Equivalent to Cider's ModelItem.
/// </summary>
public abstract class DesignItem : INotifyPropertyChanged
{
	[DebuggerDisplay("ExtensionEntry - {Extension} / {Server}")]
	private struct ExtensionEntry(Extension extension, ExtensionServer server)
	{
		internal readonly Extension Extension = extension;

		internal readonly ExtensionServer Server = server;
	}

	private ExtensionServer[] _extensionServers;

	private bool[] _extensionServerIsApplied;

	private List<ExtensionEntry> _extensions = new List<ExtensionEntry>();

	private readonly Dictionary<Type, object> _behaviorObjects = new Dictionary<Type, object>();

	/// <summary>
	/// Gets the component this DesignSite was created for.
	/// </summary>
	public abstract object Component { get; }

	/// <summary>
	/// Gets the component type of this design site.
	/// This value may be different from Component.GetType() if a CustomInstanceFactory created
	/// an object using a different type (e.g. ComponentType=Window but Component.GetType()=WindowClone).
	/// </summary>
	public abstract Type ComponentType { get; }

	/// <summary>
	/// Gets the view used for the component.
	/// </summary>
	public abstract UIElement View { get; }

	/// <summary>
	/// Gets the design context.
	/// </summary>
	public abstract DesignContext Context { get; }

	/// <summary>
	/// Gets the parent design item.
	/// </summary>
	public abstract DesignItem Parent { get; }

	/// <summary>
	/// Gets the property where this DesignItem is used as a value.
	/// </summary>
	public abstract DesignItemProperty ParentProperty { get; }

	/// <summary>
	/// Gets properties set on the design item.
	/// </summary>
	public abstract DesignItemPropertyCollection Properties { get; }

	/// <summary>
	/// Gets properties set on the design item.
	/// </summary>
	public abstract IEnumerable<DesignItemProperty> AllSetProperties { get; }

	/// <summary>
	/// Gets/Sets the name of the design item.
	/// </summary>
	public abstract string Name { get; set; }

	/// <summary>
	/// Gets/Sets the value of the "x:Key" attribute on the design item.
	/// </summary>
	public abstract string Key { get; set; }

	/// <summary>
	/// Gets an instance that provides convenience properties for the most-used designers.
	/// </summary>
	public ServiceContainer Services
	{
		[DebuggerStepThrough]
		get
		{
			return Context.Services;
		}
	}

	/// <summary>
	/// Gets the extensions registered for this DesignItem.
	/// </summary>
	public IEnumerable<Extension> Extensions => _extensions.Select((ExtensionEntry x) => x.Extension).ToList();

	/// <summary>
	/// Gets the name of the content property (the property that contains the logical children)
	/// </summary>
	public abstract string ContentPropertyName { get; }

	/// <summary>
	/// Gets the content property (the property that contains the logical children)
	/// </summary>
	public DesignItemProperty ContentProperty
	{
		get
		{
			if (ContentPropertyName == null)
			{
				return null;
			}
			return Properties[ContentPropertyName];
		}
	}

	/// <summary>
	/// Gets the component this DesignSite was created for.
	/// </summary>
	public int DepthLevel
	{
		get
		{
			int num = 0;
			for (DesignItem parent = Parent; parent != null; parent = parent.Parent)
			{
				num++;
			}
			return num;
		}
	}

	/// <summary>
	/// Occurs when the parent of this design item changes.
	/// </summary>
	public abstract event EventHandler ParentChanged;

	/// <summary>
	/// Is raised when the name of the design item changes.
	/// </summary>
	public abstract event EventHandler NameChanged;

	/// <summary>
	/// This event is raised whenever a model property on the DesignItem changes.
	/// </summary>
	public event PropertyChangedEventHandler PropertyChanged;

	/// <summary>
	/// Set the View for a Component
	/// </summary>
	/// <param name="newView"></param>
	public abstract void SetView(UIElement newView);

	/// <summary>
	/// Opens a new change group used to batch several changes.
	/// ChangeGroups work as transactions and are used to support the Undo/Redo system.
	/// Note: the ChangeGroup applies to the whole <see cref="T:ICSharpCode.WpfDesign.DesignContext" />, not just to
	/// this item!
	/// </summary>
	public ChangeGroup OpenGroup(string changeGroupTitle)
	{
		return Context.OpenGroup(changeGroupTitle, new DesignItem[1] { this });
	}

	internal void SetExtensionServers(ExtensionManager extensionManager, ExtensionServer[] extensionServers)
	{
		_extensionServers = extensionServers;
		_extensionServerIsApplied = new bool[extensionServers.Length];
		for (int i = 0; i < _extensionServers.Length; i++)
		{
			bool flag = _extensionServers[i].ShouldApplyExtensions(this);
			if (flag != _extensionServerIsApplied[i])
			{
				_extensionServerIsApplied[i] = flag;
				ApplyUnapplyExtensionServer(extensionManager, flag, _extensionServers[i]);
			}
		}
	}

	internal void ReapplyExtensionServer(ExtensionManager extensionManager, ExtensionServer server)
	{
		for (int i = 0; i < _extensionServers.Length; i++)
		{
			if (_extensionServers[i] == server)
			{
				bool flag = server.ShouldApplyExtensions(this);
				if ((server.ShouldBeReApplied() & flag) && flag == _extensionServerIsApplied[i])
				{
					_extensionServerIsApplied[i] = false;
					ApplyUnapplyExtensionServer(extensionManager, shouldApply: false, server);
				}
				if (flag != _extensionServerIsApplied[i])
				{
					_extensionServerIsApplied[i] = flag;
					ApplyUnapplyExtensionServer(extensionManager, flag, server);
				}
			}
		}
	}

	private void ApplyUnapplyExtensionServer(ExtensionManager extensionManager, bool shouldApply, ExtensionServer server)
	{
		if (shouldApply)
		{
			foreach (Extension item in extensionManager.CreateExtensions(server, this))
			{
				_extensions.Add(new ExtensionEntry(item, server));
			}
			return;
		}
		_extensions.RemoveAll((ExtensionEntry entry) =>
		{
			if (entry.Server == server)
			{
				server.RemoveExtension(entry.Extension);
				return true;
			}
			return false;
		});
	}

	/// <summary>
	/// Removes one specific Extension
	/// </summary>
	public void RemoveExtension(Extension extension)
	{
		if (_extensions.Any((ExtensionEntry x) => x.Extension.GetType() == extension.GetType()))
		{
			ExtensionEntry extensionEntry = _extensions.FirstOrDefault((ExtensionEntry x) => x.Extension.GetType() == extension.GetType());
			extensionEntry.Server.RemoveExtension(extensionEntry.Extension);
		}
	}

	/// <summary>
	/// Reapplies all extensions.
	/// </summary>
	public void ReapplyAllExtensions()
	{
		ExtensionManager service = Services.GetService<ExtensionManager>();
		List<ExtensionServer> list = (from entry in _extensions
			group entry by entry.Server into grp
			select grp.First().Server).ToList();
		foreach (ExtensionServer item in list)
		{
			ApplyUnapplyExtensionServer(service, shouldApply: false, item);
			ApplyUnapplyExtensionServer(service, shouldApply: true, item);
		}
	}

	/// <summary>
	/// Reapplies a specific extension.
	/// </summary>
	public void ReapplyExtension(Type extensionType)
	{
		ExtensionManager service = Services.GetService<ExtensionManager>();
		List<ExtensionServer> list = (from entry in _extensions
			group entry by entry.Server into grp
			select grp.First().Server).ToList();
		foreach (ExtensionServer server in list)
		{
			_extensions.RemoveAll((ExtensionEntry entry) =>
			{
				if (entry.Server == server && entry.Extension.GetType() == extensionType)
				{
					server.RemoveExtension(entry.Extension);
					return true;
				}
				return false;
			});
			foreach (Extension item in service.CreateExtensions(server, this, extensionType))
			{
				_extensions.Add(new ExtensionEntry(item, server));
			}
		}
	}

	private T GetParentObject<T>(XamlObject obj) where T : FrameworkElement
	{
		if (obj == null)
		{
			return null;
		}
		for (XamlObject parentObject = obj.ParentObject; parentObject != null; parentObject = parentObject.ParentObject)
		{
			if (parentObject.Instance is T)
			{
				return (T)parentObject.Instance;
			}
		}
		return null;
	}

	/// <summary>
	/// 鼠标移动到控件时是否显示边框
	/// </summary>
	/// <returns></returns>
	public bool IsCanMouseOverShowBorder()
	{
		if (!(Component is IXamlObjectOwner))
		{
			return false;
		}
		IXamlObjectOwner xamlObjectOwner2 = Component as IXamlObjectOwner;
		return GetParentObject<TabItem>(xamlObjectOwner2.XamlObject)?.IsSelected ?? true;
	}

	/// <summary>
	/// Adds a bevahior extension object to this design item.
	/// </summary>
	public void AddBehavior(Type behaviorInterface, object behaviorImplementation)
	{
		if (behaviorInterface == null)
		{
			throw new ArgumentNullException("behaviorInterface");
		}
		if (behaviorImplementation == null)
		{
			throw new ArgumentNullException("behaviorImplementation");
		}
		if (!behaviorInterface.IsInstanceOfType(behaviorImplementation))
		{
			throw new ArgumentException("behaviorImplementation must implement bevahiorInterface", "behaviorImplementation");
		}
		_behaviorObjects[behaviorInterface] = behaviorImplementation;
	}

	/// <summary>
	/// Gets a bevahior extension object from the design item.
	/// </summary>
	/// <returns>The behavior object, or null if it was not found.</returns>
	public T GetBehavior<T>() where T : class
	{
		_behaviorObjects.TryGetValue(typeof(T), out var value);
		return (T)value;
	}

	/// <summary>
	/// Raises the <see cref="E:ICSharpCode.WpfDesign.DesignItem.PropertyChanged" /> event.
	/// </summary>
	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, e);
		}
	}

	/// <summary>
	/// Removes this design item from its parent property/collection.
	/// </summary>
	public void Remove()
	{
		if (ParentProperty != null)
		{
			if (ParentProperty.IsCollection)
			{
				ParentProperty.CollectionElements.Remove(this);
			}
			else
			{
				ParentProperty.Reset();
			}
		}
	}

	/// <summary>
	/// Creates a copy of this design item.
	/// </summary>
	public abstract DesignItem Clone();

	/// <summary>
	/// Gets a <see cref="T:System.Windows.Media.Transform" /> that represents all transforms applied to the item's view.
	/// </summary>
	public Transform GetCompleteAppliedTransformationToView()
	{
		TransformGroup transformGroup = new TransformGroup();
		for (Visual visual = View; visual != null; visual = visual.TryFindParent<Visual>(searchCompleteVisualTree: true))
		{
			FrameworkElement frameworkElement = visual as FrameworkElement;
			if (frameworkElement != null && frameworkElement.LayoutTransform != null)
			{
				transformGroup.Children.Add(frameworkElement.LayoutTransform);
			}
			if (frameworkElement != null && frameworkElement.RenderTransform != null)
			{
				transformGroup.Children.Add(frameworkElement.RenderTransform);
			}
			if (visual is ContainerVisual && ((ContainerVisual)visual).Transform != null)
			{
				transformGroup.Children.Add(((ContainerVisual)visual).Transform);
			}
		}
		return transformGroup;
	}
}
