
undefined4
FUN_1800f6980(longlong param_1,undefined8 param_2,undefined4 param_3,undefined8 param_4,
             undefined8 param_5)

{
  int *piVar1;
  longlong lVar2;
  int iVar3;
  undefined4 uVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong local_res8;
  longlong local_48 [3];
  longlong *local_30;
  
  local_48[1] = 0xfffffffffffffffe;
  lVar2 = *(longlong *)(param_1 + 0x20);
  lVar5 = FUN_1800202d0(param_1 + 0x20);
  if ((lVar5 == *(longlong *)(param_1 + 0x20)) ||
     (iVar3 = FUN_180020a60(param_2,lVar5 + 0x20), iVar3 < 0)) {
    local_48[0] = *(longlong *)(param_1 + 0x20);
    plVar6 = local_48;
  }
  else {
    plVar6 = &local_res8;
    local_res8 = lVar5;
  }
  if (*plVar6 == lVar2) {
    uVar4 = 0xe0000314;
  }
  else {
    FUN_1800f7b90(param_1,local_48 + 2,param_2);
    if (local_48[2] == 0) {
      uVar4 = 0xe0000003;
    }
    else {
      uVar4 = FUN_18000fee0(local_48[2],param_3,param_4,param_5);
    }
    if (local_30 != (longlong *)0x0) {
      LOCK();
      plVar6 = local_30 + 1;
      *(int *)plVar6 = (int)*plVar6 + -1;
      UNLOCK();
      if ((int)*plVar6 == 0) {
        (**(code **)*local_30)(local_30);
        LOCK();
        piVar1 = (int *)((longlong)local_30 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_30 + 8))(local_30);
        }
      }
    }
  }
  return uVar4;
}

