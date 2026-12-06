
int FUN_180005830(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  
  iVar4 = 1;
  iVar5 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    if ((uint)(*(int *)(param_1 + 0x20) >> 0x1f ^ *(int *)(param_1 + 0x20) * 2) < 0x80) {
      iVar5 = 1;
    }
    else {
      iVar5 = FUN_1801a6f90();
    }
    iVar5 = iVar5 + 1;
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    lVar1 = *(longlong *)(param_1 + 0x18);
    uVar2 = *(ulonglong *)(lVar1 + 0x10);
    if ((uint)uVar2 < 0x80) {
      iVar3 = 1;
    }
    else {
      iVar3 = FUN_1801a6f90(uVar2 & 0xffffffff);
    }
    iVar5 = iVar5 + 1 + *(int *)(lVar1 + 0x10) + iVar3;
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    if ((uint)(*(int *)(param_1 + 0x24) >> 0x1f ^ *(int *)(param_1 + 0x24) * 2) < 0x80) {
      iVar3 = 1;
    }
    else {
      iVar3 = FUN_1801a6f90();
    }
    iVar5 = iVar5 + 1 + iVar3;
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    lVar1 = *(longlong *)(param_1 + 0x28);
    uVar2 = *(ulonglong *)(lVar1 + 0x10);
    if (0x7f < (uint)uVar2) {
      iVar4 = FUN_1801a6f90(uVar2 & 0xffffffff);
    }
    return *(int *)(lVar1 + 0x10) + 1 + iVar4 + iVar5;
  }
  return iVar5;
}

