
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180708590(longlong param_1)

{
  uint uVar1;
  uint uVar2;
  ulonglong uVar3;
  int iVar4;
  int iVar5;
  ulonglong uVar6;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar3 = 0;
  uStack_28 = 0;
  iVar5 = 0;
  if ((*(byte *)(param_1 + 0x28) & 0x3f) != 0) {
    iVar4 = 10;
    iVar5 = 0;
    if ((*(byte *)(param_1 + 0x28) & 1) != 0) {
      iVar5 = iVar4;
      if (-1 < (int)*(uint *)(param_1 + 0x30)) {
        if (*(uint *)(param_1 + 0x30) < 0x80) {
          iVar5 = 1;
        }
        else {
          iVar5 = func_0x0001806f88b0();
        }
      }
      iVar5 = iVar5 + 1;
    }
    if ((*(uint *)(param_1 + 0x28) >> 1 & 1) != 0) {
      iVar5 = iVar5 + 2;
    }
    if ((*(uint *)(param_1 + 0x28) >> 2 & 1) != 0) {
      if (-1 < (int)*(uint *)(param_1 + 0x34)) {
        if (*(uint *)(param_1 + 0x34) < 0x80) {
          iVar4 = 1;
        }
        else {
          iVar4 = func_0x0001806f88b0();
        }
      }
      iVar5 = iVar5 + 1 + iVar4;
    }
    uVar1 = *(uint *)(param_1 + 0x28);
    if ((uVar1 >> 3 & 1) != 0) {
      iVar5 = iVar5 + 2;
    }
    if ((uVar1 >> 4 & 1) != 0) {
      iVar5 = iVar5 + 2;
    }
    if ((uVar1 >> 5 & 1) != 0) {
      iVar5 = iVar5 + 2;
    }
  }
  iVar5 = iVar5 + *(int *)(param_1 + 0x40) * 2;
  uVar6 = uVar3;
  if (0 < *(int *)(param_1 + 0x40)) {
    do {
      uVar1 = FUN_180709860(*(undefined8 *)(*(longlong *)(param_1 + 0x48) + 8 + uVar6));
      if (uVar1 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar1);
      }
      uVar2 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar2;
      iVar5 = iVar5 + iVar4 + uVar1;
      uVar6 = uVar6 + 8;
    } while ((int)uVar2 < *(int *)(param_1 + 0x40));
  }
  iVar4 = FUN_18072fe40(param_1 + 8);
  iVar5 = iVar5 + iVar4;
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    iVar4 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe);
    iVar5 = iVar5 + iVar4;
  }
  *(int *)(param_1 + 0x2c) = iVar5;
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

