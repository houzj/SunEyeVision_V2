
void FUN_1800efff0(longlong param_1,undefined4 param_2)

{
  int iVar1;
  longlong local_res8;
  undefined4 local_res10 [2];
  
  local_res10[0] = param_2;
  FUN_1800efad0();
  FUN_1800efb90(param_1,param_2);
  iVar1 = _Mtx_lock(param_1 + 400);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  FUN_18009ac40(param_1 + 0x108,&local_res8,local_res10);
  if (local_res8 != *(longlong *)(param_1 + 0x108)) {
    FUN_1800f0da0(param_1 + 0x108,local_res10);
  }
  iVar1 = _Mtx_unlock(param_1 + 400);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return;
}

