
bool FUN_18069c9c0(longlong *param_1,undefined4 param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  bool bVar3;
  undefined8 *puStackX_8;
  undefined8 *puStack_20;
  undefined8 uStack_18;
  
  puStack_20 = (undefined8 *)0x0;
  uStack_18 = 0;
  puStack_20 = (undefined8 *)FUN_1805a1950(&puStack_20,0,0);
  (**(code **)(*param_1 + 0x18))(param_1,param_2,&puStack_20);
  FUN_18069d570(&puStackX_8,*puStack_20,puStack_20,param_3);
  bVar3 = puStackX_8 != puStack_20;
  puVar2 = (undefined8 *)*puStack_20;
  *puStack_20 = puStack_20;
  puStack_20[1] = puStack_20;
  uStack_18 = 0;
  if (puVar2 != puStack_20) {
    do {
      puVar1 = (undefined8 *)*puVar2;
      if (0xf < (ulonglong)puVar2[5]) {
        __3_YAXPEAX_Z(puVar2[2]);
      }
      puVar2[5] = 0xf;
      puVar2[4] = 0;
      *(undefined1 *)(puVar2 + 2) = 0;
      __3_YAXPEAX_Z(puVar2);
      puVar2 = puVar1;
    } while (puVar1 != puStack_20);
  }
  __3_YAXPEAX_Z();
  return bVar3;
}

