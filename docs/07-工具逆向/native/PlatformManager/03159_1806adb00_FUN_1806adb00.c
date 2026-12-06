
undefined8 * FUN_1806adb00(undefined8 param_1)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x68);
  if (puVar1 != (undefined8 *)0x0) {
    puVar1[1] = 0xffffffffffffffff;
    puVar1[2] = 0;
    puVar1[7] = 0x180879250;
    puVar1[3] = 0;
    puVar1[5] = 0;
    puVar1[6] = 0;
    puVar1[8] = 0;
    puVar1[9] = 0;
    *(undefined4 *)(puVar1 + 4) = 5;
    *puVar1 = &UNK_1807ec8b0;
    puVar1[10] = 0x180879250;
    puVar1[0xb] = 0x180879250;
    puVar1[0xc] = 0x180879250;
    FUN_1806ada60(param_1,puVar1);
    return puVar1;
  }
  return (undefined8 *)0x0;
}

