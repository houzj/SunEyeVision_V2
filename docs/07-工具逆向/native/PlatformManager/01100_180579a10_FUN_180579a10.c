
undefined8 * FUN_180579a10(longlong param_1)

{
  undefined8 *puVar1;
  
  if (param_1 != 0) {
    puVar1 = (undefined8 *)FUN_1806f62a0(param_1,0x18085aab8,0x28);
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_1807c6060;
      puVar1[1] = 0;
      *(undefined8 *)((longlong)puVar1 + 0x14) = 0;
      *(undefined4 *)((longlong)puVar1 + 0x1c) = 0;
      puVar1[4] = 0;
      *(undefined4 *)(puVar1 + 2) = 0;
    }
    FUN_1806f6240(param_1,puVar1,&UNK_180579da0);
    return puVar1;
  }
  puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  if (puVar1 == (undefined8 *)0x0) {
    return (undefined8 *)0x0;
  }
  *puVar1 = &UNK_1807c6060;
  puVar1[1] = 0;
  *(undefined8 *)((longlong)puVar1 + 0x14) = 0;
  *(undefined4 *)((longlong)puVar1 + 0x1c) = 0;
  puVar1[4] = 0;
  *(undefined4 *)(puVar1 + 2) = 0;
  return puVar1;
}

