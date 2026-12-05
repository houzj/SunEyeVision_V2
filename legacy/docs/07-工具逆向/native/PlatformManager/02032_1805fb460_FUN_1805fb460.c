
undefined8 * FUN_1805fb460(undefined8 *param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  *param_1 = 0;
  param_1[1] = 0;
  puVar2 = (undefined8 *)0x0;
  *(undefined2 *)((longlong)param_1 + 0xe) = 0;
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  param_1[5] = 0;
  param_1[6] = 0;
  param_1[7] = 0;
  param_1[8] = 0;
  param_1[9] = 0x400;
  *(undefined4 *)(param_1 + 10) = 0;
  param_1[0xb] = 0;
  if (param_1[2] == 0) {
    puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = 0;
      puVar1[1] = 0x10000;
      puVar1[2] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar2 = puVar1;
    }
    param_1[2] = puVar2;
    param_1[3] = puVar2;
  }
  return param_1;
}

