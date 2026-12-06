
void FUN_1806e83b0(longlong param_1,longlong param_2,longlong param_3,longlong param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768d40,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768d40,&UNK_1807689c8,uVar3);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 9) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768d40,9);
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    uVar2 = func_0x0001806e6830(param_1,param_2,param_3);
    lVar1 = FUN_1805784a0(uVar2);
    if (lVar1 == param_4) {
      return;
    }
  }
  else {
    lVar1 = FUN_18072f220(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                          *(undefined1 *)(param_3 + 0x3c),param_3);
  }
  FUN_180577f30(lVar1,param_4,0,0xffffffffffffffff);
  return;
}

