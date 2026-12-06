
undefined1 *
FUN_1806ea220(longlong param_1,undefined1 *param_2,longlong param_3,longlong param_4,int param_5)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_4 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_4,&UNK_180768cf0,&UNK_180768940,0);
  }
  if (*(int *)(param_4 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_4,&UNK_180768cf0,&UNK_1807689c8,uVar3);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_4 + 0x3c) * 4) != 9) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_4,&UNK_180768cf0,9);
  }
  if (*(char *)(param_4 + 0x44) == '\0') {
    lVar2 = FUN_1806e6490(param_1,param_3,param_4);
    uVar1 = *(undefined8 *)(*(longlong *)(lVar2 + 0x10) + 8 + (longlong)param_5 * 8);
  }
  else {
    uVar1 = FUN_180730db0(*(int *)(param_1 + 0x34) + param_3,*(undefined4 *)(param_4 + 0x38),param_5
                         );
  }
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  FUN_180577f30(param_2,uVar1,0,0xffffffffffffffff);
  return param_2;
}

