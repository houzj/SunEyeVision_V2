
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_18008f660(void)

{
  undefined8 in_R9;
  
  if ((DAT_1802b4520 & 1) == 0) {
    DAT_1802b4520 = DAT_1802b4520 | 1;
    DAT_1802b4548 = 7;
    _DAT_1802b4540 = 0;
    DAT_1802b4530._0_2_ = 0;
    FUN_18003f2e0(&DAT_1802b4530,&DAT_18021eee0,0,in_R9,0xfffffffffffffffe);
    atexit(FUN_180203480);
  }
  return &DAT_1802b4530;
}

