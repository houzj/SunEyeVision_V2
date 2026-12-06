
int FUN_180004380(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  int iVar3;
  int iVar4;
  
  if ((~*(uint *)(param_1 + 0x10) & 3) == 0) {
    iVar3 = 1;
    if ((uint)(*(int *)(param_1 + 0x20) >> 0x1f ^ *(int *)(param_1 + 0x20) * 2) < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = FUN_1801a6f90();
    }
    lVar1 = *(longlong *)(param_1 + 0x18);
    uVar2 = *(ulonglong *)(lVar1 + 0x10);
    if (0x7f < (uint)uVar2) {
      iVar3 = FUN_1801a6f90(uVar2 & 0xffffffff);
    }
    iVar3 = iVar3 + *(int *)(lVar1 + 0x10) + iVar4 + 2;
  }
  else {
    iVar3 = FUN_1800042f0();
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar4 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar3 = iVar3 + iVar4;
  }
  *(int *)(param_1 + 0x14) = iVar3;
  return iVar3;
}

