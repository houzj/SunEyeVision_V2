
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180573eb0(longlong param_1)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  longlong lVar5;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  iVar4 = 0;
  uStack_28 = 0;
  iVar3 = *(int *)(param_1 + 0x20);
  if (0 < iVar3) {
    lVar5 = 0;
    do {
      uVar1 = FUN_1805738f0(*(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8 + lVar5));
      if (uVar1 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = func_0x0001806f88b0(uVar1);
      }
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 8;
      iVar3 = iVar3 + iVar2 + uVar1;
    } while (iVar4 < *(int *)(param_1 + 0x20));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar4 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar3 = iVar3 + iVar4;
  }
  *(int *)(param_1 + 0x14) = iVar3;
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

