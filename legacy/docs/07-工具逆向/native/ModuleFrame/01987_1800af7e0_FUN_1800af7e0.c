
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 *
FUN_1800af7e0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  DAT_1802b3f30 = 0;
  DAT_1802b3f38 = 0;
  DAT_1802b3f30 = FUN_18003c820();
  DAT_1802b3f40 = 0;
  _DAT_1802b3f48 = 0;
  DAT_1802b3f40 = FUN_1800b1920();
  iVar1 = _Mtx_init(&DAT_1802b3f50,2,param_3,param_4,uVar2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  _DAT_1802b3f58 = 0;
  return &DAT_1802b3f30;
}

