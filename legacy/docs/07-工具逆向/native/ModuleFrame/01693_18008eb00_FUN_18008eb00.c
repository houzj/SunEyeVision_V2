
undefined * FUN_18008eb00(void)

{
  if ((DAT_1802b3d60 & 1) == 0) {
    DAT_1802b3d60 = DAT_1802b3d60 | 1;
    FUN_18007cb00();
    atexit((_func_5014 *)&LAB_180203080);
  }
  return &DAT_1802b3d68;
}

