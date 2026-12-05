
void FUN_18009d920(longlong param_1)

{
  int iVar1;
  
  do {
    iVar1 = FUN_18009f390(param_1,param_1 + 0x28);
  } while (iVar1 != -1);
  FUN_18007e950(param_1 + 8,*(undefined8 *)(*(longlong *)(param_1 + 8) + 8));
  *(longlong *)(*(longlong *)(param_1 + 8) + 8) = *(longlong *)(param_1 + 8);
  *(undefined8 *)*(undefined8 *)(param_1 + 8) = *(undefined8 *)(param_1 + 8);
  *(longlong *)(*(longlong *)(param_1 + 8) + 0x10) = *(longlong *)(param_1 + 8);
  *(undefined8 *)(param_1 + 0x10) = 0;
  FUN_18009e730(param_1 + 0x30,*(undefined8 *)(*(longlong *)(param_1 + 0x30) + 8));
  *(longlong *)(*(longlong *)(param_1 + 0x30) + 8) = *(longlong *)(param_1 + 0x30);
  *(undefined8 *)*(undefined8 *)(param_1 + 0x30) = *(undefined8 *)(param_1 + 0x30);
  *(longlong *)(*(longlong *)(param_1 + 0x30) + 0x10) = *(longlong *)(param_1 + 0x30);
  *(undefined8 *)(param_1 + 0x38) = 0;
  FUN_18009e7a0(param_1 + 0x40,*(undefined8 *)(*(longlong *)(param_1 + 0x40) + 8));
  *(longlong *)(*(longlong *)(param_1 + 0x40) + 8) = *(longlong *)(param_1 + 0x40);
  *(undefined8 *)*(undefined8 *)(param_1 + 0x40) = *(undefined8 *)(param_1 + 0x40);
  *(longlong *)(*(longlong *)(param_1 + 0x40) + 0x10) = *(longlong *)(param_1 + 0x40);
  *(undefined8 *)(param_1 + 0x48) = 0;
  iVar1 = _Mtx_unlock(param_1 + 0x28);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  iVar1 = _Mtx_unlock(param_1);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return;
}

