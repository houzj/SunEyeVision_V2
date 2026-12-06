
int FUN_180571930(longlong param_1)

{
  int iVar1;
  
  if ((uint)*(ulonglong *)(param_1 + 0x10) < 0x80) {
    return *(int *)(param_1 + 0x10) + 1;
  }
  iVar1 = func_0x0001806f88b0(*(ulonglong *)(param_1 + 0x10) & 0xffffffff);
  return iVar1 + *(int *)(param_1 + 0x10);
}

