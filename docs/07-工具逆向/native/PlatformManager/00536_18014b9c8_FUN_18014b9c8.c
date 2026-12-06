
void FUN_18014b9c8(longlong param_1,longlong param_2)

{
  int *piVar1;
  uint uVar2;
  
  uVar2 = *(uint *)(param_2 + 0x38);
  if ((uVar2 >> 8 & 1) != 0) {
    piVar1 = (int *)(param_2 + 100);
    *piVar1 = *piVar1 + -1;
    *(uint *)(param_2 + 0x38) = uVar2 & 0xfffffeff;
    if ((((*piVar1 == 0) && ((uVar2 & 1) == 0)) && ((uVar2 & 0x40) != 0)) &&
       (*(uint *)(param_2 + 0x38) = uVar2 & 0xfffffebf, (uVar2 & 0x20) != 0)) {
      piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
      *piVar1 = *piVar1 + -1;
    }
  }
  uVar2 = *(uint *)(param_2 + 0x38);
  if ((uVar2 >> 0xb & 1) != 0) {
    piVar1 = (int *)(param_2 + 100);
    *piVar1 = *piVar1 + -1;
    *(uint *)(param_2 + 0x38) = uVar2 & 0xfffff7ff;
    if (((*piVar1 == 0) && ((uVar2 & 1) == 0)) &&
       (((uVar2 & 0x40) != 0 &&
        (*(uint *)(param_2 + 0x38) = uVar2 & 0xfffff7bf, (uVar2 & 0x20) != 0)))) {
      piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
      *piVar1 = *piVar1 + -1;
    }
  }
  FUN_18014b908(param_1);
  if ((*(int *)(param_2 + 0x60) == 0) && ((*(uint *)(param_2 + 0x38) & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffe7fff;
  if (((*(byte *)(param_2 + 0x38) & 0x40) == 0) || ((*(byte *)(param_2 + 0x38) & 0x20) == 0)) {
    piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
    *piVar1 = *piVar1 + 1;
  }
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xffffffbf | 1;
  return;
}

