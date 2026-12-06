
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180575b70(longlong param_1)

{
  int iVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 auStack_58 [32];
  undefined4 uStack_38;
  ulonglong uStack_30;
  
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  iVar3 = 0;
  uStack_38 = 0;
  iVar2 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    if ((uint)(*(int *)(param_1 + 0x38) >> 0x1f ^ *(int *)(param_1 + 0x38) * 2) < 0x80) {
      iVar2 = 1;
    }
    else {
      iVar2 = func_0x0001806f88b0();
    }
    iVar2 = iVar2 + 1;
  }
  iVar6 = 0;
  iVar4 = 0;
  lVar7 = 8;
  if (0 < *(int *)(param_1 + 0x18)) {
    lVar8 = 8;
    iVar6 = 0;
    do {
      iVar5 = *(int *)(lVar8 + *(longlong *)(param_1 + 0x20));
      if ((uint)(iVar5 >> 0x1f ^ iVar5 * 2) < 0x80) {
        iVar5 = 1;
      }
      else {
        iVar5 = func_0x0001806f88b0();
      }
      iVar4 = iVar4 + 1;
      iVar6 = iVar6 + iVar5;
      lVar8 = lVar8 + 4;
    } while (iVar4 < *(int *)(param_1 + 0x18));
  }
  iVar4 = *(int *)(param_1 + 0x18);
  iVar5 = 0;
  if (0 < *(int *)(param_1 + 0x28)) {
    do {
      iVar1 = *(int *)(lVar7 + *(longlong *)(param_1 + 0x30));
      if ((uint)(iVar1 >> 0x1f ^ iVar1 * 2) < 0x80) {
        iVar1 = 1;
      }
      else {
        iVar1 = func_0x0001806f88b0();
      }
      iVar5 = iVar5 + 1;
      iVar3 = iVar3 + iVar1;
      lVar7 = lVar7 + 4;
    } while (iVar5 < *(int *)(param_1 + 0x28));
  }
  iVar2 = iVar2 + iVar4 + iVar6 + *(int *)(param_1 + 0x28) + iVar3;
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar3 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar2 = iVar2 + iVar3;
  }
  *(int *)(param_1 + 0x14) = iVar2;
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_58);
  return;
}

