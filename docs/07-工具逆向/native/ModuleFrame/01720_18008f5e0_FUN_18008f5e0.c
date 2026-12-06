
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_18008f5e0(void)

{
  undefined8 in_R9;
  
  if ((DAT_1802b44f8 & 1) == 0) {
    DAT_1802b44f8 = DAT_1802b44f8 | 1;
    DAT_1802b4518 = 7;
    _DAT_1802b4510 = 0;
    DAT_1802b4500._0_2_ = 0;
    FUN_18003f2e0(&DAT_1802b4500,&DAT_18021eee0,0,in_R9,0xfffffffffffffffe);
    atexit(FUN_180203410);
  }
  return &DAT_1802b4500;
}

