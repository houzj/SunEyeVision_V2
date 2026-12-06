
undefined * FUN_18008ea80(void)

{
  if ((DAT_1802b3c00 & 1) == 0) {
    DAT_1802b3c00 = DAT_1802b3c00 | 1;
    FUN_1800b4c80();
    atexit(FUN_180202f30);
  }
  return &DAT_1802b3c10;
}

