
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined *
FUN_1800c2e00(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  
  iVar1 = _Mtx_init(&DAT_1802b3fe0,0x102,param_3,param_4,0xfffffffffffffffe);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  iVar1 = _Mtx_init(&DAT_1802b3fe8,2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  FUN_1800c5710();
  DAT_1802b4030 = 0;
  _DAT_1802b4038 = 0;
  DAT_1802b4030 = FUN_1800a8d70();
  DAT_1802b4040 = 0;
  _DAT_1802b4048 = 0;
  DAT_1802b4040 = FUN_180070470();
  DAT_1802b4050 = 0;
  _DAT_1802b4058 = 0;
  DAT_1802b4050 = FUN_1800c70f0();
  DAT_1802b4060 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCWSTR)0x0);
  DAT_1802b4068 = 0;
  _DAT_1802b4070 = 0;
  _DAT_1802b4078 = 0;
  return &DAT_1802b3fe0;
}

