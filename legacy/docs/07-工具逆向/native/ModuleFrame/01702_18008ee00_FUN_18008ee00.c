
undefined * FUN_18008ee00(void)

{
  if ((DAT_1802b3fd8 & 1) == 0) {
    DAT_1802b3fd8 = DAT_1802b3fd8 | 1;
    FUN_1800c2e00();
    atexit((_func_5014 *)&LAB_180203390);
  }
  return &DAT_1802b3fe0;
}

