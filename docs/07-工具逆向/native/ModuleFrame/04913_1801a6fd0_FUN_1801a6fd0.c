
int FUN_1801a6fd0(ulonglong param_1)

{
  if (0x7ffffffff < param_1) {
    if (param_1 < 0x40000000000) {
      return 6;
    }
    if (param_1 < 0x2000000000000) {
      return 7;
    }
    if (param_1 < 0x100000000000000) {
      return 8;
    }
    return 10 - (uint)(param_1 < 0x8000000000000000);
  }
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

