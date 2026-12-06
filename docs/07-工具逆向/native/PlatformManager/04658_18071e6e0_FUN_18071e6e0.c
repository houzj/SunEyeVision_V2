
undefined8 *
FUN_18071e6e0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
             undefined8 *param_5)

{
  char cVar1;
  undefined8 *puVar2;
  
  puVar2 = param_2;
  if (param_1 != param_2) {
    while (puVar2 = param_2, param_3 != param_4) {
      while( true ) {
        puVar2 = param_2 + -1;
        cVar1 = FUN_18071fe70(&stack0x00000030,param_4[-1],param_2[-1]);
        param_5 = param_5 + -1;
        if (cVar1 == '\0') break;
        *param_5 = *puVar2;
        param_2 = puVar2;
        if (param_1 == puVar2) goto code_r0x00018071e769;
      }
      *param_5 = param_4[-1];
      param_4 = param_4 + -1;
    }
  }
code_r0x00018071e769:
  param_5 = param_5 + -((longlong)param_4 - (longlong)param_3 >> 3);
  memmove(param_5,param_3);
  memmove(param_5 + -((longlong)puVar2 - (longlong)param_1 >> 3),param_1);
  return param_5 + -((longlong)puVar2 - (longlong)param_1 >> 3);
}

