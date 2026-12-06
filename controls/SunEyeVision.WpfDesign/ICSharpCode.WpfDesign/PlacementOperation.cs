using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Stores data about a placement operation.
/// </summary>
public sealed class PlacementOperation
{
	/// <summary>
	/// A exception wich can Happen during Placement
	/// </summary>
	public class PlacementOperationException : InvalidOperationException
	{
		/// <summary>
		/// Constructor for Placement Exception
		/// </summary>
		/// <param name="message"></param>
		public PlacementOperationException(string message)
			: base(message)
		{
		}
	}

	private readonly ChangeGroup changeGroup;

	private readonly ReadOnlyCollection<PlacementInformation> placedItems;

	private readonly PlacementType type;

	private DesignItem currentContainer;

	private IPlacementBehavior currentContainerBehavior;

	private bool isAborted;

	private bool isCommitted;

	/// <summary>
	/// Offset for inserted Components
	/// </summary>
	public const double PasteOffset = 10.0;

	/// <summary>
	/// 额外数据
	/// </summary>
	public object ExternParam;

	/// <summary>
	/// The items being placed.
	/// </summary>
	public ReadOnlyCollection<PlacementInformation> PlacedItems => placedItems;

	/// <summary>
	/// The type of the placement being done.
	/// </summary>
	public PlacementType Type => type;

	/// <summary>
	/// Gets if the placement operation was aborted.
	/// </summary>
	public bool IsAborted => isAborted;

	/// <summary>
	/// Gets if the placement operation was committed.
	/// </summary>
	public bool IsCommitted => isCommitted;

	/// <summary>
	/// Gets the current container for the placement operation.
	/// </summary>
	public DesignItem CurrentContainer => currentContainer;

	/// <summary>
	/// Gets the placement behavior for the current container.
	/// </summary>
	public IPlacementBehavior CurrentContainerBehavior => currentContainerBehavior;

	/// <summary>
	/// Gets/Sets the description of the underlying change group.
	/// </summary>
	public string Description
	{
		get
		{
			return changeGroup.Title;
		}
		set
		{
			changeGroup.Title = value;
		}
	}

	/// <summary>
	/// Make the placed item switch the container.
	/// This method assumes that you already have checked if changing the container is possible.
	/// </summary>
	public void ChangeContainer(DesignItem newContainer)
	{
		if (newContainer == null)
		{
			throw new ArgumentNullException("newContainer");
		}
		if (isAborted || isCommitted)
		{
			throw new PlacementOperationException("The operation is not running anymore.");
		}
		if (currentContainer == newContainer)
		{
			return;
		}
		if (!currentContainerBehavior.CanLeaveContainer(this))
		{
			throw new PlacementOperationException("The items cannot be removed from their parent container.");
		}
		try
		{
			currentContainerBehavior.LeaveContainer(this);
			GeneralTransform transform = currentContainer.View.TransformToVisual(newContainer.View);
			foreach (PlacementInformation placedItem in placedItems)
			{
				placedItem.OriginalBounds = TransformRectByMiddlePoint(transform, placedItem.OriginalBounds);
				placedItem.Bounds = TransformRectByMiddlePoint(transform, placedItem.Bounds).Round();
			}
			currentContainer = newContainer;
			currentContainerBehavior = newContainer.GetBehavior<IPlacementBehavior>();
			currentContainerBehavior.EnterContainer(this);
		}
		catch (Exception)
		{
			Abort();
			throw;
		}
	}

	private static Rect TransformRectByMiddlePoint(GeneralTransform transform, Rect r)
	{
		Point point = new Point(r.Left + r.Width / 2.0, r.Top + r.Height / 2.0);
		Vector vector = transform.Transform(point) - point;
		return new Rect(r.TopLeft + vector, r.Size);
	}

	/// <summary>
	/// Deletes the items being placed, and commits the placement operation.
	/// </summary>
	public void DeleteItemsAndCommit()
	{
		if (isAborted || isCommitted)
		{
			throw new PlacementOperationException("The operation is not running anymore.");
		}
		if (!currentContainerBehavior.CanLeaveContainer(this))
		{
			throw new PlacementOperationException("The items cannot be removed from their parent container.");
		}
		currentContainerBehavior.LeaveContainer(this);
		Commit();
	}

