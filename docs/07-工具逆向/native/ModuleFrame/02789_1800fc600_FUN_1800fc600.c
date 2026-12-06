
undefined1 FUN_1800fc600(longlong param_1,int param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 uVar3;
  int iVar4;
  
  iVar4 = _Mtx_lock(param_1 + 0x10);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  iVar4 = _Mtx_lock(param_1 + 0x70);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  lVar1 = *(longlong *)(param_1 + 0x60);
  lVar2 = *(longlong *)(param_1 + 0x58);
  iVar4 = _Mtx_unlock(param_1 + 0x70);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  iVar4 = (int)(lVar1 - lVar2 >> 4);
  if (param_2 < iVar4) {
    FUN_1800fbe10(param_1);
  }
  else {
    param_2 = param_2 - iVar4;
  }
  if (param_2 < 1) {
    uVar3 = 1;
  }
  else {
    uVar3 = FUN_1800fbab0(param_1,param_2);
  }
  iVar4 = _Mtx_unlock(param_1 + 0x10);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  return uVar3;
}

