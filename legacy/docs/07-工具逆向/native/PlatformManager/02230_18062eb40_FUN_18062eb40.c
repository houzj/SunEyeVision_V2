
undefined8
FUN_18062eb40(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
             longlong *param_5)

{
  undefined4 uVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  
  puVar4 = (undefined8 *)(*param_2 + 0x20);
  if (0xf < *(ulonglong *)(*param_2 + 0x38)) {
    puVar4 = (undefined8 *)*puVar4;
  }
  uVar1 = atoi(puVar4);
  uVar2 = FUN_1806a9330();
  FUN_1806a9690(uVar2,uVar1);
  _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
  lVar3 = -1;
  do {
    lVar3 = lVar3 + 1;
  } while (*(char *)(param_3 + lVar3) != '\0');
  *param_5 = lVar3;
  return 0;
}

