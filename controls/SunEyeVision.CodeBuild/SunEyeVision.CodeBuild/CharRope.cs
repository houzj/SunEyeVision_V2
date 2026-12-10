using System;
using System.IO;

namespace SunEyeVision.CodeBuild;

public static class CharRope
{
	public static string ToString(this Rope<char> rope, int startIndex, int length)
	{
		if (rope == null)
		{
			throw new ArgumentNullException("rope");
		}
		if (length == 0)
		{
			return string.Empty;
		}
		char[] array = new char[length];
		rope.CopyTo(startIndex, array, 0, length);
		return new string(array);
	}

	private static void FillNode(RopeNode<char> node, string text, int start)
	{
		if (node.contents != null)
		{
			text.CopyTo(start, node.contents, 0, node.length);
			return;
		}
		FillNode(node.left, text, start);
		FillNode(node.right, text, start + node.left.length);
	}

	internal static void WriteTo(this RopeNode<char> node, int index, TextWriter output, int count)
	{
		if (node.height == 0)
		{
			if (node.contents == null)
			{
				node.GetContentNode().WriteTo(index, output, count);
			}
			else
			{
				output.Write(node.contents, index, count);
			}
		}
		else if (index + count <= node.left.length)
		{
			node.left.WriteTo(index, output, count);
		}
		else if (index >= node.left.length)
		{
			node.right.WriteTo(index - node.left.length, output, count);
		}
		else
		{
			int num = node.left.length - index;
			node.left.WriteTo(index, output, num);
			node.right.WriteTo(0, output, count - num);
		}
	}
}
