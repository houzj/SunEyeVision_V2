
undefined8
FUN_1800ca180(undefined8 param_1,undefined4 param_2,undefined4 *param_3,undefined4 *param_4,
             undefined4 *param_5,undefined8 *param_6,undefined8 *param_7)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined4 *local_18;
  longlong *local_10;
  
  FUN_1800cb200(param_1,&local_18,param_2);
  plVar3 = local_10;
  if (local_18 == (undefined4 *)0x0) {
    uVar4 = 0xe0000003;
  }
  else {
    *param_3 = *local_18;
    uVar4 = 0;
    *param_4 = local_18[1];
    *param_5 = local_18[2];
    *param_6 = *(undefined8 *)(local_18 + 6);
    *param_7 = *(undefined8 *)(local_18 + 8);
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
    return uVar4;
  }
  return uVar4;
}

