
bool FUN_18069cab0(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  bool bVar4;
  undefined8 *puStack_28;
  undefined8 uStack_20;
  undefined8 uStack_18;
  
  uStack_18 = 0xfffffffffffffffe;
  uStack_20 = 0;
  puStack_28 = (undefined8 *)FUN_1805a1950(&puStack_28,0,0);
  FUN_18069c620(param_1,param_2,param_3,&puStack_28);
  puVar3 = puStack_28;
  FUN_18069d570(&puStack_28,*puStack_28,puStack_28,param_4);
  bVar4 = puStack_28 != puVar3;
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
  return bVar4;
}

