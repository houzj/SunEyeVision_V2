using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interactivity;
using System.Windows.Media;
using System.Windows.Shapes;
using Apps.ErrorCode;
using Apps.Interface;
using Apps.Localization;
using Apps.Log;
using Apps.UIHelper.Extern;
using Microsoft.Win32;
using VM.Controls;
using VMControls.BaseInterface;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints | DebuggableAttribute.DebuggingModes.EnableEditAndContinue)]
[assembly: AssemblyTitle("Apps.UIHelper")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("Apps.UIHelper")]
[assembly: AssemblyCopyright("Copyright ©  2020")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
[assembly: AssemblyFileVersion("4.4.2.1516486(2025/06/03 11:56:08)")]
[assembly: TargetFramework(".NETFramework,Version=v4.5", FrameworkDisplayName = ".NET Framework 4.5")]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
[assembly: AssemblyVersion("1.0.0.0")]
[module: UnverifiableCode]
namespace Apps.UIHelper.Service
{
	public class AdornerLayer : Panel
	{
		public sealed class AdornerPanelCollection : ICollection<AdornerPanel>, IEnumerable<AdornerPanel>, IEnumerable, IReadOnlyCollection<AdornerPanel>
		{
			private readonly AdornerLayer _layer;

			public int Count => _layer.Children.Count;

			public bool IsReadOnly => false;

			public AdornerPanelCollection(AdornerLayer layer)
			{
				_layer = layer;
			}

			public void Add(AdornerPanel item)
			{
				if (item == null)
				{
					throw new ArgumentNullException("item");
				}
				_layer.AddAdorner(item);
			}

			public void Clear()
			{
				_layer.ClearAdorners();
			}

			public bool Contains(AdornerPanel item)
			{
				if (item == null)
				{
					throw new ArgumentNullException("item");
				}
				return VisualTreeHelper.GetParent(item) == _layer;
			}

			public void CopyTo(AdornerPanel[] array, int arrayIndex)
			{
				using IEnumerator<AdornerPanel> enumerator = GetEnumerator();
				while (enumerator.MoveNext())
				{
					AdornerPanel current = enumerator.Current;
					array[arrayIndex++] = current;
				}
			}

			public bool Remove(AdornerPanel item)
			{
				if (item == null)
				{
					throw new ArgumentNullException("item");
				}
				return _layer.RemoveAdorner(item);
			}

			public IEnumerator<AdornerPanel> GetEnumerator()
			{
				foreach (AdornerPanel child in _layer.Children)
				{
					yield return child;
				}
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return GetEnumerator();
			}
		}

		private sealed class AdornerInfo
		{
			internal readonly List<AdornerPanel> adorners = new List<AdornerPanel>();

			internal bool isVisible;

			internal Rect position;
		}

		private AdornerPanelCollection _adorners;

		private readonly UIElement _designPanel;

		private Dictionary<UIElement, AdornerInfo> _dict = new Dictionary<UIElement, AdornerInfo>();

		public AdornerPanelCollection Adorners => _adorners;

		public AdornerLayer(UIElement designPanel)
		{
			_designPanel = designPanel;
			LayoutUpdated += OnLayoutUpdated;
			_adorners = new AdornerPanelCollection(this);
		}

		private void OnLayoutUpdated(object sender, EventArgs e)
		{
			UpdateAllAdorners(forceInvalidate: false);
		}

		private void UpdateAllAdorners(bool forceInvalidate)
		{
			foreach (KeyValuePair<UIElement, AdornerInfo> item in _dict)
			{
				UpdateAdornersForElement(item.Key, item.Value, forceInvalidate);
			}
		}

		private void UpdateAdornersForElement(UIElement element, AdornerInfo info, bool forceInvalidate)
		{
			if (element.IsDescendantOf(_designPanel))
			{
				if (!info.isVisible)
				{
					info.isVisible = true;
					info.adorners.ForEach(AddAdornerToChildren);
				}
				Rect positionCache = GetPositionCache(element);
				if (!forceInvalidate && info.position.Equals(positionCache))
				{
					return;
				}
				info.position = positionCache;
				foreach (AdornerPanel adorner in info.adorners)
				{
					adorner.InvalidateMeasure();
				}
				InvalidateArrange();
			}
			else if (info.isVisible)
			{
				info.isVisible = false;
				info.adorners.ForEach(Children.Remove);
			}
		}

		private void AddAdornerToChildren(AdornerPanel adornerPanel)
		{
			UIElementCollection children = Children;
			int num = 0;
			for (num = 0; num < children.Count; num++)
			{
				AdornerPanel adornerPanel2 = (AdornerPanel)children[num];
			}
			children.Insert(num, adornerPanel);
		}

		private Rect GetPositionCache(UIElement element)
		{
			GeneralTransform generalTransform = element.TransformToAncestor(_designPanel);
			Point location = generalTransform.Transform(new Point(0.0, 0.0));
			return new Rect(location, element.RenderSize);
		}

		private void AddAdorner(AdornerPanel adornerPanel)
		{
			if (adornerPanel.AdornedElement == null)
			{
				throw new Exception("adornerPanel.AdornedElement must be set");
			}
			AdornerInfo orCreateAdornerInfo = GetOrCreateAdornerInfo(adornerPanel.AdornedElement);
			orCreateAdornerInfo.adorners.Add(adornerPanel);
			if (orCreateAdornerInfo.isVisible)
			{
				AddAdornerToChildren(adornerPanel);
			}
		}

		protected override Size MeasureOverride(Size availableSize)
		{
			Size availableSize2 = new Size(double.PositiveInfinity, double.PositiveInfinity);
			foreach (UIElement child in Children)
			{
				child.Measure(availableSize2);
			}
			return new Size(0.0, 0.0);
		}

		protected override Size ArrangeOverride(Size finalSize)
		{
			foreach (UIElement child in Children)
			{
				if (child is AdornerPanel adornerPanel)
				{
					if (adornerPanel.WorkAreaElement != null)
					{
						if (adornerPanel.AdornedElement.IsDescendantOf(adornerPanel.WorkAreaElement) && adornerPanel.WorkAreaElement.IsDescendantOf(_designPanel))
						{
							GeneralTransform generalTransform = adornerPanel.WorkAreaElement.TransformToAncestor(_designPanel);
							MatrixTransform matrixTransform = generalTransform as MatrixTransform;
							GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
							string[] array = matrixTransform.ToString().Split(',');
							double num = 1.0;
							double num2 = 1.0;
							if (array.Length > 4)
							{
								num = double.Parse(array[0]);
								num2 = double.Parse(array[3]);
							}
							generalTransformGroup.Children.Add(generalTransform);
							generalTransformGroup.Children.Add(new TranslateTransform(adornerPanel.offsetLeft * num, adornerPanel.offsetTop * num2));
							child.RenderTransform = generalTransformGroup.ToTransform();
						}
					}
					else if (adornerPanel.AdornedElement.IsDescendantOf(_designPanel))
					{
						GeneralTransform generalTransform2 = adornerPanel.AdornedElement.TransformToAncestor(_designPanel);
						MatrixTransform matrixTransform2 = generalTransform2 as MatrixTransform;
						GeneralTransformGroup generalTransformGroup2 = new GeneralTransformGroup();
						string[] array2 = matrixTransform2.ToString().Split(',');
						double num3 = 1.0;
						double num4 = 1.0;
						if (array2.Length > 4)
						{
							num3 = double.Parse(array2[0]);
							num4 = double.Parse(array2[3]);
						}
						generalTransformGroup2.Children.Add(generalTransform2);
						generalTransformGroup2.Children.Add(new TranslateTransform(adornerPanel.offsetLeft * num3, adornerPanel.offsetTop * num4));
						child.RenderTransform = generalTransformGroup2.ToTransform();
					}
				}
				child.Arrange(new Rect(new Point(0.0, 0.0), child.DesiredSize));
			}
			return finalSize;
		}

		private bool RemoveAdorner(AdornerPanel adornerPanel)
		{
			if (adornerPanel.AdornedElement == null)
			{
				return false;
			}
			AdornerInfo existingAdornerInfo = GetExistingAdornerInfo(adornerPanel.AdornedElement);
			if (existingAdornerInfo == null)
			{
				return false;
			}
			if (existingAdornerInfo.adorners.Remove(adornerPanel))
			{
				if (existingAdornerInfo.isVisible)
				{
					Children.Remove(adornerPanel);
				}
				if (existingAdornerInfo.adorners.Count == 0)
				{
					_dict.Remove(adornerPanel.AdornedElement);
				}
				return true;
			}
			return false;
		}

		private AdornerInfo GetExistingAdornerInfo(UIElement adornedElement)
		{
			_dict.TryGetValue(adornedElement, out var value);
			return value;
		}

		private void ClearAdorners()
		{
			if (_dict.Count != 0)
			{
				Children.Clear();
				_dict = new Dictionary<UIElement, AdornerInfo>();
			}
		}

		private AdornerInfo GetOrCreateAdornerInfo(UIElement adornedElement)
		{
			if (!_dict.TryGetValue(adornedElement, out var value))
			{
				AdornerInfo adornerInfo = (_dict[adornedElement] = new AdornerInfo());
				value = adornerInfo;
				value.isVisible = adornedElement.IsDescendantOf(_designPanel);
			}
			return value;
		}

		protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
		{
			base.OnRenderSizeChanged(sizeInfo);
			UpdateAllAdorners(forceInvalidate: true);
		}
	}
	public class AdornerPanel : Panel
	{
		public double offsetLeft = 0.0;

		public double offsetTop = 0.0;

		public double left = 0.0;

		public double top = 0.0;

		public GeneralTransform transform = null;

		public static readonly DependencyProperty PlacementProperty = DependencyProperty.RegisterAttached("Placement", typeof(AdornerPlacement), typeof(AdornerPanel), new FrameworkPropertyMetadata(AdornerPlacement.FillContent, FrameworkPropertyMetadataOptions.AffectsParentMeasure));

		private UIElement _adornedElement;

		private IExtensionItem _adornedDesignItem;

		public UIElement WorkAreaElement { get; set; }

		public UIElement AdornedElement => _adornedElement;

		public bool IsAdornedElementTransformToWorkAreaElement { get; set; } = true;

		public double OffsetLeft
		{
			get
			{
				return offsetLeft;
			}
			set
			{
				offsetLeft = value;
				(Parent as UIElement).InvalidateVisual();
			}
		}

		public double OffsetTop
		{
			get
			{
				return offsetTop;
			}
			set
			{
				offsetTop = value;
				(Parent as UIElement).InvalidateVisual();
			}
		}

		public static void SetPlacement(UIElement adorner, AdornerPlacement placement)
		{
			if (adorner == null)
			{
				throw new ArgumentNullException("adorner");
			}
			if (placement == null)
			{
				throw new ArgumentNullException("placement");
			}
			adorner.SetValue(PlacementProperty, placement);
		}

		public void SetAdornedElement(UIElement adornedElement, IExtensionItem adornedDesignItem)
		{
			if (adornedElement == null)
			{
				throw new ArgumentNullException("adornedElement");
			}
			if (_adornedElement != adornedElement || _adornedDesignItem != adornedDesignItem)
			{
				if (_adornedElement != null)
				{
					throw new InvalidOperationException("AdornedElement is already set.");
				}
				_adornedElement = adornedElement;
				_adornedDesignItem = adornedDesignItem;
			}
		}

		protected override Size MeasureOverride(Size availableSize)
		{
			if (AdornedElement != null)
			{
				foreach (DependencyObject internalChild in InternalChildren)
				{
					if (internalChild is UIElement uIElement)
					{
						uIElement.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
					}
				}
				return PlacementOperation.GetRealElementSize(AdornedElement);
			}
			return base.MeasureOverride(availableSize);
		}

		protected override Size ArrangeOverride(Size finalSize)
		{
			foreach (UIElement internalChild in InternalChildren)
			{
				GetPlacement(internalChild).Arrange(this, internalChild, finalSize);
				if (internalChild is AdornerPanel adornerPanel)
				{
					if (WorkAreaElement != null && adornerPanel.IsAdornedElementTransformToWorkAreaElement)
					{
						transform = AdornedElement.TransformToAncestor(WorkAreaElement);
					}
					else if (transform == null)
					{
						transform = new MatrixTransform();
					}
					MatrixTransform matrixTransform = transform as MatrixTransform;
					string text = matrixTransform.ToString();
					GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
					string[] array = matrixTransform.ToString().Split(',');
					double num = 1.0;
					double num2 = 1.0;
					double num3 = 0.0;
					double num4 = 0.0;
					if (array.Length > 4)
					{
						num = double.Parse(array[0]);
						num2 = double.Parse(array[3]);
						num3 = double.Parse(array[4]) * num;
						num4 = double.Parse(array[5]) * num2;
					}
					generalTransformGroup.Children.Add(transform);
					double num5 = (adornerPanel.offsetLeft - left) * num + left;
					double num6 = (adornerPanel.offsetTop - top) * num2 + top;
					generalTransformGroup.Children.Add(new TranslateTransform(num5 - num3, num6 - num4));
					internalChild.RenderTransform = generalTransformGroup.ToTransform();
				}
			}
			return finalSize;
		}

		public void SetOffsets(Point point, bool isInvalidate = true)
		{
			offsetLeft = point.X;
			offsetTop = point.Y;
			if (isInvalidate)
			{
				(Parent as UIElement).InvalidateVisual();
			}
		}

		public void SetOffsets(double left, double top)
		{
			offsetLeft = left;
			offsetTop = top;
			(Parent as UIElement).InvalidateVisual();
		}

		public static AdornerPlacement GetPlacement(UIElement adorner)
		{
			if (adorner == null)
			{
				throw new ArgumentNullException("adorner");
			}
			return (AdornerPlacement)adorner.GetValue(PlacementProperty);
		}
	}
	public class AdornerPanelAttachToWorkArea : AdornerPanel
	{
		public AdornerPanelAttachToWorkArea()
		{
			ClipToBounds = true;
		}

		protected override Size MeasureOverride(Size availableSize)
		{
			if (AdornedElement != null)
			{
				foreach (DependencyObject internalChild in InternalChildren)
				{
					if (internalChild is UIElement uIElement)
					{
						uIElement.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
					}
				}
				FrameworkElement frameworkElement = ((WorkAreaElement == null) ? Parent : WorkAreaElement) as FrameworkElement;
				return new Size(frameworkElement.ActualWidth, frameworkElement.ActualHeight);
			}
			return base.MeasureOverride(availableSize);
		}
	}
	public abstract class AdornerPlacement
	{
		private sealed class FillContentPlacement : AdornerPlacement
		{
			public override void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize)
			{
				adorner.Arrange(new Rect(adornedElementSize));
			}
		}

		public static readonly AdornerPlacement FillContent = new FillContentPlacement();

		public abstract void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize);
	}
	public abstract class AdornerProvider : DefaultExtension
	{
		private readonly Collection<AdornerPanel> _adorners;

		private bool isVisible;

		public Collection<AdornerPanel> Adorners => _adorners;

		protected AdornerProvider()
		{
			_adorners = new Collection<AdornerPanel>();
		}

		protected override void OnInitialized()
		{
			base.OnInitialized();
			isVisible = true;
			foreach (AdornerPanel adorner in _adorners)
			{
				OnAdornerAdd(adorner);
			}
		}

		internal void OnAdornerAdd(AdornerPanel item)
		{
			if (isVisible)
			{
				item.SetAdornedElement(ExtendedItem as UIElement, ExtendedItem);
				Services.GetService<IExtensionProvidePanel>()?.Adorners.Add(item);
			}
		}

		protected override void OnRemove()
		{
			base.OnRemove();
			foreach (AdornerPanel adorner in _adorners)
			{
				OnAdornerRemove(adorner);
			}
			isVisible = false;
		}

		internal void OnAdornerRemove(AdornerPanel item)
		{
			if (isVisible)
			{
				Services.GetService<IExtensionProvidePanel>()?.Adorners.Remove(item);
			}
		}
	}
	public abstract class ChangeGroup : IDisposable
	{
		private string title;

		public string Title
		{
			get
			{
				return title;
			}
			set
			{
				title = value;
			}
		}

		public abstract void Commit();

		public abstract void Abort();

		protected abstract void Dispose();

		void IDisposable.Dispose()
		{
			Dispose();
		}
	}
	public class DefaultExtension : Extension
	{
		private IExtensionItem _extendedItem;

		public IExtensionItem ExtendedItem
		{
			get
			{
				if (_extendedItem == null)
				{
					throw null;
				}
				return _extendedItem;
			}
		}

		public ServiceContainer Services => ExtendedItem.ExtensionDecorator.Services;

		public ExtensionServer Server { get; internal set; }

		protected virtual void OnInitialized()
		{
		}

		internal void InitializeDefaultExtension(IExtensionItem extendedItem)
		{
			_extendedItem = extendedItem;
			OnInitialized();
		}

		protected virtual void OnRemove()
		{
		}

		internal void CallOnRemove()
		{
			OnRemove();
		}
	}
	public abstract class DefaultExtensionServer : ExtensionServer
	{
		public override event EventHandler<ExtensionItemCollectionEventArgs> ShouldApplyExtensionsInvalidated;

		public override Extension CreateExtension(Type extensionType, IExtensionItem extendedItem)
		{
			DefaultExtension defaultExtension = (DefaultExtension)Activator.CreateInstance(extensionType);
			defaultExtension.Server = this;
			defaultExtension.InitializeDefaultExtension(extendedItem);
			return defaultExtension;
		}

		public override void RemoveExtension(Extension extension)
		{
			DefaultExtension defaultExtension = extension as DefaultExtension;
			defaultExtension.CallOnRemove();
		}

		protected void ReapplyExtensions(ICollection<IExtensionItem> items)
		{
			if (ShouldApplyExtensionsInvalidated != null)
			{
				ShouldApplyExtensionsInvalidated(this, new ExtensionItemCollectionEventArgs(items));
			}
		}
	}
	public class ExtensionItemCollectionEventArgs : EventArgs
	{
		private readonly ICollection<IExtensionItem> _items;

		public ICollection<IExtensionItem> Items => _items;

		public ExtensionItemCollectionEventArgs(ICollection<IExtensionItem> items)
		{
			_items = items;
		}
	}
	public abstract class Extension
	{
		public static readonly DependencyProperty DisabledExtensionsProperty = DependencyProperty.RegisterAttached("DisabledExtensions", typeof(string), typeof(Extension), new PropertyMetadata(null));

		public static readonly DependencyProperty DisableMouseOverExtensionsProperty = DependencyProperty.RegisterAttached("DisableMouseOverExtensions", typeof(bool), typeof(Extension), new PropertyMetadata(false));

		public static string GetDisabledExtensions(DependencyObject obj)
		{
			if (obj != null)
			{
				return (string)obj.GetValue(DisabledExtensionsProperty);
			}
			return null;
		}

		public static void SetDisabledExtensions(DependencyObject obj, string value)
		{
			obj.SetValue(DisabledExtensionsProperty, value);
		}

		public static bool GetDisableMouseOverExtensions(DependencyObject obj)
		{
			return (bool)obj.GetValue(DisableMouseOverExtensionsProperty);
		}

		public static void SetDisableMouseOverExtensions(DependencyObject obj, bool value)
		{
			obj.SetValue(DisableMouseOverExtensionsProperty, value);
		}
	}
	public class ExtensionEntry
	{
		internal readonly Type ExtensionType;

		internal readonly ExtensionServer Server;

		internal readonly List<Type> OverriddenExtensionTypes = new List<Type>();

		internal readonly int Order;

		public ExtensionEntry(Type extensionType, ExtensionServer server, Type overriddenExtensionType, int order)
		{
			ExtensionType = extensionType;
			Server = server;
			OverriddenExtensionTypes.Add(overriddenExtensionType);
			Order = order;
		}

		public ExtensionEntry(Type extensionType, ExtensionServer server, List<Type> overriddenExtensionTypes, int order)
		{
			ExtensionType = extensionType;
			Server = server;
			OverriddenExtensionTypes = overriddenExtensionTypes;
			Order = order;
		}
	}
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
	public class ExtensionForAttribute : Attribute
	{
		private Type _designedItemType;

		private List<Type> _overrideExtensions = new List<Type>();

		public Type DesignedItemType => _designedItemType;

		public Type[] OverrideExtensions
		{
			get
			{
				return _overrideExtensions.ToArray();
			}
			set
			{
				_overrideExtensions.AddRange(value);
			}
		}

		public ExtensionForAttribute(Type designedItemType)
		{
			if (designedItemType == null)
			{
				throw new ArgumentNullException("designedItemType");
			}
			if (!designedItemType.IsClass)
			{
				throw new ArgumentException("designedItemType must be a class");
			}
			_designedItemType = designedItemType;
		}
	}
	public class ExtensionItemDecorator
	{
		private struct ExtensionEntry2(Extension extension, ExtensionServer server)
		{
			internal readonly Extension Extension = extension;

			internal readonly ExtensionServer Server = server;
		}

		private FrameworkElement parent;

		private ExtensionServer[] _extensionServers;

		private bool[] _extensionServerIsApplied;

		private List<ExtensionEntry2> _extensions = new List<ExtensionEntry2>();

		private IExtensionItem ExtensionItem => parent as IExtensionItem;

		public ServiceContainer Services => parent.GetParent<IExtensionProvidePanel>()?.Services;

		public ExtensionItemDecorator(FrameworkElement uIElement)
		{
			parent = uIElement;
			parent.Loaded += DiagramItem_Loaded;
		}

		internal void SetExtensionServers(ExtensionManager extensionManager, ExtensionServer[] extensionServers)
		{
			_extensionServers = extensionServers;
			_extensionServerIsApplied = new bool[extensionServers.Length];
			for (int i = 0; i < _extensionServers.Length; i++)
			{
				bool flag = _extensionServers[i].ShouldApplyExtensions(ExtensionItem);
				if (flag != _extensionServerIsApplied[i])
				{
					_extensionServerIsApplied[i] = flag;
					ApplyUnapplyExtensionServer(extensionManager, flag, _extensionServers[i]);
				}
			}
		}

		private void DiagramItem_Loaded(object sender, RoutedEventArgs e)
		{
			if (_extensionServers == null)
			{
				IExtensionProvidePanel extensionProvidePanel = parent.GetParent<IExtensionProvidePanel>();
				if (extensionProvidePanel != null)
				{
					ExtensionManager extensionManager = extensionProvidePanel.Services.ExtensionManager();
					SetExtensionServers(extensionManager, extensionManager.GetExtensionServersForItem(ExtensionItem));
				}
			}
		}

		public void ReapplyExtensionServer(ExtensionServer server)
		{
			ExtensionManager extensionManager = Services.ExtensionManager();
			if (extensionManager == null)
			{
				return;
			}
			if (_extensionServers == null)
			{
				_extensionServers = extensionManager.GetExtensionServersForItem(ExtensionItem);
			}
			for (int i = 0; i < _extensionServers.Length; i++)
			{
				if (_extensionServers[i] == server)
				{
					bool flag = server.ShouldApplyExtensions(ExtensionItem);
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
				foreach (Extension item in extensionManager.CreateExtensions(server, ExtensionItem))
				{
					_extensions.Add(new ExtensionEntry2(item, server));
				}
				return;
			}
			_extensions.RemoveAll((ExtensionEntry2 entry) =>
			{
				if (entry.Server == server)
				{
					server.RemoveExtension(entry.Extension);
					return true;
				}
				return false;
			});
		}
	}
	public class ExtensionManager
	{
		private readonly FrameworkElement _context;

		private HashSet<Assembly> _registeredAssemblies = new HashSet<Assembly>();

		private Dictionary<Type, List<ExtensionEntry>> _extensions = new Dictionary<Type, List<ExtensionEntry>>();

		private Dictionary<Type, ExtensionServer> _extensionServers = new Dictionary<Type, ExtensionServer>();

		private static readonly ExtensionEntry[] emptyExtensionEntryArray = new ExtensionEntry[0];

		public ExtensionManager(FrameworkElement context)
		{
			_context = context;
		}

		private void ReapplyExtensions(IEnumerable<IExtensionItem> items, ExtensionServer server)
		{
			foreach (IExtensionItem item in items)
			{
				item?.ExtensionDecorator.ReapplyExtensionServer(server);
			}
		}

		public void RegisterAssembly(Assembly assembly)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			if (!_registeredAssemblies.Add(assembly))
			{
				return;
			}
			Type[] types = assembly.GetTypes();
			foreach (Type type in types)
			{
				object[] customAttributes = type.GetCustomAttributes(typeof(ExtensionForAttribute), inherit: false);
				if (customAttributes.Length != 0)
				{
					object[] array = customAttributes;
					for (int j = 0; j < array.Length; j++)
					{
						ExtensionForAttribute extensionForAttribute = (ExtensionForAttribute)array[j];
						ExtensionServer serverForExtension = GetServerForExtension(type);
						ExtensionAttribute extensionAttribute = type.GetCustomAttributes(typeof(ExtensionAttribute), inherit: false).FirstOrDefault() as ExtensionAttribute;
						AddExtensionEntry(extensionForAttribute.DesignedItemType, new ExtensionEntry(type, serverForExtension, extensionForAttribute.OverrideExtensions.ToList(), 0));
					}
				}
			}
		}

		private void AddExtensionEntry(Type extendedItemType, ExtensionEntry entry)
		{
			if (!_extensions.TryGetValue(extendedItemType, out var value))
			{
				List<ExtensionEntry> list = (_extensions[extendedItemType] = new List<ExtensionEntry>());
				value = list;
			}
			value.Add(entry);
		}

		private ExtensionServer GetServerForExtension(Type extensionType)
		{
			object[] customAttributes = extensionType.GetCustomAttributes(typeof(ExtensionServerAttribute), inherit: true);
			if (customAttributes.Length != 1)
			{
				throw new Exception("Extension types must have exactly one [ExtensionServer] attribute.");
			}
			return GetExtensionServer((ExtensionServerAttribute)customAttributes[0]);
		}

		public ExtensionServer GetExtensionServer(ExtensionServerAttribute attribute)
		{
			Type extensionServerType = attribute.ExtensionServerType;
			if (_extensionServers.TryGetValue(extensionServerType, out var value))
			{
				return value;
			}
			value = (ExtensionServer)Activator.CreateInstance(extensionServerType);
			value.InitializeExtensionServer(_context);
			_extensionServers[extensionServerType] = value;
			value.ShouldApplyExtensionsInvalidated += (object sender, ExtensionItemCollectionEventArgs e) =>
			{
				ReapplyExtensions(e.Items, (ExtensionServer)sender);
			};
			return value;
		}

		public IEnumerable<Extension> CreateExtensions(ExtensionServer server, IExtensionItem item, Type extensionType = null)
		{
			foreach (ExtensionEntry entry in GetExtensionEntries(item))
			{
				if (entry.Server == server && (extensionType == null || entry.ExtensionType == extensionType))
				{
					string disabledExtensions = Extension.GetDisabledExtensions(item as DependencyObject);
					if (string.IsNullOrEmpty(disabledExtensions) || !disabledExtensions.Split(';').Contains(entry.ExtensionType.Name))
					{
						yield return server.CreateExtension(entry.ExtensionType, item);
					}
				}
			}
		}

		private List<ExtensionEntry> GetExtensionEntries(Type extendedItemType)
		{
			List<ExtensionEntry> list = new List<ExtensionEntry>();
			List<Type> overriddenExtensions = new List<Type>();
			IEnumerable<ExtensionEntry> enumerable = _extensions.Where((KeyValuePair<Type, List<ExtensionEntry>> x) => x.Key.IsAssignableFrom(extendedItemType)).SelectMany((KeyValuePair<Type, List<ExtensionEntry>> x) => x.Value);
			foreach (ExtensionEntry item in enumerable)
			{
				if (!overriddenExtensions.Contains(item.ExtensionType))
				{
					overriddenExtensions.AddRange(item.OverriddenExtensionTypes);
					list.RemoveAll((ExtensionEntry x) => overriddenExtensions.Contains(x.ExtensionType));
					list.Add(item);
				}
			}
			return list.OrderBy((ExtensionEntry x) => x.Order).ToList();
		}

		private IEnumerable<ExtensionEntry> GetExtensionEntries(IExtensionItem extendedItem)
		{
			return GetExtensionEntries(extendedItem.GetType());
		}

		public ExtensionServer[] GetExtensionServersForItem(IExtensionItem item)
		{
			HashSet<ExtensionServer> hashSet = new HashSet<ExtensionServer>();
			foreach (ExtensionEntry extensionEntry in GetExtensionEntries(item))
			{
				hashSet.Add(extensionEntry.Server);
			}
			return hashSet.ToArray();
		}
	}
	public abstract class ExtensionServer
	{
		private FrameworkElement _context;

		public FrameworkElement Context
		{
			get
			{
				if (_context == null)
				{
					throw new InvalidOperationException("Cannot access ExtensionServer.Context: The property is not initialized yet. Please move initialization logic that depends on Context into the OnInitialized method.");
				}
				return _context;
			}
		}

		public abstract event EventHandler<ExtensionItemCollectionEventArgs> ShouldApplyExtensionsInvalidated;

		protected virtual void OnInitialized()
		{
		}

		public virtual bool ShouldBeReApplied()
		{
			return false;
		}

		internal void InitializeExtensionServer(FrameworkElement context)
		{
			_context = context;
			OnInitialized();
		}

		public abstract bool ShouldApplyExtensions(IExtensionItem extendedItem);

		public abstract Extension CreateExtension(Type extensionType, IExtensionItem extendedItem);

		public abstract void RemoveExtension(Extension extension);
	}
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	public class ExtensionServerAttribute : Attribute
	{
		private Type _extensionServerType;

		public Type ExtensionServerType => _extensionServerType;

		public ExtensionServerAttribute(Type extensionServerType)
		{
			if (extensionServerType == null)
			{
				throw new ArgumentNullException("extensionServerType");
			}
			if (!typeof(ExtensionServer).IsAssignableFrom(extensionServerType))
			{
				throw new ArgumentException("extensionServerType must derive from ExtensionServer");
			}
			if (extensionServerType.GetConstructor(new Type[0]) == null)
			{
				throw new ArgumentException("extensionServerType must have a parameter-less constructor");
			}
			_extensionServerType = extensionServerType;
		}
	}
	public interface IExtensionItem
	{
		ExtensionItemDecorator ExtensionDecorator { get; }
	}
	public interface IExtensionProvidePanel
	{
		ICollection<AdornerPanel> Adorners { get; }

		AdornerLayer AdornerLayer { get; }

		ServiceContainer Services { get; }
	}
	public interface IPlacementBehavior
	{
		bool CanPlace(IEnumerable<IExtensionItem> childItems, PlacementType type, PlacementAlignment position);

		void BeginPlacement(PlacementOperation operation);

		void EndPlacement(PlacementOperation operation);

		Rect GetPosition(PlacementOperation operation, IExtensionItem child);

		void BeforeSetPosition(PlacementOperation operation);

		void SetPosition(PlacementInformation info);

		bool CanLeaveContainer(PlacementOperation operation);

		void LeaveContainer(PlacementOperation operation);

		bool CanEnterContainer(PlacementOperation operation, bool shouldAlwaysEnter);

		void EnterContainer(PlacementOperation operation);

		Point PlacePoint(Point point);
	}
	public class MouseOverExtensionServer : DefaultExtensionServer
	{
		private IExtensionItem _lastItem = null;

		protected override void OnInitialized()
		{
			base.OnInitialized();
			if (Context != null)
			{
				Context.PreviewMouseMove += MouseOverExtensionServer_PreviewMouseMove;
				Context.MouseLeave += Context_MouseLeave;
			}
		}

		private void Context_MouseLeave(object sender, MouseEventArgs e)
		{
			if (_lastItem != null)
			{
				IExtensionItem lastItem = _lastItem;
				_lastItem = null;
				ReapplyExtensions(new IExtensionItem[1] { lastItem });
			}
		}

		private void MouseOverExtensionServer_PreviewMouseMove(object sender, MouseEventArgs e)
		{
			IExtensionItem element = null;
			VisualTreeHelper.HitTest(Context, (DependencyObject potentialHitTestTarget) =>
			{
				if (potentialHitTestTarget is AdornerLayer)
				{
					return HitTestFilterBehavior.ContinueSkipSelf;
				}
				if (Extension.GetDisableMouseOverExtensions(potentialHitTestTarget))
				{
					return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
				}
				if (potentialHitTestTarget is IExtensionItem)
				{
					element = potentialHitTestTarget as IExtensionItem;
					return HitTestFilterBehavior.Continue;
				}
				return HitTestFilterBehavior.Continue;
			}, (HitTestResult result) => HitTestResultBehavior.Stop, new PointHitTestParameters(e.GetPosition(Context)));
			IExtensionItem lastItem = _lastItem;
			_lastItem = element;
			if (lastItem != null && lastItem != element)
			{
				ReapplyExtensions(new IExtensionItem[2] { lastItem, element });
			}
			else
			{
				ReapplyExtensions(new IExtensionItem[1] { element });
			}
		}

		public override bool ShouldApplyExtensions(IExtensionItem extendedItem)
		{
			return extendedItem == _lastItem;
		}
	}
	public struct PlacementAlignment : IEquatable<PlacementAlignment>
	{
		private readonly HorizontalAlignment horizontal;

		private readonly VerticalAlignment vertical;

		public static readonly PlacementAlignment TopLeft = new PlacementAlignment(HorizontalAlignment.Left, VerticalAlignment.Top);

		public static readonly PlacementAlignment Top = new PlacementAlignment(HorizontalAlignment.Center, VerticalAlignment.Top);

		public static readonly PlacementAlignment TopRight = new PlacementAlignment(HorizontalAlignment.Right, VerticalAlignment.Top);

		public static readonly PlacementAlignment Left = new PlacementAlignment(HorizontalAlignment.Left, VerticalAlignment.Center);

		public static readonly PlacementAlignment Center = new PlacementAlignment(HorizontalAlignment.Center, VerticalAlignment.Center);

		public static readonly PlacementAlignment Right = new PlacementAlignment(HorizontalAlignment.Right, VerticalAlignment.Center);

		public static readonly PlacementAlignment BottomLeft = new PlacementAlignment(HorizontalAlignment.Left, VerticalAlignment.Bottom);

		public static readonly PlacementAlignment Bottom = new PlacementAlignment(HorizontalAlignment.Center, VerticalAlignment.Bottom);

		public static readonly PlacementAlignment BottomRight = new PlacementAlignment(HorizontalAlignment.Right, VerticalAlignment.Bottom);

		public HorizontalAlignment Horizontal => horizontal;

		public VerticalAlignment Vertical => vertical;

		public PlacementAlignment(HorizontalAlignment horizontal, VerticalAlignment vertical)
		{
			if (horizontal == HorizontalAlignment.Stretch)
			{
				throw new ArgumentException("Strech is not a valid value", "horizontal");
			}
			if (vertical == VerticalAlignment.Stretch)
			{
				throw new ArgumentException("Strech is not a valid value", "vertical");
			}
			this.horizontal = horizontal;
			this.vertical = vertical;
		}

		public override bool Equals(object obj)
		{
			if (obj is PlacementAlignment)
			{
				return Equals((PlacementAlignment)obj);
			}
			return false;
		}

		public bool Equals(PlacementAlignment other)
		{
			return horizontal == other.horizontal && vertical == other.vertical;
		}

		public override int GetHashCode()
		{
			return horizontal.GetHashCode() * 27 + vertical.GetHashCode();
		}

		public static bool operator ==(PlacementAlignment lhs, PlacementAlignment rhs)
		{
			return lhs.Equals(rhs);
		}

		public static bool operator !=(PlacementAlignment lhs, PlacementAlignment rhs)
		{
			return !lhs.Equals(rhs);
		}
	}
	public sealed class PlacementInformation
	{
		public const int BoundsPrecision = 0;

		private Rect originalBounds;

		private Rect bounds;

		private readonly IExtensionItem item;

		private readonly PlacementOperation operation;

		public IExtensionItem Item => item;

		public PlacementOperation Operation => operation;

		public Rect OriginalBounds
		{
			get
			{
				return originalBounds;
			}
			set
			{
				originalBounds = value;
			}
		}

		public Rect Bounds
		{
			get
			{
				return bounds;
			}
			set
			{
				bounds = value;
			}
		}

		public PlacementAlignment? ResizeThumbAlignment { get; set; }

		internal PlacementInformation(IExtensionItem item, PlacementOperation operation)
		{
			this.item = item;
			this.operation = operation;
		}

		public override string ToString()
		{
			return string.Concat("[PlacementInformation OriginalBounds=", originalBounds, " Bounds=", bounds, " Item=", item, "]");
		}
	}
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
	public sealed class PlacementType
	{
		public static readonly PlacementType MovePoint = Register("MovePoint");

		public static readonly PlacementType Resize = Register("Resize");

		public static readonly PlacementType Move = Register("Move");

		public static readonly PlacementType MoveAndIgnoreOtherContainers = Register("MoveAndIgnoreOtherContainers");

		public static readonly PlacementType AddItem = Register("AddItem");

		public static readonly PlacementType Delete = Register("Delete");

		public static readonly PlacementType PasteItem = Register("PasteItem");

		private readonly string name;

		private PlacementType(string name)
		{
			this.name = name;
		}

		public static PlacementType Register(string name)
		{
			return new PlacementType(name);
		}

		public override string ToString()
		{
			return name;
		}
	}
	public static class ServiceExtern
	{
		public static ExtensionManager ExtensionManager(this ServiceContainer serviceContainer)
		{
			return GetRequiredService<ExtensionManager>(serviceContainer);
		}

		public static T GetRequiredService<T>(ServiceContainer serviceContainer) where T : class
		{
			T val = (T)serviceContainer.GetService(typeof(T));
			if (val == null)
			{
				throw new ArgumentNullException(typeof(T).ToString());
			}
			return val;
		}

		public static T GetService<T>(this ServiceContainer serviceContainer) where T : class
		{
			return (T)serviceContainer.GetService(typeof(T));
		}
	}
}
namespace Apps.UIHelper.Service.ExtensionControl
{
	public class ExtensionGrid : Grid, IExtensionItem
	{
		private ExtensionItemDecorator extensionItemHelper;

