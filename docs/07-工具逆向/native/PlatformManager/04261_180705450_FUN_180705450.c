
undefined8 * FUN_180705450(undefined8 param_1,char param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)FUN_1806f62a0(param_1,0x18085a168,0x70,param_4,0xfffffffffffffffe);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = &UNK_18076dcb8;
    puVar1[1] = 0;
    puVar1[3] = 0;
    puVar1[4] = 0;
    puVar1[6] = 0;
    puVar1[7] = 0;
    puVar1[0xb] = 0;
    puVar1[0xc] = 0;
    puVar1[0xd] = 0;
    FUN_180717cc0(puVar1);
  }
  if (param_2 == '\0') {
    FUN_1806f6240(param_1,puVar1,&UNK_1806c6cf0);
  }
  return puVar1;
}

