
void FUN_180034750(longlong *param_1)

{
  if (*param_1 != 0) {
    FUN_1800370c0(param_1,*param_1,param_1[1]);
    operator_delete((void *)*param_1);
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

