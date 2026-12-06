
undefined4 * FUN_1805a5dc0(undefined4 *param_1,undefined4 *param_2)

{
  *param_1 = *param_2;
  if (param_1 + 2 != param_2 + 2) {
    FUN_180577f30(param_1 + 2,param_2 + 2,0,0xffffffffffffffff);
  }
  if (param_1 + 10 != param_2 + 10) {
    FUN_180577f30(param_1 + 10,param_2 + 10,0,0xffffffffffffffff);
  }
  return param_1;
}

