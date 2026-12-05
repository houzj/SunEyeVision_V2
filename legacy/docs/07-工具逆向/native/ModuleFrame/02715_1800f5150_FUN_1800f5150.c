
longlong FUN_1800f5150(undefined8 param_1,undefined8 param_2,longlong param_3,int param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *local_20;
  longlong *local_18;
  
  FUN_1800f79e0(param_1,&local_20,param_2,param_4,0xfffffffffffffffe);
  if (local_20 == (longlong *)0x0) {
    lVar4 = 0xe0000003;
  }
  else {
    (**(code **)(*local_20 + 8))();
    lVar4 = 0;
    lVar3 = lVar4;
    if (0 < (longlong)param_4) {
      do {
        FUN_18000fd30(local_20,*(undefined4 *)(param_3 + lVar3 * 4));
        lVar3 = lVar3 + 1;
      } while (lVar3 < param_4);
    }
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
  return lVar4;
}

