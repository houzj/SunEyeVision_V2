
undefined * FUN_18008edc0(void)

{
  if ((DAT_1802b3f70 & 1) == 0) {
    DAT_1802b3f70 = DAT_1802b3f70 | 1;
    FUN_180093940();
    atexit(FUN_1802032e0);
  }
  return &DAT_1802b3f80;
}

