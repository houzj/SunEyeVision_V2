using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Forms;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Controls;
using SunEyeVision.FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;

namespace SunEyeVision.FrontendUI.Design.Editors;

public sealed class ImageTreeView : TreeView
{
	private string[] filternames = new string[4] { "fArrivalTimeStampLow", "fArrivalTimeStampHigh", "fLeaveTimeStampLow", "fLeaveTimeStampHigh" };

	private static readonly Assembly _assm = Assembly.LoadWithPartialName("SunEyeVision.Frontend.Resources");

	private object _selected;

	public object SelectedValue
	{
		get
		{
			return _selected;
		}
		private set
		{
			if (_selected == null || _selected != value)
			{
				_selected = value;
				if (SelectedChanged != null)
				{
					SelectedChanged(this, new EventArgs());
				}
			}
		}
	}

	public event EventHandler SelectedChanged;

	private ImageTreeNode getTreeNodesByCR(ClassReflection cr)
	{
		return new ImageTreeNode
		{
			Text = cr.DisplayNameA,
			Tag = cr,
			Image = ImageList.Images[1]
		};
	}

	private ImageTreeNode getTreeNodesByProp(ClassReflection classReflection, ValuetypeEnum valueType)
	{
		bool num;
		if (valueType != ValuetypeEnum.Method)
		{
			if (classReflection.PropsLstA.Count > 0 || classReflection.ClassMemberA.Count > 0)
			{
				goto IL_004c;
			}
			num = classReflection.ListMemberA.Count > 0;
		}
		else
		{
			num = classReflection.FuncsLstA.Count > 0;
		}
		if (!num)
		{
			return null;
		}
		goto IL_004c;
		IL_004c:
		ImageTreeNode imageTreeNode = new ImageTreeNode
		{
			Text = classReflection.DisplayNameA,
			Image = ImageList.Images[0]
		};
		if (valueType == ValuetypeEnum.Method)
		{
			foreach (FuncInfo funcsLstum in classReflection.FuncsLstA)
			{
				ImageTreeNode node = new ImageTreeNode
				{
					Text = funcsLstum.DisplayNameA,
					Tag = funcsLstum,
					Image = ImageList.Images[1]
				};
				imageTreeNode.Nodes.Add(node);
			}
		}
		else
		{
			foreach (ClassReflection item in classReflection.ClassMemberA)
			{
				ImageTreeNode treeNodesByProp = getTreeNodesByProp(item, valueType);
				if (treeNodesByProp != null)
				{
					imageTreeNode.Nodes.Add(treeNodesByProp);
				}
			}
			foreach (ClassReflection item2 in classReflection.ListMemberA)
			{
				ImageTreeNode treeNodesByProp2 = getTreeNodesByProp(item2, valueType);
				if (treeNodesByProp2 != null)
				{
					imageTreeNode.Nodes.Add(treeNodesByProp2);
				}
			}
			foreach (PropInfo propsLstum in classReflection.PropsLstA)
			{
				if (propsLstum.IsMatchType(valueType))
				{
					ImageTreeNode node2 = new ImageTreeNode
					{
						Text = propsLstum.DisplayNameA,
						Tag = propsLstum,
						Image = ImageList.Images[1]
					};
					imageTreeNode.Nodes.Add(node2);
				}
			}
		}
		if (imageTreeNode.Nodes.Count == 0)
		{
			return null;
		}
		return imageTreeNode;
	}

	private ValuetypeEnum getValueType(string valueType)
	{
		ValuetypeEnum result = ValuetypeEnum.String;
		switch (valueType)
		{
		case "integerparam":
			result = ValuetypeEnum.Int;
			break;
		case "floatparam":
			result = ValuetypeEnum.Float;
			break;
		case "string":
			result = ValuetypeEnum.String;
			break;
		case "num":
			result = ValuetypeEnum.Num;
			break;
		case "num_string":
			result = (ValuetypeEnum)12;
			break;
		case "method":
			result = ValuetypeEnum.Method;
			break;
		case "bool":
			result = ValuetypeEnum.Bool;
			break;
		case "list":
			result = ValuetypeEnum.List;
			break;
		}
		return result;
	}

