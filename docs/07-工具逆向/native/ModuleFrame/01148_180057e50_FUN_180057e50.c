
undefined4 FUN_180057e50(undefined8 param_1,undefined4 param_2,void *param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  longlong local_20;
  longlong *local_18;
  
  uVar5 = 0xfffffffffffffffe;
  if (param_3 == (void *)0x0) {
    uVar4 = 0xe0000001;
  }
  else {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_1801115d0(&DAT_1802b2890,&local_20,param_2,param_4,uVar5);
    if (local_20 == 0) {
      uVar4 = 0xe0000322;
    }
    else {
      memset(param_3,0,0x58484);
      uVar4 = FUN_1800a36a0(local_20,param_3);
    }
    plVar3 = local_18;
    if (local_18 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_18 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_18)(local_18);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_18 + 8))();
        }
      }
    }
  }
  return uVar4;
}

