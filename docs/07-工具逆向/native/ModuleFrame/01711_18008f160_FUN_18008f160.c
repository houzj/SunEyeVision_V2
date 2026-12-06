
undefined * FUN_18008f160(void)

{
  if ((DAT_1802b4358 & 1) == 0) {
    DAT_1802b4358 = DAT_1802b4358 | 1;
    FUN_18008f1a0();
    atexit(thunk_FUN_18008f260);
  }
  return &DAT_1802b4360;
}

