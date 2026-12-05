
undefined * FUN_18008eb40(void)

{
  if ((DAT_1802b3d98 & 1) == 0) {
    DAT_1802b3d98 = DAT_1802b3d98 | 1;
    FUN_1800d8ff0();
    atexit((_func_5014 *)&LAB_180203090);
  }
  return &DAT_1802b3da0;
}

