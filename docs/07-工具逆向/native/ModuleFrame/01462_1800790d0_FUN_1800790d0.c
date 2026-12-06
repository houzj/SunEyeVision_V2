
undefined8 * FUN_1800790d0(undefined8 *param_1,undefined8 param_2)

{
  if (7 < (ulonglong)param_1[3]) {
    operator_delete((void *)*param_1);
  }
  param_1[3] = 7;
  param_1[2] = 0;
  *(undefined2 *)param_1 = 0;
  FUN_18003ee10(param_1,param_2);
  return param_1;
}

