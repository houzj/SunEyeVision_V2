
int FUN_18000b3b0(longlong param_1)

{
  int iVar1;
  int iVar2;
  uint uVar3;
  
  if ((~*(uint *)(param_1 + 0x10) & 3) == 0) {
    iVar1 = FUN_1801a6fd0(*(longlong *)(param_1 + 0x18) >> 0x3f ^ *(longlong *)(param_1 + 0x18) * 2)
    ;
    uVar3 = *(int *)(param_1 + 0x20) >> 0x1f ^ *(int *)(param_1 + 0x20) * 2;
    if (uVar3 < 0x80) {
      iVar1 = iVar1 + 3;
    }
    else {
      iVar2 = FUN_1801a6f90(uVar3);
      iVar1 = iVar1 + 2 + iVar2;
    }
  }
  else {
    iVar1 = FUN_18000b330();
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar2 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar1 = iVar1 + iVar2;
  }
  *(int *)(param_1 + 0x14) = iVar1;
  return iVar1;
}

