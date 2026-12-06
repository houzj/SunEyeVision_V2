
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1801b7e30(longlong param_1)

{
  longlong lVar1;
  int iVar2;
  uint uVar3;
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
  iVar4 = 0;
  if ((*(uint *)(param_1 + 0x10) & 0x7e) != 0) {
    iVar4 = 0;
    if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x30);
      uVar7 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar7 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar7 & 0xffffffff);
      }
      iVar4 = *(int *)(lVar1 + 0x10) + 1 + iVar4;
    }
    if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
      iVar2 = FUN_1801a6fd0(*(undefined8 *)(param_1 + 0x38));
      iVar4 = iVar4 + iVar2 + 1;
    }
    if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
      iVar2 = FUN_1801a6fd0(*(undefined8 *)(param_1 + 0x40));
      iVar4 = iVar4 + iVar2 + 1;
    }
    if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
      iVar4 = iVar4 + 9;
    }
    if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x50);
      uVar7 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar7 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = FUN_1801a6f90(uVar7 & 0xffffffff);
      }
      iVar4 = iVar4 + 1 + *(int *)(lVar1 + 0x10) + iVar2;
    }
    if ((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x58);
      uVar7 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar7 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = FUN_1801a6f90(uVar7 & 0xffffffff);
      }
      iVar4 = iVar4 + 1 + *(int *)(lVar1 + 0x10) + iVar2;
    }
  }
  iVar4 = iVar4 + *(int *)(param_1 + 0x20);
  uVar7 = uVar5;
  if (0 < *(int *)(param_1 + 0x20)) {
    do {
      uVar3 = FUN_1801b7fd0(*(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8 + uVar5));
      if (uVar3 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = FUN_1801a6f90(uVar3);
      }
      uVar6 = (int)uVar7 + 1;
      uVar5 = uVar5 + 8;
      iVar4 = iVar4 + iVar2 + uVar3;
      uVar7 = (ulonglong)uVar6;
    } while ((int)uVar6 < *(int *)(param_1 + 0x20));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar2 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar4 = iVar4 + iVar2;
  }
  *(int *)(param_1 + 0x14) = iVar4;
  return iVar4;
}

