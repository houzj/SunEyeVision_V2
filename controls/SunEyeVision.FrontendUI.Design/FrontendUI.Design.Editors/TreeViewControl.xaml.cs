using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class TreeViewControl : Control, IComponentConnector, IStyleConnector
{
	private TreeView innerTree;

	public IList<CommonTreeViewItemModel> ItemsSourceData => (IList<CommonTreeViewItemModel>)innerTree.ItemsSource;

	public TreeViewControl()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		innerTree = Template.FindName("innerTree", this) as TreeView;
	}

	private void ScrView_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			scrollViewer.Focus();
			double num = Math.Abs(e.Delta / 2);
			double num2 = 0.0;
			num2 = ((e.Delta <= 0) ? Math.Min(scrollViewer.ScrollableHeight, scrollViewer.VerticalOffset + num) : Math.Max(0.0, scrollViewer.VerticalOffset - num));
			if (num2 != scrollViewer.VerticalOffset)
			{
				scrollViewer.ScrollToVerticalOffset(num2);
				e.Handled = true;
			}
		}
	}

	public void SetItemsSourceData<TSource, TId>(IEnumerable<TSource> itemsArray, Func<TSource, string> captionSelector, Func<TSource, TId> idSelector, Func<TSource, TId> parentIdSelector) where TId : IEquatable<TId>
	{
		List<CommonTreeViewItemModel> list = new List<CommonTreeViewItemModel>();
		foreach (TSource item in itemsArray.Where((TSource a) => object.Equals(default(TId), parentIdSelector(a))))
		{
			CommonTreeViewItemModel commonTreeViewItemModel = new CommonTreeViewItemModel();
			commonTreeViewItemModel.Caption = captionSelector(item).ToString();
			commonTreeViewItemModel.Id = idSelector(item);
			commonTreeViewItemModel.Tag = item;
			commonTreeViewItemModel.TagType = item.GetType();
			list.Add(commonTreeViewItemModel);
			RecursiveAddChildren(commonTreeViewItemModel, itemsArray, captionSelector, idSelector, parentIdSelector);
		}
		innerTree.ItemsSource = list;
	}

	private CommonTreeViewItemModel RecursiveAddChildren<TSource, TId>(CommonTreeViewItemModel parent, IEnumerable<TSource> itemsArray, Func<TSource, string> captionSelector, Func<TSource, TId> idSelector, Func<TSource, TId> parentIdSelector)
	{
		foreach (TSource item in itemsArray.Where((TSource a) => parent.Id.Equals(parentIdSelector(a))))
		{
			CommonTreeViewItemModel commonTreeViewItemModel = new CommonTreeViewItemModel();
			commonTreeViewItemModel.Caption = captionSelector(item);
			commonTreeViewItemModel.Id = idSelector(item);
			commonTreeViewItemModel.Tag = item;
			commonTreeViewItemModel.TagType = item.GetType();
			commonTreeViewItemModel.Parent = parent;
			parent.Children.Add(commonTreeViewItemModel);
			RecursiveAddChildren(commonTreeViewItemModel, itemsArray, captionSelector, idSelector, parentIdSelector);
		}
		return parent;
	}
}
