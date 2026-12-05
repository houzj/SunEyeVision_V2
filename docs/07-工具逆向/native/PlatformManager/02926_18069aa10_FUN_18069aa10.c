
void FUN_18069aa10(longlong param_1)

{
  longlong lVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  
  lVar1 = param_1 + 8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  puVar3 = *(undefined8 **)(param_1 + 0x30);
  puVar4 = (undefined8 *)*puVar3;
  while (puVar4 != puVar3) {
    if (puVar4[5] != 0) {
      *(undefined1 *)(puVar4[5] + 0x1d0) = 0;
    }
    if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
      puVar5 = (undefined8 *)puVar4[2];
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        cVar2 = *(char *)((longlong)*puVar5 + 0x19);
        puVar4 = puVar5;
        puVar5 = (undefined8 *)*puVar5;
        while (cVar2 == '\0') {
          cVar2 = *(char *)((longlong)*puVar5 + 0x19);
          puVar4 = puVar5;
          puVar5 = (undefined8 *)*puVar5;
        }
      }
      else {
        cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar6 = (undefined8 *)puVar4[1];
        puVar5 = puVar4;
        while ((puVar4 = puVar6, cVar2 == '\0' && (puVar5 == (undefined8 *)puVar4[2]))) {
          cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar6 = (undefined8 *)puVar4[1];
          puVar5 = puVar4;
        }
      }
    }
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

