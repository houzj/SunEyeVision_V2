
longlong FUN_18003c420(undefined8 param_1,int *param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined8 *puVar7;
  
  puVar2 = (undefined8 *)DAT_1802b21a0[1];
  puVar5 = DAT_1802b21a0;
  puVar7 = DAT_1802b21a0;
  if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
    puVar3 = puVar2;
    do {
      if (*(int *)(puVar3 + 4) < *param_2) {
        puVar4 = (undefined8 *)puVar3[2];
      }
      else {
        if ((*(char *)((longlong)puVar7 + 0x19) != '\0') && (*param_2 < *(int *)(puVar3 + 4))) {
          puVar7 = puVar3;
        }
        puVar4 = (undefined8 *)*puVar3;
        puVar5 = puVar3;
      }
      puVar3 = puVar4;
    } while (*(char *)((longlong)puVar4 + 0x19) == '\0');
  }
  if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
    puVar2 = (undefined8 *)*puVar7;
  }
  if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
    do {
      if (*param_2 < *(int *)(puVar2 + 4)) {
        puVar3 = (undefined8 *)*puVar2;
        puVar7 = puVar2;
      }
      else {
        puVar3 = (undefined8 *)puVar2[2];
      }
      puVar2 = puVar3;
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  lVar6 = 0;
  puVar2 = puVar5;
  while (puVar2 != puVar7) {
    lVar6 = lVar6 + 1;
    if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
      puVar3 = (undefined8 *)puVar2[2];
      if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)*puVar3 + 0x19);
        puVar2 = puVar3;
        puVar3 = (undefined8 *)*puVar3;
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)*puVar3 + 0x19);
          puVar2 = puVar3;
          puVar3 = (undefined8 *)*puVar3;
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
        puVar4 = (undefined8 *)puVar2[1];
        puVar3 = puVar2;
        while ((puVar2 = puVar4, cVar1 == '\0' && (puVar3 == (undefined8 *)puVar2[2]))) {
          cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar4 = (undefined8 *)puVar2[1];
          puVar3 = puVar2;
        }
      }
    }
  }
  if ((puVar5 == (undefined8 *)*DAT_1802b21a0) && (puVar7 == DAT_1802b21a0)) {
    FUN_18003c5a0();
    return lVar6;
  }
  while (puVar5 != puVar7) {
    if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
      puVar2 = (undefined8 *)puVar5[2];
      if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)*puVar2 + 0x19);
        puVar5 = puVar2;
        puVar2 = (undefined8 *)*puVar2;
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)*puVar2 + 0x19);
          puVar5 = puVar2;
          puVar2 = (undefined8 *)*puVar2;
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
        puVar3 = (undefined8 *)puVar5[1];
        puVar2 = puVar5;
        while ((puVar5 = puVar3, cVar1 == '\0' && (puVar2 == (undefined8 *)puVar5[2]))) {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar3 = (undefined8 *)puVar5[1];
          puVar2 = puVar5;
        }
      }
    }
    FUN_18003c0d0();
  }
  return lVar6;
}

