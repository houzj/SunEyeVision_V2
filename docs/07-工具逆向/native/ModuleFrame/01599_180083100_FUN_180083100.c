
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined *
FUN_180083100(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  _DAT_1802b4088 = CFrameRuntimeInfo::vftable;
  DAT_1802b4090 = 0;
  _DAT_1802b4098 = 0;
  DAT_1802b4090 = FUN_18003c820();
  DAT_1802b40a0 = 0;
  _DAT_1802b40a8 = 0;
  DAT_1802b40a0 = FUN_18003c820();
  DAT_1802b40b0 = 0;
  _DAT_1802b40b8 = 0;
  DAT_1802b40b0 = FUN_18003c820();
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180113260(&DAT_1802b2890,&DAT_1802b4088,param_3,param_4,uVar1);
  return &DAT_1802b4088;
}