	private void addCRListToNodes(TreeNodeCollection nodes, List<ClassReflection> crList, string strValueType, bool bIsByProp = true)
	{
		if (crList == null)
		{
			return;
		}
		foreach (ClassReflection cr in crList)
		{
			ImageTreeNode imageTreeNode = (bIsByProp ? getTreeNodesByProp(cr, getValueType(strValueType)) : getTreeNodesByCR(cr));
			if (!bIsByProp && cr.ClassMemberA.Count > 0)
			{
				foreach (ClassReflection item in cr.ClassMemberA)
				{
					ImageTreeNode treeNodesByCR = getTreeNodesByCR(item);
					imageTreeNode.Nodes.Add(treeNodesByCR);
				}
			}
			if (imageTreeNode != null)
			{
				nodes.Add(imageTreeNode);
			}
		}
	}

	private List<ClassReflection> getControlMethodClassReflection(List<ClassReflection> methodClassReflection, DesignContext dc)
	{
		if (methodClassReflection == null)
		{
			return null;
		}
		List<ClassReflection> list = new List<ClassReflection>();
		IEnumerable<IGrouping<Type, object>> enumerable = ModelTools.GetAllDesignItems(dc)?.Select((DesignItem x) => x.Component).GroupBy((object x) => x.GetType());
		if (enumerable == null)
		{
			return null;
		}
		IGrouping<Type, object> grouping = enumerable.FirstOrDefault((IGrouping<Type, object> t) => t.Key == typeof(CustomControl));
		foreach (ClassReflection tem in methodClassReflection)
		{
			IGrouping<Type, object> grouping2 = enumerable.FirstOrDefault((IGrouping<Type, object> t) => t.Key == tem.TypeA);
			if (grouping2 != null)
			{
				foreach (object item3 in grouping2)
				{
					if (!(item3 is FrameworkElement frameworkElement) || string.IsNullOrEmpty(frameworkElement.Name))
					{
						continue;
					}
					ClassReflection classReflection = new ClassReflection(tem.TypeA, item3, (item3 as FrameworkElement).Name);
					List<FuncInfo> list2 = new List<FuncInfo>();
					foreach (FuncInfo funcsLstum in tem.FuncsLstA)
					{
						string strValueDisplayName = frameworkElement.Name + funcsLstum.ValueDisplayNameA;
						string strDataPath = "(" + frameworkElement.Name + ")" + funcsLstum.DataPathA;
						FuncInfo item = new FuncInfo(frameworkElement, funcsLstum.TA, funcsLstum.DisplayNameA, strDataPath, strValueDisplayName);
						list2.Add(item);
					}
					classReflection.FuncsLstA = list2;
					list.Add(classReflection);
				}
			}
			else
			{
				if (grouping == null || !(grouping.FirstOrDefault((object t) => !string.IsNullOrEmpty((t as CustomControl)?.Name) && (t as CustomControl)?.Child?.GetType() == tem.TypeA) is CustomControl customControl))
				{
					continue;
				}
				ClassReflection classReflection2 = new ClassReflection(tem.TypeA, customControl, customControl.Name);
				List<FuncInfo> list3 = new List<FuncInfo>();
				foreach (FuncInfo funcsLstum2 in tem.FuncsLstA)
				{
					string strValueDisplayName2 = customControl.Name + funcsLstum2.ValueDisplayNameA;
					string strDataPath2 = "(" + customControl.Name + ")" + funcsLstum2.DataPathA;
					FuncInfo item2 = new FuncInfo(customControl.Child, funcsLstum2.TA, funcsLstum2.DisplayNameA, strDataPath2, strValueDisplayName2);
					list3.Add(item2);
				}
				classReflection2.FuncsLstA = list3;
				list.Add(classReflection2);
			}
		}
		return list;
	}

