
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18000fe00(undefined8 param_1,longlong param_2)

{
  int iVar1;
  longlong lVar2;
  undefined1 auStack_38 [32];
  undefined4 local_18;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_38;
  iVar1 = 0;
  local_18 = 0;
  if (0 < *(int *)(param_2 + 0x40)) {
    lVar2 = 8;
    do {
      FUN_18000fd30(param_1,*(undefined4 *)(*(longlong *)(param_2 + 0x48) + lVar2));
      iVar1 = iVar1 + 1;
      lVar2 = lVar2 + 4;
    } while (iVar1 < *(int *)(param_2 + 0x40));
  }
  return 0;
}

