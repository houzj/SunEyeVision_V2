
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180641dc0(longlong param_1,undefined8 param_2,undefined8 param_3,int param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  ulonglong uVar4;
  undefined1 auStack_158 [32];
  undefined8 uStack_138;
  undefined1 auStack_128 [24];
  undefined *puStack_110;
  undefined1 *puStack_108;
  undefined1 auStack_f0 [208];
  longlong *plStack_20;
  ulonglong uStack_18;
  
  uStack_138 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  FUN_180641740(auStack_128,param_2,param_3,param_3);
  if (param_4 == 0) {
    FUN_180645860(param_1,auStack_128);
  }
  else {
    iVar3 = _Mtx_lock(param_1);
    if (iVar3 != 0) {
      __Throw_C_error_std__YAXH_Z(iVar3);
    }
    FUN_180641640(*(longlong *)(param_1 + 0x28) * 0x110 + *(longlong *)(param_1 + 0x30));
    uVar4 = (*(longlong *)(param_1 + 0x28) + 1U) % *(ulonglong *)(param_1 + 0x18);
    *(ulonglong *)(param_1 + 0x28) = uVar4;
    if (uVar4 == *(ulonglong *)(param_1 + 0x20)) {
      *(ulonglong *)(param_1 + 0x20) =
           (*(ulonglong *)(param_1 + 0x20) + 1) % *(ulonglong *)(param_1 + 0x18);
      *(longlong *)(param_1 + 0x48) = *(longlong *)(param_1 + 0x48) + 1;
    }
    iVar3 = _Mtx_unlock(param_1);
    if (iVar3 != 0) {
      __Throw_C_error_std__YAXH_Z(iVar3);
    }
    iVar3 = _Cnd_signal(param_1 + 8);
    if (iVar3 != 0) {
      __Throw_C_error_std__YAXH_Z(iVar3);
    }
  }
  if (plStack_20 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_20 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_20)(plStack_20);
      LOCK();
      piVar2 = (int *)((longlong)plStack_20 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_20 + 8))(plStack_20);
      }
    }
  }
  puStack_110 = &UNK_1807e43e8;
  if (puStack_108 != auStack_f0) {
    __3_YAXPEAX_Z();
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_158);
  return;
}

