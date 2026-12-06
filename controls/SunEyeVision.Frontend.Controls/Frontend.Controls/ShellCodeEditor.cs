using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Localization;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.CodeCompletion;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using ICSharpCode.AvalonEdit.Indentation;
using ICSharpCode.AvalonEdit.Indentation.CSharp;
using ICSharpCode.NRefactory;
using ICSharpCode.NRefactory.Editor;
using SunEyeVision.CodeCompletion;
using SunEyeVision.CodeCompletion.DataItems;

namespace SunEyeVision.Frontend.Controls;

public class ShellCodeEditor : CodeTextEditor
{
	private readonly MenuItem _addModule = new MenuItem
	{
		Header = AppLocalizationService.GetLang("添加模块名")
	};

	private List<CompletionData> completionDatas_Shell;

	private List<CompletionData> completionDatas_Shell_In = new List<CompletionData>();

	private List<CompletionData> completionDatas_Shell_Out = new List<CompletionData>();

	private bool _branchSet;

	private ObservableCollection<string> _modulenames;

	private int ReplaceLeft { get; set; }

	private int ReplaceRight { get; set; }

	public bool IsBranchSet
	{
		get
		{
			return _branchSet;
		}
		set
		{
			_branchSet = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("IsBranchSet"));
			}
		}
	}

	public ObservableCollection<string> ModuleNames
	{
		set
		{
			_modulenames = value;
			if (_modulenames == null)
			{
				return;
			}
			_modulenames.CollectionChanged += (object s, NotifyCollectionChangedEventArgs e) =>
			{
				switch (e.Action)
				{
				case NotifyCollectionChangedAction.Add:
				{
					foreach (object newItem in e.NewItems)
					{
						MenuItem menuItem2 = new MenuItem
						{
							Header = newItem.ToString()
						};
						_addModule.Items.Add(menuItem2);
						menuItem2.Click += MenuItem_Click;
					}
					break;
				}
				case NotifyCollectionChangedAction.Remove:
				{
					foreach (object oldItem in e.OldItems)
					{
						for (int i = 0; i < _addModule.Items.Count; i++)
						{
							MenuItem menuItem = _addModule.Items[i] as MenuItem;
							if (menuItem == null || menuItem.Header == null || !(menuItem.Header.ToString() != oldItem.ToString()))
							{
								if (menuItem != null)
								{
									menuItem.Click -= MenuItem_Click;
									menuItem.RemoveEvents();
								}
								_addModule.Items.RemoveAt(i);
								break;
							}
						}
						oldItem.RemoveEvents();
					}
					break;
				}
				}
			};
		}
	}

	public List<CompletionData> CompletionDatas_Shell
	{
		get
		{
			if (completionDatas_Shell == null)
			{
				completionDatas_Shell = new List<CompletionData>();
			}
			completionDatas_Shell.Clear();
			completionDatas_Shell.AddRange(completionDatas_Shell_In);
			completionDatas_Shell.AddRange(completionDatas_Shell_Out);
			return completionDatas_Shell;
		}
		set
		{
			completionDatas_Shell = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ShellCodeEditor()
	{
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected Obj, but got Unknown
		BeginAddVariable += ShellCodeEditor_BeginAddVariable;
		((TextEditor)this).TextArea.Caret.PositionChanged += Caret_PositionChanged;
		Completion = new CSharpCompletion();
		FwContextMenu fwContextMenu = new FwContextMenu
		{
			StaysOpen = true,
			Items = 
			{
				(object)new MenuItem
				{
					Header = "复制"
				},
				(object)new MenuItem
				{
					Header = "剪切"
				},
				(object)new MenuItem
				{
					Header = "粘贴"
				},
				(object)new MenuItem
				{
					Header = "撤销"
				},
				(object)new MenuItem
				{
					Header = "重做"
				},
				(object)new MenuItem
				{
					Header = "智能感知"
				}
			}
		};
		(fwContextMenu.Items[0] as MenuItem).Click += SevMenuItem_Click;
		(fwContextMenu.Items[1] as MenuItem).Click += SevMenuItem_Click;
		(fwContextMenu.Items[2] as MenuItem).Click += SevMenuItem_Click;
		(fwContextMenu.Items[3] as MenuItem).Click += SevMenuItem_Click;
		(fwContextMenu.Items[4] as MenuItem).Click += SevMenuItem_Click;
		(fwContextMenu.Items[5] as MenuItem).Click += SevMenuItem_Click;
		((FrameworkElement)(object)((TextEditor)this).TextArea).ContextMenu = fwContextMenu;
		((TextEditor)this).TextArea.IndentationStrategy = (IIndentationStrategy)new CSharpIndentationStrategy(((TextEditor)this).Options);
		((TextEditor)this).Encoding = Encoding.GetEncoding("GB2312");
	}

	private void SevMenuItem_Click(object sender, RoutedEventArgs e)
	{
		if (!(sender is MenuItem { Header: var header }))
		{
			return;
		}
		object obj = header;
		if (obj != null)
		{
			switch (obj as string)
			{
			case "复制":
				((TextEditor)this).Copy();
				break;
			case "剪切":
				((TextEditor)this).Cut();
				break;
			case "粘贴":
				((TextEditor)this).Paste();
				break;
			case "撤销":
				((TextEditor)this).Undo();
				break;
			case "重做":
				((TextEditor)this).Redo();
				break;
			case "智能感知":
				cmdCtrlSpace.Execute(new object(), (IInputElement)this);
				break;
			}
		}
	}

	private void Caret_PositionChanged(object sender, EventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		IsBranchSet = false;
		Caret caret = ((TextEditor)this).TextArea.Caret;
		TextViewPosition position = caret.Position;
		if (position.IsAtEndOfLine)
		{
			return;
		}
		position = caret.Position;
		ICSharpCode.AvalonEdit.Document.TextLocation location = position.Location;
		if (location.IsEmpty)
		{
			return;
		}
		int column = caret.Column;
		if (column <= 1)
		{
			return;
		}
		DocumentLine lineByNumber = ((TextEditor)this).TextArea.TextView.Document.GetLineByNumber(caret.Line);
		string text = ((TextEditor)this).TextArea.TextView.Document.GetText((ICSharpCode.AvalonEdit.Document.ISegment)(object)lineByNumber);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		try
		{
			string leftorg = text.Substring(0, column - 1);
			string rightorg = text.Substring(column - 1, text.Length - column + 1);
			VerifyBranchSet(leftorg, rightorg, column);
		}
		catch (Exception ex)
		{
			FwMessageBox.Show(ex.Message, MessageIcons.Error);
		}
	}

	private void ShellCodeEditor_BeginAddVariable(object sender, EventArgs e)
	{
		if (completionWindow == null)
		{
			return;
		}
		IList<ICompletionData> completionData = completionWindow.CompletionList.CompletionData;
		foreach (CompletionData item in CompletionDatas_Shell.OrderBy((CompletionData item) => item.Text))
		{
			int num = item.Description.IndexOf('.');
			string text = (string.IsNullOrWhiteSpace(CurrentClassName) ? "" : (CurrentClassName + "." + item.Text));
			if (!item.Description.EndsWith(item.Text))
			{
				item.Description += text;
			}
			completionData.Add((ICompletionData)(object)item);
		}
	}

	private void ReplaceLine(string param)
	{
		if (IsBranchSet)
		{
			DocumentLine lineByNumber = ((TextEditor)this).TextArea.TextView.Document.GetLineByNumber(((TextEditor)this).TextArea.Caret.Line);
			string text = ((TextEditor)this).TextArea.TextView.Document.GetText((ICSharpCode.AvalonEdit.Document.ISegment)(object)lineByNumber);
			string arg = text.Substring(0, ReplaceLeft);
			string text2 = text.Substring(ReplaceRight - 1, text.Length - ReplaceRight + 1);
			string text3 = $"{arg}\"{param}\"{text2}";
			((TextEditor)this).TextArea.Document.Replace((ICSharpCode.AvalonEdit.Document.ISegment)(object)lineByNumber, text3);
			Caret caret = ((TextEditor)this).TextArea.Caret;
			caret.Offset -= text2.Length;
		}
	}

	private void VerifyBranchSet(string leftorg, string rightorg, int column)
	{
		ReplaceLeft = 0;
		ReplaceRight = 0;
		string text = leftorg;
		int num = 0;
		if (text.Contains(" "))
		{
			num = text.LastIndexOf(" ", StringComparison.Ordinal) + 1;
		}
		text = text.Substring(num, text.Length - num);
		int num2 = text.IndexOf("Setbranch(", StringComparison.Ordinal);
		if (num2 < 0)
		{
			return;
		}
		if (num2 > 0)
		{
			num2 = text.LastIndexOf(";", StringComparison.Ordinal);
			if (num2 < 0)
			{
				return;
			}
			num = num + num2 + 1;
			text = leftorg.Substring(num, leftorg.Length - num);
			num2 = text.IndexOf("Setbranch(", StringComparison.Ordinal);
			if (num2 != 0)
			{
				return;
			}
		}
		num += "Setbranch(".Length;
		int num3 = rightorg.LastIndexOf(")", StringComparison.Ordinal);
		if (num3 >= 0)
		{
			ReplaceRight = column + num3;
			ReplaceLeft = num;
			IsBranchSet = true;
		}
	}

	public void MenuItem_Click(object sender, RoutedEventArgs e)
	{
		if (sender is MenuItem { Header: not null } menuItem)
		{
			ReplaceLine(menuItem.Header.ToString());
		}
	}
}
