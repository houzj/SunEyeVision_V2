
void FUN_1800c7ed0(longlong param_1,longlong *param_2)

{
  *(longlong *)param_2[1] = *param_2;
  *(longlong *)(*param_2 + 8) = param_2[1];
  *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + -1;
  if (7 < (ulonglong)param_2[9]) {
    operator_delete((void *)param_2[6]);
  }
  param_2[9] = 7;
  param_2[8] = 0;
  *(undefined2 *)(param_2 + 6) = 0;
  if (7 < (ulonglong)param_2[5]) {
    operator_delete((void *)param_2[2]);
  }
  param_2[5] = 7;
  param_2[4] = 0;
  *(undefined2 *)(param_2 + 2) = 0;
  operator_delete(param_2);
  return;
}

