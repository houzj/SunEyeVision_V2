
undefined8 FUN_1800efad0(longlong param_1,undefined4 param_2)

{
  int iVar1;
  longlong local_res8;
  undefined4 local_res10 [2];
  
  local_res10[0] = param_2;
  iVar1 = _Mtx_lock(param_1 + 0x188);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  FUN_18009ac40(param_1 + 0x48,&local_res8,local_res10);
  if (local_res8 != *(longlong *)(param_1 + 0x48)) {
    FUN_1800f0a20(param_1 + 0x48,local_res10);
  }
  FUN_18009ac40(param_1 + 8,&local_res8,local_res10);
  if (local_res8 != *(longlong *)(param_1 + 8)) {
    FUN_1800f0860(param_1 + 8,local_res10);
  }
  iVar1 = _Mtx_unlock(param_1 + 0x188);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return 0;
}

