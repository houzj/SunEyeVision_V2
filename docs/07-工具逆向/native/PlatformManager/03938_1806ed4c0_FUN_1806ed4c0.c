
void FUN_1806ed4c0(longlong param_1,longlong param_2,longlong param_3,undefined4 param_4)

{
  undefined4 auStack_38 [2];
  undefined4 uStack_30;
  
  uStack_30 = 0;
  auStack_38[0] = param_4;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768b10,&UNK_180768940);
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768b10,&UNK_180768978);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 3) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768b10,3);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_180734220(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                  *(undefined1 *)(param_3 + 0x3c),param_4,param_3);
    return;
  }
  FUN_1806e6950(param_1,param_2,param_3,auStack_38);
  return;
}

