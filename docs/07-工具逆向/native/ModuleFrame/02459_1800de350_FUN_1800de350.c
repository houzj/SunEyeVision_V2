
int FUN_1800de350(longlong param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4)

{
  int *piVar1;
  bool bVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 *puVar6;
  longlong lVar7;
  bool bVar8;
  longlong *plVar9;
  undefined8 uVar10;
  longlong local_50;
  longlong *local_48;
  undefined8 local_40;
  undefined8 uStack_38;
  undefined1 local_30 [8];
  longlong *local_28;
  
  uVar10 = 0xfffffffffffffffe;
  bVar8 = false;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_1801115d0(&DAT_1802b2890,&local_50,param_2,param_4,uVar10);
  if (local_50 == 0) {
    iVar5 = -0x1ffffcfe;
    plVar9 = local_48;
    goto LAB_1800de4cf;
  }
  if (*(char *)(local_50 + 0x1b8) == '\0') {
    puVar6 = (undefined8 *)FUN_1800d3740(local_30);
    bVar8 = true;
    cVar4 = FUN_1800d5c90(*puVar6,param_2,*(undefined8 *)(param_1 + 0x198));
    if (cVar4 == '\0') goto LAB_1800de402;
    bVar2 = false;
  }
  else {
LAB_1800de402:
    bVar2 = true;
  }
  if ((bVar8) && (local_28 != (longlong *)0x0)) {
    LOCK();
    plVar9 = local_28 + 1;
    *(int *)plVar9 = (int)*plVar9 + -1;
    UNLOCK();
    if ((int)*plVar9 == 0) {
      (**(code **)*local_28)(local_28);
      LOCK();
      piVar1 = (int *)((longlong)local_28 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_28 + 8))(local_28);
      }
    }
  }
  if (bVar2) {
    iVar5 = -0x1ffffd00;
    plVar9 = local_48;
  }
  else {
    iVar5 = FUN_1800e2ab0(param_1);
    plVar9 = local_48;
    if (iVar5 == 0) {
      iVar5 = *(int *)(param_1 + 0x50);
      lVar7 = FUN_18008e6f0();
      if (iVar5 == 100000) {
        *(undefined4 *)(lVar7 + 0x150) = 1;
      }
      else {
        *(undefined4 *)(lVar7 + (0x2b4b - (longlong)iVar5) * 4) = 1;
      }
      uVar10 = FUN_18008e6f0();
      FUN_18011aaa0(uVar10,param_2);
      plVar9 = local_48;
      local_40 = 0;
      uStack_38 = 0;
      if (local_48 != (longlong *)0x0) {
        LOCK();
        *(int *)(local_48 + 1) = (int)local_48[1] + 1;
        UNLOCK();
      }
      FUN_180015c40(&local_40,local_50,local_48);
      iVar5 = FUN_180101100(param_1 + 200,&local_40);
    }
  }
LAB_1800de4cf:
  plVar3 = local_48;
  if (plVar9 != (longlong *)0x0) {
    LOCK();
    plVar9 = plVar9 + 1;
    *(int *)plVar9 = (int)*plVar9 + -1;
    UNLOCK();
    if ((int)*plVar9 == 0) {
      (**(code **)*local_48)(local_48);
      LOCK();
      piVar1 = (int *)((longlong)plVar3 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_48 + 8))();
      }
    }
  }
  return iVar5;
}

