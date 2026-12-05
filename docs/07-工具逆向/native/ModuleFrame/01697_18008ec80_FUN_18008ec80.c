
undefined * FUN_18008ec80(void)

{
  if ((DAT_1802b3df8 & 1) == 0) {
    DAT_1802b3df8 = DAT_1802b3df8 | 1;
    FUN_1800eca40();
    atexit(FUN_180203140);
  }
  return &DAT_1802b3e00;
}

