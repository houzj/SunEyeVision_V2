
undefined * FUN_18008f120(void)

{
  if ((DAT_1802b4230 & 1) == 0) {
    DAT_1802b4230 = DAT_1802b4230 | 1;
    FUN_18007fb80();
    atexit(thunk_FUN_18007fd40);
  }
  return &DAT_1802b4240;
}