	public ImageTreeView(string strValueType, FrameworkElement control)
	{
		DrawMode = TreeViewDrawMode.OwnerDrawAll;
		HotTracking = true;
		HideSelection = false;
		BorderStyle = BorderStyle.None;
		Font = new Font("Microsoft YaHei", 9.7f);
		FullRowSelect = true;
		NodeMouseDoubleClick += ImageTreeView_NodeMouseDoubleClick;
		ImageList = new ImageList
		{
			ImageSize = new System.Drawing.Size(16, 16),
			ColorDepth = ColorDepth.Depth32Bit
		};
		ImageList.Images.Add(Image.FromStream(_assm.GetManifestResourceStream("SunEyeVision.Frontend.Resources.folder.png")));
		ImageList.Images.Add(Image.FromStream(_assm.GetManifestResourceStream("SunEyeVision.Frontend.Resources.data.png")));
		List<ClassReflection> crList = null;
		List<ClassReflection> crList2 = null;
		List<ClassReflection> crList3 = null;
		List<ClassReflection> crList4 = null;
		List<ClassReflection> crList5 = null;
		List<ClassReflection> crList6 = null;
		switch (strValueType)
		{
		case "method":
		{
			crList = SingletonBase<DesignerDataSourceHelper>.Instance.GetCustomDataSourceInfo(ReflectionType.Method);
			List<ClassReflection> customDataSourceInfo = SingletonBase<DesignerDataSourceHelper>.Instance.GetCustomDataSourceInfo(ReflectionType.ControlMethod);
			DesignContext dc = FrontendWindowInstanceHelper.GetParentFrontendWindow(control)?.GetDesignContext();
			crList6 = getControlMethodClassReflection(customDataSourceInfo, dc);
			break;
		}
		default:
			if (!(strValueType == "list"))
			{
				if (strValueType == "customcontrol")
				{
					crList5 = SingletonBase<DesignerDataSourceHelper>.Instance.GetCustomDataSourceInfo(ReflectionType.CustomControl);
				}
				break;
			}
			goto case "num_string";
		case "num_string":
		case "bool":
			crList = SingletonBase<DesignerDataSourceHelper>.Instance.GetCustomDataSourceInfo(ReflectionType.Member);
			crList2 = SingletonBase<DesignerDataSourceHelper>.Instance.GetOpDataSourceInfo(strValueType);
			crList3 = SingletonBase<DesignerDataSourceHelper>.Instance.GetVMDataSourceInfo(strValueType);
			crList4 = SingletonBase<DesignerDataSourceHelper>.Instance.GetGlobalVariableDataSourceInfo(strValueType);
			break;
		}
		addCRListToNodes(Nodes, crList, strValueType);
		addCRListToNodes(Nodes, crList6, strValueType);
		ImageTreeNode imageTreeNode = new ImageTreeNode
		{
			Text = "框架应用",
			Image = ImageList.Images[0]
		};
		addCRListToNodes(imageTreeNode.Nodes, crList2, strValueType);
		if (imageTreeNode.Nodes.Count > 0)
		{
			Nodes.Add(imageTreeNode);
		}
		ImageTreeNode imageTreeNode2 = new ImageTreeNode
		{
			Text = "视觉方案",
			Image = ImageList.Images[0]
		};
		addCRListToNodes(imageTreeNode2.Nodes, crList3, strValueType);
		if (imageTreeNode2.Nodes.Count > 0)
		{
			Nodes.Add(imageTreeNode2);
		}
		ImageTreeNode imageTreeNode3 = new ImageTreeNode
		{
			Text = "全局参数",
			Image = ImageList.Images[0]
		};
		addCRListToNodes(imageTreeNode3.Nodes, crList4, strValueType);
		if (imageTreeNode3.Nodes.Count > 0)
		{
			Nodes.Add(imageTreeNode3);
		}
		addCRListToNodes(Nodes, crList5, strValueType, bIsByProp: false);
	}

