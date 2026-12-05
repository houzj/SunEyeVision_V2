
undefined8 FUN_1800e8c10(undefined8 param_1,undefined4 param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 uVar6;
  void *pvVar7;
  longlong lVar8;
  undefined8 uVar9;
  longlong local_30;
  longlong *local_28;
  undefined8 local_20;
  longlong *plStack_18;
  
  uVar9 = 0xfffffffffffffffe;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010aa90(&DAT_1802b2890,&local_30,param_2);
  lVar8 = local_30;
  if (local_30 == 0) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_18001db50();
      FUN_180015b40(uVar6,4,"[%s@%d] Create a copy of module[%d] failed, invalid module id",
                    "CReentrantObjMgr::DuplicateModuleNode",0x3f,param_2,uVar9);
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
    uVar6 = 0xe0000302;
  }
  else {
    uVar6 = 0;
    pvVar7 = operator_new(0x150);
    uVar9 = uVar6;
    if (pvVar7 != (void *)0x0) {
      uVar9 = FUN_1800b8740(pvVar7);
    }
    local_20 = 0;
    plStack_18 = (longlong *)0x0;
    FUN_1800eb860(&local_20,uVar9);
    FUN_18001d870(param_3,&local_20);
    plVar4 = plStack_18;
    if (plStack_18 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_18 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      lVar8 = local_30;
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_18)(plStack_18);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        lVar8 = local_30;
        if (*piVar2 == 0) {
          (**(code **)(*plStack_18 + 8))();
          lVar8 = local_30;
        }
      }
    }
    *(undefined4 *)(*param_3 + 0x28) = *(undefined4 *)(lVar8 + 0x28);
    *(undefined4 *)(*param_3 + 0x2c) = *(undefined4 *)(lVar8 + 0x2c);
    if (*param_3 + 0x88 != lVar8 + 0x88) {
      FUN_180006470(*param_3 + 0x88,lVar8 + 0x88,0,0xffffffffffffffff);
    }
    if (*param_3 + 0xa8 != lVar8 + 0xa8) {
      FUN_180006470(*param_3 + 0xa8,lVar8 + 0xa8,0,0xffffffffffffffff);
    }
    plVar4 = local_28;
    *(undefined1 *)(*param_3 + 0x80) = *(undefined1 *)(lVar8 + 0x80);
    *(undefined1 *)(*param_3 + 0x82) = *(undefined1 *)(lVar8 + 0x82);
    if (local_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_28 + 1;
      lVar8 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar8 == 1) {
        (**(code **)*local_28)(local_28);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        iVar3 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          (**(code **)(*local_28 + 8))();
        }
      }
    }
  }
  return uVar6;
}

