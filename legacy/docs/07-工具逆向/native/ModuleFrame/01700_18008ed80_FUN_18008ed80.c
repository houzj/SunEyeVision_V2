
undefined8 * FUN_18008ed80(void)

{
  if ((DAT_1802b3f20 & 1) == 0) {
    DAT_1802b3f20 = DAT_1802b3f20 | 1;
    FUN_1800af7e0();
    atexit(FUN_180203200);
  }
  return &DAT_1802b3f30;
}

