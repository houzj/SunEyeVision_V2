
undefined * FUN_18008ee80(void)

{
  if ((DAT_1802b40c4 & 1) == 0) {
    DAT_1802b40c4 = DAT_1802b40c4 | 1;
    FUN_1800bd270();
    atexit((_func_5014 *)&LAB_1802033c0);
  }
  return &DAT_1802b40d0;
}

