
longlong FUN_1806e31f0(longlong *param_1,ulonglong *param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined8 *puVar8;
  undefined1 auStackX_8 [8];
  
  puVar6 = (undefined8 *)*param_1;
  puVar2 = (undefined8 *)puVar6[1];
  puVar5 = puVar6;
  puVar8 = puVar6;
  if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
    puVar4 = puVar6;
    puVar3 = puVar2;
    do {
      puVar5 = puVar3;
      if ((ulonglong)puVar5[4] < *param_2) {
        puVar3 = (undefined8 *)puVar5[2];
        puVar5 = puVar4;
      }
      else {
        if ((*(char *)((longlong)puVar8 + 0x19) != '\0') && (*param_2 < (ulonglong)puVar5[4])) {
          puVar8 = puVar5;
        }
        puVar3 = (undefined8 *)*puVar5;
      }
      puVar4 = puVar5;
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  if (*(char *)((longlong)puVar8 + 0x19) == '\0') {
    puVar2 = (undefined8 *)*puVar8;
  }
  if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
    do {
      if (*param_2 < (ulonglong)puVar2[4]) {
        puVar3 = (undefined8 *)*puVar2;
        puVar8 = puVar2;
      }
      else {
        puVar3 = (undefined8 *)puVar2[2];
      }
      puVar2 = puVar3;
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  lVar7 = 0;
  puVar2 = puVar5;
  while (puVar2 != puVar8) {
    lVar7 = lVar7 + 1;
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
  if ((puVar5 == (undefined8 *)*puVar6) && (puVar8 == puVar6)) {
    FUN_180727ad0(param_1);
  }
  else {
    while (puVar5 != puVar8) {
      puVar6 = puVar5;
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        puVar6 = (undefined8 *)puVar5[2];
        if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
          cVar1 = *(char *)((longlong)*puVar6 + 0x19);
          puVar2 = (undefined8 *)*puVar6;
          while (cVar1 == '\0') {
            cVar1 = *(char *)((longlong)*puVar2 + 0x19);
            puVar6 = puVar2;
            puVar2 = (undefined8 *)*puVar2;
          }
        }
        else {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar3 = (undefined8 *)puVar5[1];
          puVar2 = puVar5;
          while ((puVar6 = puVar3, cVar1 == '\0' && (puVar2 == (undefined8 *)puVar6[2]))) {
            cVar1 = *(char *)((longlong)puVar6[1] + 0x19);
            puVar3 = (undefined8 *)puVar6[1];
            puVar2 = puVar6;
          }
        }
      }
      FUN_18072d970(param_1,auStackX_8,puVar5);
      puVar5 = puVar6;
    }
  }
  return lVar7;
}

