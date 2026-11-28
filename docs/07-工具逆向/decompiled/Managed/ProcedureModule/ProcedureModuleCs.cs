using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using VM.Core;
using VM.PlatformSDKCS;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: AssemblyTitle("ProcedureModule")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("ProcedureModule")]
[assembly: AssemblyCopyright("Copyright ©  2021")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: Guid("4b9ac699-6c94-4e9f-907a-3312c4a49cb4")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.6.1", FrameworkDisplayName = ".NET Framework 4.6.1")]
[assembly: AssemblyVersion("1.0.0.0")]
namespace ProcedureModuleCs;

public class ProcedureModuleTool : VmProcedure
{
	private CModuleResultBase _result;

	public ProcedureModuleTool(object param)
		: base(param)
	{
		Init();
	}

	private void Init()
	{
		string text = "ModuRunTime";
		AddDefaultIOByType(GetOutputs(), "float", text, isVisiable: true);
	}

	private void AddDefaultIOByType(VmIOCollection vmCollection, string type, string name, bool isVisiable = false, bool isPrivate = false, bool visibleInResultTree = true)
	{
		if (vmCollection != null && !string.IsNullOrWhiteSpace(type) && !string.IsNullOrWhiteSpace(name) && vmCollection.GetIO(name) == null)
		{
			VmIO item = new VmIO
			{
				Name = name,
				Root = this,
				Parent = this,
				TypeName = type,
				CustomVisibleA = false,
				Visible = isVisiable,
				IsPrivate = isPrivate,
				VisibleInResultTree = visibleInResultTree
			};
			((Collection<VmIO>)(object)vmCollection).Add(item);
		}
	}
}
