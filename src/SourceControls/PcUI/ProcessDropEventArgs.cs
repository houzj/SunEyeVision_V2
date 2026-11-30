using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace SunEyeVision.SourceCommon.PcUI.DragDropControl;

public class ProcessDropEventArgs<ItemType> : EventArgs where ItemType : class
{
	private ObservableCollection<ItemType> itemsSource;

	private ItemType dataItem;

	private object oldIndex;

	private object newIndex;

	private DragDropEffects allowedEffects = DragDropEffects.None;

	private DragDropEffects effects = DragDropEffects.None;

	public ObservableCollection<ItemType> ItemsSource => itemsSource;

	public ItemType DataItem => dataItem;

	public object OldIndex => oldIndex;

	public object NewIndex => newIndex;

	public DragDropEffects AllowedEffects => allowedEffects;

	public DragDropEffects Effects
	{
		get
		{
			return effects;
		}
		set
		{
			effects = value;
		}
	}

	internal ProcessDropEventArgs(ItemType dataItem, object oldIndex, object newIndex, DragDropEffects allowedEffects)
	{
		this.dataItem = dataItem;
		this.oldIndex = oldIndex;
		this.newIndex = newIndex;
		this.allowedEffects = allowedEffects;
	}
}
