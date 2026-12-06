
undefined8 * FUN_180571710(longlong param_1)

{
  undefined8 *puVar1;
  
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x40;
  if (*(longlong *)(param_1 + 0x38) != 0) {
    return *(undefined8 **)(param_1 + 0x38);
  }
  puVar1 = (undefined8 *)__2_YAPEAX_K_Z();
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = &UNK_1807c5fa0;
    puVar1[1] = 0;
    puVar1[3] = 0;
    puVar1[4] = 0;
    puVar1[5] = 0;
    puVar1[2] = 0;
    *(undefined8 **)(param_1 + 0x38) = puVar1;
    return puVar1;
  }
  *(undefined8 *)(param_1 + 0x38) = 0;
  return (undefined8 *)0x0;
}

