
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801e6480(undefined8 param_1,HANDLE param_2)

{
  undefined1 auStack_508 [32];
  _CONTEXT local_4e8;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_508;
  local_4e8.ContextFlags = 0x100001;
  GetThreadContext(param_2,&local_4e8);
  local_4e8.Rip = (DWORD64)FUN_1801e6b00;
  SetThreadContext(param_2,&local_4e8);
  return 0;
}

