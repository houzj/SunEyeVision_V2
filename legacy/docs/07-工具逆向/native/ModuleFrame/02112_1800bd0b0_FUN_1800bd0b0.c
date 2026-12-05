
undefined8
FUN_1800bd0b0(undefined8 param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined8 uVar5;
  longlong local_20;
  longlong *local_18;
  
  uVar5 = 0xfffffffffffffffe;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010ab20(&DAT_1802b2890,&local_20,param_2,param_4,uVar5);
  plVar4 = local_18;
  if (local_20 == 0) {
    uVar5 = 0;
  }
  else if ((*(int *)(local_20 + 0x28) == 10999) || (*(int *)(local_20 + 0x28) == 100000)) {
    uVar5 = 1;
  }
  else {
    uVar5 = 0;
  }
  if (local_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_18 + 1;
    lVar3 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar3 == 1) {
      (**(code **)*local_18)(local_18);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_18 + 8))();
      }
    }
  }
  return uVar5;
}

