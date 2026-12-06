
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1801b6130(longlong param_1)

{
  ulonglong uVar1;
  longlong lVar2;
  uint uVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  longlong lVar7;
  undefined1 auStack_48 [32];
  ulonglong local_28;
  ulonglong local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  iVar5 = 0;
  local_28 = local_28 & 0xffffffff00000000;
  local_20 = 0;
  if ((*(byte *)(param_1 + 0x10) & 0x81) != 0) {
    iVar5 = 0;
    if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
      lVar7 = *(longlong *)(param_1 + 0x18);
      uVar1 = *(ulonglong *)(lVar7 + 0x10);
      if ((uint)uVar1 < 0x80) {
        iVar5 = 1;
      }
      else {
        iVar5 = FUN_1801a6f90(uVar1 & 0xffffffff);
      }
      iVar5 = *(int *)(lVar7 + 0x10) + 1 + iVar5;
    }
    if ((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) {
      uVar3 = FUN_1801b75c0();
      if (uVar3 < 0x80) {
        iVar6 = 1;
      }
      else {
        iVar6 = FUN_1801a6f90();
      }
      iVar5 = iVar5 + 1 + iVar6 + uVar3;
    }
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0x28);
  if (0 < *(int *)(param_1 + 0x28)) {
    local_28 = 0;
    do {
      uVar3 = FUN_1801b6920(*(undefined8 *)(local_28 + 8 + *(longlong *)(param_1 + 0x30)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar3);
      }
      iVar6 = iVar6 + 1;
      local_28 = local_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0x28));
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0x40);
  if (0 < *(int *)(param_1 + 0x40)) {
    local_28 = 0;
    do {
      uVar3 = FUN_1801b6920(*(undefined8 *)(local_28 + 8 + *(longlong *)(param_1 + 0x48)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar3);
      }
      iVar6 = iVar6 + 1;
      local_28 = local_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0x40));
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0x58);
  if (0 < *(int *)(param_1 + 0x58)) {
    local_28 = 0;
    do {
      uVar3 = FUN_1801b6130(*(undefined8 *)(local_28 + 8 + *(longlong *)(param_1 + 0x60)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar3);
      }
      iVar6 = iVar6 + 1;
      local_28 = local_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0x58));
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0x70);
  if (0 < *(int *)(param_1 + 0x70)) {
    local_28 = 0;
    do {
      uVar3 = FUN_1801b6570(*(undefined8 *)(local_28 + 8 + *(longlong *)(param_1 + 0x78)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar3);
      }
      iVar6 = iVar6 + 1;
      local_28 = local_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0x70));
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0x88);
  if (0 < *(int *)(param_1 + 0x88)) {
    local_28 = 0;
    do {
      uVar3 = FUN_1801b64d0(*(undefined8 *)(local_28 + 8 + *(longlong *)(param_1 + 0x90)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar3);
      }
      iVar6 = iVar6 + 1;
      local_28 = local_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0x88));
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0xa0);
  if (0 < *(int *)(param_1 + 0xa0)) {
    local_28 = 0;
    do {
      uVar3 = FUN_1801b78c0(*(undefined8 *)(local_28 + 8 + *(longlong *)(param_1 + 0xa8)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar3);
      }
      iVar6 = iVar6 + 1;
      local_28 = local_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0xa0));
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0xc0);
  if (0 < *(int *)(param_1 + 0xc0)) {
    local_28 = 0;
    do {
      uVar3 = FUN_1801b64d0(*(undefined8 *)(local_28 + 8 + *(longlong *)(param_1 + 200)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90(uVar3);
      }
      iVar6 = iVar6 + 1;
      local_28 = local_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0xc0));
  }
  lVar7 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0xd8);
  if (0 < *(int *)(param_1 + 0xd8)) {
    do {
      lVar2 = *(longlong *)(lVar7 + 8 + *(longlong *)(param_1 + 0xe0));
      uVar1 = *(ulonglong *)(lVar2 + 0x10);
      if ((uint)uVar1 < 0x80) {
        iVar6 = 1;
      }
      else {
        iVar6 = FUN_1801a6f90(uVar1 & 0xffffffff);
      }
      lVar7 = lVar7 + 8;
      uVar3 = (int)local_20 + 1;
      local_20 = (ulonglong)uVar3;
      iVar5 = iVar5 + *(int *)(lVar2 + 0x10) + iVar6;
    } while ((int)uVar3 < *(int *)(param_1 + 0xd8));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar6 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar5 = iVar5 + iVar6;
  }
  *(int *)(param_1 + 0x14) = iVar5;
  return iVar5;
}

