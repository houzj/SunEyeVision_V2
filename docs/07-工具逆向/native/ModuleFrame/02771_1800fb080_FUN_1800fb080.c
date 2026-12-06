
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined *
FUN_1800fb080(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  _DAT_1802b3ce0 = CSubscribeMappingMgr::vftable;
  DAT_1802b3ce8 = 0;
  _DAT_1802b3cf0 = 0;
  DAT_1802b3ce8 = FUN_18003c820();
  iVar1 = _Mtx_init(&DAT_1802b3cf8,2,param_3,param_4,uVar2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180113260(&DAT_1802b2890,&DAT_1802b3ce0);
  FUN_1801e5520(&DAT_1802b3d00,0);
  return &DAT_1802b3ce0;
}

