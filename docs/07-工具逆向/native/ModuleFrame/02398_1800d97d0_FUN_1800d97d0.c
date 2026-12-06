
undefined8 FUN_1800d97d0(undefined8 param_1,undefined4 param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 uVar3;
  longlong *plVar4;
  undefined8 uVar5;
  undefined8 *local_18;
  longlong *local_10;
  
  FUN_1800d9740(param_1,&local_18,param_2);
  plVar4 = local_10;
  if (local_18 == (undefined8 *)0x0) {
    uVar5 = 0xe0001101;
  }
  else {
    uVar3 = param_3[1];
    uVar5 = 0;
    *local_18 = *param_3;
    local_18[1] = uVar3;
    uVar3 = param_3[3];
    local_18[2] = param_3[2];
    local_18[3] = uVar3;
    local_18[4] = param_3[4];
  }
  if (local_10 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_10 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_10)(local_10);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_10 + 8))();
      }
    }
    return uVar5;
  }
  return uVar5;
}

