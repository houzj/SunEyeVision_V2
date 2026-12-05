
void FUN_1801cc260(undefined8 *param_1,undefined8 *param_2,undefined8 param_3)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  longlong lVar5;
  undefined8 local_res18;
  
  local_res18 = param_3;
  puVar3 = param_1;
  if (param_1 != param_2) {
    while (puVar3 = puVar3 + 1, puVar3 != param_2) {
      uVar1 = *puVar3;
      cVar4 = FUN_1801ce380(&local_res18,uVar1,*param_1);
      if (cVar4 == '\0') {
        cVar4 = FUN_1801ce380(&local_res18,uVar1,puVar3[-1]);
        puVar2 = puVar3;
        while (cVar4 != '\0') {
          *puVar2 = puVar2[-1];
          cVar4 = FUN_1801ce380(&local_res18,uVar1,puVar2[-2]);
          puVar2 = puVar2 + -1;
        }
        *puVar2 = uVar1;
      }
      else {
        lVar5 = (longlong)puVar3 - (longlong)param_1 >> 3;
        memmove(puVar3 + (1 - lVar5),param_1,lVar5 * 8);
        *param_1 = uVar1;
      }
    }
  }
  return;
}

