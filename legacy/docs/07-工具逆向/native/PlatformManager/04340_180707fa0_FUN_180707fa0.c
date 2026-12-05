
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180707fa0(longlong param_1)

{
  longlong lVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  uint uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar6 = 0;
  uStack_28 = 0;
  iVar4 = 0;
  if ((*(byte *)(param_1 + 0x10) & 5) != 0) {
    iVar4 = 0;
    if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x18);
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
      uVar2 = FUN_1807080c0(*(undefined8 *)(param_1 + 0x38));
      if (uVar2 < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = func_0x0001806f88b0(uVar2);
      }
      iVar4 = iVar4 + 1 + iVar3 + uVar2;
    }
  }
  iVar4 = iVar4 + *(int *)(param_1 + 0x28);
  uVar7 = uVar6;
  if (0 < *(int *)(param_1 + 0x28)) {
    do {
      uVar2 = FUN_1807081a0(*(undefined8 *)(*(longlong *)(param_1 + 0x30) + 8 + uVar7));
      if (uVar2 < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = func_0x0001806f88b0(uVar2);
      }
      uVar5 = (int)uVar6 + 1;
      uVar6 = (ulonglong)uVar5;
      iVar4 = iVar4 + iVar3 + uVar2;
      uVar7 = uVar7 + 8;
    } while ((int)uVar5 < *(int *)(param_1 + 0x28));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar3 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar4 = iVar4 + iVar3;
  }
  *(int *)(param_1 + 0x14) = iVar4;
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

