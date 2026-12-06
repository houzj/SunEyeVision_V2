
int FUN_1805748f0(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  int iVar3;
  uint uVar4;
  int iVar5;
  int iVar6;
  
  iVar5 = 1;
  iVar6 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    if ((uint)(*(int *)(param_1 + 0x18) >> 0x1f ^ *(int *)(param_1 + 0x18) * 2) < 0x80) {
      iVar6 = 1;
    }
    else {
      iVar6 = func_0x0001806f88b0();
    }
    iVar6 = iVar6 + 1;
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    if ((uint)(*(int *)(param_1 + 0x1c) >> 0x1f ^ *(int *)(param_1 + 0x1c) * 2) < 0x80) {
      iVar3 = 1;
    }
    else {
      iVar3 = func_0x0001806f88b0();
    }
    iVar6 = iVar6 + 1 + iVar3;
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    lVar1 = *(longlong *)(param_1 + 0x20);
    uVar2 = *(ulonglong *)(lVar1 + 0x10);
    if ((uint)uVar2 < 0x80) {
      iVar3 = 1;
    }
    else {
      iVar3 = func_0x0001806f88b0(uVar2 & 0xffffffff);
    }
    iVar6 = iVar6 + 1 + *(int *)(lVar1 + 0x10) + iVar3;
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    lVar1 = *(longlong *)(param_1 + 0x28);
    uVar2 = *(ulonglong *)(lVar1 + 0x10);
    if ((uint)uVar2 < 0x80) {
      iVar3 = 1;
    }
    else {
      iVar3 = func_0x0001806f88b0(uVar2 & 0xffffffff);
    }
    iVar6 = iVar6 + 1 + *(int *)(lVar1 + 0x10) + iVar3;
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    lVar1 = *(longlong *)(param_1 + 0x30);
    uVar2 = *(ulonglong *)(lVar1 + 0x10);
    if ((uint)uVar2 < 0x80) {
      iVar3 = 1;
    }
    else {
      iVar3 = func_0x0001806f88b0(uVar2 & 0xffffffff);
    }
    iVar6 = iVar6 + 1 + iVar3 + *(int *)(lVar1 + 0x10);
  }
  if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
    if ((uint)(*(int *)(param_1 + 0x40) >> 0x1f ^ *(int *)(param_1 + 0x40) * 2) < 0x80) {
      iVar3 = 1;
    }
    else {
      iVar3 = func_0x0001806f88b0();
    }
    iVar6 = iVar6 + 1 + iVar3;
  }
  if ((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) {
    uVar4 = FUN_1805730d0(*(undefined8 *)(param_1 + 0x38));
    if (0x7f < uVar4) {
      iVar5 = func_0x0001806f88b0(uVar4);
    }
    return uVar4 + 1 + iVar5 + iVar6;
  }
  return iVar6;
}

