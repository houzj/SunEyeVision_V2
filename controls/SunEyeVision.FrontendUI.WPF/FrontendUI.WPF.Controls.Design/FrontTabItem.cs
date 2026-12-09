using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml;
using SunEyeVision.FrontendUI.WPF.Helper;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;
using ICSharpCode.WpfDesign.Designer.PropertyGrid;
using ICSharpCode.WpfDesign.Designer.Xaml;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.WPF.Controls.Design;

[TemplatePart(Name = "PART_Close", Type = typeof(Button))]
[TemplatePart(Name = "Content", Type = typeof(ContentPresenter))]
public class FrontTabItem : TabItem, INotifyPropertyChanged
{
	private Button _closeButton;

	private ContentPresenter _content;

	public static readonly DependencyProperty SelectCommandProperty;

	private DesignItem _designItem;

	public static readonly DependencyProperty HighLightProperty;

	public static readonly DependencyProperty DepthProperty;

	public static readonly DependencyProperty ClosAbleProperty;

	public ICommand SelectCommand
	{
		get
		{
			return (ICommand)GetValue(SelectCommandProperty);
		}
		set
		{
			SetValue(SelectCommandProperty, value);
		}
	}

	public DesignItem DesignItem => _designItem;

	public bool HighLight
	{
		get
		{
			return (bool)GetValue(HighLightProperty);
		}
		set
		{
			SetValue(HighLightProperty, value);
		}
	}

	public int Depth
	{
		get
		{
			return (int)GetValue(DepthProperty);
		}
		set
		{
			SetValue(DepthProperty, value);
		}
	}

	public object Text => (DataContext == null) ? Header : ((SubWindow)DataContext).Text;

	private FrontTabItem[] Parents
	{
		get
		{
			List<FrontTabItem> list = new List<FrontTabItem>();
			for (FrontTabItem parentItem = GetParentItem(); parentItem != null; parentItem = parentItem.GetParentItem())
			{
				list.Add(parentItem);
			}
			return list.OrderBy((FrontTabItem p) => p.Depth).ToArray();
		}
	}

	public DesignSurface DesignSurface
	{
		get
		{
			object content = Content;
			return (DesignSurface)((content is DesignSurface) ? content : null);
		}
	}

	public bool ClosAble
	{
		get
		{
			return (bool)GetValue(ClosAbleProperty);
		}
		set
		{
			SetValue(ClosAbleProperty, value);
		}
	}

	public FrontTabControl TabControl => FrontendWindowInstanceHelper.GetFrontendWindow()?.GetTabControl();

	public event PropertyChangedEventHandler PropertyChanged;

	public event CancelEventHandler Closing;

	public event EventHandler Closed;

	public FrontTabItem()
	{
		SelectCommand = new DelegateCommand(Select);
	}

