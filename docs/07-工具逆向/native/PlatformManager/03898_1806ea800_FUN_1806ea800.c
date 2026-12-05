
undefined8 FUN_1806ea800(longlong param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768b60,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768b60,&UNK_180768978,uVar3);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 4) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768b60,4);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    uVar1 = func_0x0001807311f0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                                *(undefined8 *)(param_3 + 0x88));
    return uVar1;
  }
  puVar2 = (undefined8 *)FUN_1806e6490(param_1,param_2,param_3);
  return *puVar2;
}

