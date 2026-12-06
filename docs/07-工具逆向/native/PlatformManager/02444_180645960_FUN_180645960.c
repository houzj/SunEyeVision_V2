
undefined8 FUN_180645960(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  int iVar2;
  undefined8 auStackX_18 [2];
  undefined8 uVar3;
  longlong lStack_20;
  char cStack_18;
  
  uVar3 = 0xfffffffffffffffe;
  auStackX_18[0] = param_3;
  lStack_20 = param_1;
  iVar2 = _Mtx_lock();
  if (iVar2 != 0) {
    __Throw_C_error_std__YAXH_Z(iVar2);
  }
  cStack_18 = '\x01';
  cVar1 = FUN_180648610(param_1 + 8,&lStack_20,auStackX_18,param_1,uVar3);
  if (cVar1 == '\0') {
    if (cStack_18 != '\0') {
      iVar2 = _Mtx_unlock(lStack_20);
      if (iVar2 != 0) {
        __Throw_C_error_std__YAXH_Z(iVar2);
      }
    }
    uVar3 = 0;
  }
  else {
    FUN_180641640(param_2);
    *(ulonglong *)(param_1 + 0x20) =
         (*(longlong *)(param_1 + 0x20) + 1U) % *(ulonglong *)(param_1 + 0x18);
    if (cStack_18 != '\0') {
      iVar2 = _Mtx_unlock(lStack_20);
      if (iVar2 != 0) {
        __Throw_C_error_std__YAXH_Z(iVar2);
      }
    }
    iVar2 = _Cnd_signal(param_1 + 0x10);
    if (iVar2 != 0) {
      __Throw_C_error_std__YAXH_Z(iVar2);
    }
    uVar3 = 1;
  }
  return uVar3;
}

