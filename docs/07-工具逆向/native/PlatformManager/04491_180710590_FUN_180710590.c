
void FUN_180710590(longlong param_1,longlong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  int iVar5;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_18076dfe0,0x345f);
  }
  iVar5 = *(int *)(param_2 + 0x20);
  if (iVar5 != 0) {
    lVar1 = *(longlong *)(param_2 + 0x28);
    uVar3 = FUN_1806f55c0(param_1 + 0x18,iVar5);
    FUN_180706170(param_1 + 0x18,uVar3,lVar1 + 8,iVar5,
                  **(int **)(param_1 + 0x28) - *(int *)(param_1 + 0x20));
    iVar5 = *(int *)(param_1 + 0x20) + iVar5;
    *(int *)(param_1 + 0x20) = iVar5;
    if (**(int **)(param_1 + 0x28) < iVar5) {
      **(int **)(param_1 + 0x28) = iVar5;
    }
  }
  if ((*(uint *)(param_2 + 0x10) & 0x1fe) != 0) {
    if ((*(uint *)(param_2 + 0x10) >> 1 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      FUN_1806e6190(param_1 + 0x30,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x30));
    }
    if ((*(uint *)(param_2 + 0x10) >> 2 & 1) != 0) {
      uVar3 = *(undefined8 *)(param_2 + 0x38);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
      *(undefined8 *)(param_1 + 0x38) = uVar3;
    }
    if ((*(uint *)(param_2 + 0x10) >> 3 & 1) != 0) {
      uVar3 = *(undefined8 *)(param_2 + 0x40);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
      *(undefined8 *)(param_1 + 0x40) = uVar3;
    }
    if ((*(uint *)(param_2 + 0x10) >> 4 & 1) != 0) {
      uVar3 = *(undefined8 *)(param_2 + 0x48);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
      *(undefined8 *)(param_1 + 0x48) = uVar3;
    }
    if ((*(uint *)(param_2 + 0x10) >> 5 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x20;
      FUN_1806e6190(param_1 + 0x50,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x50));
    }
    if ((*(uint *)(param_2 + 0x10) >> 6 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x40;
      FUN_1806e6190(param_1 + 0x58,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x58));
    }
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