		public ExtensionItemDecorator ExtensionDecorator => extensionItemHelper;

		public ExtensionGrid()
		{
			extensionItemHelper = new ExtensionItemDecorator(this);
		}
	}
}
namespace Apps.UIHelper.Properties
{
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		private static ResourceManager resourceMan;

		private static CultureInfo resourceCulture;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (resourceMan == null)
				{
					ResourceManager resourceManager = new ResourceManager("Apps.UIHelper.Properties.Resources", typeof(Resources).Assembly);
					resourceMan = resourceManager;
				}
				return resourceMan;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return resourceCulture;
			}
			set
			{
				resourceCulture = value;
			}
		}

		internal Resources()
		{
		}
	}
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "11.0.0.0")]
	internal sealed class Settings : ApplicationSettingsBase
	{
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

		public static Settings Default => defaultInstance;
	}
}
namespace Apps.UIHelper.Extern
{
	public class ObjectCollection : ObservableCollection<object>
	{
		public object Parent { get; set; }

		protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
		{
			base.OnCollectionChanged(e);
			switch (e.Action)
			{
			case NotifyCollectionChangedAction.Add:
			{
				foreach (IObjectCollection item in e.NewItems.OfType<IObjectCollection>())
				{
					item.OnAddCollection(this);
				}
				break;
			}
			case NotifyCollectionChangedAction.Remove:
			{
				foreach (IObjectCollection item2 in e.OldItems.OfType<IObjectCollection>())
				{
					item2.OnRemoveCollection();
				}
				break;
			}
			default:
				throw new Exception("未实现");
			}
		}
	}
	public class DragDropAdorner : Adorner
	{
		private Rectangle child = null;

