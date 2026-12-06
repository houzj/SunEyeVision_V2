
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 *
FUN_18008ecc0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  if ((DAT_1802b3e28 & 1) == 0) {
    DAT_1802b3e28 = DAT_1802b3e28 | 1;
    DAT_1802b3e30 = 0;
    _DAT_1802b3e38 = 0;
    DAT_1802b3e30 = FUN_18003c820();
    iVar1 = _Mtx_init(&DAT_1802b3e40,2,param_3,param_4,uVar2);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
    atexit((_func_5014 *)&LAB_1802031d0);
  }
  return &DAT_1802b3e30;
}

