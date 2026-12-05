
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined *
FUN_18015adb0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  _DAT_1802b3990 = CVmThreadPool::vftable;
  FUN_1800fb860(&DAT_1802b3998);
  FUN_1800fb860(&DAT_1802b3a10);
  _DAT_1802b3a88 = 0;
  _DAT_1802b3a90 = 0;
  _DAT_1802b3a88 = FUN_18003c820();
  _DAT_1802b3a98 = 0;
  _DAT_1802b3aa0 = 0;
  _DAT_1802b3a98 = FUN_1800ee130();
  iVar1 = _Mtx_init(&DAT_1802b3aa8,2,param_3,param_4,uVar2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  _DAT_1802b3ab0 = _DAT_18023a7a0;
  uRam00000001802b3ab8 = _UNK_18023a7a8;
  iVar1 = _Mtx_init(&DAT_1802b3ac0,2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180113260(&DAT_1802b2890,&DAT_1802b3990);
  return &DAT_1802b3990;
}

