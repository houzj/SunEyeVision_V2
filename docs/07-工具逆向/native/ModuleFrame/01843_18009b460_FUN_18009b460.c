
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined *
FUN_18009b460(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  iVar1 = _Mtx_init(&DAT_1802b3ed0,2,param_3,param_4,0xfffffffffffffffe);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  DAT_1802b3ed8 = 0;
  DAT_1802b3ee0 = 0;
  DAT_1802b3ed8 = FUN_18003c820();
  DAT_1802b3ee8 = 0;
  _DAT_1802b3ef0 = 0;
  DAT_1802b3ee8 = FUN_180079120(&DAT_1802b3ee8);
  iVar1 = _Mtx_init(&DAT_1802b3ef8,2,param_3,param_4,uVar2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  DAT_1802b3f00 = 0;
  _DAT_1802b3f08 = 0;
  DAT_1802b3f00 = FUN_18003c820();
  DAT_1802b3f10 = 0;
  _DAT_1802b3f18 = 0;
  DAT_1802b3f10 = FUN_18003c820();
  return &DAT_1802b3ed0;
}

