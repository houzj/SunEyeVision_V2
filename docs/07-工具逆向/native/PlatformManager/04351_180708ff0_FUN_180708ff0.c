
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180708ff0(longlong param_1)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  uint uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar5 = 0;
  iVar3 = 0;
  uStack_28 = 0;
  uVar1 = *(uint *)(param_1 + 0x28);
  if ((uVar1 & 0xf) != 0) {
    iVar3 = 0;
    if ((uVar1 & 1) != 0) {
      iVar3 = 2;
    }
    if ((uVar1 >> 1 & 1) != 0) {
      iVar3 = iVar3 + 2;
    }
    if ((uVar1 >> 2 & 1) != 0) {
      iVar3 = iVar3 + 2;
    }
    if ((uVar1 >> 3 & 1) != 0) {
      iVar3 = iVar3 + 2;
    }
  }
  iVar3 = iVar3 + *(int *)(param_1 + 0x38) * 2;
  uVar6 = uVar5;
  if (0 < *(int *)(param_1 + 0x38)) {
    do {
      uVar1 = FUN_180709860(*(undefined8 *)(*(longlong *)(param_1 + 0x40) + 8 + uVar6));
      if (uVar1 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = func_0x0001806f88b0(uVar1);
      }
      uVar4 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar4;
      iVar3 = iVar3 + iVar2 + uVar1;
      uVar6 = uVar6 + 8;
    } while ((int)uVar4 < *(int *)(param_1 + 0x38));
  }
  iVar2 = FUN_18072fe40(param_1 + 8);
  iVar3 = iVar3 + iVar2;
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    iVar2 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe);
    iVar3 = iVar3 + iVar2;
  }
  *(int *)(param_1 + 0x2c) = iVar3;
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

