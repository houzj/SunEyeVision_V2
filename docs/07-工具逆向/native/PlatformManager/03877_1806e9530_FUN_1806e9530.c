
ulonglong FUN_1806e9530(longlong param_1,longlong param_2,longlong param_3)

{
  ulonglong uVar1;
  uint *puVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768d50,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768d50,&UNK_180768978,uVar3);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 8) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768d50,8);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    uVar1 = func_0x000180730530(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                                *(undefined4 *)(*(longlong *)(param_3 + 0x88) + 0x10));
    return uVar1;
  }
  puVar2 = (uint *)FUN_1806e6490(param_1,param_2,param_3);
  return (ulonglong)*puVar2;
}

