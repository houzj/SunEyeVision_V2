using System;
using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;

namespace SunEyeVision.SourceCommon.UtilSpace.Reflection;

public class ReflectionExplore : Form, IComparer
{
	private Assembly asm;

	private Type baseType;

	private bool _MultiSelect;

	private Type _SelectedType;

	private Type[] _SelectedTypes;

	private IContainer components = null;

	private Panel pnlFunc;

	private GroupBox groupBox1;

	private Panel pnlMain;

	private Button btnCancel;

	private Button btnOK;

	private Panel pnlTop;

	private GroupBox groupBox2;

	private ComboBox cmbType;

	private Label label2;

	private ComboBox cmbAsm;

	private Label label1;

	private ListView listView;

	private ColumnHeader columnHeader1;

	private ColumnHeader columnHeader2;

	private Button btnFind;

	private Button btnSetNull;

	public bool MultiSelect
	{
		get
		{
			_MultiSelect = listView.MultiSelect;
			return _MultiSelect;
		}
		set
		{
			_MultiSelect = value;
			listView.MultiSelect = value;
		}
	}

	public Type SelectedType
	{
		get
		{
			return _SelectedType;
		}
		set
		{
			_SelectedType = value;
		}
	}

	public Type[] SelectedTypes
	{
		get
		{
			return _SelectedTypes;
		}
		set
		{
			_SelectedTypes = value;
		}
	}

	public ReflectionExplore()
	{
		InitializeComponent();
		cmbAsm.Items.Add(string.Empty);
		foreach (string key in ReflectionHelper.AssemblyTable.Keys)
		{
			cmbAsm.Items.Add(key);
		}
		cmbAsm.SelectedIndex = 0;
	}

	public ReflectionExplore(Type BaseType)
		: this()
	{
		baseType = BaseType;
		cmbType.SelectedItem = BaseType;
		cmbType.Text = BaseType.FullName;
		cmbType.Tag = BaseType;
		cmbType.Enabled = false;
	}

