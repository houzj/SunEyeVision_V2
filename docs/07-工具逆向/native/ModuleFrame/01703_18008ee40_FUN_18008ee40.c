
undefined * FUN_18008ee40(void)

{
  if ((DAT_1802b4080 & 1) == 0) {
    DAT_1802b4080 = DAT_1802b4080 | 1;
    FUN_180083100();
    atexit(thunk_FUN_1800831d0);
  }
  return &DAT_1802b4088;
}

