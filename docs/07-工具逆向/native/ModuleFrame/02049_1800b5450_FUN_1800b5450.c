
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined *
FUN_1800b5450(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  _DAT_1802b3ad0 = CModuleLoader::vftable;
  DAT_1802b3ad8 = 0;
  _DAT_1802b3ae0 = 0;
  DAT_1802b3ad8 = FUN_18003c820();
  DAT_1802b3ae8 = 0;
  _DAT_1802b3af0 = 0;
  DAT_1802b3ae8 = FUN_1800b1920();
  DAT_1802b3af8 = 0;
  _DAT_1802b3b00 = 0;
  DAT_1802b3af8 = FUN_180020380(&DAT_1802b3af8);
  iVar1 = _Mtx_init(&DAT_1802b3b08,2,param_3,param_4,uVar2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  iVar1 = _Mtx_init(&DAT_1802b3b10,2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  DAT_1802b3b18 = 0;
  _DAT_1802b3b20 = 0;
  DAT_1802b3b18 = FUN_180070510();
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180113260(&DAT_1802b2890,&DAT_1802b3ad0);
  return &DAT_1802b3ad0;
}

