
void FUN_18003e6f0(undefined8 param_1,undefined8 *param_2,undefined8 *param_3)

{
  for (; param_2 != param_3; param_2 = param_2 + 4) {
    if (7 < (ulonglong)param_2[3]) {
      operator_delete((void *)*param_2);
    }
    param_2[3] = 7;
    param_2[2] = 0;
    *(undefined2 *)param_2 = 0;
  }
  return;
}

