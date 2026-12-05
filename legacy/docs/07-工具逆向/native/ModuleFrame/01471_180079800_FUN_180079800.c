
void FUN_180079800(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  iVar1 = _Mtx_lock(&DAT_1802b21b0);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  FUN_18006ded0(&DAT_1802b21b8,param_1 + 4,param_3,param_4,uVar2);
  uVar2 = FUN_18008e7e0(*(undefined8 *)(param_1 + 8));
  FUN_1800cbb20(uVar2,*(undefined4 *)(param_1 + 4));
  iVar1 = _Mtx_unlock(&DAT_1802b21b0);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return;
}

