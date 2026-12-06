
undefined8 *
FUN_180579890(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  if (param_1 == 0) {
    puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x48);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = &UNK_1807c5b70;
      puVar1[1] = 0;
      FUN_180574170(puVar1);
    }
    return puVar1;
  }
  puVar1 = (undefined8 *)FUN_1806f62a0(param_1,0x18085ab48,0x48,param_4,0xfffffffffffffffe);
  if (puVar1 == (undefined8 *)0x0) {
    puVar1 = (undefined8 *)0x0;
  }
  else {
    *puVar1 = &UNK_1807c5b70;
    puVar1[1] = 0;
    FUN_180574170(puVar1);
  }
  FUN_1806f6240(param_1,puVar1,&UNK_180579da0);
  return puVar1;
}

