
undefined4 FUN_1801e3930(undefined8 *param_1)

{
  undefined4 *puVar1;
  
  if (param_1 == (undefined8 *)0x0) {
    return 0x16;
  }
  puVar1 = malloc(0x28);
  if (puVar1 == (undefined4 *)0x0) {
    return 0xc;
  }
  puVar1[8] = 1;
  puVar1[9] = 1;
  *(undefined8 *)(puVar1 + 4) = 0;
  *(undefined8 *)(puVar1 + 2) = 0;
  *(undefined8 *)(puVar1 + 6) = 0;
  *puVar1 = 0xc4c0ffee;
  *param_1 = puVar1;
  return 0;
}

