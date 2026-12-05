
undefined8 FUN_1806eb8b0(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  longlong *plVar5;
  
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768a28,&UNK_180768940);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768a28,&UNK_1807689c8);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 10) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768a28,10);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    uVar4 = FUN_180732fa0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38));
    return uVar4;
  }
  cVar2 = func_0x0001806e3890(param_3);
  if (cVar2 == '\0') {
    plVar5 = (longlong *)func_0x0001806e6830(param_1,param_2,param_3);
  }
  else {
    uVar4 = func_0x0001806e6830(param_1,param_2,param_3);
    plVar5 = (longlong *)FUN_1806fcda0(uVar4);
  }
  *(int *)(plVar5 + 1) = (int)plVar5[1] + -1;
  piVar1 = (int *)plVar5[2];
  uVar4 = *(undefined8 *)(piVar1 + (longlong)(int)plVar5[1] * 2 + 2);
  *piVar1 = *piVar1 + -1;
  piVar1 = (int *)plVar5[2];
  if ((int)plVar5[1] < *piVar1) {
    *(undefined8 *)(piVar1 + (longlong)(int)plVar5[1] * 2 + 2) =
         *(undefined8 *)(piVar1 + (longlong)*piVar1 * 2 + 2);
  }
  if (*plVar5 == 0) {
    return uVar4;
  }
  uVar3 = func_0x0001806bcab0(uVar4,0);
  func_0x0001806bc360(uVar4,uVar3);
  return uVar3;
}

