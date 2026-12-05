
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805762f0(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  int iVar3;
  int iVar4;
  longlong lVar5;
  int iVar6;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  iVar6 = 0;
  uStack_28 = 0;
  iVar4 = *(int *)(param_1 + 0x20);
  if (0 < iVar4) {
    lVar5 = 0;
    do {
      lVar1 = *(longlong *)(*(longlong *)(param_1 + 0x28) + 8 + lVar5);
      uVar2 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar2 < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = func_0x0001806f88b0(uVar2 & 0xffffffff);
      }
      iVar6 = iVar6 + 1;
      lVar5 = lVar5 + 8;
      iVar4 = iVar4 + *(int *)(lVar1 + 0x10) + iVar3;
    } while (iVar6 < *(int *)(param_1 + 0x20));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar6 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar4 = iVar4 + iVar6;
  }
  *(int *)(param_1 + 0x14) = iVar4;
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

