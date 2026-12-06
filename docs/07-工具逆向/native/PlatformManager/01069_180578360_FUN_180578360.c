
undefined8 * FUN_180578360(longlong param_1)

{
  undefined8 *puVar1;
  
  if (param_1 != 0) {
    puVar1 = (undefined8 *)FUN_1806f62a0(param_1,0x18085aa60,0x10);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = 0;
    }
    FUN_1806f6240(param_1,puVar1,&UNK_1805714b0);
    return puVar1;
  }
  puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x10);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = 0;
    return puVar1;
  }
  return (undefined8 *)0x0;
}

