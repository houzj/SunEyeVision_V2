
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1801b7120(longlong param_1)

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
  iVar2 = 0;
  local_28 = 0;
  uVar3 = *(uint *)(param_1 + 0x28);
  if ((char)uVar3 != '\0') {
    iVar2 = 0;
    if ((uVar3 & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x30);
      uVar7 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar7 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = FUN_1801a6f90(uVar7 & 0xffffffff);
      }
      iVar2 = *(int *)(lVar1 + 0x10) + 1 + iVar2;
    }
    if ((*(uint *)(param_1 + 0x28) >> 1 & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x38);
      uVar7 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar7 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar7 & 0xffffffff);
      }
      iVar2 = iVar2 + 1 + *(int *)(lVar1 + 0x10) + iVar4;
    }
    uVar3 = *(uint *)(param_1 + 0x28);
    if ((uVar3 >> 2 & 1) != 0) {
      iVar2 = iVar2 + 2;
    }
    if ((uVar3 >> 3 & 1) != 0) {
      iVar2 = iVar2 + 3;
    }
    if ((uVar3 >> 4 & 1) != 0) {
      iVar2 = iVar2 + 3;
    }
    if ((uVar3 >> 5 & 1) != 0) {
      if ((int)*(uint *)(param_1 + 0x44) < 0) {
        iVar4 = 10;
      }
      else if (*(uint *)(param_1 + 0x44) < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90();
      }
      iVar2 = iVar2 + 1 + iVar4;
    }
    if ((*(uint *)(param_1 + 0x28) >> 6 & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x48);
      uVar7 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar7 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar7 & 0xffffffff);
      }
      iVar2 = iVar2 + 1 + *(int *)(lVar1 + 0x10) + iVar4;
    }
    uVar3 = *(uint *)(param_1 + 0x28);
    if ((uVar3 >> 7 & 1) != 0) {
      iVar2 = iVar2 + 3;
    }
  }
  if ((uVar3 & 0x3f00) != 0) {
    if ((uVar3 >> 8 & 1) != 0) {
      iVar2 = iVar2 + 3;
    }
    if ((uVar3 >> 9 & 1) != 0) {
      iVar2 = iVar2 + 3;
    }
    if ((uVar3 >> 10 & 1) != 0) {
      iVar2 = iVar2 + 3;
    }
    if ((uVar3 >> 0xb & 1) != 0) {
      iVar2 = iVar2 + 3;
    }
    if ((uVar3 >> 0xc & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x50);
      uVar7 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar7 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar7 & 0xffffffff);
      }
      iVar2 = iVar2 + 2 + *(int *)(lVar1 + 0x10) + iVar4;
    }
    if ((*(uint *)(param_1 + 0x28) >> 0xd & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x58);
      uVar7 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar7 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar7 & 0xffffffff);
      }
      iVar2 = iVar2 + 2 + *(int *)(lVar1 + 0x10) + iVar4;
    }
  }
  iVar2 = iVar2 + *(int *)(param_1 + 0x68) * 2;
  uVar7 = uVar5;
  if (0 < *(int *)(param_1 + 0x68)) {
    do {
      uVar3 = FUN_1801b7e30(*(undefined8 *)(*(longlong *)(param_1 + 0x70) + 8 + uVar5));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar3);
      }
      uVar6 = (int)uVar7 + 1;
      uVar5 = uVar5 + 8;
      iVar2 = iVar2 + iVar4 + uVar3;
      uVar7 = (ulonglong)uVar6;
    } while ((int)uVar6 < *(int *)(param_1 + 0x68));
  }
  iVar4 = FUN_1801ddc40(param_1 + 8);
  iVar2 = iVar2 + iVar4;
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    iVar4 = FUN_18019f750(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe);
    iVar2 = iVar2 + iVar4;
  }
  *(int *)(param_1 + 0x2c) = iVar2;
  return iVar2;
}

