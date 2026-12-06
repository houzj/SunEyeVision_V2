
int FUN_1805738f0(longlong param_1)

{
  int iVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  
  if ((~*(uint *)(param_1 + 0x10) & 7) == 0) {
    iVar3 = 1;
    if ((uint)(*(int *)(param_1 + 0x18) >> 0x1f ^ *(int *)(param_1 + 0x18) * 2) < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = func_0x0001806f88b0();
    }
    if ((uint)(*(int *)(param_1 + 0x1c) >> 0x1f ^ *(int *)(param_1 + 0x1c) * 2) < 0x80) {
      iVar1 = 1;
    }
    else {
      iVar1 = func_0x0001806f88b0();
    }
    uVar2 = FUN_1805730d0(*(undefined8 *)(param_1 + 0x20));
    if (0x7f < uVar2) {
      iVar3 = func_0x0001806f88b0(uVar2);
    }
    iVar3 = iVar3 + uVar2 + iVar1 + iVar4 + 3;
  }
  else {
    iVar3 = FUN_180573830();
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar4 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar3 = iVar3 + iVar4;
  }
  *(int *)(param_1 + 0x14) = iVar3;
  return iVar3;
}

