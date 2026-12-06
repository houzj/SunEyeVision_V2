
undefined8 FUN_1806eb6b0(longlong param_1,longlong param_2,longlong param_3,int param_4)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined4 uVar4;
  
  uVar4 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768ed8,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768ed8,&UNK_1807689c8,uVar4);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 10) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768ed8,10);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    uVar2 = FUN_180731cd0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4
                         );
    return uVar2;
  }
  cVar1 = func_0x0001806e3890(param_3);
  if (cVar1 == '\0') {
    lVar3 = func_0x0001806e6830(param_1,param_2,param_3);
  }
  else {
    uVar2 = func_0x0001806e6830(param_1,param_2,param_3);
    lVar3 = FUN_1806fcda0(uVar2);
  }
  return *(undefined8 *)(*(longlong *)(lVar3 + 0x10) + 8 + (longlong)param_4 * 8);
}

