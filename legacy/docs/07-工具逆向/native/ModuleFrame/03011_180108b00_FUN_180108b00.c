
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180108b00(longlong param_1,int param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  char cVar5;
  undefined8 uVar6;
  void *pvVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  undefined1 auStack_a8 [48];
  int local_78 [2];
  void *local_70;
  longlong *plStack_68;
  longlong *local_58;
  undefined1 local_50 [16];
  undefined8 local_40;
  undefined8 local_38;
  undefined8 local_30;
  undefined8 *local_28;
  ulonglong local_20;
  
  local_30 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  local_78[0] = param_2;
  local_28 = param_3;
  cVar5 = FUN_180108eb0();
  if (cVar5 == '\0') {
    pvVar7 = operator_new(0x250);
    if (pvVar7 == (void *)0x0) {
      uVar6 = 0;
    }
    else {
      local_38 = 0xf;
      local_40 = 0;
      local_50[0] = 0;
      local_70 = pvVar7;
      FUN_180006470(local_50,param_3,0,0xffffffffffffffff);
      uVar6 = FUN_1800dc690(pvVar7,local_78[0],local_50);
    }
    local_70 = (void *)0x0;
    plStack_68 = (longlong *)0x0;
    FUN_1800eb940(&local_70,uVar6);
    puVar8 = (undefined8 *)FUN_1800854d0(param_1,local_78);
    if (plStack_68 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_68 + 1) = (int)plStack_68[1] + 1;
      UNLOCK();
    }
    plVar9 = (longlong *)puVar8[1];
    puVar8[1] = plStack_68;
    *puVar8 = local_70;
    local_58 = plVar9;
    if (plVar9 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar9 + 1;
      lVar4 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar4 == 1) {
        (**(code **)*plVar9)(plVar9);
        LOCK();
        piVar2 = (int *)((longlong)plVar9 + 0xc);
        iVar3 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          (**(code **)(*local_58 + 8))();
        }
      }
    }
    plVar9 = plStack_68;
    if (plStack_68 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_68 + 1;
      lVar4 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar4 == 1) {
        (**(code **)*plStack_68)(plStack_68);
        LOCK();
        piVar2 = (int *)((longlong)plVar9 + 0xc);
        iVar3 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          (**(code **)(*plStack_68 + 8))();
        }
      }
    }
    iVar3 = local_78[0];
    if (((local_78[0] != 10999) && (local_78[0] != 100000)) &&
       (plVar9 = *(longlong **)(param_1 + 0x100), plVar9 != *(longlong **)(param_1 + 0x108))) {
      do {
        puVar8 = (undefined8 *)*plVar9;
        if (puVar8 != (undefined8 *)0x0) {
          (**(code **)*puVar8)(puVar8,iVar3);
        }
        plVar9 = plVar9 + 1;
      } while (plVar9 != *(longlong **)(param_1 + 0x108));
    }
    if (0xf < (ulonglong)param_3[3]) {
      operator_delete((void *)*param_3);
    }
    param_3[3] = 0xf;
    param_3[2] = 0;
    *(undefined1 *)param_3 = 0;
    uVar6 = 0;
  }
  else {
    if (0xf < (ulonglong)param_3[3]) {
      operator_delete((void *)*param_3);
    }
    param_3[3] = 0xf;
    param_3[2] = 0;
    *(undefined1 *)param_3 = 0;
    uVar6 = 0xe0000317;
  }
  return uVar6;
}

