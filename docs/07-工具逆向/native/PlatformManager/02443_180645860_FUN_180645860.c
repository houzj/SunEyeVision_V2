
void FUN_180645860(longlong param_1)

{
  int iVar1;
  ulonglong uVar2;
  
  iVar1 = _Mtx_lock();
  if (iVar1 != 0) {
    __Throw_C_error_std__YAXH_Z(iVar1);
  }
  if ((*(longlong *)(param_1 + 0x28) + 1U) % *(ulonglong *)(param_1 + 0x18) ==
      *(ulonglong *)(param_1 + 0x20)) {
    do {
      iVar1 = _Cnd_wait(param_1 + 0x10);
      if (iVar1 != 0) {
        __Throw_C_error_std__YAXH_Z(iVar1);
      }
    } while ((*(longlong *)(param_1 + 0x28) + 1U) % *(ulonglong *)(param_1 + 0x18) ==
             *(ulonglong *)(param_1 + 0x20));
  }
  FUN_180641640(*(longlong *)(param_1 + 0x28) * 0x110 + *(longlong *)(param_1 + 0x30));
  uVar2 = (*(longlong *)(param_1 + 0x28) + 1U) % *(ulonglong *)(param_1 + 0x18);
  *(ulonglong *)(param_1 + 0x28) = uVar2;
  if (uVar2 == *(ulonglong *)(param_1 + 0x20)) {
    *(ulonglong *)(param_1 + 0x20) =
         (*(ulonglong *)(param_1 + 0x20) + 1) % *(ulonglong *)(param_1 + 0x18);
    *(longlong *)(param_1 + 0x48) = *(longlong *)(param_1 + 0x48) + 1;
  }
  iVar1 = _Mtx_unlock(param_1);
  if (iVar1 != 0) {
    __Throw_C_error_std__YAXH_Z(iVar1);
  }
  iVar1 = _Cnd_signal(param_1 + 8);
  if (iVar1 != 0) {
    __Throw_C_error_std__YAXH_Z(iVar1);
  }
  return;
}

