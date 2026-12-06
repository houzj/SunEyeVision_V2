
undefined8 *
FUN_180579970(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  if (param_1 != 0) {
    puVar1 = (undefined8 *)FUN_1806f62a0(param_1,0x18085a8b8,0x30,param_4,0xfffffffffffffffe);
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_1807c5ed0;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      FUN_180575ed0(puVar1);
    }
    FUN_1806f6240(param_1,puVar1,&UNK_180579da0);
    return puVar1;
  }
  puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x30);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = &UNK_1807c5ed0;
    puVar1[1] = 0;
    puVar1[3] = 0;
    puVar1[4] = 0;
    puVar1[5] = 0;
    FUN_180575ed0(puVar1);
  }
  return puVar1;
}

