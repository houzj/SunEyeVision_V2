
undefined8 FUN_18010b150(longlong param_1,undefined4 param_2,undefined4 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 local_res10 [2];
  undefined4 local_res18 [4];
  undefined8 uVar4;
  longlong local_40;
  longlong *local_38;
  longlong local_30;
  longlong *local_28;
  
  uVar4 = 0xfffffffffffffffe;
  local_res10[0] = param_2;
  local_res18[0] = param_3;
  FUN_18010ab20(param_1,&local_30,param_2,param_4,0xfffffffffffffffe);
  if (local_30 == 0) {
    uVar4 = 0xe0000302;
  }
  else {
    FUN_18010ab20(param_1,&local_40,param_3,param_4,uVar4);
    if (local_40 == 0) {
      uVar4 = 0xe0000302;
    }
    else {
      uVar4 = FUN_18009e380(param_1 + 0x50,local_res10);
      FUN_18006ded0(uVar4,local_res18);
      uVar4 = FUN_18009e380(param_1 + 0x60,local_res10);
      FUN_18006ded0(uVar4,local_res18);
      FUN_1801131b0(param_1,*(undefined4 *)(local_30 + 0x28));
      FUN_1801131b0(param_1,*(undefined4 *)(local_40 + 0x28));
      uVar4 = 0;
    }
    plVar3 = local_38;
    if (local_38 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_38 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_38)(local_38);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_38 + 8))();
        }
      }
    }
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
  return uVar4;
}

