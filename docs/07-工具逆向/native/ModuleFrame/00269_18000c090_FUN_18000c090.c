
int FUN_18000c090(longlong param_1)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  
  iVar3 = 0;
  iVar2 = 1;
  iVar4 = 10;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    iVar3 = iVar4;
    if (-1 < (int)*(uint *)(param_1 + 0x18)) {
      if (*(uint *)(param_1 + 0x18) < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = FUN_1801a6f90();
      }
    }
    iVar3 = iVar3 + 1;
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    if (-1 < (int)*(uint *)(param_1 + 0x1c)) {
      if (*(uint *)(param_1 + 0x1c) < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = FUN_1801a6f90();
      }
    }
    iVar3 = iVar3 + 1 + iVar4;
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    uVar1 = FUN_18000b3b0(*(undefined8 *)(param_1 + 0x20));
    if (uVar1 < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = FUN_1801a6f90(uVar1);
    }
    iVar3 = iVar3 + 1 + iVar4 + uVar1;
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    uVar1 = FUN_180008950(*(undefined8 *)(param_1 + 0x28));
    if (uVar1 < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = FUN_1801a6f90(uVar1);
    }
    iVar3 = iVar3 + 1 + iVar4 + uVar1;
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    uVar1 = FUN_180009180(*(undefined8 *)(param_1 + 0x30));
    if (uVar1 < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = FUN_1801a6f90(uVar1);
    }
    iVar3 = iVar3 + 1 + iVar4 + uVar1;
  }
  if ((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) {
    uVar1 = FUN_180009810(*(undefined8 *)(param_1 + 0x50));
    if (uVar1 < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = FUN_1801a6f90(uVar1);
    }
    iVar3 = iVar3 + 1 + iVar4 + uVar1;
  }
  if ((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) {
    if (0x7f < (uint)(*(int *)(param_1 + 0x58) >> 0x1f ^ *(int *)(param_1 + 0x58) * 2)) {
      iVar2 = FUN_1801a6f90();
    }
    iVar3 = iVar2 + 1 + iVar3;
  }
  return iVar3;
}

