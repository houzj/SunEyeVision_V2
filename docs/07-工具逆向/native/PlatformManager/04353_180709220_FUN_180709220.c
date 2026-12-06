
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180709220(longlong param_1)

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
  iVar3 = 0;
  if ((*(byte *)(param_1 + 0x28) & 1) != 0) {
    iVar3 = 3;
  }
  iVar3 = iVar3 + *(int *)(param_1 + 0x38) * 2;
  if (0 < *(int *)(param_1 + 0x38)) {
    lVar5 = 0;
    do {
      uVar1 = FUN_180709860(*(undefined8 *)(*(longlong *)(param_1 + 0x40) + 8 + lVar5));
      if (uVar1 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = func_0x0001806f88b0(uVar1);
      }
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 8;
      iVar3 = iVar3 + iVar2 + uVar1;
    } while (iVar4 < *(int *)(param_1 + 0x38));
  }
  iVar4 = FUN_18072fe40(param_1 + 8);
  iVar3 = iVar3 + iVar4;
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    iVar4 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe);
    iVar3 = iVar3 + iVar4;
  }
  *(int *)(param_1 + 0x2c) = iVar3;
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

