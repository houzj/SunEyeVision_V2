
int FUN_180575370(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  uint uVar3;
  int iVar4;
  int iVar5;
  
  if ((~*(uint *)(param_1 + 0x10) & 3) == 0) {
    uVar3 = FUN_180574a70(*(undefined8 *)(param_1 + 0x18));
    iVar4 = 1;
    if (uVar3 < 0x80) {
      iVar5 = 1;
    }
    else {
      iVar5 = func_0x0001806f88b0(uVar3);
    }
    lVar1 = *(longlong *)(param_1 + 0x20);
    uVar2 = *(ulonglong *)(lVar1 + 0x10);
    if (0x7f < (uint)uVar2) {
      iVar4 = func_0x0001806f88b0(uVar2 & 0xffffffff);
    }
    iVar4 = iVar4 + *(int *)(lVar1 + 0x10) + uVar3 + 2 + iVar5;
  }
  else {
    iVar4 = FUN_1805752e0();
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar5 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar4 = iVar4 + iVar5;
  }
  *(int *)(param_1 + 0x14) = iVar4;
  return iVar4;
}

