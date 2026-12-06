
undefined * FUN_18008ed40(void)

{
  if ((DAT_1802b3ec0 & 1) == 0) {
    DAT_1802b3ec0 = DAT_1802b3ec0 | 1;
    FUN_18009b460();
    atexit((_func_5014 *)&LAB_1802031f0);
  }
  return &DAT_1802b3ed0;
}

