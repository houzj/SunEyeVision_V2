
int FUN_1800f7480(longlong param_1,undefined8 param_2,int param_3,longlong *param_4,
                 undefined4 *param_5,int *param_6)

{
  int *piVar1;
  longlong lVar2;
  longlong *plVar3;
  int iVar4;
  int iVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined4 uVar8;
  longlong local_78;
  undefined4 *local_70;
  longlong local_68;
  undefined4 local_60;
  longlong local_58;
  longlong *local_50;
  undefined8 local_48;
  
  local_48 = 0xfffffffffffffffe;
  local_70 = param_5;
  local_60 = 0;
  lVar2 = *(longlong *)(param_1 + 0x60);
  lVar6 = FUN_1800202d0(param_1 + 0x60);
  if ((lVar6 == *(longlong *)(param_1 + 0x60)) ||
     (iVar4 = FUN_180020a60(param_2,lVar6 + 0x20), iVar4 < 0)) {
    local_78 = *(longlong *)(param_1 + 0x60);
    plVar7 = &local_78;
  }
  else {
    local_68 = lVar6;
    plVar7 = &local_68;
  }
  if (*plVar7 == lVar2) {
    return -0x1ffffcec;
  }
  FUN_1800f80a0(param_1,&local_58);
  if (local_58 == 0) {
    iVar5 = -0x1ffffffd;
  }
  else {
    plVar7 = (longlong *)0x0;
    uVar8 = 0;
    if (param_3 < 0) {
      iVar5 = -0x1fffffec;
    }
    else {
      lVar2 = *(longlong *)(local_58 + 0x10);
      if (lVar2 == 0) {
        iVar5 = -0x1ffffcec;
      }
      else {
        iVar4 = *(int *)(lVar2 + 0x58);
        *param_6 = iVar4;
        if (param_3 < iVar4) {
          plVar3 = *(longlong **)
                    (*(longlong *)(*(longlong *)(lVar2 + 0x60) + 8 + (longlong)param_3 * 8) + 0x18);
          plVar7 = plVar3;
          if (0xf < (ulonglong)plVar3[3]) {
            plVar7 = (longlong *)*plVar3;
          }
          uVar8 = (undefined4)plVar3[2];
        }
        else {
          iVar5 = -0x1fffffec;
          if (iVar4 == 0) {
            iVar5 = -0x1ffffcec;
          }
          if (iVar5 != 0) goto LAB_1800f75ab;
        }
        *param_4 = (longlong)plVar7;
        *local_70 = uVar8;
        iVar5 = 0;
      }
    }
  }
LAB_1800f75ab:
  if (local_50 != (longlong *)0x0) {
    LOCK();
    plVar7 = local_50 + 1;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)*plVar7 == 0) {
      (**(code **)*local_50)(local_50);
      LOCK();
      piVar1 = (int *)((longlong)local_50 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_50 + 8))(local_50);
      }
    }
  }
  return iVar5;
}

