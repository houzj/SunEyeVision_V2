
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180004ea0(longlong param_1)

{
  longlong lVar1;
  longlong lVar2;
  int iVar3;
  uint uVar4;
  int iVar5;
  ulonglong uVar6;
  uint uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar6 = 0;
  local_28 = 0;
  if ((~*(uint *)(param_1 + 0x10) & 0xc) == 0) {
    lVar1 = *(longlong *)(param_1 + 0x48);
    uVar8 = *(ulonglong *)(lVar1 + 0x10);
    if ((uint)uVar8 < 0x80) {
      iVar3 = 1;
    }
    else {
      iVar3 = FUN_1801a6f90(uVar8 & 0xffffffff);
    }
    lVar2 = *(longlong *)(param_1 + 0x50);
    iVar3 = *(int *)(lVar1 + 0x10) + 1 + iVar3;
    if ((uint)*(ulonglong *)(lVar2 + 0x10) < 0x80) {
      iVar3 = *(int *)(lVar2 + 0x10) + 2 + iVar3;
    }
    else {
      iVar5 = FUN_1801a6f90(*(ulonglong *)(lVar2 + 0x10) & 0xffffffff);
      iVar3 = *(int *)(lVar2 + 0x10) + 1 + iVar5 + iVar3;
    }
  }
  else {
    iVar3 = FUN_180004e00();
  }
  iVar3 = iVar3 + *(int *)(param_1 + 0x20);
  uVar8 = uVar6;
  uVar9 = uVar6;
  if (0 < *(int *)(param_1 + 0x20)) {
    do {
      uVar4 = FUN_180004380(*(undefined8 *)(uVar9 + 8 + *(longlong *)(param_1 + 0x28)));
      if (uVar4 < 0x80) {
        iVar5 = 1;
      }
      else {
        iVar5 = FUN_1801a6f90(uVar4);
      }
      uVar7 = (int)uVar8 + 1;
      iVar3 = iVar3 + iVar5 + uVar4;
      uVar8 = (ulonglong)uVar7;
      uVar9 = uVar9 + 8;
    } while ((int)uVar7 < *(int *)(param_1 + 0x20));
  }
  iVar3 = iVar3 + *(int *)(param_1 + 0x38);
  uVar8 = uVar6;
  if (0 < *(int *)(param_1 + 0x38)) {
    do {
      uVar4 = FUN_180004380(*(undefined8 *)(uVar8 + 8 + *(longlong *)(param_1 + 0x40)));
      if (uVar4 < 0x80) {
        iVar5 = 1;
      }
      else {
        iVar5 = FUN_1801a6f90(uVar4);
      }
      uVar7 = (int)uVar6 + 1;
      uVar6 = (ulonglong)uVar7;
      iVar3 = iVar3 + iVar5 + uVar4;
      uVar8 = uVar8 + 8;
    } while ((int)uVar7 < *(int *)(param_1 + 0x38));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar5 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar3 = iVar3 + iVar5;
  }
  *(int *)(param_1 + 0x14) = iVar3;
  return iVar3;
}

