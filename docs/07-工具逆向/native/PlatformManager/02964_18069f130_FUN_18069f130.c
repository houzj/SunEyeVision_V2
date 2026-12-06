
bool FUN_18069f130(undefined8 param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *apuStackX_18 [2];
  undefined8 *puStack_30;
  undefined8 uStack_28;
  
  uStack_28 = 0;
  puStack_30 = (undefined8 *)FUN_1805a1950(&puStack_30,0,0);
  FUN_18069e250(param_1,&puStack_30);
  FUN_18069e570();
  puVar3 = puStack_30;
  FUN_18069d570(apuStackX_18,*puStack_30,puStack_30,param_2);
  puVar1 = (undefined8 *)*puVar3;
  *puVar3 = puVar3;
  puVar3[1] = puVar3;
  while (puVar1 != puVar3) {
    puVar2 = (undefined8 *)*puVar1;
    if (0xf < (ulonglong)puVar1[5]) {
      __3_YAXPEAX_Z(puVar1[2]);
    }
    puVar1[5] = 0xf;
    puVar1[4] = 0;
    *(undefined1 *)(puVar1 + 2) = 0;
    __3_YAXPEAX_Z(puVar1);
    puVar1 = puVar2;
  }
  __3_YAXPEAX_Z(puVar3);
  return apuStackX_18[0] != puVar3;
}

