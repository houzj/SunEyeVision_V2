
void FUN_1801543b0(longlong param_1,undefined8 param_2,int param_3)

{
  int iVar1;
  ulonglong uVar2;
  
  if (param_3 == 0) {
    FUN_180154100();
    return;
  }
  iVar1 = _Mtx_lock();
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  FUN_1801542b0(*(longlong *)(param_1 + 0x28) * 0x110 + *(longlong *)(param_1 + 0x30));
  uVar2 = (*(longlong *)(param_1 + 0x28) + 1U) % *(ulonglong *)(param_1 + 0x18);
  *(ulonglong *)(param_1 + 0x28) = uVar2;
  if (uVar2 == *(ulonglong *)(param_1 + 0x20)) {
    *(longlong *)(param_1 + 0x48) = *(longlong *)(param_1 + 0x48) + 1;
    *(ulonglong *)(param_1 + 0x20) =
         (*(ulonglong *)(param_1 + 0x20) + 1) % *(ulonglong *)(param_1 + 0x18);
  }
  iVar1 = _Mtx_unlock(param_1);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  iVar1 = _Cnd_signal(param_1 + 8);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return;
}

