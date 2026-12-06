
undefined8 FUN_1801e84e0(DWORD param_1,undefined8 param_2,ULONG_PTR *param_3)

{
  DWORD DVar1;
  BOOL BVar2;
  HANDLE hProcess;
  DWORD dwErrCode;
  ULONG_PTR local_res18;
  ULONG_PTR local_res20;
  
  dwErrCode = 0;
  if (param_3 == (ULONG_PTR *)0x0) {
    dwErrCode = 0xe;
  }
  else {
    if (param_1 == 0) {
      param_1 = GetCurrentProcessId();
    }
    hProcess = OpenProcess(0x400,0,param_1);
    if (hProcess == (HANDLE)0x0) {
      DVar1 = GetLastError();
      dwErrCode = 3;
      if (DVar1 == 5) {
        dwErrCode = 1;
      }
    }
    else {
      BVar2 = GetProcessAffinityMask(hProcess,&local_res18,&local_res20);
      if (BVar2 == 0) {
        dwErrCode = 0xb;
      }
      else {
        *param_3 = local_res18;
      }
    }
    CloseHandle(hProcess);
    if (dwErrCode == 0) {
      return 0;
    }
  }
  _set_errno(dwErrCode);
  SetLastError(dwErrCode);
  return 0xffffffff;
}

