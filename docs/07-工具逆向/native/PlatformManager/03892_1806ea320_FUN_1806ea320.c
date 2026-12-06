
undefined8 FUN_1806ea320(longlong param_1,longlong param_2,longlong param_3,int param_4)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768d08,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768d08,&UNK_1807689c8,uVar3);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 9) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768d08,9);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    uVar1 = FUN_180730db0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4
                         );
    return uVar1;
  }
  lVar2 = FUN_1806e6490(param_1,param_2,param_3);
  return *(undefined8 *)(*(longlong *)(lVar2 + 0x10) + 8 + (longlong)param_4 * 8);
}

