
void FUN_1800ed2b0(longlong param_1,undefined4 param_2)

{
  int iVar1;
  undefined4 local_res10 [6];
  
  if (*(int *)(param_1 + 0x10) == 2) {
    local_res10[0] = param_2;
    iVar1 = _Mtx_lock(param_1 + 8);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
    FUN_18006ded0(param_1 + 0x18,local_res10);
    iVar1 = _Mtx_unlock(param_1 + 8);
    if (iVar1 != 0) {
                    /* WARNING: Could not recover jumptable at 0x0001800ed305. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      std::_Throw_C_error(iVar1);
      return;
    }
  }
  return;
}

