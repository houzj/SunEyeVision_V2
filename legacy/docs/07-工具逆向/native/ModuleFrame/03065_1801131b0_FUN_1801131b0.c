
void FUN_1801131b0(undefined8 param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong local_20;
  longlong *local_18;
  
  FUN_180108f30(param_1,&local_20,param_2,param_4,0xfffffffffffffffe);
  if (local_20 != 0) {
    *(undefined1 *)(local_20 + 0xea) = 1;
    if ((DAT_1802b4158 & 1) == 0) {
      DAT_1802b4158 = DAT_1802b4158 | 1;
      FUN_1800e88e0();
      atexit(thunk_FUN_18008ef40);
    }
    FUN_1800ea790(&DAT_1802b4160,*(undefined4 *)(local_20 + 0x50));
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
  return;
}

