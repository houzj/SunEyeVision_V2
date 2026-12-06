
int FUN_1807092f0(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  uint uVar3;
  int iVar4;
  int iVar5;
  
  iVar5 = 0;
  if ((*(byte *)(param_1 + 0x10) & 3) != 0) {
    iVar4 = 1;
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
      uVar3 = FUN_1807093a0(*(undefined8 *)(param_1 + 0x20));
      if (0x7f < uVar3) {
        iVar4 = func_0x0001806f88b0(uVar3);
      }
      iVar5 = iVar5 + 1 + iVar4 + uVar3;
    }
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar4 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar5 = iVar5 + iVar4;
  }
  *(int *)(param_1 + 0x14) = iVar5;
  return iVar5;
}

