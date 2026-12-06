
int FUN_180009810(longlong param_1)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  
  uVar1 = *(uint *)(param_1 + 0x10);
  if ((~uVar1 & 7) == 0) {
    iVar3 = 0xf;
  }
  else {
    iVar3 = 0;
    if ((uVar1 & 1) != 0) {
      iVar3 = 5;
    }
    if ((uVar1 >> 1 & 1) != 0) {
      iVar3 = iVar3 + 5;
    }
    if ((uVar1 >> 2 & 1) != 0) {
      iVar3 = iVar3 + 5;
    }
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar2 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar3 = iVar3 + iVar2;
  }
  *(int *)(param_1 + 0x14) = iVar3;
  return iVar3;
}

