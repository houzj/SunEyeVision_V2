
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180005f50(longlong param_1)

{
  int iVar1;
  uint uVar2;
  int iVar3;
  uint uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar5 = 0;
  local_28 = 0;
  iVar1 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    if ((uint)(*(int *)(param_1 + 0x30) >> 0x1f ^ *(int *)(param_1 + 0x30) * 2) < 0x80) {
      iVar1 = 1;
    }
    else {
      iVar1 = FUN_1801a6f90();
    }
    iVar1 = iVar1 + 1;
  }
  iVar1 = iVar1 + *(int *)(param_1 + 0x20);
  uVar6 = uVar5;
  if (0 < *(int *)(param_1 + 0x20)) {
    do {
      uVar2 = FUN_180005930(*(undefined8 *)(uVar6 + 8 + *(longlong *)(param_1 + 0x28)));
      if (uVar2 < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = FUN_1801a6f90(uVar2);
      }
      uVar4 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar4;
      iVar1 = iVar1 + iVar3 + uVar2;
      uVar6 = uVar6 + 8;
    } while ((int)uVar4 < *(int *)(param_1 + 0x20));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar3 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar1 = iVar1 + iVar3;
  }
  *(int *)(param_1 + 0x14) = iVar1;
  return iVar1;
}

