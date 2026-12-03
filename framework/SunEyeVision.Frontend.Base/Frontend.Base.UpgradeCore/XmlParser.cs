using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using SunEyeVision.Utility;

namespace SunEyeVision.Frontend.Base.UpgradeCore;

public class XmlParser
{
	public class ModuleRoiData
	{
	}

	public class DataColumnItem
	{
		public string ColumnName { get; set; }

		public string ValueType { get; set; }

		public string BindingPath { get; set; }
	}

	private readonly XNamespace _controls = "clr-namespace:FrontendUI.WPF.Controls;assembly=FrontendUI.WPF";

	private readonly XNamespace _x = "http://schemas.microsoft.com/winfx/2006/xaml";

	private readonly XNamespace _d = "http://schemas.microsoft.com/expression/blend/2008";

	private readonly XNamespace _mc = "http://schemas.microsoft.com/expression/blend/2008";

	private ColorConverter _colorConverter = new ColorConverter();

	private const string HexColorPattern = "^#([a-fA-F\\d]{3}|[a-fA-F\\d]{6})$";

	private readonly Dictionary<string, string> _typeMap = new Dictionary<string, string>
	{
		{ "FrontedUI.Controls.RootControl, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "Root" },
		{ "FrontedUI.Controls.GroupBox, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "GroupBox" },
		{ "FrontedUI.Controls.PicBox, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "PicBox" },
		{ "FrontedUI.Controls.NumbericParamSetter, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "NumbericParamControl" },
		{ "FrontedUI.Controls.BooleanParamSetter, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "BooleanParamControl" },
		{ "FrontedUI.Controls.CommandButton, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "CommandButton" },
		{ "FrontedUI.Controls.TableControl, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "TableControl" },
		{ "FrontedUI.Controls.Label, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "Label" },
		{ "FrontedUI.Controls.OKNGControl, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "OKNGControl" },
		{ "FrontedUI.Controls.StatusControl, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "WorkStatusControl" },
		{ "FrontedUI.Controls.ImageControlWPF, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "ImageControl" },
		{ "FrontedUI.Controls.ControllerButtons, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "Controller" }
	};

	private readonly Dictionary<string, List<PropertyMapInfo>> _propertyeMap = new Dictionary<string, List<PropertyMapInfo>>
	{
		{
			"FrontedUI.Controls.RootControl, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Title",
					TargetName = "Title"
				},
				new PropertyMapInfo
				{
					SourceName = "HeaderBrush",
					TargetName = "HeaderBrush",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "Size",
					TargetName = "Size"
				},
				new PropertyMapInfo
				{
					SourceName = "BackColor",
					TargetName = "Background",
					Type = PropertyMapInfo.ValueType.Color
				}
			}
		},
		{
			"FrontedUI.Controls.GroupBox, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Size",
					TargetName = "Size"
				},
				new PropertyMapInfo
				{
					SourceName = "Location",
					TargetName = "Margin",
					Type = PropertyMapInfo.ValueType.Margin
				},
				new PropertyMapInfo
				{
					SourceName = "FitToParent",
					TargetName = "FitSize"
				},
				new PropertyMapInfo
				{
					SourceName = "BackColor",
					TargetName = "Background",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "Text",
					TargetName = "Header"
				},
				new PropertyMapInfo
				{
					SourceName = "Font",
					TargetName = "Font"
				},
				new PropertyMapInfo
				{
					SourceName = "ForeColor",
					TargetName = "Foreground",
					Type = PropertyMapInfo.ValueType.Color
				}
			}
		},
		{
			"FrontedUI.Controls.PicBox, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Size",
					TargetName = "Size"
				},
				new PropertyMapInfo
				{
					SourceName = "Location",
					TargetName = "Margin",
					Type = PropertyMapInfo.ValueType.Margin
				},
				new PropertyMapInfo
				{
					SourceName = "FitToParent",
					TargetName = "FitSize"
				},
				new PropertyMapInfo
				{
					SourceName = "BackColor",
					TargetName = "Background",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "BorderColor",
					TargetName = "BorderBrush",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "Image",
					TargetName = "ImageData",
					Type = PropertyMapInfo.ValueType.Binary
				}
			}
		},
		{
			"FrontedUI.Controls.NumbericParamSetter, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Size",
					TargetName = "Size"
				},
				new PropertyMapInfo
				{
					SourceName = "Location",
					TargetName = "Margin",
					Type = PropertyMapInfo.ValueType.Margin
				},
				new PropertyMapInfo
				{
					SourceName = "FitToParent",
					TargetName = "FitSize"
				},
				new PropertyMapInfo
				{
					SourceName = "ParamType",
					TargetName = "ParamType"
				},
				new PropertyMapInfo
				{
					SourceName = "BindingPath",
					TargetName = "BindingPath"
				},
				new PropertyMapInfo
				{
					SourceName = "BackColor",
					TargetName = "Background",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "Font",
					TargetName = "Font"
				},
				new PropertyMapInfo
				{
					SourceName = "ForeColor",
					TargetName = "Foreground",
					Type = PropertyMapInfo.ValueType.Color
				}
			}
		},
		{
			"FrontedUI.Controls.BooleanParamSetter, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Size",
					TargetName = "Size"
				},
				new PropertyMapInfo
				{
					SourceName = "Location",
					TargetName = "Margin",
					Type = PropertyMapInfo.ValueType.Margin
				},
				new PropertyMapInfo
				{
					SourceName = "FitToParent",
					TargetName = "FitSize"
				},
				new PropertyMapInfo
				{
					SourceName = "BindingPath",
					TargetName = "BindingPath"
				}
			}
		},
		{
			"FrontedUI.Controls.CommandButton, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Size",
					TargetName = "Size"
				},
				new PropertyMapInfo
				{
					SourceName = "Location",
					TargetName = "Margin",
					Type = PropertyMapInfo.ValueType.Margin
				},
				new PropertyMapInfo
				{
					SourceName = "FitToParent",
					TargetName = "FitSize"
				},
				new PropertyMapInfo
				{
					SourceName = "CommandType",
					TargetName = "CommandType"
				},
				new PropertyMapInfo
				{
					SourceName = "BindingPath",
					TargetName = "BindingPath"
				},
				new PropertyMapInfo
				{
					SourceName = "BackColor",
					TargetName = "Background",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "Content",
					TargetName = "Text"
				},
				new PropertyMapInfo
				{
					SourceName = "CornerRadius",
					TargetName = "CornerRadius"
				},
				new PropertyMapInfo
				{
					SourceName = "Font",
					TargetName = "Font"
				},
				new PropertyMapInfo
				{
					SourceName = "ForeColor",
					TargetName = "Foreground",
					Type = PropertyMapInfo.ValueType.Color
				}
			}
		},
		{
			"FrontedUI.Controls.TableControl, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "ColumnCout",
					TargetName = "ColumnCout"
				},
				new PropertyMapInfo
				{
					SourceName = "RowCount",
					TargetName = "RowCount"
				},
				new PropertyMapInfo
				{
					SourceName = "Columns",
					TargetName = "ColumnsData",
					Type = PropertyMapInfo.ValueType.TableData
				},
				new PropertyMapInfo
				{
					SourceName = "Size",
					TargetName = "Size"
				},
				new PropertyMapInfo
				{
					SourceName = "Location",
					TargetName = "Margin",
					Type = PropertyMapInfo.ValueType.Margin
				},
				new PropertyMapInfo
				{
					SourceName = "FitToParent",
					TargetName = "FitSize"
				},
				new PropertyMapInfo
				{
					SourceName = "BorderColor",
					TargetName = "BorderBrush",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "BackColor",
					TargetName = "Background",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "Font",
					TargetName = "Font"
				},
				new PropertyMapInfo
				{
					SourceName = "ForeColor",
					TargetName = "Foreground",
					Type = PropertyMapInfo.ValueType.Color
				}
			}
		},
		{
			"FrontedUI.Controls.Label, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Location",
					TargetName = "Margin",
					Type = PropertyMapInfo.ValueType.Margin
				},
				new PropertyMapInfo
				{
					SourceName = "ValueType",
					TargetName = "ValueType"
				},
				new PropertyMapInfo
				{
					SourceName = "BindingPath",
					TargetName = "BindingPath"
				},
				new PropertyMapInfo
				{
					SourceName = "Text",
					TargetName = "Text"
				},
				new PropertyMapInfo
				{
					SourceName = "Format",
					TargetName = "Format"
				},
				new PropertyMapInfo
				{
					SourceName = "Font",
					TargetName = "Font"
				},
				new PropertyMapInfo
				{
					SourceName = "ForeColor",
					TargetName = "Foreground",
					Type = PropertyMapInfo.ValueType.Color
				}
			}
		},
		{
			"FrontedUI.Controls.OKNGControl, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Size",
					TargetName = "Size"
				},
				new PropertyMapInfo
				{
					SourceName = "Location",
					TargetName = "Margin",
					Type = PropertyMapInfo.ValueType.Margin
				},
				new PropertyMapInfo
				{
					SourceName = "FitToParent",
					TargetName = "FitSize"
				},
				new PropertyMapInfo
				{
					SourceName = "BindingPath",
					TargetName = "BindingPath"
				},
				new PropertyMapInfo
				{
					SourceName = "OKStyle",
					TargetName = "OKStyle",
					Type = PropertyMapInfo.ValueType.OKNGData
				},
				new PropertyMapInfo
				{
					SourceName = "NGStyle",
					TargetName = "NGStyle",
					Type = PropertyMapInfo.ValueType.OKNGData
				}
			}
		},
		{
			"FrontedUI.Controls.StatusControl, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Size",
					TargetName = "Size"
				},
				new PropertyMapInfo
				{
					SourceName = "Location",
					TargetName = "Margin",
					Type = PropertyMapInfo.ValueType.Margin
				},
				new PropertyMapInfo
				{
					SourceName = "FitToParent",
					TargetName = "FitSize"
				},
				new PropertyMapInfo
				{
					SourceName = "CornerRadius",
					TargetName = "CornerRadius"
				},
				new PropertyMapInfo
				{
					SourceName = "RunColor",
					TargetName = "BusyBackColor",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "RunForeColor",
					TargetName = "BusyForeColor",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "StopColor",
					TargetName = "FreeBackColor",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "StopForeColor",
					TargetName = "FreeForeColor",
					Type = PropertyMapInfo.ValueType.Color
				}
			}
		},
		{
			"FrontedUI.Controls.ImageControlWPF, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Size",
					TargetName = "Size"
				},
				new PropertyMapInfo
				{
					SourceName = "Location",
					TargetName = "Margin",
					Type = PropertyMapInfo.ValueType.Margin
				},
				new PropertyMapInfo
				{
					SourceName = "FitToParent",
					TargetName = "FitSize"
				},
				new PropertyMapInfo
				{
					SourceName = "BindingPath",
					TargetName = "BindingPath"
				},
				new PropertyMapInfo
				{
					SourceName = "RoiBinding",
					TargetName = "Graphics",
					Type = PropertyMapInfo.ValueType.ImageData
				},
				new PropertyMapInfo
				{
					SourceName = "BackColor",
					TargetName = "Background",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "BorderColor",
					TargetName = "BorderBrush",
					Type = PropertyMapInfo.ValueType.Color
				}
			}
		},
		{
			"FrontedUI.Controls.ControllerButtons, FrontedUI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Size",
					TargetName = "Size"
				},
				new PropertyMapInfo
				{
					SourceName = "Location",
					TargetName = "Margin",
					Type = PropertyMapInfo.ValueType.Margin
				},
				new PropertyMapInfo
				{
					SourceName = "FitToParent",
					TargetName = "FitSize"
				},
				new PropertyMapInfo
				{
					SourceName = "ButtonColor",
					TargetName = "ButtonColor",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "BorderColor",
					TargetName = "BorderBrush",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "FillColor",
					TargetName = "IconColor",
					Type = PropertyMapInfo.ValueType.Color
				}
			}
		},
		{
			"OKStyle",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Font",
					TargetName = "OKFont"
				},
				new PropertyMapInfo
				{
					SourceName = "FontColor",
					TargetName = "OKForeColor",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "DisplayText",
					TargetName = "OKContent"
				},
				new PropertyMapInfo
				{
					SourceName = "BorderColor",
					TargetName = "OKBorderColor",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "FillBrush",
					TargetName = "OKBackColor",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "Thickness",
					TargetName = "OKBorderThickness"
				}
			}
		},
		{
			"NGStyle",
			new List<PropertyMapInfo>
			{
				new PropertyMapInfo
				{
					SourceName = "Font",
					TargetName = "NGFont"
				},
				new PropertyMapInfo
				{
					SourceName = "FontColor",
					TargetName = "NGForeColor",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "DisplayText",
					TargetName = "NGContent"
				},
				new PropertyMapInfo
				{
					SourceName = "BorderColor",
					TargetName = "NGBorderColor",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "FillBrush",
					TargetName = "NGBackColor",
					Type = PropertyMapInfo.ValueType.Color
				},
				new PropertyMapInfo
				{
					SourceName = "Thickness",
					TargetName = "NGBorderThickness"
				}
			}
		}
	};

	private XDocument xmlDocument;

	private XDocument xamlDocument;

	public bool Obsolete(XDocument xDocument)
	{
		if (xDocument == null || xDocument.Root == null)
		{
			return false;
		}
		xmlDocument = xDocument;
		XElement root = xmlDocument.Root;
		if (root != null && root.ElementName() != "Object")
		{
			return false;
		}
		return true;
	}

	public bool Obsolete(Stream stream)
	{
		try
		{
			return Obsolete(XDocument.Load(stream));
		}
		catch
		{
			return false;
		}
	}

	public XDocument UpgradeToXAML(Stream stream, out string info)
	{
		info = string.Empty;
		XDocument document = XDocument.Load(stream);
		return UpgradeToXAML(document, out info);
	}

	public XDocument UpgradeToXAML(XDocument document, out string info)
	{
		info = string.Empty;
		try
		{
			xmlDocument = document;
			xamlDocument = new XDocument();
			Upgrade();
		}
		catch (Exception ex)
		{
			info += string.Format("{0}:{1}", ResourceHelper.FindResoure("升级失败"), ex.Message);
			return null;
		}
		return xamlDocument;
	}

	private void Upgrade()
	{
		XElement root = xmlDocument.Root;
		if (root != null && root.ElementName() != "Object")
		{
			throw new Exception(ResourceHelper.FindResoure("文件格式错误"));
		}
		UpgradeNode(root, null);
	}

	private void UpgradeNode(XElement source, XElement xamlParent)
	{
		string text = _typeMap[GetTypeName(source)];
		XElement xElement = null;
		xElement = new XElement(_controls + text);
		if (xamlParent == null)
		{
			xElement.Add(new XAttribute(XNamespace.Xmlns + "controls", _controls));
			xElement.Add(new XAttribute("xmlns", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"));
			xElement.Add(new XAttribute(XNamespace.Xmlns + "x", _x));
			xElement.Add(new XAttribute(XNamespace.Xmlns + "d", _d));
			xElement.Add(new XAttribute(XNamespace.Xmlns + "mc", _mc));
			xamlDocument.Add(xElement);
		}
		else
		{
			xamlParent.Add(xElement);
			xElement.Add(new XAttribute("HorizontalAlignment", "Left"));
			xElement.Add(new XAttribute("VerticalAlignment", "Top"));
		}
		List<PropertyMapInfo> pmap = _propertyeMap[GetTypeName(source)];
		XElement[] properties = GetProperties(source);
		UpdateProperty(properties, xElement, pmap);
		XElement[] objects = GetObjects(source);
		for (int num = objects.Length - 1; num >= 0; num--)
		{
			UpgradeNode(objects[num], xElement);
		}
	}

	private void UpdateProperty(XElement[] properties, XElement targetElement, List<PropertyMapInfo> pmap)
	{
		foreach (XElement p in properties)
		{
			if (p.IsEmpty)
			{
				continue;
			}
			PropertyMapInfo propertyMapInfo = pmap.FirstOrDefault((PropertyMapInfo s) => s.SourceName == GetName(p));
			if (propertyMapInfo == null)
			{
				continue;
			}
			string value = null;
			switch (propertyMapInfo.Type)
			{
			case PropertyMapInfo.ValueType.String:
			case PropertyMapInfo.ValueType.Binary:
				value = p.Value;
				break;
			case PropertyMapInfo.ValueType.Color:
				try
				{
					if (string.IsNullOrEmpty(p.Value))
					{
						continue;
					}
					string text = ColorTranslator.ToHtml((Color)_colorConverter.ConvertFrom(p.Value));
					if (Regex.IsMatch(text, "^#([a-fA-F\\d]{3}|[a-fA-F\\d]{6})$"))
					{
						value = text;
					}
					break;
				}
				catch
				{
					break;
				}
			case PropertyMapInfo.ValueType.Margin:
				try
				{
					int[] array = p.Value.Trim().Split(',').Select(int.Parse)
						.ToArray();
					value = $"{array[0]},{array[1]},0,0";
				}
				catch
				{
				}
				break;
			case PropertyMapInfo.ValueType.TableData:
				try
				{
					IEnumerable<XElement> enumerable2 = p.Elements();
					List<SunEyeVision.Frontend.Base.UpgradeCore.DataColumnItem> list2 = new List<SunEyeVision.Frontend.Base.UpgradeCore.DataColumnItem>();
					foreach (XElement item in enumerable2)
					{
						if (!item.IsEmpty)
						{
							byte[] buffer2 = Convert.FromBase64String(item.Value);
							using MemoryStream stream2 = new MemoryStream(buffer2);
							list2.Add(typeof(SunEyeVision.Frontend.Base.UpgradeCore.DataColumnItem).DeSerialization(XElement.Load((Stream)stream2)) as SunEyeVision.Frontend.Base.UpgradeCore.DataColumnItem);
						}
					}
					value = list2.Select((SunEyeVision.Frontend.Base.UpgradeCore.DataColumnItem d) => new DataColumnItem
					{
						ColumnName = d.Name,
						BindingPath = d.BindingPath,
						ValueType = d.ValueType
					}).ToList().ToXml(omitXmlDeclaration: true)
						.String2Base64();
				}
				catch
				{
				}
				break;
			case PropertyMapInfo.ValueType.ImageData:
				try
				{
					IEnumerable<XElement> enumerable = p.Elements();
					List<ModuleRoiData> list = new List<ModuleRoiData>();
					foreach (XElement item2 in enumerable)
					{
						if (!item2.IsEmpty)
						{
							byte[] buffer = Convert.FromBase64String(item2.Value);
							using MemoryStream stream = new MemoryStream(buffer);
							list.Add(typeof(ModuleRoiData).DeSerialization(XElement.Load((Stream)stream)) as ModuleRoiData);
						}
					}
				}
				catch
				{
				}
				break;
			case PropertyMapInfo.ValueType.OKNGData:
				if (p.HasElements)
				{
					string name = GetName(p);
					List<PropertyMapInfo> pmap2 = _propertyeMap[name];
					XElement[] properties2 = GetProperties(p);
					UpdateProperty(properties2, targetElement, pmap2);
				}
				break;
			}
			if (!string.IsNullOrEmpty(value))
			{
				targetElement.Add(new XAttribute(propertyMapInfo.TargetName, value));
			}
		}
	}

	private string GetName(XElement element)
	{
		return element.GetAttribute("name")?.Value;
	}

	private string GetTypeName(XElement element)
	{
		return element.GetAttribute("type")?.Value;
	}

	private XElement[] GetProperties(XElement element)
	{
		return element.Elements("Property").ToArray();
	}

	private XElement[] GetObjects(XElement element)
	{
		return element.Elements("Object").ToArray();
	}
}
