
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18000ccb0(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  int iVar3;
  int iVar4;
  ulonglong uVar5;
  uint uVar6;
  ulonglong uVar7;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar5 = 0;
  local_28 = 0;
  iVar3 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    if ((uint)(*(int *)(param_1 + 0x30) >> 0x1f ^ *(int *)(param_1 + 0x30) * 2) < 0x80) {
      iVar3 = 1;
    }
    else {
      iVar3 = FUN_1801a6f90();
    }
    iVar3 = iVar3 + 1;
  }
  iVar3 = iVar3 + *(int *)(param_1 + 0x20);
  uVar7 = uVar5;
  if (0 < *(int *)(param_1 + 0x20)) {
    do {
      lVar1 = *(longlong *)(*(longlong *)(param_1 + 0x28) + 8 + uVar5);
      uVar2 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar2 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar2 & 0xffffffff);
      }
      uVar6 = (int)uVar7 + 1;
      uVar5 = uVar5 + 8;
      iVar3 = iVar3 + iVar4 + *(int *)(lVar1 + 0x10);
      uVar7 = (ulonglong)uVar6;
    } while ((int)uVar6 < *(int *)(param_1 + 0x20));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar4 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar3 = iVar3 + iVar4;
  }
  *(int *)(param_1 + 0x14) = iVar3;
  return iVar3;
}