	/// <summary>
	/// Starts a new placement operation that changes the placement of <paramref name="placedItems" />.
	/// </summary>
	/// <param name="placedItems">The items to be placed.</param>
	/// <param name="type">The type of the placement.</param>
	/// <returns>A PlacementOperation object.</returns>
	/// <remarks>
	/// You MUST call either <see cref="M:ICSharpCode.WpfDesign.PlacementOperation.Abort" /> or <see cref="M:ICSharpCode.WpfDesign.PlacementOperation.Commit" /> on the returned PlacementOperation
	/// once you are done with it, otherwise a ChangeGroup will be left open and Undo/Redo will fail to work!
	/// </remarks>
	public static PlacementOperation Start(ICollection<DesignItem> placedItems, PlacementType type)
	{
		if (placedItems == null)
		{
			throw new ArgumentNullException("placedItems");
		}
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		DesignItem[] array = placedItems.ToArray();
		if (array.Length == 0)
		{
			throw new ArgumentException("placedItems.Length must be > 0");
		}
		PlacementOperation placementOperation = new PlacementOperation(array, type);
		try
		{
			if (placementOperation.currentContainerBehavior == null)
			{
				throw new PlacementOperationException("Starting the operation is not supported");
			}
			placementOperation.currentContainerBehavior.BeginPlacement(placementOperation);
			foreach (PlacementInformation placedItem in placementOperation.placedItems)
			{
				placedItem.OriginalBounds = placementOperation.currentContainerBehavior.GetPosition(placementOperation, placedItem.Item);
				placedItem.Bounds = placedItem.OriginalBounds;
			}
		}
		catch (Exception)
		{
			placementOperation.changeGroup.Abort();
			throw;
		}
		return placementOperation;
	}

	private PlacementOperation(DesignItem[] items, PlacementType type)
	{
		currentContainerBehavior = GetPlacementBehavior(items, out var moveableItems, type);
		PlacementInformation[] array = new PlacementInformation[moveableItems.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new PlacementInformation(moveableItems[i], this);
		}
		placedItems = new ReadOnlyCollection<PlacementInformation>(array);
		this.type = type;
		currentContainer = moveableItems[0].Parent;
		changeGroup = moveableItems[0].Context.OpenGroup(type.ToString(), moveableItems);
	}

	/// <summary>
	/// The Size wich the Element really should have (even if its smaller Rendered (like emtpy Image!))
	/// </summary>
	/// <param name="element"></param>
	/// <returns></returns>
	public static Size GetRealElementSize(UIElement element)
	{
		Size renderSize = element.RenderSize;
		if (element is FrameworkElement && !double.IsNaN(((FrameworkElement)element).Width))
		{
			renderSize.Width = ((FrameworkElement)element).Width;
		}
		if (element is FrameworkElement && !double.IsNaN(((FrameworkElement)element).Height))
		{
			renderSize.Height = ((FrameworkElement)element).Height;
		}
		if (element is FrameworkElement && renderSize.Width < ((FrameworkElement)element).MinWidth)
		{
			renderSize.Width = ((FrameworkElement)element).MinWidth;
		}
		if (element is FrameworkElement && renderSize.Height < ((FrameworkElement)element).MinHeight)
		{
			renderSize.Height = ((FrameworkElement)element).MinHeight;
		}
		return renderSize;
	}

	/// <summary>
	/// Gets the placement behavior associated with the specified items.
	/// </summary>
	public static IPlacementBehavior GetPlacementBehavior(ICollection<DesignItem> items)
	{
		List<DesignItem> moveableItems;
		return GetPlacementBehavior(items, out moveableItems, PlacementType.Move);
	}