		private double offsetLeft = 0.0;

		private double offsetTop = 0.0;

		public double OffsetLeft
		{
			get
			{
				return offsetLeft;
			}
			set
			{
				offsetLeft = value;
				UpdateLocation();
			}
		}

		public double OffsetTop
		{
			get
			{
				return offsetTop;
			}
			set
			{
				offsetTop = value;
				UpdateLocation();
			}
		}

		protected override int VisualChildrenCount => 1;

		public DragDropAdorner(UIElement adornedElement, Size size, Brush brush)
			: base(adornedElement)
		{
			child = new Rectangle
			{
				Fill = brush,
				Width = size.Width,
				Height = size.Height,
				IsHitTestVisible = false
			};
		}

		public DragDropAdorner(UIElement adornedElement, FrameworkElement DragObj, Rect region, Brush brush)
			: base(adornedElement)
		{
			child = new Rectangle
			{
				Clip = new RectangleGeometry(new Rect(0.0 - region.X, 0.0 - region.Y, region.Width, region.Height)),
				Margin = new Thickness(region.X, region.Y, 0.0, 0.0),
				Fill = brush,
				Width = region.Width,
				Height = region.Height,
				IsHitTestVisible = false
			};
		}

		public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
		{
			if (transform != null)
			{
				GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
				transform = base.GetDesiredTransform(transform);
				string[] array = transform.ToString().Split(',');
				double num = 1.0;
				double num2 = 1.0;
				if (array.Length > 4)
				{
					num = double.Parse(array[0]);
					num2 = double.Parse(array[3]);
				}
				generalTransformGroup.Children.Add(transform);
				generalTransformGroup.Children.Add(new TranslateTransform(offsetLeft * num, offsetTop * num2));
				return generalTransformGroup;
			}
			return null;
		}

