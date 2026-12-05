
undefined * FUN_18008ea30(void)

{
  if ((DAT_1802b3b48 & 1) == 0) {
    DAT_1802b3b48 = DAT_1802b3b48 | 1;
    FUN_1800c92a0(&DAT_1802b3b50);
    atexit((_func_5014 *)&LAB_180202f20);
  }
  return &DAT_1802b3b50;
}

