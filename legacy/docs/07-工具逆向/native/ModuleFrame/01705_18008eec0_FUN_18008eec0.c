
undefined * FUN_18008eec0(void)

{
  if ((DAT_1802b4120 & 1) == 0) {
    DAT_1802b4120 = DAT_1802b4120 | 1;
    FUN_1800e39c0();
    atexit(thunk_FUN_1800e3ac0);
  }
  return &DAT_1802b4128;
}

