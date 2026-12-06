
int FUN_1801a6f90(uint param_1)

{
  if (param_1 < 0x80) {
    return 1;
  }
  if (param_1 < 0x4000) {
    return 2;
  }
  if (param_1 < 0x200000) {
    return 3;
  }
  return 5 - (uint)(param_1 < 0x10000000);
}

