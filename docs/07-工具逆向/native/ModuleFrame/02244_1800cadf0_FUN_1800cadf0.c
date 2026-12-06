
int FUN_1800cadf0(longlong param_1,undefined4 param_2,undefined8 param_3,undefined4 param_4,
                 undefined8 param_5,undefined8 param_6,undefined4 *param_7,undefined8 param_8,
                 undefined8 param_9)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 *puVar3;
  longlong *plVar4;
  int iVar5;
  undefined4 local_48 [2];
  longlong local_40 [3];
  longlong *local_28;
  
  puVar3 = param_7;
  local_40[1] = 0xfffffffffffffffe;
  if (param_7 == (undefined4 *)0x0) {
    iVar5 = -0x1fffffff;
  }
  else {
    local_48[0] = param_2;
    FUN_18009ac40(param_1 + 8,local_40,local_48);
    if (local_40[0] == *(longlong *)(param_1 + 8)) {
      iVar5 = -0x1ffffcec;
    }
    else {
      FUN_1800cb190(param_1,local_40 + 2,param_2);
      if (local_40[2] == 0) {
        iVar5 = -0x1ffffffd;
      }
      else {
        param_7._0_4_ = 0;
        iVar5 = FUN_1800f6a80(local_40[2],param_3,param_4,param_5,param_6,&param_7,param_8,param_9);
        if (iVar5 == 0) {
          *puVar3 = param_7._0_4_;
        }
      }
      plVar4 = local_28;
      if (local_28 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_28 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_28)(local_28);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_28 + 8))();
          }
        }
      }
    }
  }
  return iVar5;
}

