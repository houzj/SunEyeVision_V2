
void FUN_18070dd20(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  int iVar4;
  longlong lVar5;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_18076dfe0,0xe36);
  }
  iVar4 = *(int *)(param_2 + 0x28);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x30);
    uVar2 = FUN_1806f55c0(param_1 + 0x20,iVar4);
    FUN_180705af0(param_1 + 0x20,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x30) - *(int *)(param_1 + 0x28));
    iVar4 = *(int *)(param_1 + 0x28) + iVar4;
    *(int *)(param_1 + 0x28) = iVar4;
    if (**(int **)(param_1 + 0x30) < iVar4) {
      **(int **)(param_1 + 0x30) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0x40);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x48);
    uVar2 = FUN_1806f55c0(param_1 + 0x38,iVar4);
    FUN_180705af0(param_1 + 0x38,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x48) - *(int *)(param_1 + 0x40));
    iVar4 = *(int *)(param_1 + 0x40) + iVar4;
    *(int *)(param_1 + 0x40) = iVar4;
    if (**(int **)(param_1 + 0x48) < iVar4) {
      **(int **)(param_1 + 0x48) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0x58);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x60);
    uVar2 = FUN_1806f55c0(param_1 + 0x50,iVar4);
    FUN_1807056e0(param_1 + 0x50,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x60) - *(int *)(param_1 + 0x58));
    iVar4 = *(int *)(param_1 + 0x58) + iVar4;
    *(int *)(param_1 + 0x58) = iVar4;
    if (**(int **)(param_1 + 0x60) < iVar4) {
      **(int **)(param_1 + 0x60) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0x70);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x78);
    uVar2 = FUN_1806f55c0(param_1 + 0x68,iVar4);
    FUN_180705950(param_1 + 0x68,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x78) - *(int *)(param_1 + 0x70));
    iVar4 = *(int *)(param_1 + 0x70) + iVar4;
    *(int *)(param_1 + 0x70) = iVar4;
    if (**(int **)(param_1 + 0x78) < iVar4) {
      **(int **)(param_1 + 0x78) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0x88);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x90);
    uVar2 = FUN_1806f55c0(param_1 + 0x80,iVar4);
    FUN_1807057b0(param_1 + 0x80,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x90) - *(int *)(param_1 + 0x88));
    iVar4 = *(int *)(param_1 + 0x88) + iVar4;
    *(int *)(param_1 + 0x88) = iVar4;
    if (**(int **)(param_1 + 0x90) < iVar4) {
      **(int **)(param_1 + 0x90) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0xa0);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0xa8);
    uVar2 = FUN_1806f55c0(param_1 + 0x98,iVar4);
    FUN_180705e30(param_1 + 0x98,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0xa8) - *(int *)(param_1 + 0xa0));
    iVar4 = *(int *)(param_1 + 0xa0) + iVar4;
    *(int *)(param_1 + 0xa0) = iVar4;
    if (**(int **)(param_1 + 0xa8) < iVar4) {
      **(int **)(param_1 + 0xa8) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0xc0);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 200);
    uVar2 = FUN_1806f55c0(param_1 + 0xb8,iVar4);
    FUN_180705880(param_1 + 0xb8,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 200) - *(int *)(param_1 + 0xc0));
    iVar4 = *(int *)(param_1 + 0xc0) + iVar4;
    *(int *)(param_1 + 0xc0) = iVar4;
    if (**(int **)(param_1 + 200) < iVar4) {
      **(int **)(param_1 + 200) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0xd8);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0xe0);
    uVar2 = FUN_1806f55c0(param_1 + 0xd0,iVar4);
    FUN_180578f60(param_1 + 0xd0,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0xe0) - *(int *)(param_1 + 0xd8));
    iVar4 = *(int *)(param_1 + 0xd8) + iVar4;
    *(int *)(param_1 + 0xd8) = iVar4;
    if (**(int **)(param_1 + 0xe0) < iVar4) {
      **(int **)(param_1 + 0xe0) = iVar4;
    }
  }
  if (*(char *)(param_2 + 0x10) != '\0') {
    if ((*(byte *)(param_2 + 0x10) & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      FUN_1806e6190(param_1 + 0x18,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x18));
    }
    if ((*(uint *)(param_2 + 0x10) >> 7 & 1) != 0) {
      lVar5 = *(longlong *)(param_2 + 0xb0);
      if (lVar5 == 0) {
        lVar5 = *(longlong *)(lRam000000018085cf18 + 0xb0);
      }
      uVar2 = FUN_1806e3ca0(param_1);
      FUN_18070f7e0(uVar2,lVar5);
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

