
void FUN_1800def30(longlong param_1)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *local_80;
  undefined8 local_78;
  longlong *local_70;
  undefined8 local_68;
  longlong *local_60;
  undefined8 local_58;
  longlong local_50;
  longlong *local_48;
  longlong local_40;
  longlong *local_38;
  longlong local_30;
  longlong *local_28;
  
  plVar7 = (longlong *)(param_1 + 0x118);
  FUN_18001ee90(plVar7);
  local_58 = 0;
  local_60 = (longlong *)FUN_18001f150();
  local_78 = 0;
  local_80 = (longlong *)FUN_18001f150();
  local_68 = 0;
  local_70 = (longlong *)FUN_18001f150();
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180115850(&DAT_1802b2890,*(undefined4 *)(param_1 + 0x50),&local_60,&local_80,&local_70);
  plVar5 = (longlong *)*local_60;
  if (plVar5 != local_60) {
    do {
      local_48 = (longlong *)plVar5[3];
      local_50 = plVar5[2];
      if (local_48 != (longlong *)0x0) {
        LOCK();
        *(int *)(local_48 + 1) = (int)local_48[1] + 1;
        UNLOCK();
      }
      lVar4 = *plVar7;
      lVar3 = FUN_180072ee0(local_50,lVar4,*(undefined8 *)(lVar4 + 8),&local_50);
      plVar8 = local_48;
      if (*(longlong *)(param_1 + 0x120) == 0x7fffffffffffffe) {
        std::_Xlength_error("list<T> too long");
        break;
      }
      *(longlong *)(param_1 + 0x120) = *(longlong *)(param_1 + 0x120) + 1;
      *(longlong *)(lVar4 + 8) = lVar3;
      **(longlong **)(lVar3 + 8) = lVar3;
      if (local_48 != (longlong *)0x0) {
        LOCK();
        plVar6 = local_48 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*local_48)(local_48);
          LOCK();
          piVar1 = (int *)((longlong)plVar8 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_48 + 8))();
          }
        }
      }
      plVar5 = (longlong *)*plVar5;
    } while (plVar5 != local_60);
  }
  plVar5 = (longlong *)*local_80;
  plVar8 = local_80;
  if (plVar5 != local_80) {
    do {
      local_38 = (longlong *)plVar5[3];
      local_40 = plVar5[2];
      if (local_38 != (longlong *)0x0) {
        LOCK();
        *(int *)(local_38 + 1) = (int)local_38[1] + 1;
        UNLOCK();
        plVar8 = local_80;
      }
      lVar4 = *plVar7;
      lVar3 = FUN_180072ee0(local_40,lVar4,*(undefined8 *)(lVar4 + 8),&local_40);
      plVar6 = local_38;
      if (*(longlong *)(param_1 + 0x120) == 0x7fffffffffffffe) {
        std::_Xlength_error("list<T> too long");
        break;
      }
      *(longlong *)(param_1 + 0x120) = *(longlong *)(param_1 + 0x120) + 1;
      *(longlong *)(lVar4 + 8) = lVar3;
      **(longlong **)(lVar3 + 8) = lVar3;
      if (local_38 != (longlong *)0x0) {
        LOCK();
        plVar2 = local_38 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        plVar8 = local_80;
        if ((int)*plVar2 == 0) {
          (**(code **)*local_38)(local_38);
          LOCK();
          piVar1 = (int *)((longlong)plVar6 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar8 = local_80;
          if (*piVar1 == 0) {
            (**(code **)(*local_38 + 8))();
            plVar8 = local_80;
          }
        }
      }
      plVar5 = (longlong *)*plVar5;
    } while (plVar5 != plVar8);
  }
  plVar5 = (longlong *)*local_70;
  plVar6 = local_70;
  if (plVar5 != local_70) {
    do {
      local_28 = (longlong *)plVar5[3];
      local_30 = plVar5[2];
      if (local_28 != (longlong *)0x0) {
        LOCK();
        *(int *)(local_28 + 1) = (int)local_28[1] + 1;
        UNLOCK();
        plVar6 = local_70;
      }
      plVar8 = (longlong *)*plVar7;
      lVar4 = FUN_180072ee0(local_30,plVar8,plVar8[1],&local_30);
      plVar2 = local_28;
      if (*(longlong *)(param_1 + 0x120) == 0x7fffffffffffffe) {
        std::_Xlength_error("list<T> too long");
        break;
      }
      *(longlong *)(param_1 + 0x120) = *(longlong *)(param_1 + 0x120) + 1;
      plVar8[1] = lVar4;
      **(longlong **)(lVar4 + 8) = lVar4;
      if (local_28 != (longlong *)0x0) {
        LOCK();
        plVar8 = local_28 + 1;
        *(int *)plVar8 = (int)*plVar8 + -1;
        UNLOCK();
        plVar6 = local_70;
        if ((int)*plVar8 == 0) {
          (**(code **)*local_28)(local_28);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar6 = local_70;
          if (*piVar1 == 0) {
            (**(code **)(*local_28 + 8))();
            plVar6 = local_70;
          }
        }
      }
      plVar5 = (longlong *)*plVar5;
      plVar8 = local_80;
    } while (plVar5 != plVar6);
  }
  plVar7 = (longlong *)*plVar6;
  *plVar6 = (longlong)plVar6;
  plVar6[1] = (longlong)plVar6;
  if (plVar7 != plVar6) {
    do {
      plVar5 = (longlong *)*plVar7;
      plVar8 = (longlong *)plVar7[3];
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar8 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        plVar6 = local_70;
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar1 = (int *)((longlong)plVar8 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar6 = local_70;
          if (*piVar1 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
            plVar6 = local_70;
          }
        }
      }
      operator_delete(plVar7);
      plVar8 = local_80;
      plVar7 = plVar5;
    } while (plVar5 != plVar6);
  }
  operator_delete(plVar6);
  plVar7 = (longlong *)*plVar8;
  *plVar8 = (longlong)plVar8;
  plVar8[1] = (longlong)plVar8;
  if (plVar7 != plVar8) {
    do {
      plVar5 = (longlong *)*plVar7;
      plVar6 = (longlong *)plVar7[3];
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar6 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        plVar8 = local_80;
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar1 = (int *)((longlong)plVar6 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar8 = local_80;
          if (*piVar1 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
            plVar8 = local_80;
          }
        }
      }
      operator_delete(plVar7);
      plVar7 = plVar5;
    } while (plVar5 != plVar8);
  }
  operator_delete(plVar8);
  plVar7 = (longlong *)*local_60;
  *local_60 = (longlong)local_60;
  local_60[1] = (longlong)local_60;
  if (plVar7 != local_60) {
    do {
      plVar5 = (longlong *)*plVar7;
      plVar8 = (longlong *)plVar7[3];
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar6 = plVar8 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar1 = (int *)((longlong)plVar8 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
      operator_delete(plVar7);
      plVar7 = plVar5;
    } while (plVar5 != local_60);
  }
                    /* WARNING: Could not recover jumptable at 0x0001800df32b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(local_60);
  return;
}

