
void FUN_1801499d8(longlong param_1,longlong param_2)

{
  int *piVar1;
  
  if (*(longlong *)(param_2 + 0x98) != -1) {
    CloseHandle();
    *(undefined8 *)(param_2 + 0x98) = 0xffffffffffffffff;
  }
  if ((*(int *)(param_2 + 0xa0) == 0) && ((*(uint *)(param_2 + 0x38) & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  if (((*(byte *)(param_2 + 0x38) & 0x40) == 0) || ((*(byte *)(param_2 + 0x38) & 0x20) == 0)) {
    piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
    *piVar1 = *piVar1 + 1;
  }
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xffffffbf | 1;
  return;
}

