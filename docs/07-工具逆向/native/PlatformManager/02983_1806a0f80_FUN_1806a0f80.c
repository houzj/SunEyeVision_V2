
undefined8 FUN_1806a0f80(longlong param_1,int param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *puStackX_8;
  
  puVar1 = *(undefined8 **)(param_1 + 0x18);
  cVar3 = *(char *)((longlong)puVar1[1] + 0x19);
  puStackX_8 = puVar1;
  puVar7 = (undefined8 *)puVar1[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar7 + 4) < param_2) {
      puVar5 = (undefined8 *)puVar7[2];
      puVar7 = puStackX_8;
    }
    else {
      puVar5 = (undefined8 *)*puVar7;
    }
    puStackX_8 = puVar7;
    puVar7 = puVar5;
    cVar3 = *(char *)((longlong)puVar5 + 0x19);
  }
  if ((puStackX_8 == puVar1) || (param_2 < *(int *)(puStackX_8 + 4))) {
    puStackX_8 = puVar1;
  }
  puVar7 = puStackX_8;
  if (puStackX_8 != puVar1) {
    iVar4 = FreeLibrary(*(undefined8 *)(puStackX_8[5] + 0xc0));
    if (((iVar4 == 0) && (iVar4 = GetLastError(), iVar4 != 0)) &&
       (cVar3 = FUN_18057a5b0(4), cVar3 != '\0')) {
      lVar2 = puVar7[5];
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807eac88,&UNK_1807eacb8,0xa8,lVar2 + 8,iVar4);
    }
    __3_YAXPEAX_Z(puVar7[5]);
    puVar7[5] = 0;
    FUN_180596810(param_1 + 0x18,&puStackX_8,puVar7);
  }
  return 0;
}

