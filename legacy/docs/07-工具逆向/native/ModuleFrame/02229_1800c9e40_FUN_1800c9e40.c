
undefined4
FUN_1800c9e40(undefined8 param_1,undefined4 param_2,undefined8 param_3,undefined4 param_4,
             longlong param_5,undefined4 param_6,undefined8 param_7)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  longlong local_20;
  longlong *local_18;
  
  uVar5 = 0xfffffffffffffffe;
  if (param_5 == 0) {
    uVar4 = 0xe0000001;
  }
  else {
    FUN_1800cb190(param_1,&local_20,param_2);
    if (local_20 == 0) {
      uVar4 = 0xe0000003;
    }
    else {
      uVar4 = FUN_1800f5210(local_20,param_3,param_4,param_5,param_6,param_7,uVar5);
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

