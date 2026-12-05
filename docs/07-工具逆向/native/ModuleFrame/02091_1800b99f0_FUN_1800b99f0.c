
void FUN_1800b99f0(longlong param_1,undefined2 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  longlong local_20;
  longlong *local_18;
  
  uVar4 = 0xfffffffffffffffe;
  *param_2 = 0;
  *(undefined1 *)(param_2 + 1) = 0;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180110bb0(&DAT_1802b2890,&local_20,*(undefined4 *)(param_1 + 0x2c),param_4,uVar4);
  plVar3 = local_18;
  if (local_20 != 0) {
    *(undefined1 *)((longlong)param_2 + 1) = *(undefined1 *)(local_20 + 0x260);
    *(undefined1 *)param_2 = 1;
    *(bool *)(param_2 + 1) = *(int *)(local_20 + 0x22c) == 1;
  }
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

