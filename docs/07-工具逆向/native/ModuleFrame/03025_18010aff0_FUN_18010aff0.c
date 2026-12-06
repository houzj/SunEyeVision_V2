
undefined8 FUN_18010aff0(longlong param_1,undefined4 param_2,undefined4 param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined4 local_res10 [2];
  undefined4 local_res18 [4];
  longlong local_60;
  longlong *local_58;
  longlong local_50;
  longlong *local_48;
  undefined1 local_40 [16];
  undefined1 local_30 [24];
  
  local_res10[0] = param_2;
  local_res18[0] = param_3;
  FUN_18010ab20(param_1,&local_50,param_2);
  if (local_50 == 0) {
    uVar4 = 0xe0000302;
  }
  else {
    FUN_18010ab20(param_1,&local_60,param_3);
    if (local_60 == 0) {
      uVar4 = 0xe0000302;
    }
    else {
      uVar4 = FUN_18009e380(param_1 + 0x50,local_res10);
      FUN_180071bb0(uVar4,local_40,0,local_res18,DAT_1802b2205);
      uVar4 = FUN_18009e380(param_1 + 0x60,local_res10);
      FUN_180071bb0(uVar4,local_30,0,local_res18,DAT_1802b2205);
      FUN_1801131b0(param_1,*(undefined4 *)(local_50 + 0x28));
      FUN_1801131b0(param_1,*(undefined4 *)(local_60 + 0x28));
      uVar4 = 0;
    }
    plVar3 = local_58;
    if (local_58 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_58 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_58)(local_58);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_58 + 8))();
        }
      }
    }
  }
  plVar3 = local_48;
  if (local_48 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_48 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_48)(local_48);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_48 + 8))();
      }
    }
  }
  return uVar4;
}

