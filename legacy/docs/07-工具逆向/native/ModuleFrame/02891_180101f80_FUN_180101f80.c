
void FUN_180101f80(uint *param_1)

{
  if ((*param_1 & 0x200) != 0) {
    operator_delete__(*(void **)(param_1 + 2));
  }
  *param_1 = 0;
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  param_1[5] = 0;
  return;
}

