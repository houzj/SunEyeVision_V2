
undefined8 *
FUN_180705540(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 *puVar2;
  
  if (param_1 == 0) {
    lVar1 = func_0x000180745d1e(0x70);
    puVar2 = (undefined8 *)0x0;
    if (lVar1 != 0) {
      puVar2 = (undefined8 *)FUN_180706fa0(lVar1);
    }
    return puVar2;
  }
  puVar2 = (undefined8 *)FUN_1806f62a0(param_1,0x18085a168,0x70,param_4,0xfffffffffffffffe);
  if (puVar2 != (undefined8 *)0x0) {
    *puVar2 = &UNK_18076dcb8;
    puVar2[1] = 0;
    puVar2[3] = 0;
    puVar2[4] = 0;
    puVar2[6] = 0;
    puVar2[7] = 0;
    puVar2[0xb] = 0;
    puVar2[0xc] = 0;
    puVar2[0xd] = 0;
    FUN_180717cc0(puVar2);
  }
  FUN_1806f6240(param_1,puVar2,&UNK_1806c6cf0);
  return puVar2;
}

