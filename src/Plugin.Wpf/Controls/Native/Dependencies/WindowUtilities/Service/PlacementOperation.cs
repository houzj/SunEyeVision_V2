using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public sealed class PlacementOperation
{
	public class PlacementOperationException : InvalidOperationException
	{
		public PlacementOperationException(string message)
			: base(message)
		{
		}
	}

	private readonly ChangeGroup changeGroup;

	private readonly ReadOnlyCollection<PlacementInformation> placedItems;

	private readonly PlacementType type;

	private IExtensionItem currentContainer;

	private IPlacementBehavior currentContainerBehavior;

	private bool isAborted;

	private bool isCommitted;

	public const double PasteOffset = 10.0;

	public ReadOnlyCollection<PlacementInformation> PlacedItems => placedItems;

	public PlacementType Type => type;

	public bool IsAborted => isAborted;

	public bool IsCommitted => isCommitted;

	public IExtensionItem CurrentContainer => currentContainer;

	public IPlacementBehavior CurrentContainerBehavior => currentContainerBehavior;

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

	public void ChangeContainer(IExtensionItem newContainer)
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

	public static PlacementOperation Start(ICollection<IExtensionItem> placedItems, PlacementType type)
	{
		if (placedItems == null)
		{
			throw new ArgumentNullException("placedItems");
		}
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		IExtensionItem[] array = placedItems.ToArray();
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

	private PlacementOperation(IExtensionItem[] items, PlacementType type)
	{
		currentContainerBehavior = GetPlacementBehavior(items, out var moveableItems, type);
		PlacementInformation[] array = new PlacementInformation[moveableItems.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new PlacementInformation(moveableItems[i], this);
		}
		placedItems = new ReadOnlyCollection<PlacementInformation>(array);
		this.type = type;
	}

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

	public static IPlacementBehavior GetPlacementBehavior(ICollection<IExtensionItem> items)
	{
		List<IExtensionItem> moveableItems;
		return GetPlacementBehavior(items, out moveableItems, PlacementType.Move);
	}

	public static IPlacementBehavior GetPlacementBehavior(ICollection<IExtensionItem> items, out List<IExtensionItem> moveableItems, PlacementType placementType)
	{
		moveableItems = new List<IExtensionItem>();
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (items.Count == 0)
		{
			return null;
		}
		return null;
	}

	public static PlacementOperation TryStartInsertNewComponents(IExtensionItem container, IList<IExtensionItem> placedItems, IList<Rect> positions, PlacementType type)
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
		IExtensionItem[] items = placedItems.ToArray();
		PlacementOperation placementOperation = new PlacementOperation(items, type);
		try
		{
		}
		catch (Exception)
		{
			placementOperation.changeGroup.Abort();
			throw;
		}
		return placementOperation;
	}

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
