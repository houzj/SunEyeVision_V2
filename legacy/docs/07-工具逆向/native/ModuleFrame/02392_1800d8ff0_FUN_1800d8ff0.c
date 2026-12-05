
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined *
FUN_1800d8ff0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  
  _DAT_1802b3da0 = CModuleStatusRecord::vftable;
  iVar1 = _Mtx_init(&DAT_1802b3da8,2,param_3,param_4,0xfffffffffffffffe);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  DAT_1802b3db0 = 0;
  _DAT_1802b3db8 = 0;
  DAT_1802b3db0 = FUN_18003c820();
  DAT_1802b3dc0 = 0;
  _DAT_1802b3dc8 = 0;
  DAT_1802b3dc0 = FUN_18003c820();
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180113260(&DAT_1802b2890,&DAT_1802b3da0);
  return &DAT_1802b3da0;
}

