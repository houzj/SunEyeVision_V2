
void FUN_1800b47f0(longlong param_1,undefined8 param_2,longlong param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 local_res10;
  longlong local_res18;
  
  local_res10 = param_2;
  local_res18 = param_3;
  iVar4 = _Mtx_lock(param_1 + 0x10);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  uVar5 = FUN_1800b4a90(param_1,&local_res10);
  FUN_18007dd70(uVar5,param_3);
  iVar4 = _Mtx_unlock(param_1 + 0x10);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  plVar3 = *(longlong **)(param_3 + 8);
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  return;
}

