
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined * FUN_18008f1a0(void)

{
  int iVar1;
  
  _DAT_1802b4360 = CSafePointerResultCache::vftable;
  FUN_1800900e0(&DAT_1802b4368);
  FUN_180090170(&DAT_1802b43a8);
  FUN_180090200(&DAT_1802b43e8);
  FUN_180090170(&DAT_1802b4428);
  FUN_180090290(&DAT_1802b4468);
  FUN_180081640(&DAT_1802b44a8);
  iVar1 = _Mtx_init(&DAT_1802b44e8,2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  iVar1 = _Mtx_init(&DAT_1802b44f0,2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return &DAT_1802b4360;
}

