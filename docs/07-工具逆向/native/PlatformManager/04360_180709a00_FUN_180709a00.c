
int FUN_180709a00(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  uint uVar3;
  int iVar4;
  int iVar5;
  
  if ((~*(uint *)(param_1 + 0x10) & 3) == 0) {
    lVar1 = *(longlong *)(param_1 + 0x18);
    uVar2 = *(ulonglong *)(lVar1 + 0x10);
    uVar3 = (uint)uVar2;
    if (uVar3 < 0x80) {
      iVar5 = uVar3 + 4;
    }
    else {
      iVar5 = func_0x0001806f88b0(uVar2 & 0xffffffff);
      iVar5 = *(int *)(lVar1 + 0x10) + 3 + iVar5;
    }
  }
  else {
    iVar5 = 0;
    if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x18);
      uVar2 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar2 < 0x80) {
        iVar5 = 1;
      }
      else {
        iVar5 = func_0x0001806f88b0(uVar2 & 0xffffffff);
      }
      iVar5 = *(int *)(lVar1 + 0x10) + 1 + iVar5;
    }
    if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
      iVar5 = iVar5 + 2;
    }
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar4 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar5 = iVar5 + iVar4;
  }
  *(int *)(param_1 + 0x14) = iVar5;
  return iVar5;
}

