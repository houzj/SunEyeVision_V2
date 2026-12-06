
undefined8 *
FUN_1806c6ed0(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  *param_1 = param_2;
  param_1[1] = param_3;
  param_1[2] = param_4;
  param_1[3] = 0;
  param_1[4] = 0;
  param_1[5] = 0;
  *(undefined1 *)(param_1 + 6) = 0;
  param_1[10] = 0xf;
  param_1[9] = 0;
  *(undefined1 *)(param_1 + 7) = 0;
  param_1[0xd] = 0;
  param_1[0xe] = 0;
  uVar1 = FUN_1806de7a0(param_1 + 0xd);
  param_1[0xd] = uVar1;
  param_1[0xf] = 0;
  param_1[0x10] = 0;
  uVar1 = FUN_1806de7a0(param_1 + 0xf);
  param_1[0xf] = uVar1;
  param_1[0x11] = 0;
  param_1[0x15] = 0xf;
  param_1[0x14] = 0;
  *(undefined1 *)(param_1 + 0x12) = 0;
  param_1[0x19] = 0xf;
  param_1[0x18] = 0;
  *(undefined1 *)(param_1 + 0x16) = 0;
  FUN_180577de0(param_1 + 0x16,&UNK_1807c90ad,0);
  return param_1;
}

