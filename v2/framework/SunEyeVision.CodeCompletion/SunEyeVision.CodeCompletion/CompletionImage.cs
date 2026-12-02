using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ICSharpCode.NRefactory.TypeSystem;
using ICSharpCode.NRefactory.TypeSystem.Implementation;

namespace SunEyeVision.CodeCompletion;

/// <summary>
/// Provides icons for code-completion.
/// </summary>
public class CompletionImage
{
	private static readonly BitmapImage namespaceImage = LoadBitmap("NameSpace");

	private static readonly CompletionImage imageClass = new CompletionImage("Class", showStaticOverlay: false);

	private static readonly CompletionImage imageStruct = new CompletionImage("Struct", showStaticOverlay: false);

	private static readonly CompletionImage imageInterface = new CompletionImage("Interface", showStaticOverlay: false);

	private static readonly CompletionImage imageDelegate = new CompletionImage("Delegate", showStaticOverlay: false);

	private static readonly CompletionImage imageEnum = new CompletionImage("Enum", showStaticOverlay: false);

	private static readonly CompletionImage imageStaticClass = new CompletionImage("StaticClass", showStaticOverlay: false);

	private static readonly CompletionImage imageField = new CompletionImage("Field", showStaticOverlay: true);

	private static readonly CompletionImage imageFieldReadOnly = new CompletionImage("FieldReadOnly", showStaticOverlay: true);

	private static readonly CompletionImage imageLiteral = new CompletionImage("Literal", showStaticOverlay: false);

	private static readonly CompletionImage imageEnumValue = new CompletionImage("EnumValue", showStaticOverlay: false);

	private static readonly CompletionImage imageMethod = new CompletionImage("Method", showStaticOverlay: true);

	private static readonly CompletionImage imageConstructor = new CompletionImage("Constructor", showStaticOverlay: true);

	private static readonly CompletionImage imageVirtualMethod = new CompletionImage("VirtualMethod", showStaticOverlay: true);

	private static readonly CompletionImage imageOperator = new CompletionImage("Operator", showStaticOverlay: false);

	private static readonly CompletionImage imageExtensionMethod = new CompletionImage("ExtensionMethod", showStaticOverlay: true);

	private static readonly CompletionImage imagePInvokeMethod = new CompletionImage("PInvokeMethod", showStaticOverlay: true);

	private static readonly CompletionImage imageProperty = new CompletionImage("Property", showStaticOverlay: true);

	private static readonly CompletionImage imageIndexer = new CompletionImage("Indexer", showStaticOverlay: true);

	private static readonly CompletionImage imageEvent = new CompletionImage("Event", showStaticOverlay: true);

	private static readonly BitmapImage overlayStatic = LoadBitmap("OverlayStatic");

	private const int AccessibilityOverlaysLength = 5;

	private static readonly BitmapImage[] accessibilityOverlays = new BitmapImage[5]
	{
		null,
		LoadBitmap("OverlayPrivate"),
		LoadBitmap("OverlayProtected"),
		LoadBitmap("OverlayInternal"),
		LoadBitmap("OverlayProtectedInternal")
	};

	private readonly string imageName;

	private readonly bool showStaticOverlay;

	private ImageSource[] images = new ImageSource[10];

	/// <summary>
	/// Gets the image for namespaces.
	/// </summary>
	public static ImageSource NamespaceImage => namespaceImage;

	/// <summary>Gets the image used for non-static classes.</summary>
	public static CompletionImage Class => imageClass;

	/// <summary>Gets the image used for structs.</summary>
	public static CompletionImage Struct => imageStruct;

	/// <summary>Gets the image used for interfaces.</summary>
	public static CompletionImage Interface => imageInterface;

	/// <summary>Gets the image used for delegates.</summary>
	public static CompletionImage Delegate => imageDelegate;

	/// <summary>Gets the image used for enums.</summary>
	public static CompletionImage Enum => imageEnum;

	/// <summary>Gets the image used for modules/static classes.</summary>
	public static CompletionImage StaticClass => imageStaticClass;

	/// <summary>Gets the image used for non-static classes.</summary>
	public static CompletionImage Field => imageField;

	/// <summary>Gets the image used for structs.</summary>
	public static CompletionImage ReadOnlyField => imageFieldReadOnly;

	/// <summary>Gets the image used for constants.</summary>
	public static CompletionImage Literal => imageLiteral;

	/// <summary>Gets the image used for enum values.</summary>
	public static CompletionImage EnumValue => imageEnumValue;

	/// <summary>Gets the image used for methods.</summary>
	public static CompletionImage Method => imageMethod;

