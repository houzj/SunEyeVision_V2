
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180709860(longlong param_1)

{
  longlong lVar1;
  int iVar2;
  uint uVar3;
  int iVar4;
  ulonglong uVar5;
  uint uVar6;
  ulonglong uVar7;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar5 = 0;
  uStack_28 = 0;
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
        iVar4 = func_0x0001806f88b0(uVar7 & 0xffffffff);
      }
      iVar4 = *(int *)(lVar1 + 0x10) + 1 + iVar4;
    }
    if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
      iVar2 = func_0x0001806f88f0(*(undefined8 *)(param_1 + 0x38));
      iVar4 = iVar4 + iVar2 + 1;
    }
    if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
      iVar2 = func_0x0001806f88f0(*(undefined8 *)(param_1 + 0x40));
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
        iVar2 = func_0x0001806f88b0(uVar7 & 0xffffffff);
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
        iVar2 = func_0x0001806f88b0(uVar7 & 0xffffffff);
      }
      iVar4 = iVar4 + 1 + *(int *)(lVar1 + 0x10) + iVar2;
    }
  }
  iVar4 = iVar4 + *(int *)(param_1 + 0x20);
  uVar7 = uVar5;
  if (0 < *(int *)(param_1 + 0x20)) {
    do {
      uVar3 = FUN_180709a00(*(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8 + uVar5));
      if (uVar3 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = func_0x0001806f88b0(uVar3);
      }
      uVar6 = (int)uVar7 + 1;
      uVar5 = uVar5 + 8;
      iVar4 = iVar4 + iVar2 + uVar3;
      uVar7 = (ulonglong)uVar6;
    } while ((int)uVar6 < *(int *)(param_1 + 0x20));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar2 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar4 = iVar4 + iVar2;
  }
  *(int *)(param_1 + 0x14) = iVar4;
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

