using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace SunEyeVision.SourceCommon.UtilSpace.Security.UI;

public class CryptForm : Form
{
	private string fileName = string.Empty;

	private bool isSave = true;

	protected IXmlEncrypt XmlEncrypt = AesCryptHelper.GetInstance();

	private IContainer components = null;

	private MenuStrip ms;

	private ToolStripMenuItem tsmiFile;

	private ToolStripMenuItem tsmiOpen;

	private ToolStripMenuItem tsmiSaveEncrypt;

	private ToolStripSeparator toolStripSeparator1;

	private ToolStripMenuItem tsmiExit;

	private RichTextBox rchContent;

	private ContextMenuStrip cms;

	private ToolStripMenuItem tsmiCut;

	private ToolStripMenuItem tsmiCopy;

	private ToolStripMenuItem tsmiPaste;

	private ToolStripMenuItem tsmiDelete;

	private ToolStripSeparator toolStripSeparator2;

	private ToolStripMenuItem tsmiSelectAll;

	private ToolStripMenuItem tsmiUndo;

	private ToolStripSeparator toolStripSeparator3;

	private OpenFileDialog ofd;

	private SaveFileDialog sfd;

	private ToolStripMenuItem tsmiSaveAs;

	private ToolStripMenuItem tsmiOption;

	private ToolStripMenuItem tsmiEncryptCheck;

	public CryptForm()
	{
		InitializeComponent();
	}

	private void Open(string fileName)
	{
		this.fileName = fileName;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		xmlDocument.Load(fileName);
		DisplayXmlString("", append: false);
		for (int i = 0; i < xmlDocument.ChildNodes.Count; i++)
		{
			XmlNode xmlNode = xmlDocument.ChildNodes[i];
			if (xmlNode.Name == XmlEncrypt.NodeNameplate)
			{
				string strXml = XmlEncrypt.Decrypt(xmlNode.InnerText);
				DisplayXmlString(strXml, append: true);
			}
			else
			{
				DisplayXmlString(xmlNode.OuterXml, append: true);
			}
		}
		rchContent.ClearUndo();
		Text = fileName.Substring(fileName.LastIndexOf('\\') + 1) + " - AES加/解密工具";
	}

	private void DisplayXmlString(string strXml, bool append)
	{
		if (append)
		{
			rchContent.AppendText(strXml);
		}
		else
		{
			rchContent.Text = strXml;
		}
	}

	private void Save(bool needEncrypt)
	{
		if (fileName == string.Empty)
		{
			sfd.FileName = "xml文件.xml";
			sfd.Filter = "Xml文件 (*.xml)|*.xml";
			if (sfd.ShowDialog() == DialogResult.OK)
			{
				fileName = sfd.FileName;
			}
		}
		try
		{
			Save(fileName, needEncrypt);
			isSave = true;
		}
		catch (Exception ex)
		{
			MessageBox.Show("保存出错,详细:" + ex.Message, "系统提示");
		}
	}

