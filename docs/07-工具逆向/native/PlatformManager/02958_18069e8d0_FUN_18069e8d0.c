
undefined8 *
FUN_18069e8d0(undefined8 param_1,undefined8 *param_2,undefined4 param_3,undefined8 *param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined4 uVar6;
  undefined8 *puStack_28;
  undefined8 uStack_20;
  
  uStack_20 = 0;
  puStack_28 = (undefined8 *)FUN_1805a1950(&puStack_28,0,0);
  FUN_18069e710();
  FUN_18069e250(param_1,&puStack_28);
  FUN_18069c060();
  uVar6 = 1;
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    puVar5 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puVar5 = (undefined8 *)*param_2;
    }
    if (0xf < (ulonglong)param_4[3]) {
      param_4 = (undefined8 *)*param_4;
    }
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,2,&UNK_1807ea648,&UNK_1807ea5c8,0x9c,param_3,param_4,puVar5,uVar6);
  }
  puVar2 = puStack_28;
  puVar5 = (undefined8 *)*puStack_28;
  *puStack_28 = puStack_28;
  puStack_28[1] = puStack_28;
  while (puVar5 != puVar2) {
    puVar1 = (undefined8 *)*puVar5;
    if (0xf < (ulonglong)puVar5[5]) {
      __3_YAXPEAX_Z(puVar5[2]);
    }
    puVar5[5] = 0xf;
    puVar5[4] = 0;
    *(undefined1 *)(puVar5 + 2) = 0;
    __3_YAXPEAX_Z(puVar5);
    puVar5 = puVar1;
  }
  __3_YAXPEAX_Z(puVar2);
  return param_2;
}