		public void SetOffsets(double left, double top)
		{
			offsetLeft = left;
			offsetTop = top;
			UpdateLocation();
		}

		protected override Size MeasureOverride(Size constraint)
		{
			child.Measure(constraint);
			return child.DesiredSize;
		}

		protected override Size ArrangeOverride(Size finalSize)
		{
			child.Arrange(new Rect(finalSize));
			return finalSize;
		}

		protected override Visual GetVisualChild(int index)
		{
			return child;
		}

		private void UpdateLocation()
		{
			if (Parent is AdornerLayer adornerLayer)
			{
				adornerLayer.Update(AdornedElement);
			}
		}
	}
	public delegate void ObjectEventHandler(object sender, ObjectEventArgs args);
	public delegate void EndEventHandler(object sender, EndEventArgs args);
	public class ObjectEventArgs : EventArgs
	{
		public object Param { get; set; }
	}
	public class DiagramEventArgs : EventArgs
	{
		public object Param { get; set; }

		public Point Point { get; set; }
	}
	public class TextBoxFocusEventArgs : EventArgs
	{
		public string Text { get; set; }

		public bool IsFocus { get; set; }

		public int SelectionStart { get; set; }
	}
	public class EndEventArgs : EventArgs
	{
		public uint ClientType { get; set; }

