using System;
using System.Collections;
using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

public sealed class LogicalThreadContextStack : IFixingRequired
{
	private sealed class StackFrame
	{
		private readonly string m_message;

		private readonly StackFrame m_parent;

		private string m_fullMessage;

		internal string Message => m_message;

		internal string FullMessage
		{
			get
			{
				if (m_fullMessage == null && m_parent != null)
				{
					m_fullMessage = m_parent.FullMessage + " " + m_message;
				}
				return m_fullMessage;
			}
		}

		internal StackFrame(string message, StackFrame parent)
		{
			m_message = message;
			m_parent = parent;
			if (parent == null)
			{
				m_fullMessage = message;
			}
		}
	}

	private struct AutoPopStackFrame : IDisposable
	{
		private int m_frameDepth;

		private LogicalThreadContextStack m_logicalThreadContextStack;

		internal AutoPopStackFrame(LogicalThreadContextStack logicalThreadContextStack, int frameDepth)
		{
			m_frameDepth = frameDepth;
			m_logicalThreadContextStack = logicalThreadContextStack;
		}

		public void Dispose()
		{
			if (m_frameDepth >= 0 && m_logicalThreadContextStack.m_stack != null)
			{
				Stack stack = new Stack(new Stack(m_logicalThreadContextStack.m_stack));
				while (stack.Count > m_frameDepth)
				{
					stack.Pop();
				}
				LogicalThreadContextStack logicalThreadContextStack = new LogicalThreadContextStack(m_logicalThreadContextStack.m_propertyKey, m_logicalThreadContextStack.m_registerNew);
				logicalThreadContextStack.m_stack = stack;
				m_logicalThreadContextStack.m_registerNew(m_logicalThreadContextStack.m_propertyKey, logicalThreadContextStack);
			}
		}
	}

	private Stack m_stack = new Stack();

	private string m_propertyKey;

	private TwoArgAction<string, LogicalThreadContextStack> m_registerNew;

	public int Count => m_stack.Count;

	internal Stack InternalStack
	{
		get
		{
			return m_stack;
		}
		set
		{
			m_stack = value;
		}
	}

	internal LogicalThreadContextStack(string propertyKey, TwoArgAction<string, LogicalThreadContextStack> registerNew)
	{
		m_propertyKey = propertyKey;
		m_registerNew = registerNew;
	}

	public void Clear()
	{
		m_registerNew(m_propertyKey, new LogicalThreadContextStack(m_propertyKey, m_registerNew));
	}

	public string Pop()
	{
		Stack stack = new Stack(new Stack(m_stack));
		string result = "";
		if (stack.Count > 0)
		{
			result = ((StackFrame)stack.Pop()).Message;
		}
		LogicalThreadContextStack logicalThreadContextStack = new LogicalThreadContextStack(m_propertyKey, m_registerNew);
		logicalThreadContextStack.m_stack = stack;
		m_registerNew(m_propertyKey, logicalThreadContextStack);
		return result;
	}

	public IDisposable Push(string message)
	{
		Stack stack = new Stack(new Stack(m_stack));
		stack.Push(new StackFrame(message, (stack.Count > 0) ? ((StackFrame)stack.Peek()) : null));
		LogicalThreadContextStack logicalThreadContextStack = new LogicalThreadContextStack(m_propertyKey, m_registerNew);
		logicalThreadContextStack.m_stack = stack;
		m_registerNew(m_propertyKey, logicalThreadContextStack);
		return new AutoPopStackFrame(logicalThreadContextStack, stack.Count - 1);
	}

	internal string GetFullMessage()
	{
		Stack stack = m_stack;
		if (stack.Count > 0)
		{
			return ((StackFrame)stack.Peek()).FullMessage;
		}
		return null;
	}

	public override string ToString()
	{
		return GetFullMessage();
	}

	object IFixingRequired.GetFixedObject()
	{
		return GetFullMessage();
	}
}
