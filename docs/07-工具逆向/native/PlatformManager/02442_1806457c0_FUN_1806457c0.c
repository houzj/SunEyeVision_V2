
longlong FUN_1806457c0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  
  iVar1 = _Mtx_init(param_1,2,param_3,param_4,0xfffffffffffffffe);
  if (iVar1 != 0) {
    __Throw_C_error_std__YAXH_Z(iVar1);
  }
  iVar1 = _Cnd_init(param_1 + 8);
  if (iVar1 != 0) {
    __Throw_C_error_std__YAXH_Z(iVar1);
  }
  iVar1 = _Cnd_init(param_1 + 0x10);
  if (iVar1 != 0) {
    __Throw_C_error_std__YAXH_Z(iVar1);
  }
  *(longlong *)(param_1 + 0x18) = param_2 + 1;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  FUN_180646520(param_1 + 0x30);
  *(undefined8 *)(param_1 + 0x48) = 0;
  return param_1;
}

