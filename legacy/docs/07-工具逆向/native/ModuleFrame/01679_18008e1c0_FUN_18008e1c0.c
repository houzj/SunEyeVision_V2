
undefined8 * FUN_18008e1c0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  
  for (; param_1 != param_2; param_1 = (undefined8 *)((longlong)param_1 + 0x2c)) {
    if (param_3 != (undefined8 *)0x0) {
      uVar1 = param_1[1];
      *param_3 = *param_1;
      param_3[1] = uVar1;
      uVar1 = param_1[3];
      param_3[2] = param_1[2];
      param_3[3] = uVar1;
      param_3[4] = param_1[4];
      *(undefined4 *)(param_3 + 5) = *(undefined4 *)(param_1 + 5);
    }
    param_3 = (undefined8 *)((longlong)param_3 + 0x2c);
  }
  return param_3;
}

