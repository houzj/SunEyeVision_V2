using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.CodeAnalysis;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript.CodeCompletion;

/// <summary>
/// 补全项图标。图片与映射规则取自原件 VM.CodeCompletion.CompletionImage（images/*.png）。
/// 原件按实体类型取底图、再叠加静态/可见性小图标；这里同样合成。
/// </summary>
internal static class CompletionIcons
{
	private const string BaseUri = "pack://application:,,,/SunEyeVision.Plugin.Wpf;component/Controls/Native/Input/GlobalScript/CodeCompletion/Images/";

	private static readonly Dictionary<string, BitmapImage> Cache = new Dictionary<string, BitmapImage>(StringComparer.OrdinalIgnoreCase);

	private static BitmapImage Load(string name)
	{
		if (Cache.TryGetValue(name, out BitmapImage cached))
		{
			return cached;
		}
		var image = new BitmapImage(new Uri(BaseUri + name + ".png", UriKind.Absolute));
		image.Freeze();
		Cache[name] = image;
		return image;
	}

	public static ImageSource For(ISymbol symbol)
	{
		if (symbol == null)
		{
			return null;
		}
		string glyph = GlyphName(symbol);
		if (glyph == null)
		{
			return null;
		}
		string overlay = OverlayName(symbol);
		if (overlay == null)
		{
			return Load(glyph);
		}
		var group = new DrawingGroup();
		group.Children.Add(new ImageDrawing(Load(glyph), new Rect(0, 0, 16, 16)));
		group.Children.Add(new ImageDrawing(Load(overlay), new Rect(0, 0, 16, 16)));
		group.Freeze();
		return new DrawingImage(group);
	}

	private static string GlyphName(ISymbol symbol)
	{
		switch (symbol)
		{
			case INamespaceSymbol _:
				return "namespace";
			case INamedTypeSymbol type:
				switch (type.TypeKind)
				{
					case TypeKind.Interface:
						return "interface";
					case TypeKind.Struct:
						return "struct";
					case TypeKind.Enum:
						return "enum";
					case TypeKind.Delegate:
						return "delegate";
					case TypeKind.Class:
						return type.IsStatic ? "staticclass" : "class";
					default:
						return "class";
				}
			case IFieldSymbol field:
				if (field.IsConst)
				{
					return field.ContainingType != null && field.ContainingType.TypeKind == TypeKind.Enum ? "enumvalue" : "literal";
				}
				return field.IsReadOnly ? "fieldreadonly" : "field";
			case IPropertySymbol _:
				return "property";
			case IEventSymbol _:
				return "event";
			case IMethodSymbol method:
				if (method.MethodKind == MethodKind.Constructor || method.MethodKind == MethodKind.StaticConstructor)
				{
					return "constructor";
				}
				if (method.MethodKind == MethodKind.UserDefinedOperator || method.MethodKind == MethodKind.Conversion)
				{
					return "operator";
				}
				if (method.IsExtensionMethod)
				{
					return "extensionmethod";
				}
				if (method.IsStatic && method.GetAttributes().Any(a => a.AttributeClass?.Name == "DllImportAttribute"))
				{
					return "pinvokemethod";
				}
				return method.IsOverride || method.IsVirtual || method.IsAbstract ? "virtualmethod" : "method";
			default:
				return null;
		}
	}

	private static string OverlayName(ISymbol symbol)
	{
		if (symbol.IsStatic && (symbol is IFieldSymbol || symbol is IPropertySymbol || symbol is IMethodSymbol))
		{
			return "overlaystatic";
		}
		return symbol.DeclaredAccessibility switch
		{
			Microsoft.CodeAnalysis.Accessibility.Private => "overlayprivate",
			Microsoft.CodeAnalysis.Accessibility.Protected => "overlayprotected",
			Microsoft.CodeAnalysis.Accessibility.Internal => "overlayinternal",
			Microsoft.CodeAnalysis.Accessibility.ProtectedAndInternal => "overlayprotectedinternal",
			_ => null
		};
	}
}
