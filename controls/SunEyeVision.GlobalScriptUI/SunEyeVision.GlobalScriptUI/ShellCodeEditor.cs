using TextLocation = ICSharpCode.AvalonEdit.Document.TextLocation;
using ISegment = ICSharpCode.AvalonEdit.Document.ISegment;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using ICSharpCode.AvalonEdit.Indentation;
using ICSharpCode.AvalonEdit.Indentation.CSharp;
using ICSharpCode.NRefactory;
using ICSharpCode.NRefactory.Editor;
using SunEyeVision.CodeCompletion;
using SunEyeVision.Controls;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.GlobalScriptUI;

public class ShellCodeEditor : CodeTextEditor
{
	private bool _branchSet;

	private string curAssemblyPath = "";

	private List<Assembly> objListAssembly = null;

	private List<string> objListAssmblyName = null;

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

	public string CurAssemblyPath
	{
		get
		{
			if (string.IsNullOrEmpty(curAssemblyPath))
			{
				string location = Assembly.GetExecutingAssembly().Location;
				curAssemblyPath = location.Substring(0, location.LastIndexOf('\\') + 1);
			}
			return curAssemblyPath;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void UnEnable()
	{
		((UIElement)(object)((TextEditor)this).TextArea).IsEnabled = false;
		((UIElement)(object)this).MouseMove -= ShellCodeEditor_MouseMove;
		((UIElement)(object)this).MouseMove += ShellCodeEditor_MouseMove;
	}

	public void Enable()
	{
		((UIElement)(object)((TextEditor)this).TextArea).IsEnabled = true;
		((UIElement)(object)this).MouseMove -= ShellCodeEditor_MouseMove;
	}

	private void ShellCodeEditor_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		((FrameworkElement)(object)this).Cursor = System.Windows.Input.Cursors.No;
	}

	public ShellCodeEditor()
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		((TextEditor)this).TextArea.Caret.PositionChanged += Caret_PositionChanged;
		List<Assembly> assemblies = GetAssemblies();
		Completion = new CSharpCompletion(assemblies);
		SevContextMenu contextMenu = new SevContextMenu
		{
			StaysOpen = true,
			Items = 
			{
				(object)new System.Windows.Controls.MenuItem
				{
					Command = ApplicationCommands.Copy
				},
				(object)new System.Windows.Controls.MenuItem
				{
					Command = ApplicationCommands.Cut
				},
				(object)new System.Windows.Controls.MenuItem
				{
					Command = ApplicationCommands.Paste
				},
				(object)new System.Windows.Controls.MenuItem
				{
					Command = ApplicationCommands.Undo
				},
				(object)new System.Windows.Controls.MenuItem
				{
					Command = ApplicationCommands.Redo
				},
				(object)new System.Windows.Controls.MenuItem
				{
					Command = cmdCtrlSpace,
					Header = LanguageHelper.GetLang("智能感知")
				}
			}
		};
		((FrameworkElement)(object)((TextEditor)this).TextArea).ContextMenu = contextMenu;
		((TextEditor)this).TextArea.IndentationStrategy = (IIndentationStrategy)new CSharpIndentationStrategy(((TextEditor)this).Options);
	}

	public bool UpdateAssembile(ShellRefrences[] assembilesName)
	{
		try
		{
			if (assembilesName == null || assembilesName.Length < 1)
			{
				return false;
			}
			List<Assembly> list = new List<Assembly>();
			for (int i = 0; i < assembilesName.Length; i++)
			{
				if (!string.IsNullOrEmpty(assembilesName[i].Name))
				{
					Assembly item = Assembly.LoadFrom(assembilesName[i].FullName());
					list.Add(item);
				}
			}
			Completion = new CSharpCompletion(list);
		}
		catch (Exception)
		{
		}
		return true;
	}