	private void ImageTreeView_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
	{
		ImageTreeNode imageTreeNode = e.Node as ImageTreeNode;
		if (e.Node.Tag != null)
		{
			SelectedValue = e.Node.Tag;
		}
		if (imageTreeNode != null && imageTreeNode.ShowCheckBox)
		{
			ImageTreeNode imageTreeNode2 = imageTreeNode;
			imageTreeNode2.IsChecked = !imageTreeNode2.IsChecked;
		}
	}

	protected override void Dispose(bool disposing)
	{
		this.RemoveEvents();
		base.Dispose(disposing);
	}

	protected override void OnDrawNode(DrawTreeNodeEventArgs e)
	{
		base.OnDrawNode(e);
		ImageTreeNode imageTreeNode = e.Node as ImageTreeNode;
		Rectangle rect = new Rectangle(1, e.Bounds.Top, e.Bounds.Width - 3, e.Bounds.Height - 1);
		if (e.Node.IsSelected)
		{
			if (Focused)
			{
				using (SolidBrush brush = new SolidBrush(Color.FromArgb(209, 232, 255)))
				{
					e.Graphics.FillRectangle(brush, rect);
				}
				using Pen pen = new Pen(Color.FromArgb(102, 167, 232), 1f);
				e.Graphics.DrawRectangle(pen, rect);
			}
		}
		else if ((e.State & TreeNodeStates.Hot) != 0 && e.Node.Text != "")
		{
			using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(229, 243, 251)))
			{
				e.Graphics.FillRectangle(brush2, rect);
			}
			using Pen pen2 = new Pen(Color.FromArgb(112, 192, 231), 1f);
			e.Graphics.DrawRectangle(pen2, rect);
		}
		else
		{
			e.Graphics.FillRectangle(Brushes.White, e.Bounds);
		}
		int num = 0;
		if (e.Node.Nodes.Count > 0)
		{
			Rectangle rect2 = new Rectangle(e.Node.Bounds.X - 31, e.Node.Bounds.Y + 6, 10, 10);
			using (Stream stream = _assm.GetManifestResourceStream(e.Node.IsExpanded ? "SunEyeVision.Frontend.Resources.collapse.png" : "SunEyeVision.Frontend.Resources.expand_frontend.png"))
			{
				if (stream != null)
				{
					using (Image image = Image.FromStream(stream))
					{
						e.Graphics.DrawImage(image, rect2);
					}
					stream.Close();
				}
			}
			num += 12;
		}
		if (imageTreeNode != null)
		{
			if (imageTreeNode.ShowCheckBox)
			{
				Rectangle rect3 = new Rectangle(e.Node.Bounds.X - 22 + num, e.Node.Bounds.Y + 4, 15, 15);
				using (Stream stream2 = _assm.GetManifestResourceStream(imageTreeNode.IsChecked ? "SunEyeVision.Frontend.Resources.ImageResources.checked.png" : "SunEyeVision.Frontend.Resources.ImageResources.unchecked.png"))
				{
					if (stream2 != null)
					{
						using (Image image2 = Image.FromStream(stream2))
						{
							e.Graphics.DrawImage(image2, rect3);
						}
						stream2.Close();
					}
				}
				num += 17;
			}
			if (imageTreeNode.Image != null)
			{
				Rectangle rect4 = new Rectangle(e.Node.Bounds.X - 27 + num, e.Node.Bounds.Y + 3, 16, 16);
				e.Graphics.DrawImage(imageTreeNode.Image, rect4);
			}
		}
		else
		{
			num -= 14;
		}
		Rectangle rectangle = new Rectangle(e.Node.Bounds.Left + num - 7, e.Node.Bounds.Top + 2, e.Node.Bounds.Width + 2, e.Node.Bounds.Height);
		rectangle.Width += 4;
		rectangle.Height -= 4;
		e.Graphics.DrawString(e.Node.Text, e.Node.TreeView.Font, new SolidBrush(Color.Black), rectangle);
	}
}
