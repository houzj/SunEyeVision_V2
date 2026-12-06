
int FUN_18000b330(longlong param_1)

{
  int iVar1;
  int iVar2;
  
  iVar1 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    iVar1 = FUN_1801a6fd0(*(longlong *)(param_1 + 0x18) >> 0x3f ^ *(longlong *)(param_1 + 0x18) * 2)
    ;
    iVar1 = iVar1 + 1;
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    if ((uint)(*(int *)(param_1 + 0x20) >> 0x1f ^ *(int *)(param_1 + 0x20) * 2) < 0x80) {
      return iVar1 + 2;
    }
    iVar2 = FUN_1801a6f90();
    return iVar2 + 1 + iVar1;
  }
  return iVar1;
}

