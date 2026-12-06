
void FUN_180151d24(longlong param_1)

{
  int *piVar1;
  uint uVar2;
  uint uVar3;
  
  CloseHandle(*(undefined8 *)(param_1 + 0xd8));
  if ((*(uint *)(param_1 + 0x38) & 0x100) != 0) {
    FUN_180150854(param_1);
  }
  *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) & 0xfffe7fff;
  if (((*(byte *)(param_1 + 0x38) & 0x40) == 0) || ((*(byte *)(param_1 + 0x38) & 0x20) == 0)) {
    piVar1 = (int *)(*(longlong *)(param_1 + 0x10) + 0x10);
    *piVar1 = *piVar1 + 1;
  }
  uVar2 = *(uint *)(param_1 + 0x38);
  uVar3 = uVar2 & 0xffffffbf;
  *(uint *)(param_1 + 0x38) = uVar3 | 1;
  if ((*(int *)(param_1 + 0x60) == 0) && ((uVar2 & 4) == 0)) {
    *(uint *)(param_1 + 0x38) = uVar3 | 5;
    *(undefined8 *)(param_1 + 0x30) = *(undefined8 *)(*(longlong *)(param_1 + 0x10) + 0x58);
    *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x58) = param_1;
  }
  return;
}

