
int FUN_180573830(longlong param_1)

{
  int iVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  
  iVar3 = 1;
  iVar4 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    if ((uint)(*(int *)(param_1 + 0x18) >> 0x1f ^ *(int *)(param_1 + 0x18) * 2) < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = func_0x0001806f88b0();
    }
    iVar4 = iVar4 + 1;
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    if ((uint)(*(int *)(param_1 + 0x1c) >> 0x1f ^ *(int *)(param_1 + 0x1c) * 2) < 0x80) {
      iVar1 = 1;
    }
    else {
      iVar1 = func_0x0001806f88b0();
    }
    iVar4 = iVar4 + 1 + iVar1;
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    uVar2 = FUN_1805730d0(*(undefined8 *)(param_1 + 0x20));
    if (0x7f < uVar2) {
      iVar3 = func_0x0001806f88b0(uVar2);
    }
    return uVar2 + 1 + iVar3 + iVar4;
  }
  return iVar4;
}

