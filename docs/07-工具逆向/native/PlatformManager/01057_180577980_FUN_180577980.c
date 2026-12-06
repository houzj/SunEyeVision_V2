
void FUN_180577980(longlong param_1,longlong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  int iVar5;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_1807c5460,0x11fb);
  }
  iVar5 = *(int *)(param_2 + 0x20);
  if (iVar5 != 0) {
    lVar1 = *(longlong *)(param_2 + 0x28);
    uVar3 = FUN_1806f55c0(param_1 + 0x18,iVar5);
    FUN_180579360(param_1 + 0x18,uVar3,lVar1 + 8,iVar5,
                  **(int **)(param_1 + 0x28) - *(int *)(param_1 + 0x20));
    iVar5 = *(int *)(param_1 + 0x20) + iVar5;
    *(int *)(param_1 + 0x20) = iVar5;
    if (**(int **)(param_1 + 0x28) < iVar5) {
      **(int **)(param_1 + 0x28) = iVar5;
    }
  }
  iVar5 = *(int *)(param_2 + 0x38);
  if (iVar5 != 0) {
    lVar1 = *(longlong *)(param_2 + 0x40);
    uVar3 = FUN_1806f55c0(param_1 + 0x30,iVar5);
    FUN_180579440(param_1 + 0x30,uVar3,lVar1 + 8,iVar5,
                  **(int **)(param_1 + 0x40) - *(int *)(param_1 + 0x38));
    iVar5 = *(int *)(param_1 + 0x38) + iVar5;
    *(int *)(param_1 + 0x38) = iVar5;
    if (**(int **)(param_1 + 0x40) < iVar5) {
      **(int **)(param_1 + 0x40) = iVar5;
    }
  }
  iVar5 = *(int *)(param_2 + 0x50);
  if (iVar5 != 0) {
    lVar1 = *(longlong *)(param_2 + 0x58);
    uVar3 = FUN_1806f55c0(param_1 + 0x48,iVar5);
    FUN_180579520(param_1 + 0x48,uVar3,lVar1 + 8,iVar5,
                  **(int **)(param_1 + 0x58) - *(int *)(param_1 + 0x50));
    iVar5 = *(int *)(param_1 + 0x50) + iVar5;
    *(int *)(param_1 + 0x50) = iVar5;
    if (**(int **)(param_1 + 0x58) < iVar5) {
      **(int **)(param_1 + 0x58) = iVar5;
    }
  }
  iVar5 = *(int *)(param_2 + 0x68);
  if (iVar5 != 0) {
    lVar1 = *(longlong *)(param_2 + 0x70);
    uVar3 = FUN_1806f55c0(param_1 + 0x60,iVar5);
    FUN_180579600(param_1 + 0x60,uVar3,lVar1 + 8,iVar5,
                  **(int **)(param_1 + 0x70) - *(int *)(param_1 + 0x68));
    iVar5 = *(int *)(param_1 + 0x68) + iVar5;
    *(int *)(param_1 + 0x68) = iVar5;
    if (**(int **)(param_1 + 0x70) < iVar5) {
      **(int **)(param_1 + 0x70) = iVar5;
    }
  }
  if (((*(uint *)(param_2 + 0x10) & 0xff0) != 0) && ((*(uint *)(param_2 + 0x10) >> 4 & 1) != 0)) {
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
    FUN_1806e6190(param_1 + 0x78,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x78));
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar2 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar4 = FUN_180571530();
    }
    else {
      uVar4 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1806f6d10(uVar4,uVar2 & 0xfffffffffffffffe);
  }
  return;
}

