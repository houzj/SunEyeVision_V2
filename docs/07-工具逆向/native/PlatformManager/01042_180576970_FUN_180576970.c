
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180576970(longlong param_1)

{
  int iVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  longlong lVar5;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  iVar3 = 0;
  uStack_28 = 0;
  iVar4 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    if ((uint)(*(int *)(param_1 + 0x28) >> 0x1f ^ *(int *)(param_1 + 0x28) * 2) < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = func_0x0001806f88b0();
    }
    iVar4 = iVar4 + 1;
  }
  iVar2 = 0;
  if (0 < *(int *)(param_1 + 0x18)) {
    lVar5 = 8;
    do {
      iVar1 = *(int *)(lVar5 + *(longlong *)(param_1 + 0x20));
      if ((uint)(iVar1 >> 0x1f ^ iVar1 * 2) < 0x80) {
        iVar1 = 1;
      }
      else {
        iVar1 = func_0x0001806f88b0();
      }
      iVar2 = iVar2 + 1;
      iVar3 = iVar3 + iVar1;
      lVar5 = lVar5 + 4;
    } while (iVar2 < *(int *)(param_1 + 0x18));
  }
  iVar4 = iVar4 + *(int *)(param_1 + 0x18) + iVar3;
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar3 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar4 = iVar4 + iVar3;
  }
  *(int *)(param_1 + 0x14) = iVar4;
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

