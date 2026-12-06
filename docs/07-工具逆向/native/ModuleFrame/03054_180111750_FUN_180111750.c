
undefined8 FUN_180111750(longlong param_1,undefined4 param_2,undefined4 param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined8 uVar5;
  undefined4 local_res10 [2];
  undefined4 local_res18 [2];
  longlong local_18;
  longlong *local_10;
  
  local_res10[0] = param_2;
  local_res18[0] = param_3;
  cVar4 = FUN_180110a80();
  if (cVar4 != '\0') {
    cVar4 = FUN_180110a80(param_1,param_3);
    if (cVar4 != '\0') {
      FUN_1801115d0(param_1,&local_18,param_3);
      plVar3 = local_10;
      *(undefined4 *)(local_18 + 0x168) = 0xffffffff;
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
    }
    uVar5 = FUN_18009e380(param_1 + 0xd0,local_res10);
    FUN_18006ded0(uVar5,local_res18);
    FUN_18006ded0(param_1 + 0x80,local_res18);
    return 0;
  }
  return 0xe0000322;
}