	/// <summary>Gets the image used for constructos.</summary>
	public static CompletionImage Constructor => imageConstructor;

	/// <summary>Gets the image used for virtual methods.</summary>
	public static CompletionImage VirtualMethod => imageVirtualMethod;

	/// <summary>Gets the image used for operators.</summary>
	public static CompletionImage Operator => imageOperator;

	/// <summary>Gets the image used for extension methods.</summary>
	public static CompletionImage ExtensionMethod => imageExtensionMethod;

	/// <summary>Gets the image used for P/Invoke methods.</summary>
	public static CompletionImage PInvokeMethod => imagePInvokeMethod;

	/// <summary>Gets the image used for properties.</summary>
	public static CompletionImage Property => imageProperty;

	/// <summary>Gets the image used for indexers.</summary>
	public static CompletionImage Indexer => imageIndexer;

	/// <summary>Gets the image used for events.</summary>
	public static CompletionImage Event => imageEvent;

	/// <summary>
	/// Gets the overlay image for the static modifier.
	/// </summary>
	public ImageSource StaticOverlay => overlayStatic;

	/// <summary>
	/// Gets the image without any overlays.
	/// </summary>
	public ImageSource BaseImage
	{
		get
		{
			ImageSource imageSource = images[0];
			if (imageSource == null)
			{
				imageSource = LoadBitmap(imageName);
				Thread.MemoryBarrier();
				images[0] = imageSource;
			}
			return imageSource;
		}
	}

	private static BitmapImage LoadBitmap(string name)
	{
		BitmapImage bitmapImage = new BitmapImage(new Uri("pack://application:,,,/SunEyeVision.CodeCompletion;component/Images/" + name + ".png"));
		bitmapImage.Freeze();
		return bitmapImage;
	}

