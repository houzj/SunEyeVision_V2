
undefined8 *
FUN_18071e440(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
             undefined8 *param_5)

{
  undefined8 uVar1;
  char cVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong lVar5;
  
  puVar3 = param_5;
  if ((param_1 != param_2) && (param_3 != param_4)) {
    do {
      while (cVar2 = FUN_18071fe70(&stack0x00000030,*param_3,*param_1), cVar2 != '\0') {
        uVar1 = *param_3;
        param_3 = param_3 + 1;
        puVar3 = param_5 + 1;
        *param_5 = uVar1;
        param_5 = puVar3;
        if (param_3 == param_4) goto code_r0x00018071e4c5;
      }
      uVar1 = *param_1;
      param_1 = param_1 + 1;
      puVar3 = param_5 + 1;
      *param_5 = uVar1;
      param_5 = puVar3;
    } while (param_1 != param_2);
  }
code_r0x00018071e4c5:
  lVar5 = (longlong)param_2 - (longlong)param_1 >> 3;
  memmove(puVar3,param_1,lVar5 * 8);
  lVar4 = (longlong)param_4 - (longlong)param_3 >> 3;
  memmove(puVar3 + lVar5,param_3,lVar4 * 8);
  return puVar3 + lVar5 + lVar4;
}

