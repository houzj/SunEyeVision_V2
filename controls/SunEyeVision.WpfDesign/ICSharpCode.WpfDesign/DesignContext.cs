using System.Collections.Generic;
using System.Diagnostics;
using System.Xml;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// The context that the designer uses.
/// </summary>
public abstract class DesignContext
{
	private readonly ServiceContainer _services = new ServiceContainer();

	/// <summary>
	/// Gets the <see cref="T:ICSharpCode.WpfDesign.ServiceContainer" />.
	/// </summary>
	public ServiceContainer Services
	{
		[DebuggerStepThrough]
		get
		{
			return _services;
		}
	}

	/// <summary>
	/// Gets the root design item.
	/// </summary>
	public abstract DesignItem RootItem { get; }

	/// <summary>
	/// Creates a new DesignContext instance.
	/// </summary>
	protected DesignContext()
	{
		_services.AddService(typeof(ExtensionManager), new ExtensionManager(this));
	}

	/// <summary>
	/// Save the designed elements as XML.
	/// </summary>
	public abstract void Save(XmlWriter writer);

	/// <summary>
	/// Opens a new change group used to batch several changes.
	/// ChangeGroups work as transactions and are used to support the Undo/Redo system.
	/// </summary>
	public abstract ChangeGroup OpenGroup(string changeGroupTitle, ICollection<DesignItem> affectedItems);
}
