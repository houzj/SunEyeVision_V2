
void FUN_18070ed60(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  int iVar4;
  longlong lVar5;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_18076dfe0,0x752);
  }
  iVar4 = *(int *)(param_2 + 0x30);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x38);
    uVar2 = FUN_1806f55c0(param_1 + 0x28,iVar4);
    FUN_180578f60(param_1 + 0x28,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x38) - *(int *)(param_1 + 0x30));
    iVar4 = *(int *)(param_1 + 0x30) + iVar4;
    *(int *)(param_1 + 0x30) = iVar4;
    if (**(int **)(param_1 + 0x38) < iVar4) {
      **(int **)(param_1 + 0x38) = iVar4;
    }
  }
  FUN_180578590(param_1 + 0x40,param_2 + 0x40);
  FUN_180578590(param_1 + 0x50,param_2 + 0x50);
  iVar4 = *(int *)(param_2 + 0x68);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x70);
    uVar2 = FUN_1806f55c0(param_1 + 0x60,iVar4);
    FUN_1807056e0(param_1 + 0x60,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x70) - *(int *)(param_1 + 0x68));
    iVar4 = *(int *)(param_1 + 0x68) + iVar4;
    *(int *)(param_1 + 0x68) = iVar4;
    if (**(int **)(param_1 + 0x70) < iVar4) {
      **(int **)(param_1 + 0x70) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0x80);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x88);
    uVar2 = FUN_1806f55c0(param_1 + 0x78,iVar4);
    FUN_180705950(param_1 + 0x78,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x88) - *(int *)(param_1 + 0x80));
    iVar4 = *(int *)(param_1 + 0x80) + iVar4;
    *(int *)(param_1 + 0x80) = iVar4;
    if (**(int **)(param_1 + 0x88) < iVar4) {
      **(int **)(param_1 + 0x88) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0x98);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0xa0);
    uVar2 = FUN_1806f55c0(param_1 + 0x90,iVar4);
    FUN_180705f00(param_1 + 0x90,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0xa0) - *(int *)(param_1 + 0x98));
    iVar4 = *(int *)(param_1 + 0x98) + iVar4;
    *(int *)(param_1 + 0x98) = iVar4;
    if (**(int **)(param_1 + 0xa0) < iVar4) {
      **(int **)(param_1 + 0xa0) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0xb0);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0xb8);
    uVar2 = FUN_1806f55c0(param_1 + 0xa8,iVar4);
    FUN_180705af0(param_1 + 0xa8,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0xb8) - *(int *)(param_1 + 0xb0));
    iVar4 = *(int *)(param_1 + 0xb0) + iVar4;
    *(int *)(param_1 + 0xb0) = iVar4;
    if (**(int **)(param_1 + 0xb8) < iVar4) {
      **(int **)(param_1 + 0xb8) = iVar4;
    }
  }
  if (*(char *)(param_2 + 0x10) != '\0') {
    if ((*(byte *)(param_2 + 0x10) & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      FUN_1806e6190(param_1 + 0x18,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x18));
    }
    if ((*(uint *)(param_2 + 0x10) >> 1 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      FUN_1806e6190(param_1 + 0x20,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x20));
    }
  }
  if ((*(uint *)(param_2 + 0x10) & 0x1fe00) != 0) {
    if ((*(uint *)(param_2 + 0x10) >> 9 & 1) != 0) {
      lVar5 = *(longlong *)(param_2 + 0xc0);
      if (lVar5 == 0) {
        lVar5 = *(longlong *)(lRam000000018085cf50 + 0xc0);
      }
      uVar2 = FUN_1806e3df0(param_1);
      FUN_18070f260(uVar2,lVar5);
    }
    if ((*(uint *)(param_2 + 0x10) >> 10 & 1) != 0) {
      lVar5 = *(longlong *)(param_2 + 200);
      if (lVar5 == 0) {
        lVar5 = *(longlong *)(lRam000000018085cf50 + 200);
      }
      uVar2 = FUN_1806e3f40(param_1);
      FUN_180710280(uVar2,lVar5);
    }
    if ((*(uint *)(param_2 + 0x10) >> 0xb & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x800;
      FUN_1806e6190(param_1 + 0xd0,uRam000000018085ce30,*(undefined8 *)(param_2 + 0xd0));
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

