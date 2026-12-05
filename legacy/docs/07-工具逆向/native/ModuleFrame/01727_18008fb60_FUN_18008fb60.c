
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_18008fb60(void)

{
  if ((DAT_1802b4558 & 1) == 0) {
    DAT_1802b4558 = DAT_1802b4558 | 1;
    DAT_1802b4560 = 0;
    _DAT_1802b4568 = 0;
    DAT_1802b4560 = FUN_180079120(&DAT_1802b4560);
    atexit(FUN_1802034f0);
  }
  return &DAT_1802b4560;
}