	private void cmbAsm_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbType.Enabled)
		{
			cmbType.Items.Clear();
			Type[] array;
			if (cmbAsm.SelectedIndex == 0)
			{
				array = new Type[ReflectionHelper.TypeTable.Values.Count];
				ReflectionHelper.TypeTable.Values.CopyTo(array, 0);
			}
			else
			{
				asm = ReflectionHelper.GetAssemblyByFile(cmbAsm.Text);
				array = asm.GetTypes();
			}
			if (array != null)
			{
				Array.Sort(array, this);
				ComboBox.ObjectCollection items = cmbType.Items;
				object[] items2 = array;
				items.AddRange(items2);
			}
		}
	}

	private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
	{
		cmbType.Tag = cmbType.SelectedItem;
	}

	private void listView_ItemChecked(object sender, ItemCheckedEventArgs e)
	{
		if (listView.MultiSelect || !e.Item.Checked)
		{
			return;
		}
		e.Item.Selected = true;
		foreach (ListViewItem item in listView.Items)
		{
			if (item != e.Item)
			{
				item.Checked = false;
			}
		}
	}

	private void btnFind_Click(object sender, EventArgs e)
	{
		listView.Items.Clear();
		baseType = cmbType.Tag as Type;
		if (baseType == null)
		{
			return;
		}
		if (cmbAsm.SelectedIndex != 0)
		{
			string asmFile = cmbAsm.Text;
			asm = ReflectionHelper.GetAssemblyByFile(asmFile);
		}
		else
		{
			asm = null;
		}
		Type[] array = ((!(asm == null)) ? ReflectionHelper.GetChildTypes(asm, baseType) : ReflectionHelper.GetChildTypes(baseType));
		if (array != null)
		{
			Array.Sort(array, this);
			Type[] array2 = array;
			foreach (Type type in array2)
			{
				ListViewItem listViewItem = new ListViewItem(new string[2]
				{
					type.Assembly.ManifestModule.Name,
					type.FullName
				});
				listViewItem.Tag = type;
				listView.Items.Add(listViewItem);
				if (_SelectedType != null && _SelectedType == type)
				{
					listViewItem.Checked = true;
				}
				if (_SelectedTypes != null && Array.IndexOf(_SelectedTypes, type) >= 0)
				{
					listViewItem.Checked = true;
				}
			}
		}
		else
		{
			MessageBox.Show("没有找到相应的子类型！", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
			if (!_MultiSelect)
			{
				if (listView.CheckedItems.Count > 0)
				{
					_SelectedType = listView.CheckedItems[0].Tag as Type;
				}
				return;
			}
			_SelectedTypes = new Type[listView.CheckedItems.Count];
			for (int i = 0; i < _SelectedTypes.Length; i++)
			{
				_SelectedTypes[i] = listView.CheckedItems[i].Tag as Type;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void btnSetNull_Click(object sender, EventArgs e)
	{
		_SelectedType = null;
		_SelectedTypes = new Type[0];
		foreach (ListViewItem checkedItem in listView.CheckedItems)
		{
			checkedItem.Checked = false;
		}
	}

	public int Compare(object x, object y)
	{
		if (x is Type && y is Type)
		{
			Type type = (Type)x;
			Type type2 = (Type)y;
			return type.FullName.CompareTo(type2.FullName);
		}
		return 0;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SunEyeVision.SourceCommon.UtilSpace.Reflection.ReflectionExplore));
		this.pnlFunc = new System.Windows.Forms.Panel();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnSetNull = new System.Windows.Forms.Button();
		this.btnOK = new System.Windows.Forms.Button();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.pnlMain = new System.Windows.Forms.Panel();
		this.listView = new System.Windows.Forms.ListView();
		this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
		this.pnlTop = new System.Windows.Forms.Panel();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.btnFind = new System.Windows.Forms.Button();
		this.cmbType = new System.Windows.Forms.ComboBox();
		this.label2 = new System.Windows.Forms.Label();
		this.cmbAsm = new System.Windows.Forms.ComboBox();
		this.label1 = new System.Windows.Forms.Label();
		this.pnlFunc.SuspendLayout();
		this.pnlMain.SuspendLayout();
		this.pnlTop.SuspendLayout();
		base.SuspendLayout();
		this.pnlFunc.Controls.Add(this.btnCancel);
		this.pnlFunc.Controls.Add(this.btnSetNull);
		this.pnlFunc.Controls.Add(this.btnOK);
		this.pnlFunc.Controls.Add(this.groupBox1);
		resources.ApplyResources(this.pnlFunc, "pnlFunc");
		this.pnlFunc.Name = "pnlFunc";
		resources.ApplyResources(this.btnCancel, "btnCancel");
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.btnSetNull, "btnSetNull");
		this.btnSetNull.Name = "btnSetNull";
		this.btnSetNull.UseVisualStyleBackColor = true;
		this.btnSetNull.Click += new System.EventHandler(this.btnSetNull_Click);
		resources.ApplyResources(this.btnOK, "btnOK");
		this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.btnOK.Name = "btnOK";
		this.btnOK.UseVisualStyleBackColor = true;
		this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
		resources.ApplyResources(this.groupBox1, "groupBox1");
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.TabStop = false;
		this.pnlMain.Controls.Add(this.listView);
		this.pnlMain.Controls.Add(this.pnlTop);
		resources.ApplyResources(this.pnlMain, "pnlMain");
		this.pnlMain.Name = "pnlMain";
		this.listView.CheckBoxes = true;
		this.listView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this.columnHeader1, this.columnHeader2 });
		resources.ApplyResources(this.listView, "listView");
		this.listView.FullRowSelect = true;
		this.listView.GridLines = true;
		this.listView.HideSelection = false;
		this.listView.MultiSelect = false;
		this.listView.Name = "listView";
		this.listView.UseCompatibleStateImageBehavior = false;
		this.listView.View = System.Windows.Forms.View.Details;
		this.listView.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.listView_ItemChecked);
		resources.ApplyResources(this.columnHeader1, "columnHeader1");
		resources.ApplyResources(this.columnHeader2, "columnHeader2");
		this.pnlTop.Controls.Add(this.groupBox2);
		this.pnlTop.Controls.Add(this.btnFind);
		this.pnlTop.Controls.Add(this.cmbType);
		this.pnlTop.Controls.Add(this.label2);
		this.pnlTop.Controls.Add(this.cmbAsm);
		this.pnlTop.Controls.Add(this.label1);
		resources.ApplyResources(this.pnlTop, "pnlTop");
		this.pnlTop.Name = "pnlTop";
		resources.ApplyResources(this.groupBox2, "groupBox2");
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.TabStop = false;
		resources.ApplyResources(this.btnFind, "btnFind");
		this.btnFind.Name = "btnFind";
		this.btnFind.UseVisualStyleBackColor = true;
		this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
		this.cmbType.FormattingEnabled = true;
		resources.ApplyResources(this.cmbType, "cmbType");
		this.cmbType.Name = "cmbType";
		this.cmbType.Sorted = true;
		this.cmbType.SelectedIndexChanged += new System.EventHandler(this.cmbType_SelectedIndexChanged);
		resources.ApplyResources(this.label2, "label2");
		this.label2.Name = "label2";
		this.cmbAsm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbAsm.FormattingEnabled = true;
		resources.ApplyResources(this.cmbAsm, "cmbAsm");
		this.cmbAsm.Name = "cmbAsm";
		this.cmbAsm.Sorted = true;
		this.cmbAsm.SelectedIndexChanged += new System.EventHandler(this.cmbAsm_SelectedIndexChanged);
		resources.ApplyResources(this.label1, "label1");
		this.label1.Name = "label1";
		base.AcceptButton = this.btnOK;
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.Controls.Add(this.pnlMain);
		base.Controls.Add(this.pnlFunc);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ReflectionExplore";
		this.pnlFunc.ResumeLayout(false);
		this.pnlMain.ResumeLayout(false);
		this.pnlTop.ResumeLayout(false);
		this.pnlTop.PerformLayout();
		base.ResumeLayout(false);
	}
}
