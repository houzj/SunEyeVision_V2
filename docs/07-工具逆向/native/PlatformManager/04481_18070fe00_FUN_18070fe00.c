
void FUN_18070fe00(longlong param_1,longlong param_2)

{
  int iVar1;
  longlong lVar2;
  ulonglong uVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_18076dfe0,0x2b05);
  }
  iVar1 = *(int *)(param_2 + 0x38);
  if (iVar1 != 0) {
    lVar2 = *(longlong *)(param_2 + 0x40);
    uVar4 = FUN_1806f55c0(param_1 + 0x30,iVar1);
    FUN_1807060a0(param_1 + 0x30,uVar4,lVar2 + 8,iVar1,
                  **(int **)(param_1 + 0x40) - *(int *)(param_1 + 0x38));
    *(int *)(param_1 + 0x38) = *(int *)(param_1 + 0x38) + iVar1;
    if (**(int **)(param_1 + 0x40) < *(int *)(param_1 + 0x38)) {
      **(int **)(param_1 + 0x40) = *(int *)(param_1 + 0x38);
    }
  }
  FUN_1807319d0(param_1 + 8,param_2 + 8);
  if ((*(byte *)(param_2 + 0x20) & 1) != 0) {
    uVar3 = *(ulonglong *)(param_2 + 0x20);
    if ((*(byte *)(param_1 + 0x20) & 1) == 0) {
      uVar5 = FUN_180571530();
    }
    else {
      uVar5 = *(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe;
    }
    FUN_1806f6d10(uVar5,uVar3 & 0xfffffffffffffffe);
  }
  return;
}

