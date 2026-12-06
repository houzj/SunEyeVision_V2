
undefined4
FUN_180101c90(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,longlong *param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 uVar4;
  undefined8 local_60;
  undefined8 uStack_58;
  undefined1 local_50 [24];
  undefined8 local_38;
  
  local_38 = 0;
  FUN_1800f3f70(local_50,param_4,param_3,param_4,0xfffffffffffffffe);
  local_60 = 0;
  uStack_58 = 0;
  if (&local_60 != param_3) {
    uStack_58 = param_3[1];
    param_3[1] = 0;
    local_60 = *param_3;
    *param_3 = 0;
  }
  uVar4 = (*(code *)*param_1)(param_2,&local_60,local_50);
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
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  plVar3 = (longlong *)param_4[3];
  if (plVar3 != (longlong *)0x0) {
    (**(code **)(*plVar3 + 0x20))(plVar3,plVar3 != param_4);
    param_4[3] = 0;
  }
  plVar3 = (longlong *)param_4[3];
  if (plVar3 != (longlong *)0x0) {
    (**(code **)(*plVar3 + 0x20))(plVar3,plVar3 != param_4);
    param_4[3] = 0;
  }
  return uVar4;
}

