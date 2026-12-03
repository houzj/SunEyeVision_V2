namespace SunEyeVision.SourceCommon.Shell.Shell.Interop;

public static class COMErrorCodes
{
	public static readonly HRESULT S_OK = (HRESULT)0;

	public static readonly HRESULT S_FALSE = (HRESULT)1;

	public static readonly HRESULT E_OUTOFMEMORY = (HRESULT)2147942414u;

	public static readonly HRESULT E_INVALIDARG = (HRESULT)2147942487u;

	public static readonly HRESULT E_NOINTERFACE = (HRESULT)2147500034u;

	public static readonly HRESULT E_FAIL = (HRESULT)2147500037u;

	public static readonly HRESULT TYPE_E_ELEMENTNOTFOUND = (HRESULT)2147647531u;

	public static readonly HRESULT MK_E_NOOBJECT = (HRESULT)2147746277u;

	public static readonly HRESULT STG_E_ACCESSDENIED = (HRESULT)2147680261u;

	public static readonly HRESULT Cancelled = HRESULT.MakeHRESULT(HRESULT.Severity.SEVERITY_ERROR, HRESULT.Facility.FACILITY_WIN32, 1223);

	public static readonly HRESULT ResourceInUse = HRESULT.MakeHRESULT(HRESULT.Severity.SEVERITY_ERROR, HRESULT.Facility.FACILITY_WIN32, 170);
}
