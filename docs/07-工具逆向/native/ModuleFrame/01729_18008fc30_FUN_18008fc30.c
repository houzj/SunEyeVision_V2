
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_18008fc30(void)

{
  undefined8 in_R9;
  
  if ((DAT_1802b4580 & 1) == 0) {
    DAT_1802b4580 = DAT_1802b4580 | 1;
    DAT_1802b45a0 = 0xf;
    _DAT_1802b4598 = 0;
    DAT_1802b4588._0_1_ = 0;
    FUN_180006300(&DAT_1802b4588,&DAT_18021cf35,0,in_R9,0xfffffffffffffffe);
    atexit(FUN_180203600);
  }
  return &DAT_1802b4588;
}

