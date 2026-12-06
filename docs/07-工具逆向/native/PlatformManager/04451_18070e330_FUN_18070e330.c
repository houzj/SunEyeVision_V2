
void FUN_18070e330(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  int iVar4;
  longlong lVar5;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_18076dfe0,0x17d2);
  }
  iVar4 = *(int *)(param_2 + 0x28);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x30);
    uVar2 = FUN_1806f55c0(param_1 + 0x20,iVar4);
    FUN_180705a20(param_1 + 0x20,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x30) - *(int *)(param_1 + 0x28));
    iVar4 = *(int *)(param_1 + 0x28) + iVar4;
    *(int *)(param_1 + 0x28) = iVar4;
    if (**(int **)(param_1 + 0x30) < iVar4) {
      **(int **)(param_1 + 0x30) = iVar4;
    }
  }
  if (*(char *)(param_2 + 0x10) != '\0') {
    if ((*(byte *)(param_2 + 0x10) & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      FUN_1806e6190(param_1 + 0x18,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x18));
    }
    if ((*(uint *)(param_2 + 0x10) >> 2 & 1) != 0) {
      lVar5 = *(longlong *)(param_2 + 0x38);
      if (lVar5 == 0) {
        lVar5 = *(longlong *)(lRam000000018085ced8 + 0x38);
      }
      uVar2 = FUN_1806e3d00(param_1);
      FUN_18070e4e0(uVar2,lVar5);
    }
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar1 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar3 = FUN_180571530();
    }
    else {
      uVar3 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1806f6d10(uVar3,uVar1 & 0xfffffffffffffffe);
  }
  return;
}

