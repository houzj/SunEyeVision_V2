
int FUN_18000db10(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  
  if ((~*(uint *)(param_1 + 0x10) & 0xf) == 0) {
    iVar5 = 1;
    if ((uint)(*(int *)(param_1 + 0x18) >> 0x1f ^ *(int *)(param_1 + 0x18) * 2) < 0x80) {
      iVar6 = 1;
    }
    else {
      iVar6 = FUN_1801a6f90();
    }
    if ((uint)(*(int *)(param_1 + 0x1c) >> 0x1f ^ *(int *)(param_1 + 0x1c) * 2) < 0x80) {
      iVar3 = 1;
    }
    else {
      iVar3 = FUN_1801a6f90();
    }
    if ((uint)(*(int *)(param_1 + 0x28) >> 0x1f ^ *(int *)(param_1 + 0x28) * 2) < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = FUN_1801a6f90();
    }
    lVar1 = *(longlong *)(param_1 + 0x20);
    uVar2 = *(ulonglong *)(lVar1 + 0x10);
    if (0x7f < (uint)uVar2) {
      iVar5 = FUN_1801a6f90(uVar2 & 0xffffffff);
    }
    iVar5 = iVar5 + *(int *)(lVar1 + 0x10) + iVar4 + iVar6 + iVar3 + 4;
  }
  else {
    iVar5 = FUN_18000da20();
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar6 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar5 = iVar5 + iVar6;
  }
  *(int *)(param_1 + 0x14) = iVar5;
  return iVar5;
}

