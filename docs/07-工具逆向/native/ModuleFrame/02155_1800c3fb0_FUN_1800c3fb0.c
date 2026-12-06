
undefined8 FUN_1800c3fb0(longlong param_1,undefined8 param_2,longlong param_3)

{
  int iVar1;
  longlong local_res8;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  iVar1 = _Mtx_lock();
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  FUN_1800c5cb0((longlong *)(param_1 + 0x10),&local_res8,param_2);
  if (local_res8 == *(longlong *)(param_1 + 0x10)) {
    uVar2 = 0;
  }
  else {
    if (param_3 != local_res8 + 0x30) {
      FUN_18003efa0(param_3,local_res8 + 0x30,0,0xffffffffffffffff,uVar2);
    }
    uVar2 = 1;
  }
  iVar1 = _Mtx_unlock(param_1);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return uVar2;
}

