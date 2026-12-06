
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1801b6b60(longlong param_1)

{
  uint uVar1;
  uint uVar2;
  ulonglong uVar3;
  int iVar4;
  int iVar5;
  ulonglong uVar6;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar3 = 0;
  local_28 = 0;
  iVar5 = 0;
  if ((*(byte *)(param_1 + 0x28) & 0x3f) != 0) {
    iVar4 = 10;
    iVar5 = 0;
    if ((*(byte *)(param_1 + 0x28) & 1) != 0) {
      iVar5 = iVar4;
      if (-1 < (int)*(uint *)(param_1 + 0x30)) {
        if (*(uint *)(param_1 + 0x30) < 0x80) {
          iVar5 = 1;
        }
        else {
          iVar5 = FUN_1801a6f90();
        }
      }
      iVar5 = iVar5 + 1;
    }
    if ((*(uint *)(param_1 + 0x28) >> 1 & 1) != 0) {
      iVar5 = iVar5 + 2;
    }
    if ((*(uint *)(param_1 + 0x28) >> 2 & 1) != 0) {
      if (-1 < (int)*(uint *)(param_1 + 0x34)) {
        if (*(uint *)(param_1 + 0x34) < 0x80) {
          iVar4 = 1;
        }
        else {
          iVar4 = FUN_1801a6f90();
        }
      }
      iVar5 = iVar5 + 1 + iVar4;
    }
    uVar1 = *(uint *)(param_1 + 0x28);
    if ((uVar1 >> 3 & 1) != 0) {
      iVar5 = iVar5 + 2;
    }
    if ((uVar1 >> 4 & 1) != 0) {
      iVar5 = iVar5 + 2;
    }
    if ((uVar1 >> 5 & 1) != 0) {
      iVar5 = iVar5 + 2;
    }
  }
  iVar5 = iVar5 + *(int *)(param_1 + 0x40) * 2;
  uVar6 = uVar3;
  if (0 < *(int *)(param_1 + 0x40)) {
    do {
      uVar1 = FUN_1801b7e30(*(undefined8 *)(*(longlong *)(param_1 + 0x48) + 8 + uVar6));
      if (uVar1 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar1);
      }
      uVar2 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar2;
      iVar5 = iVar5 + iVar4 + uVar1;
      uVar6 = uVar6 + 8;
    } while ((int)uVar2 < *(int *)(param_1 + 0x40));
  }
  iVar4 = FUN_1801ddc40(param_1 + 8);
  iVar5 = iVar5 + iVar4;
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    iVar4 = FUN_18019f750(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe);
    iVar5 = iVar5 + iVar4;
  }
  *(int *)(param_1 + 0x2c) = iVar5;
  return iVar5;
}

