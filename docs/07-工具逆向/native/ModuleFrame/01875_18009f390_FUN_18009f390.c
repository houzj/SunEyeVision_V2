
undefined8 FUN_18009f390(undefined8 param_1,undefined8 param_2)

{
  int iVar1;
  undefined8 uVar2;
  
  iVar1 = _Mtx_trylock();
  if (iVar1 == 0) {
    iVar1 = _Mtx_trylock(param_2);
    if (iVar1 == 0) {
      uVar2 = 0xffffffff;
    }
    else {
      if (iVar1 != 3) {
        std::_Throw_C_error(iVar1);
      }
      iVar1 = _Mtx_unlock(param_1);
      if (iVar1 != 0) {
        std::_Throw_C_error(iVar1);
      }
      uVar2 = 1;
    }
  }
  else {
    if (iVar1 != 3) {
      std::_Throw_C_error(iVar1);
    }
    uVar2 = 0;
  }
  return uVar2;
}

