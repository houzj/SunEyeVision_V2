
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18000ab00(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  int iVar3;
  int iVar4;
  uint uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  longlong lVar9;
  uint uVar10;
  uint uVar11;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar7 = 0;
  uVar11 = 0;
  local_28 = 0;
  if ((~*(uint *)(param_1 + 0x10) & 3) == 0) {
    lVar9 = *(longlong *)(param_1 + 0x18);
    uVar6 = *(ulonglong *)(lVar9 + 0x10);
    if ((uint)uVar6 < 0x80) {
      iVar3 = 1;
    }
    else {
      iVar3 = FUN_1801a6f90(uVar6 & 0xffffffff);
    }
    lVar1 = *(longlong *)(param_1 + 0x20);
    iVar3 = *(int *)(lVar9 + 0x10) + 1 + iVar3;
    if ((uint)*(ulonglong *)(lVar1 + 0x10) < 0x80) {
      iVar3 = *(int *)(lVar1 + 0x10) + 2 + iVar3;
    }
    else {
      iVar4 = FUN_1801a6f90(*(ulonglong *)(lVar1 + 0x10) & 0xffffffff);
      iVar3 = *(int *)(lVar1 + 0x10) + 1 + iVar4 + iVar3;
    }
  }
  else {
    iVar3 = FUN_180002b30();
  }
  iVar3 = iVar3 + *(int *)(param_1 + 0x30);
  uVar6 = uVar7;
  uVar8 = uVar7;
  if (0 < *(int *)(param_1 + 0x30)) {
    do {
      lVar9 = *(longlong *)(uVar8 + 8 + *(longlong *)(param_1 + 0x38));
      uVar2 = *(ulonglong *)(lVar9 + 0x10);
      if ((uint)uVar2 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar2 & 0xffffffff);
      }
      uVar5 = (int)uVar6 + 1;
      iVar3 = iVar3 + *(int *)(lVar9 + 0x10) + iVar4;
      uVar6 = (ulonglong)uVar5;
      uVar8 = uVar8 + 8;
    } while ((int)uVar5 < *(int *)(param_1 + 0x30));
  }
  iVar3 = iVar3 + *(int *)(param_1 + 0x40) + *(int *)(param_1 + 0x58) + *(int *)(param_1 + 0x40) * 4
  ;
  uVar6 = uVar7;
  uVar8 = uVar7;
  if (0 < *(int *)(param_1 + 0x58)) {
    do {
      uVar5 = FUN_180009e30(*(undefined8 *)(*(longlong *)(param_1 + 0x60) + 8 + uVar6));
      if (uVar5 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar5);
      }
      uVar10 = (int)uVar8 + 1;
      iVar3 = iVar3 + iVar4 + uVar5;
      uVar6 = uVar6 + 8;
      uVar8 = (ulonglong)uVar10;
    } while ((int)uVar10 < *(int *)(param_1 + 0x58));
  }
  if (0 < *(int *)(param_1 + 0x68)) {
    lVar9 = 8;
    uVar6 = uVar7;
    do {
      uVar11 = *(uint *)(lVar9 + *(longlong *)(param_1 + 0x70));
      if ((int)uVar11 < 0) {
        iVar4 = 10;
      }
      else if (uVar11 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90();
      }
      uVar5 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar5;
      uVar11 = (int)uVar6 + iVar4;
      uVar6 = (ulonglong)uVar11;
      lVar9 = lVar9 + 4;
    } while ((int)uVar5 < *(int *)(param_1 + 0x68));
  }
  iVar3 = iVar3 + *(int *)(param_1 + 0x78) * 9 + *(int *)(param_1 + 0x68) + uVar11;
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar4 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar3 = iVar3 + iVar4;
  }
  *(int *)(param_1 + 0x14) = iVar3;
  return iVar3;
}

