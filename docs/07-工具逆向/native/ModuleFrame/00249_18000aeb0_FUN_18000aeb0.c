
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18000aeb0(longlong param_1)

{
  char cVar1;
  int iVar2;
  longlong lVar3;
  undefined1 auStack_38 [32];
  undefined4 local_18;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_38;
  local_18 = 0;
  if (((byte)*(undefined4 *)(param_1 + 0x10) & 3) != 3) {
    return 0;
  }
  iVar2 = *(int *)(param_1 + 0x58) + -1;
  lVar3 = (longlong)iVar2;
  if (-1 < iVar2) {
    do {
      cVar1 = (**(code **)(**(longlong **)(*(longlong *)(param_1 + 0x60) + 8 + lVar3 * 8) + 0x38))()
      ;
      if (cVar1 == '\0') {
        return 0;
      }
      lVar3 = lVar3 + -1;
    } while (-1 < lVar3);
  }
  return 1;
}

