
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180709640(longlong param_1)

{
  int iVar1;
  int iVar2;
  uint uVar3;
  uint uVar5;
  uint uVar6;
  ulonglong uVar8;
  uint uVar9;
  longlong lVar10;
  longlong lVar11;
  undefined1 auStack_58 [32];
  undefined4 uStack_38;
  ulonglong uStack_30;
  ulonglong uVar4;
  ulonglong uVar7;
  
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  uVar8 = 0;
  uVar6 = 0;
  uStack_38 = 0;
  uVar9 = uVar6;
  if ((*(uint *)(param_1 + 0x10) & 0xc) != 0) {
    uVar9 = 0;
    if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
      lVar10 = *(longlong *)(param_1 + 0x48);
      uVar4 = *(ulonglong *)(lVar10 + 0x10);
      if ((uint)uVar4 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = func_0x0001806f88b0(uVar4 & 0xffffffff);
      }
      uVar9 = *(int *)(lVar10 + 0x10) + 1 + iVar2;
    }
    if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
      lVar10 = *(longlong *)(param_1 + 0x50);
      uVar4 = *(ulonglong *)(lVar10 + 0x10);
      if ((uint)uVar4 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = func_0x0001806f88b0(uVar4 & 0xffffffff);
      }
      uVar9 = uVar9 + 1 + *(int *)(lVar10 + 0x10) + iVar2;
    }
  }
  uVar5 = 0;
  lVar10 = 8;
  if (0 < *(int *)(param_1 + 0x18)) {
    lVar11 = 8;
    uVar4 = uVar8;
    uVar7 = uVar8;
    do {
      uVar5 = *(uint *)(lVar11 + *(longlong *)(param_1 + 0x20));
      if ((int)uVar5 < 0) {
        iVar2 = 10;
      }
      else if (uVar5 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = func_0x0001806f88b0();
      }
      uVar3 = (int)uVar4 + 1;
      uVar4 = (ulonglong)uVar3;
      uVar5 = (int)uVar7 + iVar2;
      uVar7 = (ulonglong)uVar5;
      lVar11 = lVar11 + 4;
    } while ((int)uVar3 < *(int *)(param_1 + 0x18));
    if (0 < (int)uVar5) {
      if (uVar5 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = func_0x0001806f88b0(uVar5);
      }
      uVar9 = uVar9 + 1 + iVar2;
    }
  }
  iVar2 = uVar9 + uVar5;
  *(uint *)(param_1 + 0x28) = uVar5;
  uVar4 = uVar8;
  uVar7 = uVar8;
  if (0 < *(int *)(param_1 + 0x30)) {
    do {
      uVar9 = *(uint *)(lVar10 + *(longlong *)(param_1 + 0x38));
      if ((int)uVar9 < 0) {
        iVar1 = 10;
      }
      else if (uVar9 < 0x80) {
        iVar1 = 1;
      }
      else {
        iVar1 = func_0x0001806f88b0();
      }
      uVar9 = (int)uVar4 + 1;
      uVar6 = (int)uVar7 + iVar1;
      lVar10 = lVar10 + 4;
      uVar4 = (ulonglong)uVar9;
      uVar7 = (ulonglong)uVar6;
    } while ((int)uVar9 < *(int *)(param_1 + 0x30));
    if (0 < (int)uVar6) {
      if (uVar6 < 0x80) {
        iVar1 = 1;
      }
      else {
        iVar1 = func_0x0001806f88b0(uVar6);
      }
      iVar2 = iVar2 + 1 + iVar1;
    }
  }
  *(uint *)(param_1 + 0x40) = uVar6;
  iVar2 = iVar2 + *(int *)(param_1 + 0x60) + uVar6;
  uVar4 = uVar8;
  if (0 < *(int *)(param_1 + 0x60)) {
    do {
      lVar10 = *(longlong *)(uVar8 + 8 + *(longlong *)(param_1 + 0x68));
      uVar7 = *(ulonglong *)(lVar10 + 0x10);
      if ((uint)uVar7 < 0x80) {
        iVar1 = 1;
      }
      else {
        iVar1 = func_0x0001806f88b0(uVar7 & 0xffffffff);
      }
      uVar9 = (int)uVar4 + 1;
      uVar8 = uVar8 + 8;
      iVar2 = iVar2 + *(int *)(lVar10 + 0x10) + iVar1;
      uVar4 = (ulonglong)uVar9;
    } while ((int)uVar9 < *(int *)(param_1 + 0x60));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar1 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar2 = iVar2 + iVar1;
  }
  *(int *)(param_1 + 0x14) = iVar2;
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_58);
  return;
}