		public int ErrorCode { get; set; }

		public string BoxTitle { get; set; }
	}
	public class ParamsEventCommand : TriggerAction<DependencyObject>
	{
		public static readonly DependencyProperty CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(ParamsEventCommand), new PropertyMetadata(null));

		public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(ParamsEventCommand), new PropertyMetadata(null));

		private Action<object> action;

		public ICommand Command
		{
			get
			{
				return (ICommand)((DependencyObject)(object)this).GetValue(CommandProperty);
			}
			set
			{
				((DependencyObject)(object)this).SetValue(CommandProperty, (object)value);
			}
		}

		public object CommandParameter
		{
			get
			{
				return ((DependencyObject)(object)this).GetValue(CommandParameterProperty);
			}
			set
			{
				((DependencyObject)(object)this).SetValue(CommandParameterProperty, value);
			}
		}

		public ParamsEventCommand()
		{
		}

		public ParamsEventCommand(Action<object> action)
		{
			this.action = action;
		}

		protected override void Invoke(object parameter)
		{
			if (CommandParameter != null)
			{
				parameter = CommandParameter;
			}
			Command?.Execute(parameter);
		}
	}
	public class ShowMessage
	{
		public static void ShowVmExceptionMessage(IVMException vmException)
		{
			ShowVmExceptionMessage(vmException, 0u);
		}

		public static void ShowVmExceptionMessage(IVMException vmException, uint autoTimes)
		{
			LogHelper.Error("(ShowVmExceptionMessage)" + AppLocalizationService.GetLang("errCode:") + " " + vmException.errorCode.ToString("X"));
			if (vmException.errorCode == 0)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang(vmException.Message), MessageIcons.Error);
			}
			else if (autoTimes != 0)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("errCode:") + " " + vmException.errorCode.ToString("X") + Environment.NewLine + AppLocalizationService.GetLang("errInfo:") + " " + AppLocalizationService.GetLang(ErrorCodeInfo.GetErrorInfo(vmException.errorCode)), MessageIcons.Error, MessageButtons.NoButton, autoTimes);
			}
			else
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("errCode:") + " " + vmException.errorCode.ToString("X") + Environment.NewLine + AppLocalizationService.GetLang("errInfo:") + " " + AppLocalizationService.GetLang(ErrorCodeInfo.GetErrorInfo(vmException.errorCode)), MessageIcons.Error);
			}
		}
	}
	public static class UIExtern
	{
		public static Transform ToTransform(this GeneralTransformGroup generalTransformGroup)
		{
			if (generalTransformGroup.Children == null || generalTransformGroup.Children.Count == 0)
			{
				return null;
			}
			Matrix identity = Matrix.Identity;
			foreach (Transform child in generalTransformGroup.Children)
			{
				identity *= child.Value;
			}
			return new MatrixTransform(identity);
		}

		public static bool IsInDesignMode(this FrameworkElement control)
		{
			return control != null && DesignerProperties.GetIsInDesignMode(control);
		}
	}
	public static class UIHelper
	{
		public const string SiteImagePathFront = "pack://SiteOfOrigin:,,,/";

		public static T GetParent<T>(this DependencyObject source) where T : class
		{
			DependencyObject dependencyObject = VisualTreeHelper.GetParent(source);
			if (dependencyObject == null)
			{
				dependencyObject = (source as FrameworkElement)?.Parent;
			}
			if (dependencyObject == null)
			{
				return null;
			}
			while (dependencyObject != null && !(dependencyObject is T))
			{
				dependencyObject = dependencyObject.GetParent<T>() as DependencyObject;
			}
			return dependencyObject as T;
		}

		public static T GetChild<T>(DependencyObject obj) where T : DependencyObject
		{
			if (obj != null)
			{
				for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
				{
					DependencyObject child = VisualTreeHelper.GetChild(obj, i);
					if (child != null)
					{
						if (child is T result)
						{
							return result;
						}
						T child2 = GetChild<T>(child);
						if (child2 != null)
						{
							return child2;
						}
					}
				}
			}
			return null;
		}

		public static string GenerateUniqueText(int num = 8)
		{
			string text = string.Empty;
			string text2 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
			char[] array = new char[num];
			byte[] array2 = Guid.NewGuid().ToByteArray();
			for (int i = 0; i < num; i++)
			{
				array[i] = text2[(array2[i] + array2[num + i]) % 35];
			}
			char[] array3 = array;
			foreach (char c in array3)
			{
				text += c;
			}
			return text;
		}

		public static bool CheckInitDirectory(FileDialog openfile, string path)
		{
			if (openfile == null)
			{
				return false;
			}
			if (path == null)
			{
				return false;
			}
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(path);
				if (directoryInfo.Exists)
				{
					openfile.InitialDirectory = path;
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		public static bool IsDesignMode()
		{
			bool result = false;
			if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
			{
				result = true;
			}
			else if (Process.GetCurrentProcess().ProcessName == "devenv")
			{
				result = true;
			}
			else if (Process.GetCurrentProcess().ProcessName == "LabVIEW")
			{
				string friendlyName = AppDomain.CurrentDomain.FriendlyName;
				if (friendlyName == "LabVIEW Domain for Edit")
				{
					result = true;
				}
			}
			return result;
		}

		public static T FindFirstChildByInterface<T>(DependencyObject parent) where T : class
		{
			if (parent == null)
			{
				return null;
			}
			int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
			for (int i = 0; i < childrenCount; i++)
			{
				DependencyObject child = VisualTreeHelper.GetChild(parent, i);
				if (child is T result)
				{
					return result;
				}
				T val = FindFirstChildByInterface<T>(child);
				if (val != null)
				{
					return val;
				}
			}
			return null;
		}

		public static T FindAndConvertDataContext<T>(DependencyObject parent) where T : class
		{
			if (parent == null)
			{
				return null;
			}
			int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
			for (int i = 0; i < childrenCount; i++)
			{
				DependencyObject child = VisualTreeHelper.GetChild(parent, i);
				if (child is FrameworkElement { DataContext: T dataContext })
				{
					return dataContext;
				}
				T val = FindAndConvertDataContext<T>(child);
				if (val != null)
				{
					return val;
				}
			}
			return null;
		}
	}
}
namespace Apps.UIHelper.Converter
{
	[ValueConversion(typeof(bool), typeof(bool))]
	public class InverseBooleanConverter : IValueConverter
	{
		private bool Con(object value, Type targetType)
		{
			if (targetType != typeof(bool) && targetType != typeof(bool?))
			{
				throw new InvalidOperationException("The target must be a boolean");
			}
			return !(bool)(value ?? ((object)false));
		}

		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return Con(value, targetType);
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return Con(value, targetType);
		}
	}
}
namespace Apps.UIHelper.Attach
{
	public class AttachedRoutedEvent : AttachedRoutedEventBase
	{
		public static readonly DependencyProperty EventProperty = DependencyProperty.RegisterAttached("Event", typeof(RoutedEvent), typeof(AttachedRoutedEvent), new PropertyMetadata(null, OnEventChanged));

