
undefined8 FUN_180661b30(longlong param_1,int param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  char cVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puStackX_8;
  
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,2,&UNK_1807e7020,&UNK_1807e6ff8,0x4c,*(undefined4 *)(param_1 + 0x50),param_2
                 );
  }
  lVar1 = param_1 + 0x228;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  puVar2 = *(undefined8 **)(param_1 + 0x218);
  cVar3 = *(char *)((longlong)puVar2[1] + 0x19);
  puStackX_8 = puVar2;
  puVar6 = (undefined8 *)puVar2[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar6 + 4) < param_2) {
      puVar5 = (undefined8 *)puVar6[2];
      puVar6 = puStackX_8;
    }
    else {
      puVar5 = (undefined8 *)*puVar6;
    }
    puStackX_8 = puVar6;
    puVar6 = puVar5;
    cVar3 = *(char *)((longlong)puVar5 + 0x19);
  }
  if ((puStackX_8 == puVar2) || (param_2 < *(int *)(puStackX_8 + 4))) {
    puStackX_8 = puVar2;
  }
  if (puStackX_8 != puVar2) {
    FUN_18065fa70(param_1 + 0x218,&puStackX_8);
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return 0;
}

