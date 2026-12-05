
void FUN_180034570(longlong *param_1)

{
  if (*param_1 != 0) {
    FUN_180038f10(*param_1,param_1[1]);
    operator_delete((void *)*param_1);
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

