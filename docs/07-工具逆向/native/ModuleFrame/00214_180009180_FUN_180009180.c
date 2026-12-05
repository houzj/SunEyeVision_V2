
int FUN_180009180(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  ulonglong uVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  
  if ((~*(uint *)(param_1 + 0x10) & 7) == 0) {
    iVar5 = 1;
    if ((uint)(*(int *)(param_1 + 0x28) >> 0x1f ^ *(int *)(param_1 + 0x28) * 2) < 0x80) {
      iVar6 = 1;
    }
    else {
      iVar6 = FUN_1801a6f90();
    }
    lVar2 = *(longlong *)(param_1 + 0x18);
    uVar3 = *(ulonglong *)(lVar2 + 0x10);
    if ((uint)uVar3 < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = FUN_1801a6f90(uVar3 & 0xffffffff);
    }
    iVar1 = *(int *)(lVar2 + 0x10);
    lVar2 = *(longlong *)(param_1 + 0x20);
    uVar3 = *(ulonglong *)(lVar2 + 0x10);
    if (0x7f < (uint)uVar3) {
      iVar5 = FUN_1801a6f90(uVar3 & 0xffffffff);
    }
    iVar5 = iVar5 + *(int *)(lVar2 + 0x10) + iVar6 + 3 + iVar1 + iVar4;
  }
  else {
    iVar5 = FUN_1800090b0();
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar6 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar5 = iVar5 + iVar6;
  }
  *(int *)(param_1 + 0x14) = iVar5;
  return iVar5;
}

