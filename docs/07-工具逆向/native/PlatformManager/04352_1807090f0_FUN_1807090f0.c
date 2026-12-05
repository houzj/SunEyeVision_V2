
int FUN_1807090f0(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  int iVar3;
  uint uVar4;
  int iVar5;
  int iVar6;
  
  iVar6 = 0;
  if ((*(byte *)(param_1 + 0x10) & 0x3f) != 0) {
    iVar5 = 1;
    if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x18);
      uVar2 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar2 < 0x80) {
        iVar6 = 1;
      }
      else {
        iVar6 = func_0x0001806f88b0(uVar2 & 0xffffffff);
      }
      iVar6 = *(int *)(lVar1 + 0x10) + 1 + iVar6;
    }
    if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x20);
      uVar2 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar2 < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = func_0x0001806f88b0(uVar2 & 0xffffffff);
      }
      iVar6 = iVar6 + 1 + *(int *)(lVar1 + 0x10) + iVar3;
    }
    if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x28);
      uVar2 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar2 < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = func_0x0001806f88b0(uVar2 & 0xffffffff);
      }
      iVar6 = iVar6 + 1 + *(int *)(lVar1 + 0x10) + iVar3;
    }
    if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
      uVar4 = FUN_180709220(*(undefined8 *)(param_1 + 0x30));
      if (0x7f < uVar4) {
        iVar5 = func_0x0001806f88b0(uVar4);
      }
      iVar6 = iVar6 + 1 + iVar5 + uVar4;
    }
    if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
      iVar6 = iVar6 + 2;
    }
    if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
      iVar6 = iVar6 + 2;
    }
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar5 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar6 = iVar6 + iVar5;
  }
  *(int *)(param_1 + 0x14) = iVar6;
  return iVar6;
}

