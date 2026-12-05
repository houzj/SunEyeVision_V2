
undefined8 FUN_1800e8e40(undefined8 param_1,undefined4 param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  undefined8 uVar6;
  void *pvVar7;
  undefined8 uVar8;
  longlong lVar9;
  longlong local_30;
  longlong *local_28;
  undefined8 local_20;
  longlong *plStack_18;
  
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_1801115d0(&DAT_1802b2890,&local_30,param_2);
  plVar5 = local_28;
  lVar9 = local_30;
  if (local_30 == 0) {
    if (local_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_28 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_28)(local_28);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_28 + 8))();
        }
      }
    }
    uVar6 = 0xe0000322;
  }
  else {
    uVar6 = 0;
    pvVar7 = operator_new(0x268);
    uVar8 = uVar6;
    if (pvVar7 != (void *)0x0) {
      uVar8 = FUN_1800a0620(pvVar7,param_2);
    }
    local_20 = 0;
    plStack_18 = (longlong *)0x0;
    FUN_1800eb8d0(&local_20,uVar8);
    FUN_18001d870(param_3,&local_20);
    plVar5 = plStack_18;
    if (plStack_18 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_18 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      lVar9 = local_30;
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_18)(plStack_18);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        lVar9 = local_30;
        if (*piVar2 == 0) {
          (**(code **)(*plStack_18 + 8))();
          lVar9 = local_30;
        }
      }
    }
    *(undefined4 *)(*param_3 + 0x28) = *(undefined4 *)(lVar9 + 0x28);
    *(undefined4 *)(*param_3 + 0x2c) = *(undefined4 *)(lVar9 + 0x2c);
    if (*param_3 + 0x88 != lVar9 + 0x88) {
      FUN_180006470(*param_3 + 0x88,lVar9 + 0x88,0,0xffffffffffffffff);
    }
    if (*param_3 + 0xa8 != lVar9 + 0xa8) {
      FUN_180006470(*param_3 + 0xa8,lVar9 + 0xa8,0,0xffffffffffffffff);
    }
    *(undefined1 *)(*param_3 + 0x80) = *(undefined1 *)(lVar9 + 0x80);
    *(undefined1 *)(*param_3 + 0x82) = *(undefined1 *)(lVar9 + 0x82);
    *(undefined4 *)(*param_3 + 0x168) = *(undefined4 *)(lVar9 + 0x168);
    if ((undefined8 *)(*param_3 + 0x170) != (undefined8 *)(lVar9 + 0x170)) {
      puVar4 = *(undefined8 **)(lVar9 + 0x170);
      FUN_1800a8dc0((undefined8 *)(*param_3 + 0x170),*puVar4,puVar4);
    }
    if ((undefined8 *)(*param_3 + 0x180) != (undefined8 *)(lVar9 + 0x180)) {
      puVar4 = *(undefined8 **)(lVar9 + 0x180);
      FUN_1800a8dc0((undefined8 *)(*param_3 + 0x180),*puVar4,puVar4);
    }
    plVar5 = local_28;
    *(undefined8 *)(*param_3 + 0x1a8) = *(undefined8 *)(lVar9 + 0x1a8);
    *(undefined4 *)(*param_3 + 0x21c) = *(undefined4 *)(lVar9 + 0x21c);
    *(undefined4 *)(*param_3 + 0x220) = *(undefined4 *)(lVar9 + 0x220);
    *(undefined4 *)(*param_3 + 0x228) = *(undefined4 *)(lVar9 + 0x228);
    *(undefined4 *)(*param_3 + 0x22c) = *(undefined4 *)(lVar9 + 0x22c);
    *(undefined1 *)(*param_3 + 0x230) = *(undefined1 *)(lVar9 + 0x230);
    *(undefined4 *)(*param_3 + 0x234) = *(undefined4 *)(lVar9 + 0x234);
    *(undefined4 *)(*param_3 + 0x248) = *(undefined4 *)(lVar9 + 0x248);
    *(undefined4 *)(*param_3 + 0x24c) = *(undefined4 *)(lVar9 + 0x24c);
    *(undefined1 *)(*param_3 + 0x250) = *(undefined1 *)(lVar9 + 0x250);
    if (local_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_28 + 1;
      lVar9 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar9 == 1) {
        (**(code **)*local_28)(local_28);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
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

