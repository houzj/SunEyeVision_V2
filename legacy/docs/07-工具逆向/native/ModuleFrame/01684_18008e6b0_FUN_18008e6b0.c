
undefined8 * FUN_18008e6b0(void)

{
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  return &DAT_1802b22d0;
}

