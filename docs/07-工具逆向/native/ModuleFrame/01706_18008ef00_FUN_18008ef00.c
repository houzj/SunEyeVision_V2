
undefined * FUN_18008ef00(void)

{
  if ((DAT_1802b4158 & 1) == 0) {
    DAT_1802b4158 = DAT_1802b4158 | 1;
    FUN_1800e88e0();
    atexit(thunk_FUN_18008ef40);
  }
  return &DAT_1802b4160;
}

