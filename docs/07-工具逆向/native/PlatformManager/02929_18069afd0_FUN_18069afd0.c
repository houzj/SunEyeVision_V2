
int FUN_18069afd0(longlong param_1)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  int iVar7;
  
  lVar1 = param_1 + 8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  iVar7 = 0;
  puVar4 = (undefined8 *)**(undefined8 **)(param_1 + 0x30);
  while (puVar4 != *(undefined8 **)(param_1 + 0x30)) {
    if ((puVar4[5] != 0) &&
       ((((iVar3 = *(int *)(puVar4 + 4), iVar3 == 13999 || (iVar3 - 11999U < 0x3e9)) ||
         (iVar3 < 11000)) || (0x3712 < iVar3)))) {
      iVar7 = iVar7 + 1;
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
  return iVar7;
}

