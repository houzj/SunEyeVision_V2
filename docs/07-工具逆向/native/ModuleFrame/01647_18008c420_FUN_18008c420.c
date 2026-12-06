
undefined8 FUN_18008c420(undefined4 *param_1)

{
  if (param_1 == (undefined4 *)0x0) {
    return 0xe0000001;
  }
  *(undefined8 *)(param_1 + 4) = *(undefined8 *)(param_1 + 2);
  *(undefined8 *)(param_1 + 10) = *(undefined8 *)(param_1 + 8);
  *(undefined8 *)(param_1 + 0x10) = *(undefined8 *)(param_1 + 0xe);
  *(undefined8 *)(param_1 + 0x14) = 0;
  *(undefined8 *)(param_1 + 0x16) = 0;
  *(undefined8 *)(param_1 + 0x18) = 0;
  *(undefined8 *)(param_1 + 0x1a) = 0;
  *(undefined8 *)(param_1 + 0x1c) = 0;
  *(undefined8 *)(param_1 + 0x1e) = 0;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x22) = 0;
  *(undefined8 *)(param_1 + 0x24) = 0;
  *(undefined8 *)(param_1 + 0x26) = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  *(undefined8 *)(param_1 + 0x2a) = 0;
  param_1[0x2c] = 0;
  *param_1 = 0;
  return 0;
}

