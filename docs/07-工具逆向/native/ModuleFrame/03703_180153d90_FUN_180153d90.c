
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180153d90(longlong param_1,undefined8 param_2,undefined8 param_3,int param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  ulonglong uVar4;
  undefined1 auStack_158 [32];
  undefined8 local_138;
  undefined1 local_128 [24];
  undefined **local_110;
  undefined1 *local_108;
  undefined1 local_f0 [208];
  longlong *local_20;
  ulonglong local_18;
  
  local_138 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  FUN_180153c80(local_128,param_2,param_3,param_3);
  if (param_4 == 0) {
    FUN_180154100(param_1,local_128);
  }
  else {
    iVar3 = _Mtx_lock(param_1);
    if (iVar3 != 0) {
      std::_Throw_C_error(iVar3);
    }
    FUN_1801542b0(*(longlong *)(param_1 + 0x28) * 0x110 + *(longlong *)(param_1 + 0x30));
    uVar4 = (*(longlong *)(param_1 + 0x28) + 1U) % *(ulonglong *)(param_1 + 0x18);
    *(ulonglong *)(param_1 + 0x28) = uVar4;
    if (uVar4 == *(ulonglong *)(param_1 + 0x20)) {
      *(ulonglong *)(param_1 + 0x20) =
           (*(ulonglong *)(param_1 + 0x20) + 1) % *(ulonglong *)(param_1 + 0x18);
      *(longlong *)(param_1 + 0x48) = *(longlong *)(param_1 + 0x48) + 1;
    }
    iVar3 = _Mtx_unlock(param_1);
    if (iVar3 != 0) {
      std::_Throw_C_error(iVar3);
    }
    iVar3 = _Cnd_signal(param_1 + 8);
    if (iVar3 != 0) {
      std::_Throw_C_error(iVar3);
    }
  }
  if (local_20 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_20 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_20)(local_20);
      LOCK();
      piVar2 = (int *)((longlong)local_20 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_20 + 8))(local_20);
      }
    }
  }
  local_110 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
  if (local_108 != local_f0) {
    operator_delete(local_108);
  }
  return;
}

