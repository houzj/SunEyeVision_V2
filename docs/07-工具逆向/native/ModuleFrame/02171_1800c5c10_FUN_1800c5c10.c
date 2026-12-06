
undefined8 * FUN_1800c5c10(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  
  if (param_1 != param_2) {
    if (0xf < (ulonglong)param_1[3]) {
      operator_delete((void *)*param_1);
    }
    param_1[3] = 0xf;
    param_1[2] = 0;
    *(undefined1 *)param_1 = 0;
    FUN_18001f540(param_1,param_2);
  }
  puVar1 = param_1 + 4;
  if (puVar1 != param_2 + 4) {
    if (0xf < (ulonglong)param_1[7]) {
      operator_delete((void *)*puVar1);
    }
    param_1[7] = 0xf;
    param_1[6] = 0;
    *(undefined1 *)puVar1 = 0;
    FUN_18001f540(puVar1,param_2 + 4);
  }
  return param_1;
}

