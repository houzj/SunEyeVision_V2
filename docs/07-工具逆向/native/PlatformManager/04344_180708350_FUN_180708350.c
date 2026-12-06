
int FUN_180708350(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  int iVar3;
  uint uVar4;
  int iVar5;
  int iVar6;
  
  iVar6 = 0;
  iVar5 = 1;
  if (*(char *)(param_1 + 0x10) != '\0') {
    if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x18);
      uVar2 = *(ulonglong *)(lVar1 + 0x10);
      iVar6 = iVar5;
      if (0x7f < (uint)uVar2) {
        iVar6 = func_0x0001806f88b0(uVar2 & 0xffffffff);
      }
      iVar6 = *(int *)(lVar1 + 0x10) + 1 + iVar6;
    }
    if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
      if ((int)*(uint *)(param_1 + 0x20) < 0) {
        iVar3 = 10;
      }
      else {
        iVar3 = iVar5;
        if (0x7f < *(uint *)(param_1 + 0x20)) {
          iVar3 = func_0x0001806f88b0();
        }
      }
      iVar6 = iVar6 + 1 + iVar3;
    }
    if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
      if ((int)*(uint *)(param_1 + 0x24) < 0) {
        iVar3 = 10;
      }
      else {
        iVar3 = iVar5;
        if (0x7f < *(uint *)(param_1 + 0x24)) {
          iVar3 = func_0x0001806f88b0();
        }
      }
      iVar6 = iVar6 + 1 + iVar3;
    }
    if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
      if ((int)*(uint *)(param_1 + 0x38) < 0) {
        iVar3 = 10;
      }
      else {
        iVar3 = iVar5;
        if (0x7f < *(uint *)(param_1 + 0x38)) {
          iVar3 = func_0x0001806f88b0();
        }
      }
      iVar6 = iVar6 + 1 + iVar3;
    }
    if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x28);
      uVar2 = *(ulonglong *)(lVar1 + 0x10);
      iVar3 = iVar5;
      if (0x7f < (uint)uVar2) {
        iVar3 = func_0x0001806f88b0(uVar2 & 0xffffffff);
      }
      iVar6 = iVar6 + 1 + *(int *)(lVar1 + 0x10) + iVar3;
    }
    if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x30);
      uVar2 = *(ulonglong *)(lVar1 + 0x10);
      iVar3 = iVar5;
      if (0x7f < (uint)uVar2) {
        iVar3 = func_0x0001806f88b0(uVar2 & 0xffffffff);
      }
      iVar6 = iVar6 + 1 + iVar3 + *(int *)(lVar1 + 0x10);
    }
    if ((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x40);
      uVar2 = *(ulonglong *)(lVar1 + 0x10);
      iVar3 = iVar5;
      if (0x7f < (uint)uVar2) {
        iVar3 = func_0x0001806f88b0(uVar2 & 0xffffffff);
      }
      iVar6 = iVar6 + 1 + *(int *)(lVar1 + 0x10) + iVar3;
    }
    if ((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) {
      iVar3 = 10;
      if ((-1 < (int)*(uint *)(param_1 + 0x3c)) && (iVar3 = iVar5, 0x7f < *(uint *)(param_1 + 0x3c))
         ) {
        iVar3 = func_0x0001806f88b0();
      }
      iVar6 = iVar6 + 1 + iVar3;
    }
  }
  if ((*(uint *)(param_1 + 0x10) & 0x300) != 0) {
    if ((*(uint *)(param_1 + 0x10) & 0x100) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x48);
      uVar2 = *(ulonglong *)(lVar1 + 0x10);
      iVar3 = iVar5;
      if (0x7f < (uint)uVar2) {
        iVar3 = func_0x0001806f88b0(uVar2 & 0xffffffff);
      }
      iVar6 = iVar6 + 1 + *(int *)(lVar1 + 0x10) + iVar3;
    }
    if ((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) {
      uVar4 = FUN_180708590(*(undefined8 *)(param_1 + 0x50));
      if (0x7f < uVar4) {
        iVar5 = func_0x0001806f88b0(uVar4);
      }
      iVar6 = iVar6 + 1 + iVar5 + uVar4;
    }
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar5 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar6 = iVar6 + iVar5;
  }
  *(int *)(param_1 + 0x14) = iVar6;
  return iVar6;
}

