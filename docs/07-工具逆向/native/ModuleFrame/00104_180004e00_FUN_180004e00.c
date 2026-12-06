
int FUN_180004e00(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  int iVar3;
  int iVar4;
  
  iVar3 = 1;
  iVar4 = 0;
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    lVar1 = *(longlong *)(param_1 + 0x48);
    uVar2 = *(ulonglong *)(lVar1 + 0x10);
    if ((uint)uVar2 < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = FUN_1801a6f90(uVar2 & 0xffffffff);
    }
    iVar4 = *(int *)(lVar1 + 0x10) + 1 + iVar4;
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    lVar1 = *(longlong *)(param_1 + 0x50);
    uVar2 = *(ulonglong *)(lVar1 + 0x10);
    if (0x7f < (uint)uVar2) {
      iVar3 = FUN_1801a6f90(uVar2 & 0xffffffff);
    }
    return *(int *)(lVar1 + 0x10) + 1 + iVar3 + iVar4;
  }
  return iVar4;
}

