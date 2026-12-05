
void FUN_1800cbbb0(longlong param_1,undefined4 param_2,undefined4 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  longlong local_30;
  longlong *local_28;
  
  iVar4 = _Mtx_lock(param_1 + 0x58);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  FUN_1800cb190(param_1,&local_30,param_2);
  if (local_30 != 0) {
    FUN_1800f8680(local_30,param_3,param_4);
  }
  plVar3 = local_28;
  if (local_28 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_28 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_28)(local_28);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_28 + 8))();
      }
    }
  }
  iVar4 = _Mtx_unlock(param_1 + 0x58);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  return;
}

