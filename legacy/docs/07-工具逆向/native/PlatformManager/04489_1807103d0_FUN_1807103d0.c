
void FUN_1807103d0(longlong param_1,longlong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  int iVar5;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_18076dfe0,0x37bc);
  }
  FUN_180578590(param_1 + 0x18,param_2 + 0x18);
  FUN_180578590(param_1 + 0x30,param_2 + 0x30);
  iVar5 = *(int *)(param_2 + 0x60);
  if (iVar5 != 0) {
    lVar1 = *(longlong *)(param_2 + 0x68);
    uVar3 = FUN_1806f55c0(param_1 + 0x58,iVar5);
    FUN_180578f60(param_1 + 0x58,uVar3,lVar1 + 8,iVar5,
                  **(int **)(param_1 + 0x68) - *(int *)(param_1 + 0x60));
    iVar5 = *(int *)(param_1 + 0x60) + iVar5;
    *(int *)(param_1 + 0x60) = iVar5;
    if (**(int **)(param_1 + 0x68) < iVar5) {
      **(int **)(param_1 + 0x68) = iVar5;
    }
  }
  if ((*(uint *)(param_2 + 0x10) & 0x3fc) != 0) {
    if ((*(uint *)(param_2 + 0x10) >> 2 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
      FUN_1806e6190(param_1 + 0x48,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x48));
    }
    if ((*(uint *)(param_2 + 0x10) >> 3 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
      FUN_1806e6190(param_1 + 0x50,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x50));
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

