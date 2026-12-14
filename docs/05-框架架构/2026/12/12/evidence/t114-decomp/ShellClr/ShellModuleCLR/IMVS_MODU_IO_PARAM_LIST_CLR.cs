namespace ShellModuleCLR;

public class IMVS_MODU_IO_PARAM_LIST_CLR
{
	public IMVS_MODU_IO_PARAM_CLR[] ModuleParams { get; set; }

	public uint[] nReserved { get; set; }

	public uint ParamsNum => (uint)ModuleParams.Length;
}
