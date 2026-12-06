
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180577720(longlong param_1)

{
  longlong lVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  ulonglong uVar5;
  uint uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar5 = 0;
  uStack_28 = 0;
  iVar4 = 0;
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    lVar1 = *(longlong *)(param_1 + 0x78);
    uVar7 = *(ulonglong *)(lVar1 + 0x10);
    if ((uint)uVar7 < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = func_0x0001806f88b0(uVar7 & 0xffffffff);
    }
    iVar4 = *(int *)(lVar1 + 0x10) + 1 + iVar4;
  }
  iVar4 = iVar4 + *(int *)(param_1 + 0x20);
  uVar7 = uVar5;
  uVar8 = uVar5;
  if (0 < *(int *)(param_1 + 0x20)) {
    do {
      uVar2 = FUN_180574a70(*(undefined8 *)(uVar8 + 8 + *(longlong *)(param_1 + 0x28)));
      if (uVar2 < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = func_0x0001806f88b0(uVar2);
      }
      uVar6 = (int)uVar7 + 1;
      iVar4 = iVar4 + iVar3 + uVar2;
      uVar7 = (ulonglong)uVar6;
      uVar8 = uVar8 + 8;
    } while ((int)uVar6 < *(int *)(param_1 + 0x20));
  }
  iVar4 = iVar4 + *(int *)(param_1 + 0x38);
  uVar7 = uVar5;
  uVar8 = uVar5;
  if (0 < *(int *)(param_1 + 0x38)) {
    do {
      uVar2 = FUN_180575b70(*(undefined8 *)(uVar8 + 8 + *(longlong *)(param_1 + 0x40)));
      if (uVar2 < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = func_0x0001806f88b0(uVar2);
      }
      uVar6 = (int)uVar7 + 1;
      iVar4 = iVar4 + iVar3 + uVar2;
      uVar7 = (ulonglong)uVar6;
      uVar8 = uVar8 + 8;
    } while ((int)uVar6 < *(int *)(param_1 + 0x38));
  }
  iVar4 = iVar4 + *(int *)(param_1 + 0x50);
  uVar7 = uVar5;
  uVar8 = uVar5;
  if (0 < *(int *)(param_1 + 0x50)) {
    do {
      uVar2 = FUN_1805762f0(*(undefined8 *)(uVar8 + 8 + *(longlong *)(param_1 + 0x58)));
      if (uVar2 < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = func_0x0001806f88b0(uVar2);
      }
      uVar6 = (int)uVar7 + 1;
      iVar4 = iVar4 + iVar3 + uVar2;
      uVar7 = (ulonglong)uVar6;
      uVar8 = uVar8 + 8;
    } while ((int)uVar6 < *(int *)(param_1 + 0x50));
  }
  iVar4 = iVar4 + *(int *)(param_1 + 0x68);
  uVar7 = uVar5;
  if (0 < *(int *)(param_1 + 0x68)) {
    do {
      uVar2 = FUN_180576970(*(undefined8 *)(uVar7 + 8 + *(longlong *)(param_1 + 0x70)));
      if (uVar2 < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = func_0x0001806f88b0(uVar2);
      }
      uVar6 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar6;
      iVar4 = iVar4 + iVar3 + uVar2;
      uVar7 = uVar7 + 8;
    } while ((int)uVar6 < *(int *)(param_1 + 0x68));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar3 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar4 = iVar4 + iVar3;
  }
  *(int *)(param_1 + 0x14) = iVar4;
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

