using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SunEyeVision.SourceCommon.UtilSpace;

public class GradientFilledButton : Control
{
	private IContainer components = null;

	private GradientFill.FillDirection fillDirectionValue;

	private Color startColorValue = Color.Red;

	private Color endColorValue = Color.Blue;

	private int startOffsetValue;

	private int endOffsetValue;

	private Bitmap bmDoubleBuffer;

	private Point lastCursorCoordinates;

	private bool bGotKeyDown = false;

	public GradientFill.FillDirection FillDirection
	{
		get
		{
			return fillDirectionValue;
		}
		set
		{
			fillDirectionValue = value;
			Invalidate();
		}
	}

	public Color StartColor
	{
		get
		{
			return startColorValue;
		}
		set
		{
			startColorValue = value;
			Invalidate();
		}
	}

	public Color EndColor
	{
		get
		{
			return endColorValue;
		}
		set
		{
			endColorValue = value;
			Invalidate();
		}
	}

	public int StartOffset
	{
		get
		{
			return startOffsetValue;
		}
		set
		{
			startOffsetValue = value;
			Invalidate();
		}
	}

	public int EndOffset
	{
		get
		{
			return endOffsetValue;
		}
		set
		{
			endOffsetValue = value;
			Invalidate();
		}
	}

	private Bitmap DoubleBufferImage
	{
		get
		{
			if (bmDoubleBuffer == null)
			{
				bmDoubleBuffer = new Bitmap(ClientSize.Width, ClientSize.Height);
			}
			return bmDoubleBuffer;
		}
		set
		{
			if (bmDoubleBuffer != null)
			{
				bmDoubleBuffer.Dispose();
			}
			bmDoubleBuffer = value;
		}
	}

	public GradientFilledButton()
	{
		components = new Container();
		Font = new Font(Font.Name, Font.Size, FontStyle.Bold);
	}

	protected override void OnResize(EventArgs e)
	{
		DoubleBufferImage = new Bitmap(ClientSize.Width, ClientSize.Height);
		base.OnResize(e);
	}

	protected override void OnGotFocus(EventArgs e)
	{
		base.OnGotFocus(e);
		Invalidate();
	}

	protected override void OnLostFocus(EventArgs e)
	{
		base.OnLostFocus(e);
		Invalidate();
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		if (Capture)
		{
			Point pt = new Point(e.X, e.Y);
			if (ClientRectangle.Contains(pt) != ClientRectangle.Contains(lastCursorCoordinates))
			{
				DrawButton(ClientRectangle.Contains(pt));
			}
			lastCursorCoordinates = pt;
		}
		base.OnMouseMove(e);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			Capture = true;
			Focus();
			DrawButton(pressed: true);
		}
		base.OnMouseDown(e);
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		Capture = false;
		DrawButton(pressed: false);
		base.OnMouseUp(e);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		bGotKeyDown = true;
		switch (e.KeyCode)
		{
		case Keys.Return:
		case Keys.Space:
			DrawButton(pressed: true);
			break;
		case Keys.Left:
		case Keys.Up:
			Parent.SelectNextControl(this, forward: false, tabStopOnly: false, nested: true, wrap: true);
			break;
		case Keys.Right:
		case Keys.Down:
			Parent.SelectNextControl(this, forward: true, tabStopOnly: false, nested: true, wrap: true);
			break;
		default:
			bGotKeyDown = false;
			base.OnKeyDown(e);
			break;
		}
	}

	protected override void OnKeyUp(KeyEventArgs e)
	{
		Keys keyCode = e.KeyCode;
		if (keyCode == Keys.Return || keyCode == Keys.Space)
		{
			if (bGotKeyDown)
			{
				DrawButton(pressed: false);
				OnClick(EventArgs.Empty);
				bGotKeyDown = false;
			}
		}
		else
		{
			base.OnKeyUp(e);
		}
	}

	protected override void OnPaintBackground(PaintEventArgs e)
	{
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		DrawButton(e.Graphics, Capture && ClientRectangle.Contains(lastCursorCoordinates));
	}

	private void DrawButton(bool pressed)
	{
		Graphics graphics = CreateGraphics();
		DrawButton(graphics, pressed);
		graphics.Dispose();
	}

	private void DrawButton(Graphics gr, bool pressed)
	{
		Graphics graphics = Graphics.FromImage(DoubleBufferImage);
		StringFormat stringFormat = null;
		try
		{
			if (startOffsetValue > 0)
			{
				if (fillDirectionValue == GradientFill.FillDirection.LeftToRight)
				{
					graphics.FillRectangle(new SolidBrush(pressed ? EndColor : StartColor), 0, 0, startOffsetValue, Height);
				}
				else
				{
					graphics.FillRectangle(new SolidBrush(pressed ? EndColor : StartColor), 0, 0, Width, startOffsetValue);
				}
			}
			Rectangle clientRectangle = ClientRectangle;
			if (fillDirectionValue == GradientFill.FillDirection.LeftToRight)
			{
				clientRectangle.X = startOffsetValue;
				clientRectangle.Width = clientRectangle.Width - startOffsetValue - endOffsetValue;
			}
			else
			{
				clientRectangle.Y = startOffsetValue;
				clientRectangle.Height = clientRectangle.Height - startOffsetValue - endOffsetValue;
			}
			GradientFill.Fill(graphics, clientRectangle, pressed ? endColorValue : startColorValue, pressed ? startColorValue : endColorValue, fillDirectionValue);
			if (endOffsetValue > 0)
			{
				if (fillDirectionValue == GradientFill.FillDirection.LeftToRight)
				{
					graphics.FillRectangle(new SolidBrush(pressed ? StartColor : EndColor), clientRectangle.X + clientRectangle.Width, 0, endOffsetValue, Height);
				}
				else
				{
					graphics.FillRectangle(new SolidBrush(pressed ? StartColor : EndColor), 0, clientRectangle.Y + clientRectangle.Height, Width, endOffsetValue);
				}
			}
			stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			graphics.DrawString(Text, Font, new SolidBrush(ForeColor), ClientRectangle, stringFormat);
			clientRectangle = ClientRectangle;
			clientRectangle.Width--;
			clientRectangle.Height--;
			Pen pen = new Pen(SystemColors.WindowFrame);
			graphics.DrawRectangle(pen, clientRectangle);
			gr.DrawImage(DoubleBufferImage, 0, 0);
		}
		catch
		{
		}
		finally
		{
			graphics.Dispose();
			stringFormat?.Dispose();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}
}
