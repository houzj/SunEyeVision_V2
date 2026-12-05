
undefined8 FUN_1800f9d00(undefined8 param_1,undefined8 param_2,int param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined1 local_78 [8];
  longlong *local_70;
  undefined1 local_68 [8];
  longlong *local_60;
  undefined1 local_58 [8];
  longlong *local_50;
  undefined1 local_48 [8];
  longlong *local_40;
  undefined1 local_38 [8];
  longlong *local_30;
  undefined1 local_28 [8];
  longlong *local_20;
  undefined1 local_18 [8];
  longlong *local_10;
  
  if (param_3 == 1) {
    plVar3 = (longlong *)FUN_1800f7840(param_1,local_78,param_2);
    local_60 = local_70;
  }
  else if (param_3 == 2) {
    plVar3 = (longlong *)FUN_1800f79e0(param_1,local_68,param_2);
  }
  else if (param_3 == 3) {
    plVar3 = (longlong *)FUN_1800f75f0(param_1,local_58,param_2);
    local_60 = local_50;
  }
  else if (param_3 == 4) {
    plVar3 = (longlong *)FUN_1800f7d40(param_1,local_48,param_2);
    local_60 = local_40;
  }
  else if (param_3 == 5) {
    plVar3 = (longlong *)FUN_1800f7ef0(param_1,local_38,param_2);
    local_60 = local_30;
  }
  else if (param_3 == 6) {
    plVar3 = (longlong *)FUN_1800f80a0(param_1,local_28,param_2);
    local_60 = local_20;
  }
  else {
    if (param_3 != 7) {
      return 0xe0000003;
    }
    plVar3 = (longlong *)FUN_1800f7b90(param_1,local_18,param_2);
    local_60 = local_10;
  }
  plVar3 = (longlong *)*plVar3;
  if (local_60 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_60 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_60)(local_60);
      LOCK();
      piVar2 = (int *)((longlong)local_60 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_60 + 8))(local_60);
      }
    }
  }
  if (plVar3 == (longlong *)0x0) {
    return 0xe0000003;
  }
  (**(code **)(*plVar3 + 8))(plVar3);
  return 0;
}

