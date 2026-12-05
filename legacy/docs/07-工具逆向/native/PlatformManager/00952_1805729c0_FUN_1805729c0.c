
int FUN_1805729c0(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  ulonglong uVar3;
  int iVar4;
  int iVar5;
  
  if ((~*(uint *)(param_1 + 0x10) & 3) == 0) {
    lVar2 = *(longlong *)(param_1 + 0x18);
    uVar3 = *(ulonglong *)(lVar2 + 0x10);
    iVar4 = 1;
    if ((uint)uVar3 < 0x80) {
      iVar5 = 1;
    }
    else {
      iVar5 = func_0x0001806f88b0(uVar3 & 0xffffffff);
    }
    iVar1 = *(int *)(lVar2 + 0x10);
    lVar2 = *(longlong *)(param_1 + 0x20);
    uVar3 = *(ulonglong *)(lVar2 + 0x10);
    if (0x7f < (uint)uVar3) {
      iVar4 = func_0x0001806f88b0(uVar3 & 0xffffffff);
    }
    iVar4 = iVar4 + *(int *)(lVar2 + 0x10) + iVar1 + 2 + iVar5;
  }
  else {
    iVar4 = FUN_180572930();
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar5 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar4 = iVar4 + iVar5;
  }
  *(int *)(param_1 + 0x14) = iVar4;
  return iVar4;
}

