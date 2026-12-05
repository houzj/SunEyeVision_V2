
void thunk_FUN_1800cbb20(longlong param_1,undefined4 param_2)

{
  int iVar1;
  undefined4 auStackX_10 [6];
  
  auStackX_10[0] = param_2;
  iVar1 = _Mtx_lock(param_1 + 0x58);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  FUN_1800cf3a0(param_1 + 8,auStackX_10);
  FUN_180085560(param_1 + 0x48,auStackX_10);
  FUN_1800cf510(param_1 + 0x60,auStackX_10);
  FUN_180085560(param_1 + 0x88,auStackX_10);
  iVar1 = _Mtx_unlock(param_1 + 0x58);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return;
}

