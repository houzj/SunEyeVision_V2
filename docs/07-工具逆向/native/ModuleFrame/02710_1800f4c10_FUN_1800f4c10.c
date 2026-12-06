
undefined4
FUN_1800f4c10(undefined8 param_1,undefined8 param_2,undefined4 param_3,undefined4 param_4)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  longlong local_30;
  longlong *local_28;
  
  FUN_1800f79e0(param_1,&local_30,param_2,param_4,0xfffffffffffffffe);
  if (local_30 == 0) {
    uVar3 = 0xe0000003;
  }
  else {
    uVar3 = FUN_1800f4370(local_30,param_3,param_4);
  }
  if (local_28 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_28 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_28)(local_28);
      LOCK();
      piVar2 = (int *)((longlong)local_28 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_28 + 8))(local_28);
      }
    }
  }
  return uVar3;
}

