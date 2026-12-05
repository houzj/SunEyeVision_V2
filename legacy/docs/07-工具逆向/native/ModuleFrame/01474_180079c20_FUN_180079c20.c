
ulonglong FUN_180079c20(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  longlong *plVar4;
  uint uVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  int iVar8;
  undefined4 local_res18 [2];
  int local_res20 [2];
  longlong local_50;
  longlong *local_48;
  longlong local_40;
  longlong *local_38;
  
  iVar8 = 0;
  local_res18[0] = 0;
  local_res20[0] = 0;
  while( true ) {
    uVar6 = FUN_18007ac40(param_1,param_2,iVar8,local_res18,local_res20);
    if ((int)uVar6 != 0) {
      return uVar6;
    }
    uVar3 = *(undefined4 *)(param_1 + 4);
    uVar7 = FUN_18008e7e0(*(undefined8 *)(param_1 + 8));
    FUN_1800cb190(uVar7,&local_50,uVar3);
    plVar4 = local_48;
    if (local_50 == 0) break;
    FUN_1800f79e0(local_50,&local_40,param_2);
    plVar4 = local_38;
    if (local_40 == 0) {
      if (local_38 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_38 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_38)(local_38);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      uVar5 = 0xe0000003;
    }
    else {
      uVar5 = FUN_1800f4370(local_40,iVar8,local_res18[0]);
      plVar4 = local_38;
      if (local_38 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_38 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_38)(local_38);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
    }
    plVar4 = local_48;
    if (local_48 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_48 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_48)(local_48);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_48 + 8))();
        }
      }
    }
    if ((uVar5 != 0) || (iVar8 = iVar8 + 1, local_res20[0] <= iVar8)) {
      return (ulonglong)uVar5;
    }
  }
  if (local_48 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_48 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_48)(local_48);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_48 + 8))();
      }
    }
  }
  return 0xe0000003;
}

