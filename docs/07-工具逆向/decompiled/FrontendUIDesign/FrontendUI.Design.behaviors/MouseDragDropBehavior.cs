using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interactivity;
using System.Windows.Media;

namespace FrontendUI.Design.behaviors;

public class MouseDragDropBehavior : Behavior<FrameworkElement>
{
	public delegate bool CheckDragOverDataValid(object sender);

	private bool _bIsPress = false;

	private Stopwatch _sw = new Stopwatch();

	private int _nMoveTime = 100;

	public Brush DragOverColor { get; set; }

	public Brush NormalColor { get; set; }

	public int DragMoveTime
	{
		get
		{
			return _nMoveTime;
		}
		set
		{
			_nMoveTime = value;
		}
	}

	public event CheckDragOverDataValid IsDragOverDataValid;

	public event MouseEventHandler DragMoveBegin;

	public event DragEventHandler DragMoveEnd;

	public event DragEventHandler DragMoveOver;

	public event DragEventHandler DragMoveLeave;

	public event DragEventHandler DragMoveEnter;

	protected override void OnAttached()
	{
		((Behavior)this).OnAttached();
		if (base.AssociatedObject != null)
		{
			base.AssociatedObject.AllowDrop = true;
			base.AssociatedObject.PreviewMouseLeftButtonDown += AssociatedObject_MouseLButtonDown;
			base.AssociatedObject.PreviewMouseLeftButtonUp += AssociatedObject_MouseLButtonUp;
			base.AssociatedObject.PreviewMouseMove += AssociatedObject_MouseMove;
			base.AssociatedObject.Drop += AssociatedObject_Drop;
			base.AssociatedObject.DragOver += AssociatedObject_DragOver;
			base.AssociatedObject.DragEnter += AssociatedObject_DragEnter;
			base.AssociatedObject.DragLeave += AssociatedObject_DragLeave;
		}
	}

	private void AssociatedObject_MouseLButtonDown(object sender, MouseButtonEventArgs e)
	{
		_bIsPress = true;
		_sw.Restart();
	}

	private void AssociatedObject_MouseLButtonUp(object sender, MouseButtonEventArgs e)
	{
		_bIsPress = false;
		_sw.Stop();
	}

	private void AssociatedObject_MouseMove(object sender, MouseEventArgs e)
	{
		if (_bIsPress && _sw.ElapsedMilliseconds >= _nMoveTime)
		{
			_sw.Stop();
			if (DragMoveBegin != null)
			{
				DragMoveBegin(sender, e);
			}
			_bIsPress = false;
		}
	}

	private void setBdColor(Brush color)
	{
		if (color != null)
		{
			if (base.AssociatedObject is Panel)
			{
				(base.AssociatedObject as Panel).Background = color;
			}
			else if (base.AssociatedObject is Border)
			{
				(base.AssociatedObject as Border).Background = color;
			}
		}
	}

	private bool OnCheckDragOverDataValid(object sender)
	{
		if (IsDragOverDataValid != null)
		{
			return IsDragOverDataValid(sender);
		}
		return true;
	}

	private void AssociatedObject_Drop(object sender, DragEventArgs e)
	{
		if (DragMoveEnd != null && OnCheckDragOverDataValid(sender))
		{
			DragMoveEnd(sender, e);
			setBdColor(NormalColor);
		}
	}

	private void AssociatedObject_DragOver(object sender, DragEventArgs e)
	{
		if (OnCheckDragOverDataValid(sender))
		{
			setBdColor(DragOverColor);
		}
		if (DragMoveOver != null)
		{
			DragMoveOver(sender, e);
		}
	}

	private void AssociatedObject_DragLeave(object sender, DragEventArgs e)
	{
		setBdColor(NormalColor);
		if (DragMoveLeave != null)
		{
			DragMoveLeave(sender, e);
		}
	}

	private void AssociatedObject_DragEnter(object sender, DragEventArgs e)
	{
		setBdColor(NormalColor);
		if (DragMoveEnter != null)
		{
			DragMoveEnter(sender, e);
		}
	}

	public static void DragEndToChangePos<T>(T dragData, T dstData, ObservableCollection<T> listData) where T : class
	{
		if (dstData != null && listData != null)
		{
			int num = listData.IndexOf(dragData);
			int num2 = listData.IndexOf(dstData);
			if (num != -1 && num2 != -1 && num != num2)
			{
				listData.Move(num, num2);
			}
		}
	}

	public static void DragEndToChangePos<T>(object sender, DragEventArgs e, ObservableCollection<T> listData) where T : class
	{
		if (e != null && e.Data != null && e.Data.GetData(typeof(T)) is T dragData)
		{
			T dstData = (sender as FrameworkElement)?.DataContext as T;
			DragEndToChangePos(dragData, dstData, listData);
		}
	}

	protected override void OnDetaching()
	{
		((Behavior)this).OnDetaching();
		if (base.AssociatedObject != null)
		{
			base.AssociatedObject.PreviewMouseLeftButtonDown -= AssociatedObject_MouseLButtonDown;
			base.AssociatedObject.PreviewMouseLeftButtonUp -= AssociatedObject_MouseLButtonUp;
			base.AssociatedObject.PreviewMouseMove -= AssociatedObject_MouseMove;
			base.AssociatedObject.Drop -= AssociatedObject_Drop;
			base.AssociatedObject.DragOver -= AssociatedObject_DragOver;
			base.AssociatedObject.DragEnter -= AssociatedObject_DragEnter;
			base.AssociatedObject.DragLeave -= AssociatedObject_DragLeave;
		}
	}
}
