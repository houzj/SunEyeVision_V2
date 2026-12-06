
longlong * FUN_18018d340(longlong *param_1,longlong *param_2,ulonglong *param_3)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  
  puVar4 = (undefined8 *)*param_1;
  puVar5 = (undefined8 *)puVar4[1];
  puVar6 = puVar4;
  if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
    uVar1 = *param_3;
    puVar2 = puVar5;
    do {
      if (((ulonglong)puVar2[4] < uVar1) ||
         (((ulonglong)puVar2[4] <= uVar1 && (*(int *)(puVar2 + 5) < (int)param_3[1])))) {
        puVar3 = (undefined8 *)puVar2[2];
      }
      else {
        if ((*(char *)((longlong)puVar6 + 0x19) != '\0') &&
           ((uVar1 < (ulonglong)puVar2[4] ||
            ((uVar1 <= (ulonglong)puVar2[4] && ((int)param_3[1] < *(int *)(puVar2 + 5))))))) {
          puVar6 = puVar2;
        }
        puVar3 = (undefined8 *)*puVar2;
        puVar4 = puVar2;
      }
      puVar2 = puVar3;
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
    puVar5 = (undefined8 *)*puVar6;
  }
  if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
    do {
      if ((*param_3 < (ulonglong)puVar5[4]) ||
         ((*param_3 <= (ulonglong)puVar5[4] && ((int)param_3[1] < *(int *)(puVar5 + 5))))) {
        puVar2 = (undefined8 *)*puVar5;
        puVar6 = puVar5;
      }
      else {
        puVar2 = (undefined8 *)puVar5[2];
      }
      puVar5 = puVar2;
    } while (*(char *)((longlong)puVar2 + 0x19) == '\0');
  }
  *param_2 = (longlong)puVar4;
  param_2[1] = (longlong)puVar6;
  return param_2;
}

