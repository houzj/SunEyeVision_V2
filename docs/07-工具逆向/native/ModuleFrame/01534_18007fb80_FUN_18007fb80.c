
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined *
FUN_18007fb80(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  iVar1 = _Mtx_init(&DAT_1802b4240,0x102,param_3,param_4,0xfffffffffffffffe);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  iVar1 = _Mtx_init(&DAT_1802b4248,2,param_3,param_4,uVar3);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  iVar1 = _Mtx_init(&DAT_1802b4250,2,param_3,param_4,uVar3);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  iVar1 = _Mtx_init(&DAT_1802b4258,2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  iVar1 = _Mtx_init(&DAT_1802b4260,2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  _DAT_1802b4268 = 0;
  _DAT_1802b4270 = 0;
  uRam00000001802b4278 = 0;
  DAT_1802b4280 = 0;
  DAT_1802b4288 = (undefined8 *)0x0;
  _DAT_1802b4290 = 0;
  _DAT_1802b4298 = 0;
  _DAT_1802b42a0 = 0;
  _DAT_1802b42a8 = 0;
  puVar2 = operator_new(0x10);
  if (puVar2 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  DAT_1802b4288 = puVar2;
  *puVar2 = 0;
  puVar2[1] = 0;
  *DAT_1802b4288 = &DAT_1802b4288;
  FUN_180081640(&DAT_1802b42b0);
  FUN_180081640(&DAT_1802b42f0);
  _DAT_1802b4330 = 0;
  uRam00000001802b4338 = 0;
  _DAT_1802b4340 = 0;
  uRam00000001802b4348 = 0;
  DAT_1802b4350 = 0;
  return &DAT_1802b4240;
}

