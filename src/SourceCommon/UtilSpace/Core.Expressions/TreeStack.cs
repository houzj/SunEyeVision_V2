namespace SunEyeVision.SourceCommon.UtilSpace.ExpEvalTS2;

public class TreeStack
{
	private ExpTreeNode[] data;

	private int top;

	public ExpTreeNode Top
	{
		get
		{
			if (top > 0)
			{
				return data[top - 1];
			}
			return null;
		}
		set
		{
			data[top - 1] = value;
		}
	}

	public bool IsEmpty()
	{
		if (top == 0)
		{
			return true;
		}
		return false;
	}

	public TreeStack(int size)
	{
		data = new ExpTreeNode[size];
		top = 0;
	}

	public void Push(ExpTreeNode f)
	{
		data[top++] = f;
	}

	public ExpTreeNode Pop()
	{
		if (top > 0)
		{
			return data[--top];
		}
		return null;
	}

	public void Clear()
	{
		top = 0;
	}
}
