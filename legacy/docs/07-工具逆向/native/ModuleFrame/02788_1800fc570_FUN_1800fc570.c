
undefined8 FUN_1800fc570(longlong param_1)

{
  int iVar1;
  longlong *plVar2;
  
  iVar1 = _Mtx_lock(param_1 + 0x70);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  plVar2 = *(longlong **)(param_1 + 0x58);
  if (plVar2 != *(longlong **)(param_1 + 0x60)) {
    do {
      if (*plVar2 != 0) {
        FUN_18003f840();
      }
      plVar2 = plVar2 + 2;
    } while (plVar2 != *(longlong **)(param_1 + 0x60));
  }
  iVar1 = _Mtx_unlock(param_1 + 0x70);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return 0;
}

