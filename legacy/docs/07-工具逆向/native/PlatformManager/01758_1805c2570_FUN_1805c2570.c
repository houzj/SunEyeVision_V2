
undefined4 * FUN_1805c2570(undefined4 *param_1,undefined4 *param_2)

{
  if (param_2 != param_1) {
    *param_1 = *param_2;
    param_1[1] = param_2[1];
    param_1[2] = param_2[2];
    param_1[3] = param_2[3];
    param_1[4] = param_2[4];
    if (param_1 + 6 != param_2 + 6) {
      FUN_180577f30(param_1 + 6,param_2 + 6,0,0xffffffffffffffff);
    }
    if (param_1 + 0xe != param_2 + 0xe) {
      FUN_180577f30(param_1 + 0xe,param_2 + 0xe,0,0xffffffffffffffff);
    }
  }
  return param_1;
}

