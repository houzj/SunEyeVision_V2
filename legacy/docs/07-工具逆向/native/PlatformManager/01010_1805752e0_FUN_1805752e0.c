
int FUN_1805752e0(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  uint uVar3;
  int iVar4;
  int iVar5;
  
  iVar4 = 1;
  iVar5 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    uVar3 = FUN_180574a70(*(undefined8 *)(param_1 + 0x18));
    if (uVar3 < 0x80) {
      iVar5 = 1;
    }
    else {
      iVar5 = func_0x0001806f88b0(uVar3);
    }
    iVar5 = uVar3 + 1 + iVar5;
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    lVar1 = *(longlong *)(param_1 + 0x20);
    uVar2 = *(ulonglong *)(lVar1 + 0x10);
    if (0x7f < (uint)uVar2) {
      iVar4 = func_0x0001806f88b0(uVar2 & 0xffffffff);
    }
    return *(int *)(lVar1 + 0x10) + 1 + iVar4 + iVar5;
  }
  return iVar5;
}

