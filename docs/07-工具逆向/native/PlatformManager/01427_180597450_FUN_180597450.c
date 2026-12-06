
undefined4 * FUN_180597450(undefined4 *param_1,undefined4 *param_2)

{
  if (param_2 != param_1) {
    *param_1 = *param_2;
    param_1[1] = param_2[1];
    param_1[2] = param_2[2];
    param_1[3] = param_2[3];
    if (param_1 + 4 != param_2 + 4) {
      FUN_180577f30(param_1 + 4,param_2 + 4,0,0xffffffffffffffff);
    }
    if (param_1 + 0xc != param_2 + 0xc) {
      FUN_180577f30(param_1 + 0xc,param_2 + 0xc,0,0xffffffffffffffff);
    }
    if (param_1 + 0x14 != param_2 + 0x14) {
      FUN_180577f30(param_1 + 0x14,param_2 + 0x14,0,0xffffffffffffffff);
    }
  }
  return param_1;
}

