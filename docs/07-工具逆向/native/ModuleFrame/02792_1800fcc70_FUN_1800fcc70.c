
undefined8 FUN_1800fcc70(longlong param_1)

{
  int iVar1;
  
  if (param_1 != 0) {
    iVar1 = _Mtx_lock(param_1 + 8);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
    *(int *)(param_1 + 0x4c) = *(int *)(param_1 + 0x4c) + 1;
    iVar1 = _Mtx_unlock(param_1 + 8);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
    FUN_1800fc270(param_1);
    iVar1 = _Mtx_lock(param_1 + 8);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
    *(int *)(param_1 + 0x4c) = *(int *)(param_1 + 0x4c) + -1;
    iVar1 = _Mtx_unlock(param_1 + 8);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
  }
  return 0;
}

