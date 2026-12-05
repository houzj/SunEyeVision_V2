
void FUN_1806a9690(longlong param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puStackX_18;
  undefined8 uVar5;
  
  if (param_2 != 0x45a) {
    uVar5 = 0xfffffffffffffffe;
    if (param_1 != 0) {
      EnterCriticalSection();
    }
    puVar2 = *(undefined8 **)(param_1 + 0x28);
    cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
    puStackX_18 = puVar2;
    puVar4 = (undefined8 *)puVar2[1];
    while (cVar1 == '\0') {
      if (*(int *)(puVar4 + 4) < param_2) {
        puVar3 = (undefined8 *)puVar4[2];
        puVar4 = puStackX_18;
      }
      else {
        puVar3 = (undefined8 *)*puVar4;
      }
      puStackX_18 = puVar4;
      puVar4 = puVar3;
      cVar1 = *(char *)((longlong)puVar3 + 0x19);
    }
    if ((puStackX_18 == puVar2) || (param_2 < *(int *)(puStackX_18 + 4))) {
      puStackX_18 = puVar2;
    }
    if (puStackX_18 != puVar2) {
      if (puStackX_18[6] != 0) {
        UnmapViewOfFile();
        puStackX_18[6] = 0;
      }
      if (puStackX_18[5] != 0) {
        CloseHandle();
        puStackX_18[5] = 0;
      }
      puStackX_18[5] = 0;
      puStackX_18[6] = 0;
      FUN_180577de0(puStackX_18 + 7,&UNK_1807c90ad,0,param_4,uVar5);
    }
    LeaveCriticalSection(param_1);
  }
  return;
}

