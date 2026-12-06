
void FUN_180648fd0(longlong *param_1)

{
  int iVar1;
  
  iVar1 = _Mtx_lock(param_1 + 3);
  if (iVar1 != 0) {
    __Throw_C_error_std__YAXH_Z(iVar1);
  }
  (**(code **)(*param_1 + 0x30))(param_1);
  iVar1 = _Mtx_unlock(param_1 + 3);
  if (iVar1 != 0) {
    __Throw_C_error_std__YAXH_Z(iVar1);
  }
  return;
}

