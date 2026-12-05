
void FUN_18071dd20(undefined8 *param_1,undefined8 *param_2,undefined8 param_3)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 uStackX_18;
  
  uStackX_18 = param_3;
  puVar3 = param_1;
  if (param_1 != param_2) {
    while (puVar3 = puVar3 + 1, puVar3 != param_2) {
      uVar1 = *puVar3;
      cVar4 = FUN_18071fe70(&uStackX_18,uVar1,*param_1);
      if (cVar4 == '\0') {
        cVar4 = FUN_18071fe70(&uStackX_18,uVar1,puVar3[-1]);
        puVar2 = puVar3;
        while (cVar4 != '\0') {
          *puVar2 = puVar2[-1];
          cVar4 = FUN_18071fe70(&uStackX_18,uVar1,puVar2[-2]);
          puVar2 = puVar2 + -1;
        }
        *puVar2 = uVar1;
      }
      else {
        memmove(puVar3 + (1 - ((longlong)puVar3 - (longlong)param_1 >> 3)),param_1);
        *param_1 = uVar1;
      }
    }
  }
  return;
}

