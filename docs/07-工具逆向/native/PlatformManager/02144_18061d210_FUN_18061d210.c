
longlong FUN_18061d210(longlong param_1)

{
  longlong lVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  
  lVar1 = param_1 + 0x1b0;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  lVar6 = 0;
  puVar3 = (undefined8 *)**(undefined8 **)(param_1 + 0x1d8);
  while (puVar3 != *(undefined8 **)(param_1 + 0x1d8)) {
    if (*(int *)(puVar3 + 8) == 1) {
      lVar6 = lVar6 + 1;
    }
    if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
      puVar4 = (undefined8 *)puVar3[2];
      if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
        cVar2 = *(char *)((longlong)*puVar4 + 0x19);
        puVar3 = puVar4;
        puVar4 = (undefined8 *)*puVar4;
        while (cVar2 == '\0') {
          cVar2 = *(char *)((longlong)*puVar4 + 0x19);
          puVar3 = puVar4;
          puVar4 = (undefined8 *)*puVar4;
        }
      }
      else {
        cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar5 = (undefined8 *)puVar3[1];
        puVar4 = puVar3;
        while ((puVar3 = puVar5, cVar2 == '\0' && (puVar4 == (undefined8 *)puVar3[2]))) {
          cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar5 = (undefined8 *)puVar3[1];
          puVar4 = puVar3;
        }
      }
    }
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return lVar6;
}