	/// <summary>
	/// Gets the CompletionImage instance for the specified entity.
	/// Returns null when no image is available for the entity type.
	/// </summary>
	public static CompletionImage GetCompletionImage(IEntity entity)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected I4, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		SymbolKind symbolKind = ((ISymbol)entity).SymbolKind;
		switch ((int)symbolKind - 1)
		{
		case 0:
			return GetCompletionImageForType(((IType)(ITypeDefinition)entity).Kind, entity.IsStatic);
		case 1:
		{
			IField val2 = (IField)entity;
			if (((IVariable)val2).IsConst)
			{
				if (((IEntity)val2).DeclaringTypeDefinition != null && (int)((IType)((IEntity)val2).DeclaringTypeDefinition).Kind == 5)
				{
					return imageEnumValue;
				}
				return imageLiteral;
			}
			return val2.IsReadOnly ? imageFieldReadOnly : imageField;
		}
		case 5:
		{
			IMethod val = (IMethod)entity;
			if (val.IsExtensionMethod)
			{
				return imageExtensionMethod;
			}
			if (((IEntity)val).IsStatic && ((IEntity)val).Attributes.Any((IAttribute a) => ((INamedElement)a.AttributeType).Name == "DllImportAttribute"))
			{
				return imagePInvokeMethod;
			}
			return ((IMember)val).IsOverridable ? imageVirtualMethod : imageMethod;
		}
		case 2:
			return imageProperty;
		case 3:
			return imageIndexer;
		case 4:
			return imageEvent;
		case 6:
		case 8:
			return imageOperator;
		case 7:
			return imageConstructor;
		default:
			return null;
		}
	}

	/// <summary>
	/// Gets the CompletionImage instance for the specified entity.
	/// Returns null when no image is available for the entity type.
	/// </summary>
	public static CompletionImage GetCompletionImage(IUnresolvedEntity entity)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected I4, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		SymbolKind symbolKind = entity.SymbolKind;
		switch ((int)symbolKind - 1)
		{
		case 0:
			return GetCompletionImageForType(((IUnresolvedTypeDefinition)entity).Kind, entity.IsStatic);
		case 1:
		{
			IUnresolvedField val3 = (IUnresolvedField)entity;
			if (val3.IsConst)
			{
				if (((IUnresolvedEntity)val3).DeclaringTypeDefinition != null && (int)((IUnresolvedEntity)val3).DeclaringTypeDefinition.Kind == 5)
				{
					return imageEnumValue;
				}
				return imageLiteral;
			}
			return val3.IsReadOnly ? imageFieldReadOnly : imageField;
		}
		case 5:
		{
			IUnresolvedMethod val = (IUnresolvedMethod)entity;
			DefaultUnresolvedMethod val2 = (DefaultUnresolvedMethod)(object)((val is DefaultUnresolvedMethod) ? val : null);
			if (val2 != null && val2.IsExtensionMethod)
			{
				return imageExtensionMethod;
			}
			return ((IUnresolvedMember)val).IsOverridable ? imageVirtualMethod : imageMethod;
		}
		case 2:
			return imageProperty;
		case 3:
			return imageIndexer;
		case 4:
			return imageEvent;
		case 6:
		case 8:
			return imageOperator;
		case 7:
			return imageConstructor;
		default:
			return null;
		}
	}

	private static CompletionImage GetCompletionImageForType(TypeKind typeKind, bool isStatic)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		switch ((int)typeKind - 1)
		{
		case 1:
			return imageInterface;
		case 2:
		case 6:
			return imageStruct;
		case 3:
			return imageDelegate;
		case 4:
			return imageEnum;
		case 0:
			return isStatic ? imageStaticClass : imageClass;
		case 5:
			return imageStaticClass;
		default:
			return null;
		}
	}

	/// <summary>
	/// Gets the image for the specified entity.
	/// Returns null when no image is available for the entity type.
	/// </summary>
	public static ImageSource GetImage(IEntity entity)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return GetCompletionImage(entity)?.GetImage(((IHasAccessibility)entity).Accessibility, entity.IsStatic);
	}

	/// <summary>
	/// Gets the image for the specified entity.
	/// Returns null when no image is available for the entity type.
	/// </summary>
	public static ImageSource GetImage(IUnresolvedEntity entity)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return GetCompletionImage(entity)?.GetImage(((IHasAccessibility)entity).Accessibility, entity.IsStatic);
	}

	/// <summary>
	/// Gets an overlay image for the specified accessibility.
	/// Returns null if no overlay exists (for example, public members don't use overlays).
	/// </summary>
	public static ImageSource GetAccessibilityOverlay(ICSharpCode.NRefactory.TypeSystem.Accessibility accessibility)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return accessibilityOverlays[GetAccessibilityOverlayIndex(accessibility)];
	}

	private static int GetAccessibilityOverlayIndex(ICSharpCode.NRefactory.TypeSystem.Accessibility accessibility)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected I4, but got Unknown
		switch ((int)accessibility - 1)
		{
		case 0:
			return 1;
		case 2:
			return 2;
		case 3:
			return 3;
		case 4:
		case 5:
			return 4;
		default:
			return 0;
		}
	}

	private CompletionImage(string imageName, bool showStaticOverlay)
	{
		this.imageName = imageName;
		this.showStaticOverlay = showStaticOverlay;
	}

	/// <summary>
	/// Gets this image combined with the specified accessibility overlay.
	/// </summary>
	public ImageSource GetImage(ICSharpCode.NRefactory.TypeSystem.Accessibility accessibility, bool isStatic = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int accessibilityOverlayIndex = GetAccessibilityOverlayIndex(accessibility);
		int num = ((!isStatic || !showStaticOverlay) ? accessibilityOverlayIndex : (accessibilityOverlays.Length + accessibilityOverlayIndex));
		if (num == 0)
		{
			return BaseImage;
		}
		ImageSource imageSource = images[num];
		if (imageSource == null)
		{
			DrawingGroup drawingGroup = new DrawingGroup();
			Rect rect = new Rect(0.0, 0.0, 16.0, 16.0);
			drawingGroup.Children.Add(new ImageDrawing(BaseImage, rect));
			if (accessibilityOverlays[accessibilityOverlayIndex] != null)
			{
				drawingGroup.Children.Add(new ImageDrawing(accessibilityOverlays[accessibilityOverlayIndex], rect));
			}
			imageSource = new DrawingImage(drawingGroup);
			imageSource.Freeze();
			Thread.MemoryBarrier();
			images[num] = imageSource;
		}
		return imageSource;
	}

	/// <summary>
	/// 根据图像名称和访问级别获取图像
	/// </summary>
	/// <param name="imgName">图像名称</param>
	/// <param name="accessibility">访问级别</param>
	/// <param name="isStatic">是否静态成员或类型</param>
	/// <param name="showStaticOverlay">是否显示静态覆盖图标</param>
	/// <returns></returns>
	public static ImageSource GetImage(string imgName, ICSharpCode.NRefactory.TypeSystem.Accessibility accessibility, bool isStatic = false, bool showStaticOverlay = false)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		CompletionImage completionImage = new CompletionImage(imgName, showStaticOverlay);
		return completionImage.GetImage(accessibility, isStatic);
	}

	/// <inheritdoc />
	public override string ToString()
	{
		return "[CompletionImage " + imageName + "]";
	}
}