	public string SetListAssembly(List<ShellRefrences> assembilesName, bool isCompare = true)
	{
		string text = string.Empty;
		if (assembilesName == null || assembilesName.Count < 1)
		{
			return text;
		}
		if (objListAssembly == null)
		{
			objListAssembly = new List<Assembly>();
		}
		if (isCompare)
		{
			IEnumerable<string> source = from a in objListAssmblyName
				join b in assembilesName on a equals b.Name
				select a;
			if (objListAssmblyName.Count == assembilesName.Count && source.Count() == assembilesName.Count)
			{
				return text;
			}
		}
		objListAssembly.Clear();
		objListAssmblyName.Clear();
		List<string> list = new List<string>();
		for (int num = 0; num < assembilesName.Count; num++)
		{
			if (string.IsNullOrEmpty(assembilesName[num].Name))
			{
				continue;
			}
			bool flag = false;
			string text2 = assembilesName[num].FullName();
			if (assembilesName[num].refrencesType == RefrencesType.GlobalScriptCustom)
			{
				if (File.Exists(text2))
				{
					list.Add(text2);
				}
				else
				{
					text = text + assembilesName[num].Name + "\r\n";
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				Assembly item = Assembly.LoadFrom(text2);
				objListAssembly.Add(item);
			}
			objListAssmblyName.Add(assembilesName[num].Name);
		}
		Completion = new CSharpCompletion(objListAssembly);
		AddAssemblyTask(list);
		return text;
	}

	private void AddAssemblyTask(List<string> assemblyName)
	{
		// .NET Core 起 Delegate.BeginInvoke 不再支持（PlatformNotSupportedException），改用 Task.Run。
		System.Threading.Tasks.Task.Run(() =>
		{
			Parallel.For(0, assemblyName.Count, (int i) =>
			{
				Completion.AddAssembly(assemblyName[i]);
			});
		});
	}

	public List<Assembly> GetAssemblies()
	{
		if (objListAssembly != null && objListAssembly.Count > 0)
		{
			return objListAssembly;
		}
		if (objListAssembly == null)
		{
			objListAssembly = new List<Assembly>();
		}
		objListAssembly.Clear();
		objListAssembly = new List<Assembly>
		{
			typeof(object).Assembly,
			typeof(Uri).Assembly,
			typeof(Enumerable).Assembly,
			typeof(System.Windows.Forms.MessageBox).Assembly
		};
		// 原厂把脚本可引用程序集放在安装目录的 GlobalScript\ 子目录，文件名为厂商程序集名
		// （VM.GlobalScript.Methods.dll / iMVS-6000PlatformSDKCS.dll / VM.Core.dll / VMControls.*.dll）。
		// 本产品按命名中立规则统一为 SunEyeVision.* 并平铺在程序目录，故按中性程序集名从程序目录加载，
		// 脚本能引用的类型集合不变。
		string productDir = CurrentPathHelper.Instance.GetCurrentPath();
		LoadAssembly(Path.Combine(productDir, "SunEyeVision.GlobalScript.dll"), "SunEyeVision.GlobalScript");
		LoadAssembly(Path.Combine(productDir, "SunEyeVision.PlatformSDKCS.dll"), "SunEyeVision.PlatformSDKCS");
		LoadAssembly(Path.Combine(productDir, "Newtonsoft.Json.dll"), "Newtonsoft.Json");
		LoadAssembly(Path.Combine(productDir, "SunEyeVision.Core.dll"), "SunEyeVision.Core");
		objListAssembly.Add(typeof(SevInterfaceManager).Assembly);
		LoadAssembly(Path.Combine(productDir, "SunEyeVision.Controls.BaseInterface.dll"), "SunEyeVision.Controls.BaseInterface");
		LoadAssembly(Path.Combine(productDir, "SunEyeVision.Controls.Interface.dll"), "SunEyeVision.Controls.Interface");
		if (objListAssmblyName == null)
		{
			objListAssmblyName = new List<string>();
		}
		objListAssmblyName.Clear();
		objListAssembly.ForEach((Assembly x) =>
		{
			objListAssmblyName.Add(x.FullName.Substring(0, x.FullName.IndexOf(",")) + ".dll");
		});
		return objListAssembly;
	}

	private void LoadAssembly(string assemblyPath, string assemblyName = null)
	{
		Assembly assembly = null;
		if (!string.IsNullOrEmpty(assemblyName))
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			assembly = assemblies.FirstOrDefault((Assembly x) => x.GetName().Name == assemblyName);
		}
		if (assembly != null)
		{
			objListAssembly.Add(assembly);
			return;
		}
		Assembly item = Assembly.LoadFrom(assemblyPath);
		objListAssembly.Add(item);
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
		TextLocation location = position.Location;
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
		string text = ((TextEditor)this).TextArea.TextView.Document.GetText((ISegment)(object)lineByNumber);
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
			SevMessageBox.Show(ex.Message, MessageIcons.Error);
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
		if (sender is System.Windows.Controls.MenuItem { Header: not null } menuItem)
		{
			ReplaceLine(menuItem.Header.ToString());
		}
	}

	private void ReplaceLine(string param)
	{
		if (IsBranchSet)
		{
			DocumentLine lineByNumber = ((TextEditor)this).TextArea.TextView.Document.GetLineByNumber(((TextEditor)this).TextArea.Caret.Line);
			string text = ((TextEditor)this).TextArea.TextView.Document.GetText((ISegment)(object)lineByNumber);
			string arg = text.Substring(0, ReplaceLeft);
			string text2 = text.Substring(ReplaceRight - 1, text.Length - ReplaceRight + 1);
			string text3 = $"{arg}\"{param}\"{text2}";
			((TextEditor)this).TextArea.Document.Replace((ISegment)(object)lineByNumber, text3);
			Caret caret = ((TextEditor)this).TextArea.Caret;
			caret.Offset -= text2.Length;
		}
	}
}
