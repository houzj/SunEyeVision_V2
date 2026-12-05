
void FUN_1800d9640(longlong param_1,undefined4 param_2)

{
  int iVar1;
  undefined4 local_res10 [6];
  
  local_res10[0] = param_2;
  iVar1 = _Mtx_lock(param_1 + 8);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  FUN_180085560(param_1 + 0x10,local_res10);
  FUN_180085560(param_1 + 0x20,local_res10);
  iVar1 = _Mtx_unlock(param_1 + 8);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return;
}

