
undefined4
FUN_1800ca9b0(longlong param_1,undefined4 param_2,undefined8 param_3,undefined4 param_4,
             undefined8 param_5,longlong param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined4 uVar5;
  longlong local_38 [3];
  longlong *local_20;
  
  lVar3 = param_6;
  local_38[1] = 0xfffffffffffffffe;
  if (param_6 == 0) {
    uVar5 = 0xe0000001;
  }
  else {
    param_6._0_4_ = param_2;
    FUN_18009ac40(param_1 + 8,local_38,&param_6);
    if (local_38[0] == *(longlong *)(param_1 + 8)) {
      uVar5 = 0xe0000314;
    }
    else {
      FUN_1800cb190(param_1,local_38 + 2,param_2);
      if (local_38[2] == 0) {
        uVar5 = 0xe0000003;
      }
      else {
        uVar5 = FUN_1800f6400(local_38[2],param_3,param_4,param_5,lVar3);
      }
      plVar4 = local_20;
      if (local_20 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_20 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_20)(local_20);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_20 + 8))();
          }
        }
      }
    }
  }
  return uVar5;
}

