
undefined8
FUN_1800ca230(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
             undefined8 param_5,undefined8 param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  longlong local_38;
  longlong *local_30;
  
  FUN_1800cb200(param_1,&local_38,param_2);
  plVar3 = local_30;
  if (local_38 == 0) {
    uVar4 = 0xe0000003;
  }
  else {
    *(undefined4 *)(local_38 + 0xc) = param_3;
    uVar4 = 0;
    *(undefined4 *)(local_38 + 0x10) = param_4;
    *(undefined8 *)(local_38 + 0x18) = param_5;
    *(undefined8 *)(local_38 + 0x20) = param_6;
  }
  if (local_30 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_30 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_30)(local_30);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_30 + 8))();
      }
    }
    return uVar4;
  }
  return uVar4;
}

