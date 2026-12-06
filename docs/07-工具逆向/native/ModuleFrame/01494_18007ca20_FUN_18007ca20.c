
longlong FUN_18007ca20(longlong *param_1,int *param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined8 *puVar7;
  
  puVar3 = (undefined8 *)*param_1;
  puVar4 = (undefined8 *)puVar3[1];
  puVar7 = puVar3;
  if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
    puVar2 = puVar3;
    puVar5 = puVar4;
    do {
      puVar3 = puVar5;
      if (*(int *)((longlong)puVar3 + 0x1c) < *param_2) {
        puVar5 = (undefined8 *)puVar3[2];
        puVar3 = puVar2;
      }
      else {
        if ((*(char *)((longlong)puVar7 + 0x19) != '\0') &&
           (*param_2 < *(int *)((longlong)puVar3 + 0x1c))) {
          puVar7 = puVar3;
        }
        puVar5 = (undefined8 *)*puVar3;
      }
      puVar2 = puVar3;
    } while (*(char *)((longlong)puVar5 + 0x19) == '\0');
  }
  if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
    puVar4 = (undefined8 *)*puVar7;
  }
  if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
    do {
      if (*param_2 < *(int *)((longlong)puVar4 + 0x1c)) {
        puVar5 = (undefined8 *)*puVar4;
        puVar7 = puVar4;
      }
      else {
        puVar5 = (undefined8 *)puVar4[2];
      }
      puVar4 = puVar5;
    } while (*(char *)((longlong)puVar5 + 0x19) == '\0');
  }
  lVar6 = 0;
  while (puVar3 != puVar7) {
    lVar6 = lVar6 + 1;
    if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
      puVar4 = (undefined8 *)puVar3[2];
      if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)*puVar4 + 0x19);
        puVar3 = puVar4;
        puVar4 = (undefined8 *)*puVar4;
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)*puVar4 + 0x19);
          puVar3 = puVar4;
          puVar4 = (undefined8 *)*puVar4;
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar5 = (undefined8 *)puVar3[1];
        puVar4 = puVar3;
        while ((puVar3 = puVar5, cVar1 == '\0' && (puVar4 == (undefined8 *)puVar3[2]))) {
          cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar5 = (undefined8 *)puVar3[1];
          puVar4 = puVar3;
        }
      }
    }
  }
  return lVar6;
}

