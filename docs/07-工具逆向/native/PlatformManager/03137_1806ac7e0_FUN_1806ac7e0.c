
undefined8 * FUN_1806ac7e0(undefined8 *param_1,longlong param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  
  lVar2 = -1;
  *(undefined4 *)((longlong)param_1 + 0xc) = 0xffffffff;
  *(undefined4 *)(param_1 + 1) = 0xffffffff;
  param_1[2] = 0;
  param_1[7] = 0x180879250;
  param_1[3] = 0;
  *(undefined4 *)(param_1 + 4) = 1;
  param_1[8] = 0;
  param_1[9] = 0;
  *param_1 = &UNK_1807ec948;
  puVar1 = param_1 + 10;
  *(undefined4 *)((longlong)param_1 + 0x5c) = 0xffffffff;
  *(undefined4 *)(param_1 + 0xb) = 0xffffffff;
  param_1[0xc] = 0;
  *puVar1 = &UNK_1807ec7e0;
  param_1[0xe] = 0x180879250;
  param_1[0xf] = 0x180879250;
  param_1[0xd] = 0;
  param_1[0x11] = puVar1;
  param_1[0x10] = puVar1;
  param_1[6] = 0;
  param_1[5] = 0;
  do {
    lVar2 = lVar2 + 1;
  } while (*(char *)(param_2 + lVar2) != '\0');
  FUN_1806aba90();
  return param_1;
}

