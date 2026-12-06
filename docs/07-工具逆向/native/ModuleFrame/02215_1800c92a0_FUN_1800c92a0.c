
undefined8 *
FUN_1800c92a0(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  *param_1 = CModuleRstCache::vftable;
  FUN_1800cf260(param_1 + 1);
  param_1[9] = 0;
  param_1[10] = 0;
  uVar2 = FUN_18003c820();
  param_1[9] = uVar2;
  iVar1 = _Mtx_init(param_1 + 0xb,2,param_3,param_4,uVar3);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  param_1[0xc] = 0;
  param_1[0xd] = 0;
  uVar2 = FUN_180020380();
  param_1[0xc] = uVar2;
  param_1[0xe] = 0;
  param_1[0xf] = 0;
  param_1[0x10] = 0;
  param_1[0x11] = 0;
  param_1[0x12] = 0;
  uVar2 = FUN_18003c820();
  param_1[0x11] = uVar2;
  param_1[0x13] = 0;
  param_1[0x14] = 0;
  uVar2 = FUN_1800d0e80();
  param_1[0x13] = uVar2;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180113260(&DAT_1802b2890,param_1);
  *(undefined4 *)(param_1 + 0x15) = 0;
  return param_1;
}

