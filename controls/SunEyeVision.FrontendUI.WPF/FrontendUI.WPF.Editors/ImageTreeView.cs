using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using SunEyeVision.Frontend.Base;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.WPF.Controls;
using SunEyeVision.FrontendUI.WPF.Helper;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public sealed class ImageTreeView : TreeView
{
	private object[] _action;

	private string _valueType;

	private string[] filternames = new string[4] { "fArrivalTimeStampLow", "fArrivalTimeStampHigh", "fLeaveTimeStampLow", "fLeaveTimeStampHigh" };

	private static readonly Assembly _assm = typeof(ImageTreeView).Assembly;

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

	public ImageTreeView(IBinding bindingData)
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
			ImageSize = new Size(16, 16),
			ColorDepth = ColorDepth.Depth32Bit
		};
		ImageList.Images.Add(Image.FromStream(_assm.GetManifestResourceStream("SunEyeVision.FrontendUI.WPF.Resources.folder.png")));
		ImageList.Images.Add(Image.FromStream(_assm.GetManifestResourceStream("SunEyeVision.FrontendUI.WPF.Resources.data.png")));
		IDataSourceHost[] dataSources = ServerManager.Instance.GetDataSources();
		if (dataSources != null)
		{
			IEnumerable<IGrouping<string, IDataSourceHost>> enumerable = from p in dataSources
				group p by p.ProcessName;
			foreach (IGrouping<string, IDataSourceHost> item in enumerable)
			{
				ImageTreeNode imageTreeNode = null;
				if (item.Key != null)
				{
					imageTreeNode = new ImageTreeNode
					{
						Text = item.Key,
						Image = ImageList.Images[0]
					};
				}
				foreach (IDataSourceHost item2 in item)
				{
					if (item2.nNodeID == 13000)
					{
						continue;
					}
					ImageTreeNode imageTreeNode2 = new ImageTreeNode
					{
						Text = item2.ToString().Split('_')[0],
						Image = ImageList.Images[0]
					};
					foreach (IDataSource dataSource in item2.DataSources)
					{
						if (dataSource.Type.Equals(bindingData.ValueType) && !filternames.Contains(dataSource.FilterName))
						{
							ImageTreeNode node = new ImageTreeNode
							{
								Text = DataSourceHelper.FilterName(dataSource),
								Tag = imageTreeNode2.Text + " " + DataSourceHelper.FilterName(dataSource),
								Image = ImageList.Images[1]
							};
							imageTreeNode2.Nodes.Add(node);
						}
					}
					if (imageTreeNode2.Nodes.Count != 0)
					{
						if (imageTreeNode != null)
						{
							imageTreeNode.Nodes.Add(imageTreeNode2);
						}
						else
						{
							Nodes.Add(imageTreeNode2);
						}
					}
				}
				if (imageTreeNode != null)
				{
					Nodes.Add(imageTreeNode);
				}
			}
		}
		if (bindingData is Controller)
		{
			if (Nodes != null && Nodes.Count > 0)
			{
				Nodes.Clear();
			}
			Nodes.Add(new ImageTreeNode
			{
				Text = ResourceBinding.FindResoure("Lang_AllProcess"),
				Tag = "AllProcess",
				Image = ImageList.Images[1]
			});
			ImageTreeNode imageTreeNode3 = null;
			imageTreeNode3 = new ImageTreeNode
			{
				Text = "流程1",
				Tag = 10001 + " 流程1",
				Image = ImageList.Images[1]
			};
			Nodes.Add(imageTreeNode3);
		}
		Height = 200;
	}

	private void ImageTreeView_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
	{
		ImageTreeNode imageTreeNode = e.Node as ImageTreeNode;
		if (e.Node.Tag != null)
		{
			if (e.Node.Tag.Equals("globalvariableselectdlg"))
			{
				object[] action = _action;
				foreach (object obj in action)
				{
					if (obj == null)
					{
						continue;
					}
					if (obj is Action)
					{
						(obj as Action)();
					}
					else if (obj is Func<string, string>)
					{
						string text = (obj as Func<string, string>)(GetGlovalvariableSelectedType(_valueType));
						if (!string.IsNullOrEmpty(text) && text != SelectedValue?.ToString())
						{
							SelectedValue = "13000 " + ResourceBinding.FindResoure("Lang_GlobalVariable") + " " + text;
						}
					}
				}
			}
			else
			{
				SelectedValue = e.Node.Tag;
			}
		}
		if (imageTreeNode != null && imageTreeNode.ShowCheckBox)
		{
			ImageTreeNode imageTreeNode2 = imageTreeNode;
			imageTreeNode2.IsChecked = !imageTreeNode2.IsChecked;
		}
	}

	private string GetGlovalvariableSelectedType(string _valueType)
	{
		string result = string.Empty;
		switch (_valueType)
		{
		case "integerparam":
		case "int":
			result = "int";
			break;
		case "floatparam":
		case "float":
			result = "float";
			break;
		case "string":
			result = "string";
			break;
		}
		return result;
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
			using (Stream stream = _assm.GetManifestResourceStream(e.Node.IsExpanded ? "SunEyeVision.FrontendUI.WPF.Resources.collapse.png" : "SunEyeVision.FrontendUI.WPF.Resources.expand.png"))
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
				using (Stream stream2 = _assm.GetManifestResourceStream(imageTreeNode.IsChecked ? "SunEyeVision.FrontendUI.WPF.Resources.checked.png" : "SunEyeVision.FrontendUI.WPF.Resources.unchecked.png"))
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
