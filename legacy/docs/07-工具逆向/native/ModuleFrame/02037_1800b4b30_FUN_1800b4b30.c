
longlong FUN_1800b4b30(longlong *param_1,ulonglong *param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined1 local_res8 [8];
  
  puVar6 = (undefined8 *)*param_1;
  puVar2 = (undefined8 *)puVar6[1];
  puVar7 = puVar6;
  if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
    puVar5 = puVar6;
    puVar3 = puVar2;
    do {
      puVar6 = puVar3;
      if ((ulonglong)puVar6[4] < *param_2) {
        puVar3 = (undefined8 *)puVar6[2];
        puVar6 = puVar5;
      }
      else {
        if ((*(char *)((longlong)puVar7 + 0x19) != '\0') && (*param_2 < (ulonglong)puVar6[4])) {
          puVar7 = puVar6;
        }
        puVar3 = (undefined8 *)*puVar6;
      }
      puVar5 = puVar6;
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
    puVar2 = (undefined8 *)*puVar7;
  }
  if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
    do {
      if (*param_2 < (ulonglong)puVar2[4]) {
        puVar3 = (undefined8 *)*puVar2;
        puVar7 = puVar2;
      }
      else {
        puVar3 = (undefined8 *)puVar2[2];
      }
      puVar2 = puVar3;
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  lVar4 = 0;
  puVar2 = puVar6;
  while (puVar2 != puVar7) {
    lVar4 = lVar4 + 1;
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
        puVar5 = (undefined8 *)puVar2[1];
        puVar3 = puVar2;
        while ((puVar2 = puVar5, cVar1 == '\0' && (puVar3 == (undefined8 *)puVar2[2]))) {
          cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar5 = (undefined8 *)puVar2[1];
          puVar3 = puVar2;
        }
      }
    }
  }
  FUN_18006ef40(param_1,local_res8,puVar6);
  return lVar4;
}

