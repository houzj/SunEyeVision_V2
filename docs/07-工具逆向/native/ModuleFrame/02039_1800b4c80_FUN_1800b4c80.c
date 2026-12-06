
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined *
FUN_1800b4c80(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  FUN_1800c92a0(&DAT_1802b3c10);
  _DAT_1802b3c10 = CModuleInputCache::vftable;
  DAT_1802b3cc0 = 0;
  _DAT_1802b3cc8 = 0;
  DAT_1802b3cc0 = FUN_18003c820();
  iVar1 = _Mtx_init(&DAT_1802b3cd0,2,param_3,param_4,uVar2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return &DAT_1802b3c10;
}

