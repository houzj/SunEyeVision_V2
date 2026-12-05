
void FUN_1800d30e0(longlong param_1,longlong *param_2)

{
  *(longlong *)param_2[1] = *param_2;
  *(longlong *)(*param_2 + 8) = param_2[1];
  *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + -1;
  if (0xf < (ulonglong)param_2[5]) {
    operator_delete((void *)param_2[2]);
  }
  param_2[5] = 0xf;
  param_2[4] = 0;
  *(undefined1 *)(param_2 + 2) = 0;
  operator_delete(param_2);
  return;
}

