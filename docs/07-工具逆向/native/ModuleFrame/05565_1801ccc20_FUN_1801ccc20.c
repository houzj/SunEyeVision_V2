
undefined8 *
FUN_1801ccc20(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
             undefined8 *param_5)

{
  char cVar1;
  longlong lVar2;
  undefined8 *puVar3;
  
  puVar3 = param_2;
  if (param_1 != param_2) {
    while (puVar3 = param_2, param_3 != param_4) {
      while( true ) {
        puVar3 = param_2 + -1;
        cVar1 = FUN_1801ce380(&stack0x00000030,param_4[-1],param_2[-1]);
        param_5 = param_5 + -1;
        if (cVar1 == '\0') break;
        *param_5 = *puVar3;
        param_2 = puVar3;
        if (param_1 == puVar3) goto LAB_1801ccca9;
      }
      *param_5 = param_4[-1];
      param_4 = param_4 + -1;
    }
  }
LAB_1801ccca9:
  lVar2 = (longlong)param_4 - (longlong)param_3 >> 3;
  param_5 = param_5 + -lVar2;
  memmove(param_5,param_3,lVar2 * 8);
  lVar2 = (longlong)puVar3 - (longlong)param_1 >> 3;
  memmove(param_5 + -lVar2,param_1,lVar2 * 8);
  return param_5 + -lVar2;
}

