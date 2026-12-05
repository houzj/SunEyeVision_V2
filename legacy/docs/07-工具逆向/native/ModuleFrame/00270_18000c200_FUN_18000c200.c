
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18000c200(longlong param_1)

{
  uint uVar1;
  int iVar2;
  uint uVar3;
  int iVar4;
  uint uVar5;
  int iVar6;
  uint uVar7;
  int iVar8;
  ulonglong uVar9;
  int iVar10;
  int iVar11;
  ulonglong uVar12;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar9 = 0;
  local_28 = 0;
  if ((~*(uint *)(param_1 + 0x10) & 0xdf) == 0) {
    iVar10 = 10;
    iVar11 = iVar10;
    if (-1 < (int)*(uint *)(param_1 + 0x18)) {
      if (*(uint *)(param_1 + 0x18) < 0x80) {
        iVar11 = 1;
      }
      else {
        iVar11 = FUN_1801a6f90();
      }
    }
    if (-1 < (int)*(uint *)(param_1 + 0x1c)) {
      if (*(uint *)(param_1 + 0x1c) < 0x80) {
        iVar10 = 1;
      }
      else {
        iVar10 = FUN_1801a6f90();
      }
    }
    uVar1 = FUN_18000b3b0(*(undefined8 *)(param_1 + 0x20));
    if (uVar1 < 0x80) {
      iVar2 = 1;
    }
    else {
      iVar2 = FUN_1801a6f90(uVar1);
    }
    uVar3 = FUN_180008950(*(undefined8 *)(param_1 + 0x28));
    if (uVar3 < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = FUN_1801a6f90(uVar3);
    }
    uVar5 = FUN_180009180(*(undefined8 *)(param_1 + 0x30));
    if (uVar5 < 0x80) {
      iVar6 = 1;
    }
    else {
      iVar6 = FUN_1801a6f90(uVar5);
    }
    uVar7 = FUN_180009810(*(undefined8 *)(param_1 + 0x50));
    if (uVar7 < 0x80) {
      iVar8 = 1;
    }
    else {
      iVar8 = FUN_1801a6f90(uVar7);
    }
    iVar11 = uVar7 + iVar8 + iVar11 + iVar10 + iVar2 + uVar1 + iVar4 + uVar3 + iVar6 + uVar5 + 7;
    if ((uint)(*(int *)(param_1 + 0x58) >> 0x1f ^ *(int *)(param_1 + 0x58) * 2) < 0x80) {
      iVar11 = iVar11 + 1;
    }
    else {
      iVar10 = FUN_1801a6f90();
      iVar11 = iVar11 + iVar10;
    }
  }
  else {
    iVar11 = FUN_18000c090();
  }
  iVar11 = iVar11 + *(int *)(param_1 + 0x40);
  uVar12 = uVar9;
  if (0 < *(int *)(param_1 + 0x40)) {
    do {
      uVar1 = FUN_18000ab00(*(undefined8 *)(*(longlong *)(param_1 + 0x48) + 8 + uVar9));
      if (uVar1 < 0x80) {
        iVar10 = 1;
      }
      else {
        iVar10 = FUN_1801a6f90(uVar1);
      }
      uVar3 = (int)uVar12 + 1;
      uVar9 = uVar9 + 8;
      iVar11 = iVar11 + iVar10 + uVar1;
      uVar12 = (ulonglong)uVar3;
    } while ((int)uVar3 < *(int *)(param_1 + 0x40));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar10 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar11 = iVar11 + iVar10;
  }
  *(int *)(param_1 + 0x14) = iVar11;
  return iVar11;
}

