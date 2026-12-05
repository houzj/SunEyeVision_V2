
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1801b7440(longlong param_1)

{
  uint uVar1;
  ulonglong uVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  uint uVar6;
  int iVar7;
  longlong lVar8;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar6 = 0;
  local_28 = 0;
  iVar7 = 0;
  iVar4 = 1;
  if ((*(uint *)(param_1 + 0x10) & 0xe) != 0) {
    if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
      lVar8 = *(longlong *)(param_1 + 0x30);
      uVar2 = *(ulonglong *)(lVar8 + 0x10);
      iVar7 = iVar4;
      if (0x7f < (uint)uVar2) {
        iVar7 = FUN_1801a6f90(uVar2 & 0xffffffff);
      }
      iVar7 = *(int *)(lVar8 + 0x10) + 1 + iVar7;
    }
    if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
      if ((int)*(uint *)(param_1 + 0x38) < 0) {
        iVar5 = 10;
      }
      else {
        iVar5 = iVar4;
        if (0x7f < *(uint *)(param_1 + 0x38)) {
          iVar5 = FUN_1801a6f90();
        }
      }
      iVar7 = iVar7 + 1 + iVar5;
    }
    if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
      if ((int)*(uint *)(param_1 + 0x3c) < 0) {
        iVar5 = 10;
      }
      else {
        iVar5 = iVar4;
        if (0x7f < *(uint *)(param_1 + 0x3c)) {
          iVar5 = FUN_1801a6f90();
        }
      }
      iVar7 = iVar7 + 1 + iVar5;
    }
  }
  iVar5 = 0;
  if (0 < *(int *)(param_1 + 0x18)) {
    lVar8 = 8;
    do {
      uVar1 = *(uint *)(lVar8 + *(longlong *)(param_1 + 0x20));
      if ((int)uVar1 < 0) {
        iVar3 = 10;
      }
      else {
        iVar3 = iVar4;
        if (0x7f < uVar1) {
          iVar3 = FUN_1801a6f90();
        }
      }
      iVar5 = iVar5 + 1;
      uVar6 = uVar6 + iVar3;
      lVar8 = lVar8 + 4;
    } while (iVar5 < *(int *)(param_1 + 0x18));
    if (0 < (int)uVar6) {
      if (0x7f < uVar6) {
        iVar4 = FUN_1801a6f90(uVar6);
      }
      iVar7 = iVar7 + 1 + iVar4;
    }
  }
  iVar7 = iVar7 + uVar6;
  *(uint *)(param_1 + 0x28) = uVar6;
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar4 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar7 = iVar7 + iVar4;
  }
  *(int *)(param_1 + 0x14) = iVar7;
  return iVar7;
}

