
undefined4 * FUN_180728c80(undefined4 *param_1,undefined8 param_2,undefined8 param_3)

{
  *(undefined8 *)(param_1 + 8) = 0xf;
  *(undefined8 *)(param_1 + 6) = 0;
  *(undefined1 *)(param_1 + 2) = 0;
  *(undefined8 *)(param_1 + 0x16) = 0xf;
  *(undefined8 *)(param_1 + 0x14) = 0;
  *(undefined1 *)(param_1 + 0x10) = 0;
  *(undefined8 *)(param_1 + 0x1c) = param_2;
  *(undefined8 *)(param_1 + 0x1e) = param_3;
  *(undefined8 *)(param_1 + 0x22) = 0;
  *(undefined8 *)(param_1 + 0x24) = 0;
  *(undefined1 *)(param_1 + 0x26) = 0;
  *(undefined8 *)(param_1 + 0x27) = 0;
  *(undefined8 *)(param_1 + 0x2a) = 0;
  param_1[0x2c] = 0xffffffff;
  *(undefined1 *)(param_1 + 0x2d) = 0;
  param_1[0x2e] = 0;
  *(undefined2 *)(param_1 + 0x2f) = 1;
  *(undefined8 *)(param_1 + 10) = 0;
  param_1[0xc] = 0;
  *param_1 = 0;
  FUN_18072a8e0();
  return param_1;
}

