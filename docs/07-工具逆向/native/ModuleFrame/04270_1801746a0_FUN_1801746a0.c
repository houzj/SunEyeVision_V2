
undefined8 * FUN_1801746a0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  
  for (; param_1 != param_2; param_1 = (undefined8 *)((longlong)param_1 + 0x1c)) {
    if (param_3 != (undefined8 *)0x0) {
      uVar1 = param_1[1];
      *param_3 = *param_1;
      param_3[1] = uVar1;
      param_3[2] = param_1[2];
      *(undefined4 *)(param_3 + 3) = *(undefined4 *)(param_1 + 3);
    }
    param_3 = (undefined8 *)((longlong)param_3 + 0x1c);
  }
  return param_3;
}