	static FrontTabItem()
	{
		SelectCommandProperty = DependencyProperty.Register("SelectCommand", typeof(ICommand), typeof(FrontTabItem), new PropertyMetadata((object)null));
		HighLightProperty = DependencyProperty.Register("HighLight", typeof(bool), typeof(FrontTabItem), new PropertyMetadata(false));
		DepthProperty = DependencyProperty.Register("Depth", typeof(int), typeof(FrontTabItem), new PropertyMetadata(0));
		ClosAbleProperty = DependencyProperty.Register("ClosAble", typeof(bool), typeof(FrontTabItem), new PropertyMetadata(false));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FrontTabItem), new FrameworkPropertyMetadata(typeof(FrontTabItem)));
		FrameworkElement.DataContextProperty.OverrideMetadata(typeof(FrontTabItem), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits, OnDataContextChanged));
	}

	private void Select()
	{
		if (!IsSelected)
		{
			IsSelected = true;
		}
	}

	public void Save(bool savechild = false)
	{
		DesignItem designItem = DesignItem;
		if (designItem == null)
		{
			return;
		}
		if (savechild)
		{
			FrontTabItem[] children = GetChildren();
			FrontTabItem[] array = children;
			foreach (FrontTabItem frontTabItem in array)
			{
				frontTabItem.Save(savechild: true);
			}
		}
		DesignItemProperty property = designItem.Properties.GetProperty("Document");
		string text = DesignSurface.SaveDesignerToXamlCode().String2Base64();
		((SubWindow)DataContext).Document = text;
		property.SetValue((object)text);
	}

	private void SubWindowValueChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName != "Text"))
		{
			GenerateToolTip();
		}
	}

	public static void OnDataContextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (!(d is FrontTabItem frontTabItem))
		{
			return;
		}
		SubWindow subWindow = e.NewValue as SubWindow;
		if (e.OldValue is SubWindow subWindow2)
		{
			subWindow2.PropertyChanged -= frontTabItem.SubWindowValueChanged;
		}
		frontTabItem._designItem = null;
		if (subWindow == null || subWindow.XamlObject == null)
		{
			return;
		}
		XamlDocument ownerDocument = subWindow.XamlObject.OwnerDocument;
		if (ownerDocument != null)
		{
			object service = ownerDocument.ServiceProvider.GetService(typeof(IComponentService));
			IComponentService val = (IComponentService)((service is IComponentService) ? service : null);
			if (val != null)
			{
				frontTabItem._designItem = val.GetDesignItem((object)subWindow);
			}
			int num = 0;
			FrontTabItem frontTabItem2 = frontTabItem;
			while (frontTabItem2 != null && frontTabItem2.GetParentItem() != null)
			{
				frontTabItem2 = frontTabItem2.GetParentItem();
				num++;
			}
			int depth = (frontTabItem.Depth = num);
			subWindow.Depth = depth;
			subWindow.PropertyChanged += frontTabItem.SubWindowValueChanged;
		}
	}

	private void OnComponentsDeleting(object sender, DesignSurface.ComponentsDeletingArgs e)
	{
		DesignSurface val = (DesignSurface)((sender is DesignSurface) ? sender : null);
		if (val == null)
		{
			return;
		}
		if (e.Direct && e.Items.Any((DesignItem p) => p.ComponentType == typeof(SubWindow)) && SevMessageBox.Show("Lang_Notice", "Lang_FrontendDeleteSubWindow", MessageButtons.YesOrNo, MessageIcons.Question, isTranslate: true) != DialogResult.Yes)
		{
			((CancelEventArgs)(object)e).Cancel = true;
			return;
		}
		foreach (DesignItem item in e.Items)
		{
			if (item != null)
			{
				FrontendWindowInstanceHelper.GetFrontendWindow().GetTabControl()?.Remove(item.Component, e.Direct);
			}
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_closeButton = Template.FindName("PART_Close", this) as Button;
		_content = Template.FindName("Content", this) as ContentPresenter;
		if (_closeButton != null)
		{
			_closeButton.Click += CloseButton_Click;
		}
		if (DataContext != null)
		{
			if (DesignSurface != null)
			{
				DesignSurface.DesignerLoaded += DesignerLoaded;
				DesignSurface.DesignerUnLoading += DesignerUnLoaded;
				FillData();
				DesignSurface.AddService(typeof(PropertyGridView), (object)FrontendWindowInstanceHelper.GetFrontendWindow().GetPropertyGrid());
				DesignSurface.ComponentsDeleting += OnComponentsDeleting;
			}
			GenerateToolTip();
		}
	}

	public FrontTabItem[] GetChildren()
	{
		if (DesignItem == null)
		{
			return new FrontTabItem[0];
		}
		ItemCollection itemCollection = FrontendWindowInstanceHelper.GetFrontendWindow()?.GetTabControl().Items;
		if (itemCollection == null)
		{
			return new FrontTabItem[0];
		}
		return (from tab in itemCollection.OfType<FrontTabItem>()
			where tab.DesignSurface != null
			where tab.GetParentItem() == this
			select tab).ToArray();
	}

	public FrontTabItem GetParentItem()
	{
		if (DesignItem == null)
		{
			return null;
		}
		ItemCollection itemCollection = FrontendWindowInstanceHelper.GetFrontendWindow()?.GetTabControl().Items;
		return (itemCollection == null) ? null : itemCollection.OfType<FrontTabItem>()?.Where((FrontTabItem tab) => tab.DesignSurface != null).FirstOrDefault((FrontTabItem tab) => tab.DesignSurface.DesignContext == DesignItem.Context);
	}

	public void GenerateToolTip()
	{
		if (_content != null)
		{
			IEnumerable<string> source = Parents.Select((FrontTabItem p) => p.Header.ToString());
			string text = source.Aggregate(string.Empty, (string current, string item) => current + $"{item}\\");
			text += ((DataContext == null) ? Header : Text);
			_content.ToolTip = text;
			Tag = text;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("Text"));
			}
		}
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		RemoveSelf();
	}

	protected virtual void OnClosing(CancelEventArgs e)
	{
		if (Closing != null)
		{
			Closing(this, e);
		}
		if (e.Cancel)
		{
			return;
		}
		DesignItem designItem = DesignItem;
		if (designItem != null)
		{
			FrontTabItem[] children = GetChildren();
			foreach (FrontTabItem frontTabItem in children)
			{
				frontTabItem.RemoveSelf();
			}
			Save();
		}
		OnClose(new EventArgs());
	}

	private void DesignerLoaded(object sender, EventArgs e)
	{
		DesignSurface val = (DesignSurface)((sender is DesignSurface) ? sender : null);
		if (val != null)
		{
			ToolBox toolBox = FrontendWindowInstanceHelper.GetFrontendWindow()?.GeToolBox();
			if (toolBox != null && val.DesignContext != null)
			{
				toolBox.InitToolBox(val.DesignContext.Services.Tool);
			}
		}
	}

	public void FillData()
	{
		if (DataContext is SubWindow subWindow)
		{
			byte[] array = (string.IsNullOrEmpty(subWindow.Document) ? DocumentManager.Instance().DefaultSubBuffer : subWindow.Document.Base64ToBytesUTF8());
			if (array != null)
			{
				InitSurface(array);
			}
		}
	}

	public void InitSurface(byte[] buffer)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		if (buffer == null)
		{
			return;
		}
		XamlLoadSettings val = new XamlLoadSettings();
		val.DesignerAssemblies.Add(GetType().Assembly);
		using (MemoryStream input = new MemoryStream(buffer))
		{
			using XmlReader xmlReader = XmlReader.Create(input);
			DesignSurface.LoadDesigner(xmlReader, val);
		}
		if (DesignSurface.GetErrorsMessage(true).Count > 0)
		{
			FillData();
		}
		else if (FrontendWindowInstanceHelper.GetFrontendWindow() != null)
		{
			FrontendWindowInstanceHelper.GetFrontendWindow().GetPropertyGrid().SelectedItems = ((DesignSurface.DesignContext.Services.Selection.SelectionCount != 1) ? null : new List<DesignItem> { DesignSurface.DesignContext.Services.Selection.PrimarySelection });
		}
	}

	private void DesignerUnLoaded(object sender, EventArgs e)
	{
		DesignSurface val = (DesignSurface)((sender is DesignSurface) ? sender : null);
		if (val != null)
		{
			ToolBox toolBox = FrontendWindowInstanceHelper.GetFrontendWindow()?.GeToolBox();
			if (toolBox != null && val.DesignContext != null)
			{
				toolBox.RemoveToolService(val.DesignContext.Services.Tool);
			}
		}
	}

	internal void RemoveSelf(bool direct = false)
	{
		if (!direct)
		{
			OnClosing(new CancelEventArgs(cancel: false));
		}
		else
		{
			OnClose(new EventArgs());
		}
	}

	protected virtual void OnClose(EventArgs e)
	{
		DesignItem designItem = DesignItem;
		if (designItem != null)
		{
			FrontTabItem[] children = GetChildren();
			foreach (FrontTabItem frontTabItem in children)
			{
				frontTabItem.RemoveSelf(direct: true);
			}
		}
		if (_closeButton != null)
		{
			_closeButton.Click -= CloseButton_Click;
		}
		_designItem = null;
		DesignSurface designSurface = DesignSurface;
		(FrontendWindowInstanceHelper.GetFrontendWindow()?.GeToolBox())?.RemoveToolService(DesignSurface.DesignContext.Services.Tool);
		if (designSurface != null)
		{
			DesignSurface.DesignerLoaded -= DesignerLoaded;
			DesignSurface.DesignerUnLoading -= DesignerUnLoaded;
			DesignSurface.ComponentsDeleting -= OnComponentsDeleting;
			designSurface.UnloadDesigner();
		}
		Content = null;
		GetParentObject<FrontTabControl>(this)?.Items.Remove(this);
		if (Closing != null)
		{
			Delegate[] invocationList = Closing.GetInvocationList();
			foreach (Delegate obj in invocationList)
			{
				Closing -= (CancelEventHandler)obj;
			}
			Closing = null;
		}
		if (Closed != null)
		{
			Closed(this, e);
			if (Closed != null)
			{
				Delegate[] invocationList2 = Closed.GetInvocationList();
				foreach (Delegate obj2 in invocationList2)
				{
					Closed -= (EventHandler)obj2;
				}
			}
			Closed = null;
		}
		BindingOperations.ClearBinding(this, HeaderedContentControl.HeaderProperty);
		DataContext = null;
	}

	public T GetParentObject<T>(DependencyObject obj) where T : FrameworkElement
	{
		DependencyObject parent = VisualTreeHelper.GetParent(obj);
		while (parent != null)
		{
			if (!(parent is T result))
			{
				parent = VisualTreeHelper.GetParent(parent);
				continue;
			}
			return result;
		}
		return null;
	}
}
