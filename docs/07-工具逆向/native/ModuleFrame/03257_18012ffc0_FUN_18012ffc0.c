
int FUN_18012ffc0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  int iVar1;
  int iVar2;
  
  iVar1 = _Mtx_trylock();
  if (iVar1 == 0) {
    iVar1 = FUN_18009f390(param_2,param_3);
    if (iVar1 != -1) {
      iVar2 = _Mtx_unlock(param_1);
      if (iVar2 != 0) {
        std::_Throw_C_error(iVar2);
      }
      iVar1 = iVar1 + 1;
    }
  }
  else {
    if (iVar1 != 3) {
      std::_Throw_C_error(iVar1);
    }
    iVar1 = 0;
  }
  return iVar1;
}

