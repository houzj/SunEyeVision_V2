
undefined4
FUN_1800f6090(undefined8 param_1,undefined8 param_2,undefined4 param_3,undefined8 param_4,
             int param_5)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  longlong local_20;
  longlong *local_18;
  
  FUN_1800f80a0(param_1,&local_20,param_2,param_4,0xfffffffffffffffe);
  if (local_20 == 0) {
    uVar3 = 0xe0000003;
  }
  else {
    uVar3 = FUN_1800f46d0(local_20,param_3,param_4,(longlong)param_5);
  }
  if (local_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_18)(local_18);
      LOCK();
      piVar2 = (int *)((longlong)local_18 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_18 + 8))(local_18);
      }
    }
  }
  return uVar3;
}

