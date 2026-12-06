
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined2 * FUN_1800da690(undefined2 *param_1)

{
  BOOL BVar1;
  DWORD DVar2;
  longlong lVar3;
  undefined1 auStack_858 [32];
  undefined4 local_838;
  HMODULE local_830;
  undefined8 local_828;
  undefined2 *local_820;
  WCHAR local_818;
  undefined1 local_816 [2046];
  ulonglong local_18;
  
  local_828 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_858;
  lVar3 = 0;
  local_838 = 0;
  *(undefined8 *)(param_1 + 0xc) = 7;
  *(undefined8 *)(param_1 + 8) = 0;
  *param_1 = 0;
  local_820 = param_1;
  FUN_18003f2e0(param_1,&DAT_18021eee0,0);
  local_838 = 1;
  local_830 = (HMODULE)0x0;
  BVar1 = GetModuleHandleExW(6,(LPCWSTR)FUN_18008f4e0,&local_830);
  if (BVar1 != 0) {
    local_818 = L'\0';
    memset(local_816,0,0x7fe);
    DVar2 = GetModuleFileNameW(local_830,&local_818,0x400);
    if (DVar2 != 0) {
      if (local_818 != L'\0') {
        lVar3 = -1;
        do {
          lVar3 = lVar3 + 1;
        } while (*(short *)(local_816 + lVar3 * 2 + -2) != 0);
      }
      FUN_18003f2e0(param_1,&local_818,lVar3);
    }
  }
  return param_1;
}

