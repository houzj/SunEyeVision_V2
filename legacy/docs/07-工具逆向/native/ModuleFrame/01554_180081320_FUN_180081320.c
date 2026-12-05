
void FUN_180081320(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 local_res10;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  local_res10 = param_2;
  iVar1 = _Mtx_lock(param_1 + 8);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  FUN_1800819e0(param_1 + 0x48,&local_res10,param_3,param_4,uVar2);
  iVar1 = _Mtx_unlock(param_1 + 8);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return;
}

