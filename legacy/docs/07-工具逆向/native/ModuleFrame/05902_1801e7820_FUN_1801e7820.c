
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1801e7820(longlong *param_1)

{
  longlong lVar1;
  int iVar2;
  longlong lVar3;
  undefined1 auStack_48 [32];
  longlong local_28;
  ushort local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  lVar3 = ((longlong)(int)param_1[1] + 500000) / 1000000 + *param_1 * 1000;
  _ftime64_s(&local_28);
  lVar1 = local_28 * 1000 + (ulonglong)local_20;
  if (lVar3 <= lVar1) {
    return 0;
  }
  iVar2 = (int)lVar3 - (int)lVar1;
  if (iVar2 == -1) {
    return -2;
  }
  return iVar2;
}

