
int FUN_180707f00(longlong param_1)

{
  int iVar1;
  int iVar2;
  
  iVar1 = 0;
  if ((*(byte *)(param_1 + 0x10) & 3) != 0) {
    iVar2 = 10;
    if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
      iVar1 = iVar2;
      if (-1 < (int)*(uint *)(param_1 + 0x18)) {
        if (*(uint *)(param_1 + 0x18) < 0x80) {
          iVar1 = 1;
        }
        else {
          iVar1 = func_0x0001806f88b0();
        }
      }
      iVar1 = iVar1 + 1;
    }
    if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
      if (-1 < (int)*(uint *)(param_1 + 0x1c)) {
        if (*(uint *)(param_1 + 0x1c) < 0x80) {
          iVar2 = 1;
        }
        else {
          iVar2 = func_0x0001806f88b0();
        }
      }
      iVar1 = iVar1 + 1 + iVar2;
    }
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar2 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar1 = iVar1 + iVar2;
  }
  *(int *)(param_1 + 0x14) = iVar1;
  return iVar1;
}