	private void Save(string fileName, bool needEncrypt)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		xmlDocument.LoadXml(rchContent.Text);
		StringBuilder stringBuilder = new StringBuilder();
		string text = xmlDocument.OuterXml.Trim().Replace("\n", "\r\n");
		for (int i = 0; i < xmlDocument.ChildNodes.Count; i++)
		{
			XmlNode xmlNode = xmlDocument.ChildNodes[i];
			if (xmlNode.NodeType == XmlNodeType.XmlDeclaration)
			{
				stringBuilder.Append(xmlNode.OuterXml).Append("\r\n");
				text = text.Replace(xmlNode.OuterXml, "").Trim();
				break;
			}
		}
		if (stringBuilder.ToString().Length < 1)
		{
			stringBuilder.Append("<?xml version=\"1.0\" encoding=\"utf-8\" ?>\r\n");
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (needEncrypt)
			{
				stringBuilder.Append("<").Append(XmlEncrypt.NodeNameplate).Append(">")
					.Append("\r\n");
				stringBuilder.Append(AesCryptHelper.GetInstance().Encrypt(text)).Append("\r\n");
				stringBuilder.Append("</").Append(XmlEncrypt.NodeNameplate).Append(">")
					.Append("\r\n");
			}
			else
			{
				stringBuilder.Append(text).Append("\r\n");
			}
		}
		if (File.Exists(fileName))
		{
			File.Delete(fileName);
		}
		using TextWriter textWriter = File.CreateText(fileName);
		textWriter.Write(stringBuilder.ToString());
		textWriter.Flush();
	}

	private void tsmiOpen_Click(object sender, EventArgs e)
	{
		ofd.FileName = "Xml文件.xml";
		ofd.Filter = "Xml文件 (*.xml)|*.xml";
		if (ofd.ShowDialog() == DialogResult.OK)
		{
			try
			{
				Open(ofd.FileName);
			}
			catch
			{
				MessageBox.Show("所打开的Xml文件配置异常", "Error");
			}
		}
	}

	private void tsmiSave_Click(object sender, EventArgs e)
	{
		Save(tsmiEncryptCheck.Checked);
	}

	private void tsmiSaveAs_Click(object sender, EventArgs e)
	{
		sfd.FileName = "xml文件.xml";
		sfd.Filter = "Xml文件 (*.xml)|*.xml";
		if (sfd.ShowDialog() == DialogResult.OK)
		{
			try
			{
				Save(sfd.FileName, tsmiEncryptCheck.Checked);
			}
			catch (Exception ex)
			{
				MessageBox.Show("另存为出错,详细:" + ex.Message, "系统提示");
			}
		}
	}

	private void tsmiExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void rchContent_TextChanged(object sender, EventArgs e)
	{
		if (isSave)
		{
			isSave = false;
		}
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		if (isSave || string.IsNullOrEmpty(fileName))
		{
			return;
		}
		DialogResult dialogResult = MessageBox.Show("是否将现有的内容保存?", "系统提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (dialogResult == DialogResult.Yes)
		{
			try
			{
				Save(needEncrypt: true);
			}
			catch (Exception ex)
			{
				MessageBox.Show("保存出错,详细:" + ex.Message, "系统提示");
			}
		}
	}

	private void rchContent_MouseUp(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Right)
		{
			SetCmsEnable();
			cms.Show(rchContent, new Point(e.X, e.Y));
		}
		else if (cms.Visible)
		{
			cms.Hide();
		}
	}

	private void SetCmsEnable()
	{
		tsmiUndo.Enabled = rchContent.CanUndo;
		bool flag = string.IsNullOrEmpty(rchContent.SelectedText);
		tsmiCut.Enabled = !flag;
		tsmiCopy.Enabled = !flag;
		tsmiDelete.Enabled = !flag;
		tsmiSelectAll.Enabled = rchContent.SelectedText != rchContent.Text;
	}

	private void tsmiUndo_Click(object sender, EventArgs e)
	{
		rchContent.Undo();
	}

	private void tsmiCut_Click(object sender, EventArgs e)
	{
		rchContent.Cut();
	}

	private void tsmiCopy_Click(object sender, EventArgs e)
	{
		rchContent.Copy();
	}

	private void tsmiPaste_Click(object sender, EventArgs e)
	{
		rchContent.Paste();
	}

	private void tsmiDelete_Click(object sender, EventArgs e)
	{
		rchContent.SelectedText = string.Empty;
	}

	private void tsmiSelectAll_Click(object sender, EventArgs e)
	{
		rchContent.SelectAll();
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SunEyeVision.SourceCommon.UtilSpace.Security.UI.CryptForm));
		this.ms = new System.Windows.Forms.MenuStrip();
		this.tsmiFile = new System.Windows.Forms.ToolStripMenuItem();
		this.tsmiOpen = new System.Windows.Forms.ToolStripMenuItem();
		this.tsmiSaveEncrypt = new System.Windows.Forms.ToolStripMenuItem();
		this.tsmiSaveAs = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.tsmiExit = new System.Windows.Forms.ToolStripMenuItem();
		this.tsmiOption = new System.Windows.Forms.ToolStripMenuItem();
		this.tsmiEncryptCheck = new System.Windows.Forms.ToolStripMenuItem();
		this.rchContent = new System.Windows.Forms.RichTextBox();
		this.cms = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.tsmiUndo = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
		this.tsmiCut = new System.Windows.Forms.ToolStripMenuItem();
		this.tsmiCopy = new System.Windows.Forms.ToolStripMenuItem();
		this.tsmiPaste = new System.Windows.Forms.ToolStripMenuItem();
		this.tsmiDelete = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
		this.tsmiSelectAll = new System.Windows.Forms.ToolStripMenuItem();
		this.ofd = new System.Windows.Forms.OpenFileDialog();
		this.sfd = new System.Windows.Forms.SaveFileDialog();
		this.ms.SuspendLayout();
		this.cms.SuspendLayout();
		base.SuspendLayout();
		this.ms.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.tsmiFile, this.tsmiOption });
		this.ms.Location = new System.Drawing.Point(0, 0);
		this.ms.Name = "ms";
		this.ms.Size = new System.Drawing.Size(520, 24);
		this.ms.TabIndex = 0;
		this.ms.Text = "menuStrip1";
		this.tsmiFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.tsmiOpen, this.tsmiSaveEncrypt, this.tsmiSaveAs, this.toolStripSeparator1, this.tsmiExit });
		this.tsmiFile.Name = "tsmiFile";
		this.tsmiFile.Size = new System.Drawing.Size(59, 20);
		this.tsmiFile.Text = "文件(&F)";
		this.tsmiOpen.Name = "tsmiOpen";
		this.tsmiOpen.Size = new System.Drawing.Size(152, 22);
		this.tsmiOpen.Text = "打开(&O)";
		this.tsmiOpen.Click += new System.EventHandler(this.tsmiOpen_Click);
		this.tsmiSaveEncrypt.Name = "tsmiSaveEncrypt";
		this.tsmiSaveEncrypt.Size = new System.Drawing.Size(152, 22);
		this.tsmiSaveEncrypt.Text = "保存(&S)";
		this.tsmiSaveEncrypt.Click += new System.EventHandler(this.tsmiSave_Click);
		this.tsmiSaveAs.Name = "tsmiSaveAs";
		this.tsmiSaveAs.Size = new System.Drawing.Size(152, 22);
		this.tsmiSaveAs.Text = "另存为(&A)...";
		this.tsmiSaveAs.Click += new System.EventHandler(this.tsmiSaveAs_Click);
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new System.Drawing.Size(149, 6);
		this.tsmiExit.Name = "tsmiExit";
		this.tsmiExit.Size = new System.Drawing.Size(152, 22);
		this.tsmiExit.Text = "退出(&E)";
		this.tsmiExit.Click += new System.EventHandler(this.tsmiExit_Click);
		this.tsmiOption.CheckOnClick = true;
		this.tsmiOption.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.tsmiEncryptCheck });
		this.tsmiOption.Name = "tsmiOption";
		this.tsmiOption.Size = new System.Drawing.Size(59, 20);
		this.tsmiOption.Text = "选项(&O)";
		this.tsmiEncryptCheck.Checked = true;
		this.tsmiEncryptCheck.CheckOnClick = true;
		this.tsmiEncryptCheck.CheckState = System.Windows.Forms.CheckState.Checked;
		this.tsmiEncryptCheck.Name = "tsmiEncryptCheck";
		this.tsmiEncryptCheck.Size = new System.Drawing.Size(136, 22);
		this.tsmiEncryptCheck.Text = "密文保存(&E)";
		this.rchContent.Dock = System.Windows.Forms.DockStyle.Fill;
		this.rchContent.Font = new System.Drawing.Font("宋体", 11f);
		this.rchContent.Location = new System.Drawing.Point(0, 24);
		this.rchContent.Name = "rchContent";
		this.rchContent.Size = new System.Drawing.Size(520, 457);
		this.rchContent.TabIndex = 1;
		this.rchContent.Text = "";
		this.rchContent.MouseUp += new System.Windows.Forms.MouseEventHandler(this.rchContent_MouseUp);
		this.rchContent.TextChanged += new System.EventHandler(this.rchContent_TextChanged);
		this.cms.Items.AddRange(new System.Windows.Forms.ToolStripItem[8] { this.tsmiUndo, this.toolStripSeparator3, this.tsmiCut, this.tsmiCopy, this.tsmiPaste, this.tsmiDelete, this.toolStripSeparator2, this.tsmiSelectAll });
		this.cms.Name = "cms";
		this.cms.Size = new System.Drawing.Size(113, 148);
		this.tsmiUndo.Name = "tsmiUndo";
		this.tsmiUndo.Size = new System.Drawing.Size(112, 22);
		this.tsmiUndo.Text = "撤销(&U)";
		this.tsmiUndo.Click += new System.EventHandler(this.tsmiUndo_Click);
		this.toolStripSeparator3.Name = "toolStripSeparator3";
		this.toolStripSeparator3.Size = new System.Drawing.Size(109, 6);
		this.tsmiCut.Name = "tsmiCut";
		this.tsmiCut.Size = new System.Drawing.Size(112, 22);
		this.tsmiCut.Text = "剪切(&T)";
		this.tsmiCut.Click += new System.EventHandler(this.tsmiCut_Click);
		this.tsmiCopy.Name = "tsmiCopy";
		this.tsmiCopy.Size = new System.Drawing.Size(112, 22);
		this.tsmiCopy.Text = "复制(&C)";
		this.tsmiCopy.Click += new System.EventHandler(this.tsmiCopy_Click);
		this.tsmiPaste.Name = "tsmiPaste";
		this.tsmiPaste.Size = new System.Drawing.Size(112, 22);
		this.tsmiPaste.Text = "粘贴(&P)";
		this.tsmiPaste.Click += new System.EventHandler(this.tsmiPaste_Click);
		this.tsmiDelete.Name = "tsmiDelete";
		this.tsmiDelete.Size = new System.Drawing.Size(112, 22);
		this.tsmiDelete.Text = "删除(&D)";
		this.tsmiDelete.Click += new System.EventHandler(this.tsmiDelete_Click);
		this.toolStripSeparator2.Name = "toolStripSeparator2";
		this.toolStripSeparator2.Size = new System.Drawing.Size(109, 6);
		this.tsmiSelectAll.Name = "tsmiSelectAll";
		this.tsmiSelectAll.Size = new System.Drawing.Size(112, 22);
		this.tsmiSelectAll.Text = "全选(&A)";
		this.tsmiSelectAll.Click += new System.EventHandler(this.tsmiSelectAll_Click);
		this.ofd.FileName = "openFileDialog1";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(520, 481);
		base.Controls.Add(this.rchContent);
		base.Controls.Add(this.ms);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = this.ms;
		base.Name = "CryptForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "AES加/解密工具";
		this.ms.ResumeLayout(false);
		this.ms.PerformLayout();
		this.cms.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