		private static void Control_MouseDoubleClick(object sender, EventArgs e)
		{
			MouseButtonEventArgs e2 = e as MouseButtonEventArgs;
			e2.Handled = true;
			DependencyObject obj = sender as DependencyObject;
			ICommand command = AttachedRoutedEventBase.GetCommand(obj);
			object commandParameter = AttachedRoutedEventBase.GetCommandParameter(obj);
			if (command.CanExecute(null))
			{
				command.Execute(commandParameter);
			}
		}

		public static RoutedEvent GetEvent(DependencyObject obj)
		{
			return (RoutedEvent)obj.GetValue(EventProperty);
		}

		public static void SetEvent(DependencyObject obj, RoutedEvent value)
		{
			obj.SetValue(EventProperty, value);
		}

		private static void OnEventChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			RoutedEvent routedEvent = GetEvent(d);
			if (routedEvent != null)
			{
				(d as UIElement).AddHandler(routedEvent, new RoutedEventHandler(Control_MouseDoubleClick));
			}
		}
	}
	public class AttachedRoutedEventBase : DependencyObject
	{
		public static readonly DependencyProperty CommandProperty = DependencyProperty.RegisterAttached("Command", typeof(ICommand), typeof(AttachedRoutedEventBase), new PropertyMetadata(null));

		public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.RegisterAttached("CommandParameter", typeof(object), typeof(AttachedRoutedEventBase), new PropertyMetadata(null));

		public static ICommand GetCommand(DependencyObject obj)
		{
			return (ICommand)obj.GetValue(CommandProperty);
		}

		public static void SetCommand(DependencyObject obj, ICommand value)
		{
			obj.SetValue(CommandProperty, value);
		}

		public static object GetCommandParameter(DependencyObject obj)
		{
			return obj.GetValue(CommandParameterProperty);
		}

		public static void SetCommandParameter(DependencyObject obj, object value)
		{
			obj.SetValue(CommandParameterProperty, value);
		}
	}
	public class EventOfMouseDownToDoubleClick : AttachedRoutedEventBase
	{
		public static readonly DependencyProperty EventProperty = DependencyProperty.RegisterAttached("Event", typeof(RoutedEvent), typeof(EventOfMouseDownToDoubleClick), new PropertyMetadata(null, OnEventChanged));

		private static void Control_MouseDoubleClick(object sender, EventArgs e)
		{
			MouseButtonEventArgs e2 = e as MouseButtonEventArgs;
			if (e2.ClickCount == 2)
			{
				DependencyObject obj = sender as DependencyObject;
				ICommand command = AttachedRoutedEventBase.GetCommand(obj);
				object commandParameter = AttachedRoutedEventBase.GetCommandParameter(obj);
				if (command.CanExecute(null))
				{
					command.Execute(commandParameter);
				}
			}
		}

		public static RoutedEvent GetEvent(DependencyObject obj)
		{
			return (RoutedEvent)obj.GetValue(EventProperty);
		}

		public static void SetEvent(DependencyObject obj, RoutedEvent value)
		{
			obj.SetValue(EventProperty, value);
		}

		private static void OnEventChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			RoutedEvent routedEvent = GetEvent(d);
			(d as UIElement).AddHandler(routedEvent, new RoutedEventHandler(Control_MouseDoubleClick));
		}
	}
}
