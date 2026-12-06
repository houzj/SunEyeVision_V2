
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807086e0(longlong param_1)

{
  ulonglong uVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  uint uVar6;
  uint uVar7;
  ulonglong uVar9;
  longlong lVar10;
  ulonglong uVar11;
  longlong lVar12;
  undefined1 auStack_58 [32];
  undefined4 uStack_38;
  ulonglong uStack_30;
  ulonglong uVar8;
  
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  uVar9 = 0;
  iVar5 = 0;
  uStack_38 = 0;
  if ((*(byte *)(param_1 + 0x10) & 3) != 0) {
    iVar5 = 0;
    if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
      lVar12 = *(longlong *)(param_1 + 0x18);
      uVar8 = *(ulonglong *)(lVar12 + 0x10);
      if ((uint)uVar8 < 0x80) {
        iVar5 = 1;
      }
      else {
        iVar5 = func_0x0001806f88b0(uVar8 & 0xffffffff);
      }
      iVar5 = *(int *)(lVar12 + 0x10) + 1 + iVar5;
    }
    if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
      lVar12 = *(longlong *)(param_1 + 0x20);
      uVar8 = *(ulonglong *)(lVar12 + 0x10);
      if ((uint)uVar8 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar8 & 0xffffffff);
      }
      iVar5 = iVar5 + 1 + *(int *)(lVar12 + 0x10) + iVar4;
    }
  }
  if ((*(uint *)(param_1 + 0x10) & 0xe00) != 0) {
    if ((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) {
      uVar2 = FUN_180708b50(*(undefined8 *)(param_1 + 0xc0));
      if (uVar2 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar2);
      }
      iVar5 = iVar5 + 1 + iVar4 + uVar2;
    }
    if ((*(uint *)(param_1 + 0x10) >> 10 & 1) != 0) {
      uVar2 = FUN_180709580(*(undefined8 *)(param_1 + 200));
      if (uVar2 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar2);
      }
      iVar5 = iVar5 + 1 + iVar4 + uVar2;
    }
    if ((*(uint *)(param_1 + 0x10) >> 0xb & 1) != 0) {
      lVar12 = *(longlong *)(param_1 + 0xd0);
      uVar8 = *(ulonglong *)(lVar12 + 0x10);
      if ((uint)uVar8 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar8 & 0xffffffff);
      }
      iVar5 = iVar5 + 1 + iVar4 + *(int *)(lVar12 + 0x10);
    }
  }
  uVar2 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0x30);
  uVar8 = uVar9;
  uVar11 = uVar9;
  if (0 < *(int *)(param_1 + 0x30)) {
    do {
      lVar12 = *(longlong *)(uVar11 + 8 + *(longlong *)(param_1 + 0x38));
      uVar1 = *(ulonglong *)(lVar12 + 0x10);
      if ((uint)uVar1 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar1 & 0xffffffff);
      }
      uVar6 = (int)uVar8 + 1;
      iVar5 = iVar5 + *(int *)(lVar12 + 0x10) + iVar4;
      uVar8 = (ulonglong)uVar6;
      uVar11 = uVar11 + 8;
    } while ((int)uVar6 < *(int *)(param_1 + 0x30));
  }
  lVar12 = 8;
  uVar6 = uVar2;
  if (0 < *(int *)(param_1 + 0x40)) {
    lVar10 = 8;
    uVar8 = uVar9;
    uVar11 = uVar9;
    do {
      uVar6 = *(uint *)(lVar10 + *(longlong *)(param_1 + 0x48));
      if ((int)uVar6 < 0) {
        iVar4 = 10;
      }
      else if (uVar6 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0();
      }
      uVar7 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar7;
      uVar6 = (int)uVar11 + iVar4;
      uVar11 = (ulonglong)uVar6;
      lVar10 = lVar10 + 4;
    } while ((int)uVar7 < *(int *)(param_1 + 0x40));
  }
  iVar4 = *(int *)(param_1 + 0x40);
  uVar8 = uVar9;
  uVar11 = uVar9;
  if (0 < *(int *)(param_1 + 0x50)) {
    do {
      uVar2 = *(uint *)(lVar12 + *(longlong *)(param_1 + 0x58));
      if ((int)uVar2 < 0) {
        iVar3 = 10;
      }
      else if (uVar2 < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = func_0x0001806f88b0();
      }
      uVar7 = (int)uVar11 + 1;
      uVar2 = (int)uVar8 + iVar3;
      lVar12 = lVar12 + 4;
      uVar8 = (ulonglong)uVar2;
      uVar11 = (ulonglong)uVar7;
    } while ((int)uVar7 < *(int *)(param_1 + 0x50));
  }
  iVar5 = iVar5 + iVar4 + uVar6 + *(int *)(param_1 + 0x50) + *(int *)(param_1 + 0x68) + uVar2;
  uVar8 = uVar9;
  uVar11 = uVar9;
  if (0 < *(int *)(param_1 + 0x68)) {
    do {
      uVar2 = FUN_180707b60(*(undefined8 *)(*(longlong *)(param_1 + 0x70) + 8 + uVar8));
      if (uVar2 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar2);
      }
      uVar6 = (int)uVar11 + 1;
      iVar5 = iVar5 + iVar4 + uVar2;
      uVar8 = uVar8 + 8;
      uVar11 = (ulonglong)uVar6;
    } while ((int)uVar6 < *(int *)(param_1 + 0x68));
  }
  iVar5 = iVar5 + *(int *)(param_1 + 0x80);
  uVar8 = uVar9;
  uVar11 = uVar9;
  if (0 < *(int *)(param_1 + 0x80)) {
    do {
      uVar2 = FUN_180707fa0(*(undefined8 *)(*(longlong *)(param_1 + 0x88) + 8 + uVar11));
      if (uVar2 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar2);
      }
      uVar6 = (int)uVar8 + 1;
      iVar5 = iVar5 + iVar4 + uVar2;
      uVar8 = (ulonglong)uVar6;
      uVar11 = uVar11 + 8;
    } while ((int)uVar6 < *(int *)(param_1 + 0x80));
  }
  iVar5 = iVar5 + *(int *)(param_1 + 0x98);
  uVar8 = uVar9;
  uVar11 = uVar9;
  if (0 < *(int *)(param_1 + 0x98)) {
    do {
      uVar2 = FUN_180709460(*(undefined8 *)(uVar11 + 8 + *(longlong *)(param_1 + 0xa0)));
      if (uVar2 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar2);
      }
      uVar6 = (int)uVar8 + 1;
      iVar5 = iVar5 + iVar4 + uVar2;
      uVar8 = (ulonglong)uVar6;
      uVar11 = uVar11 + 8;
    } while ((int)uVar6 < *(int *)(param_1 + 0x98));
  }
  iVar5 = iVar5 + *(int *)(param_1 + 0xb0);
  uVar8 = uVar9;
  if (0 < *(int *)(param_1 + 0xb0)) {
    do {
      uVar2 = FUN_180708350(*(undefined8 *)(*(longlong *)(param_1 + 0xb8) + 8 + uVar9));
      if (uVar2 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar2);
      }
      uVar6 = (int)uVar8 + 1;
      uVar9 = uVar9 + 8;
      iVar5 = iVar5 + iVar4 + uVar2;
      uVar8 = (ulonglong)uVar6;
    } while ((int)uVar6 < *(int *)(param_1 + 0xb0));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar4 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar5 = iVar5 + iVar4;
  }
  *(int *)(param_1 + 0x14) = iVar5;
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_58);
  return;
}

