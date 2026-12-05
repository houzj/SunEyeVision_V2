
void FUN_18003a2b0(undefined8 param_1,longlong *param_2)

{
  if (*param_2 != 0) {
    FUN_1800370c0(param_1,*param_2,param_2[1]);
    operator_delete((void *)*param_2);
    *param_2 = 0;
    param_2[1] = 0;
    param_2[2] = 0;
  }
  return;
}

