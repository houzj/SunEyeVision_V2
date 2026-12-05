
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18000c630(longlong param_1)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined1 auStack_38 [32];
  undefined4 local_18;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_38;
  local_18 = 0;
  if ((((((byte)*(uint *)(param_1 + 0x10) & 0xdf) != 0xdf) ||
       (((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0 &&
        (cVar1 = (**(code **)(**(longlong **)(param_1 + 0x20) + 0x38))(), cVar1 == '\0')))) ||
      (((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0 &&
       (cVar1 = (**(code **)(**(longlong **)(param_1 + 0x28) + 0x38))(), cVar1 == '\0')))) ||
     (((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0 &&
      (cVar1 = (**(code **)(**(longlong **)(param_1 + 0x30) + 0x38))(), cVar1 == '\0')))) {
    return 0;
  }
  iVar2 = *(int *)(param_1 + 0x40) + -1;
  lVar4 = (longlong)iVar2;
  if (-1 < iVar2) {
    do {
      cVar1 = (**(code **)(**(longlong **)(*(longlong *)(param_1 + 0x48) + 8 + lVar4 * 8) + 0x38))()
      ;
      if (cVar1 == '\0') goto LAB_18000c700;
      lVar4 = lVar4 + -1;
    } while (-1 < lVar4);
  }
  if (((*(uint *)(param_1 + 0x10) >> 6 & 1) == 0) ||
     (cVar1 = (**(code **)(**(longlong **)(param_1 + 0x50) + 0x38))(), cVar1 != '\0')) {
    uVar3 = 1;
  }
  else {
LAB_18000c700:
    uVar3 = 0;
  }
  return uVar3;
}