	/// <summary>
	/// Gets the placement behavior associated with the specified items.
	/// </summary>
	public static IPlacementBehavior GetPlacementBehavior(ICollection<DesignItem> items, out List<DesignItem> moveableItems, PlacementType placementType)
	{
		moveableItems = new List<DesignItem>();
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (items.Count == 0)
		{
			return null;
		}
		ICollection<DesignItem> collection = items;
		if (!items.Any((DesignItem x) => x.Parent == null))
		{
			IEnumerable<IGrouping<DesignItem, DesignItem>> source = from x in items
				group x by x.Parent;
			DesignItem parents = (from x in source
				select x.Key into x
				orderby x.DepthLevel
				select x).First();
			collection = source.Where((IGrouping<DesignItem, DesignItem> x) => x.Key.DepthLevel == parents.DepthLevel).SelectMany((IGrouping<DesignItem, DesignItem> x) => x).ToList();
		}
		DesignItem designItem = collection.First();
		DesignItem parent = designItem.Parent;
		moveableItems.Add(designItem);
		foreach (DesignItem item in collection.Skip(1))
		{
			if (item.Parent != parent)
			{
				if (placementType != PlacementType.MoveAndIgnoreOtherContainers)
				{
					return null;
				}
			}
			else
			{
				moveableItems.Add(item);
			}
		}
		if (parent != null)
		{
			return parent.GetBehavior<IPlacementBehavior>();
		}
		if (collection.Count == 1)
		{
			return designItem.GetBehavior<IRootPlacementBehavior>();
		}
		return null;
	}

	/// <summary>
	/// Try to insert new components into the container.
	/// </summary>
	/// <param name="container">The container that should become the parent of the components.</param>
	/// <param name="placedItems">The components to add to the container.</param>
	/// <param name="positions">The rectangle specifying the position the element should get.</param>
	/// <param name="type">The type </param>
	/// <param name="externParam">额外参数</param>
	/// <returns>The operation that inserts the new components, or null if inserting is not possible.</returns>
	public static PlacementOperation TryStartInsertNewComponents(DesignItem container, IList<DesignItem> placedItems, IList<Rect> positions, PlacementType type, object externParam = null)
	{
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		if (placedItems == null)
		{
			throw new ArgumentNullException("placedItems");
		}
		if (positions == null)
		{
			throw new ArgumentNullException("positions");
		}
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (placedItems.Count == 0)
		{
			throw new ArgumentException("placedItems.Count must be > 0");
		}
		if (placedItems.Count != positions.Count)
		{
			throw new ArgumentException("positions.Count must be = placedItems.Count");
		}
		DesignItem[] array = placedItems.ToArray();
		PlacementOperation placementOperation = new PlacementOperation(array, type);
		placementOperation.ExternParam = externParam;
		try
		{
			for (int i = 0; i < array.Length; i++)
			{
				PlacementInformation placementInformation = placementOperation.placedItems[i];
				Rect originalBounds = (placementOperation.placedItems[i].Bounds = positions[i]);
				placementInformation.OriginalBounds = originalBounds;
				placementOperation.placedItems[i].CurCursorPos = new Point(positions[i].X, positions[i].Y);
			}
			placementOperation.currentContainer = container;
			placementOperation.currentContainerBehavior = container.GetBehavior<IPlacementBehavior>();
			if (placementOperation.currentContainerBehavior == null || !placementOperation.currentContainerBehavior.CanEnterContainer(placementOperation, shouldAlwaysEnter: true))
			{
				placementOperation.changeGroup.Abort();
				return null;
			}
			placementOperation.currentContainerBehavior.EnterContainer(placementOperation);
		}
		catch (Exception)
		{
			placementOperation.changeGroup.Abort();
			throw;
		}
		return placementOperation;
	}

	/// <summary>
	/// Aborts the operation.
	/// This aborts the underlying change group, reverting all changes done while the operation was running.
	/// </summary>
	public void Abort()
	{
		if (!isAborted)
		{
			if (isCommitted)
			{
				throw new PlacementOperationException("PlacementOperation is committed.");
			}
			isAborted = true;
			currentContainerBehavior.EndPlacement(this);
			changeGroup.Abort();
		}
	}

	/// <summary>
	/// Commits the operation.
	/// This commits the underlying change group.
	/// </summary>
	public void Commit()
	{
		if (isAborted || isCommitted)
		{
			throw new PlacementOperationException("PlacementOperation is already aborted/committed.");
		}
		isCommitted = true;
		currentContainerBehavior.EndPlacement(this);
		changeGroup.Commit();
	}
}
