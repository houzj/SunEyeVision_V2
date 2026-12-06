
undefined8 FUN_180152480(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  int iVar2;
  undefined8 local_res18 [2];
  undefined8 uVar3;
  longlong local_20;
  char local_18;
  
  uVar3 = 0xfffffffffffffffe;
  local_res18[0] = param_3;
  local_20 = param_1;
  iVar2 = _Mtx_lock();
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  local_18 = '\x01';
  cVar1 = FUN_180152380(param_1 + 8,&local_20,local_res18,param_1,uVar3);
  if (cVar1 == '\0') {
    if (local_18 != '\0') {
      iVar2 = _Mtx_unlock(local_20);
      if (iVar2 != 0) {
        std::_Throw_C_error(iVar2);
      }
    }
    uVar3 = 0;
  }
  else {
    FUN_1801542b0(param_2);
    *(ulonglong *)(param_1 + 0x20) =
         (*(longlong *)(param_1 + 0x20) + 1U) % *(ulonglong *)(param_1 + 0x18);
    if (local_18 != '\0') {
      iVar2 = _Mtx_unlock(local_20);
      if (iVar2 != 0) {
        std::_Throw_C_error(iVar2);
      }
    }
    iVar2 = _Cnd_signal(param_1 + 0x10);
    if (iVar2 != 0) {
      std::_Throw_C_error(iVar2);
    }
    uVar3 = 1;
  }
  return uVar3;
}

