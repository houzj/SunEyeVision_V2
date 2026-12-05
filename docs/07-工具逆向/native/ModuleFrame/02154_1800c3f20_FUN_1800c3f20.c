
void FUN_1800c3f20(longlong param_1,undefined8 param_2,longlong param_3)

{
  int iVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  iVar1 = _Mtx_lock();
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  lVar2 = FUN_1800c58b0(param_1 + 0x50,param_2);
  if (lVar2 != param_3) {
    FUN_18003efa0(lVar2,param_3,0,0xffffffffffffffff,uVar3);
  }
  iVar1 = _Mtx_unlock(param_1);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return;
}

