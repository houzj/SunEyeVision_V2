
void FUN_1800cbd00(undefined8 param_1,undefined4 param_2,undefined4 param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong local_18;
  longlong *local_10;
  
  FUN_1800cb190(param_1,&local_18,param_2);
  plVar3 = local_10;
  if (local_18 != 0) {
    *(undefined4 *)(local_18 + 0x74) = param_3;
  }
  if (local_10 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_10 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_10)(local_10);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_10 + 8))();
      }
    }
  }
  return;
}

