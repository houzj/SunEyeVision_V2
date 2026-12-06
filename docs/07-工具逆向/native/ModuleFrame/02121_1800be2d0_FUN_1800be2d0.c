
void FUN_1800be2d0(longlong param_1)

{
  int iVar1;
  
  do {
    iVar1 = FUN_18009f390(param_1 + 8,param_1 + 0x20);
  } while (iVar1 != -1);
  FUN_18007e950(param_1 + 0x10,*(undefined8 *)(*(longlong *)(param_1 + 0x10) + 8));
  *(longlong *)(*(longlong *)(param_1 + 0x10) + 8) = *(longlong *)(param_1 + 0x10);
  *(undefined8 *)*(undefined8 *)(param_1 + 0x10) = *(undefined8 *)(param_1 + 0x10);
  *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x10) = *(longlong *)(param_1 + 0x10);
  *(undefined8 *)(param_1 + 0x18) = 0;
  FUN_18009e730(param_1 + 0x28,*(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8));
  *(longlong *)(*(longlong *)(param_1 + 0x28) + 8) = *(longlong *)(param_1 + 0x28);
  *(undefined8 *)*(undefined8 *)(param_1 + 0x28) = *(undefined8 *)(param_1 + 0x28);
  *(longlong *)(*(longlong *)(param_1 + 0x28) + 0x10) = *(longlong *)(param_1 + 0x28);
  *(undefined8 *)(param_1 + 0x30) = 0;
  iVar1 = _Mtx_unlock(param_1 + 0x20);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  iVar1 = _Mtx_unlock(param_1 + 8);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return;
}

