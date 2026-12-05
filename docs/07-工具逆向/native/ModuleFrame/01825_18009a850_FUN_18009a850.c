
void FUN_18009a850(longlong param_1,int param_2)

{
  int iVar1;
  int local_res10 [2];
  longlong local_res18 [2];
  
  if (((param_2 - 24000U < 2000) || (param_2 - 13000U < 1000)) || (param_2 - 31000U < 3000)) {
    local_res10[0] = param_2;
    iVar1 = _Mtx_lock(param_1 + 8);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
    FUN_18009ac40(param_1 + 0x18,local_res18,local_res10);
    if (local_res18[0] != *(longlong *)(param_1 + 0x18)) {
      FUN_18009ab60(param_1 + 0x18,local_res10);
    }
    iVar1 = _Mtx_unlock(param_1 + 8);
    if (iVar1 != 0) {
                    /* WARNING: Could not recover jumptable at 0x00018009a8e4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      std::_Throw_C_error(iVar1);
      return;
    }
  }
  return;
}

