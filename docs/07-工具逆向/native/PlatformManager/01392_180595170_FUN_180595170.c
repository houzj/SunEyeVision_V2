
undefined8 FUN_180595170(undefined8 param_1,undefined8 *param_2)

{
  byte bVar1;
  longlong lVar2;
  char cVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  
  puVar6 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puVar6 = (undefined8 *)*param_2;
  }
  lVar2 = 0;
  do {
    lVar4 = lVar2;
    bVar1 = (&UNK_1807cc050)[lVar4];
    if (*(byte *)((longlong)puVar6 + lVar4) != bVar1) goto code_r0x0001805951aa;
    lVar2 = lVar4 + 1;
  } while (lVar4 + 1 != 7);
  bVar1 = (&UNK_1807cc050)[lVar4];
code_r0x0001805951aa:
  if (bVar1 <= *(byte *)((longlong)puVar6 + lVar4)) {
    return 0;
  }
  cVar3 = FUN_18057a5b0(3);
  if (cVar3 != '\0') {
    if (0xf < (ulonglong)param_2[3]) {
      param_2 = (undefined8 *)*param_2;
    }
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,3,&UNK_1807cc080,&UNK_1807cc028,0x189,param_2);
  }
  return 1;
}

