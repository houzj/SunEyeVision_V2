
undefined8 * FUN_18008e6f0(void)

{
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  return &DAT_1802b2890;
}

