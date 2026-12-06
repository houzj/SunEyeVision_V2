
longlong FUN_1806e9850(longlong param_1,longlong param_2,longlong param_3,longlong param_4)

{
  longlong lVar1;
  longlong *plVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768e78,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768e78,&UNK_180768978,uVar3);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 10) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768e78,10);
  }
  if (param_4 == 0) {
    param_4 = *(longlong *)(param_1 + 0x50);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    lVar1 = FUN_18072c320(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                          *(undefined8 *)(param_3 + 0x68),param_4);
    return lVar1;
  }
  plVar2 = (longlong *)FUN_1806e6490(param_1,param_2,param_3);
  lVar1 = *plVar2;
  if (lVar1 == 0) {
    plVar2 = (longlong *)func_0x0001806e6320(param_1,param_3);
    lVar1 = *plVar2;
  }
  return lVar1;
}

