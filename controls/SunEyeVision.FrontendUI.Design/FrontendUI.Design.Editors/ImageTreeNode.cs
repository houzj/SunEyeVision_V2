using System;
using System.Drawing;
using System.Windows.Forms;
using SunEyeVision.Frontend.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class ImageTreeNode : TreeNode, IDisposable
{
	private Image _image;

	private bool _mdispose;

	private bool _mChecked;

	public Image Image
	{
		get
		{
			return _image;
		}
		set
		{
			_image = value;
		}
	}

	public bool IsChecked
	{
		get
		{
			return _mChecked;
		}
		set
		{
			if (ShowCheckBox)
			{
				bool mChecked = _mChecked;
				_mChecked = value;
				bool mChecked2 = _mChecked;
				if (mChecked2 != mChecked && CheckedChanged != null)
				{
					CheckedChangeEventArgs e = new CheckedChangeEventArgs(mChecked, mChecked2);
					CheckedChanged(this, e);
				}
			}
			else
			{
				_mChecked = false;
			}
		}
	}

	public bool ShowCheckBox { get; set; }

	public event EventHandler<CheckedChangeEventArgs> CheckedChanged;

	~ImageTreeNode()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!_mdispose)
		{
			if (_image != null)
			{
				_image.Dispose();
			}
			this.RemoveEvents();
			_mdispose = true;
		}
	}
}
