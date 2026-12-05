
uint FUN_18015e420(uint *param_1)

{
  uint uVar1;
  
  uVar1 = param_1[5];
  if (uVar1 < 0x7bc) {
    if (0x4f < uVar1) {
      uVar1 = uVar1 - 0x50;
    }
  }
  else {
    uVar1 = uVar1 - 0x7bc;
  }
  return (param_1[2] * 0x40 + param_1[1]) * 0x20 + (*param_1 >> 1) |
         ((uVar1 * 0x10 + param_1[4] + 1) * 0x20 + param_1[3]) * 0x10000;
}

