
ulonglong FUN_180078650(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,
                       undefined8 param_4,undefined8 param_5,undefined8 param_6,undefined8 param_7,
                       undefined4 param_8,undefined8 param_9,undefined1 param_10,undefined4 param_11
                       )

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  ulonglong uVar4;
  undefined8 local_20;
  undefined8 uStack_18;
  
  local_20 = 0;
  uStack_18 = 0;
  if (&local_20 != param_3) {
    uStack_18 = param_3[1];
    param_3[1] = 0;
    local_20 = *param_3;
    *param_3 = 0;
  }
  uVar4 = (*(code *)*param_1)(param_2,&local_20,param_4,param_5,param_6,param_7,param_8,param_9,
                              param_10,param_11,0xfffffffffffffffe);
  plVar3 = (longlong *)param_3[1];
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
      uVar4 = uVar4 & 0xffffffff;
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  return uVar4;
}

