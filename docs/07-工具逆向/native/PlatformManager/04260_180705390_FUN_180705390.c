
undefined8 *
FUN_180705390(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  if (param_1 == 0) {
    puVar1 = (undefined8 *)func_0x000180745d1e(0x28);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = &UNK_18076db38;
      puVar1[1] = 0;
      FUN_180717de0(puVar1);
    }
  }
  else {
    puVar1 = (undefined8 *)FUN_1806f62a0(param_1,0x18085a0e0,0x28,param_4,0xfffffffffffffffe);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = &UNK_18076db38;
      puVar1[1] = 0;
      FUN_180717de0(puVar1);
    }
    FUN_1806f6240(param_1,puVar1,&UNK_1806c6cf0);
  }
  return puVar1;
}

