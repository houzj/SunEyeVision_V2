
bool FUN_1806982f0(longlong param_1,int param_2)

{
  longlong lVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puStackX_8;
  
  lVar1 = param_1 + 8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  puVar3 = *(undefined8 **)(param_1 + 0x30);
  cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
  puStackX_8 = puVar3;
  puVar5 = (undefined8 *)puVar3[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar5 + 4) < param_2) {
      puVar4 = (undefined8 *)puVar5[2];
      puVar5 = puStackX_8;
    }
    else {
      puVar4 = (undefined8 *)*puVar5;
    }
    puStackX_8 = puVar5;
    puVar5 = puVar4;
    cVar2 = *(char *)((longlong)puVar4 + 0x19);
  }
  if ((puStackX_8 == puVar3) || (param_2 < *(int *)(puStackX_8 + 4))) {
    puStackX_8 = puVar3;
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return puStackX_8 != puVar3;
}

