
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18010fda0(longlong param_1,undefined4 param_2,undefined4 param_3,undefined8 *param_4)

{
  int *piVar1;
  longlong lVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong *plVar8;
  void *pvVar9;
  undefined4 uVar10;
  undefined1 auStack_e8 [32];
  undefined1 local_c8;
  undefined4 local_b8 [2];
  void *local_b0;
  longlong *plStack_a8;
  undefined4 local_a0 [4];
  longlong *local_90;
  undefined8 local_88;
  undefined8 uStack_80;
  undefined8 local_78;
  undefined1 local_70 [16];
  undefined8 *local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_78 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  local_b8[0] = param_3;
  local_a0[0] = param_2;
  local_60 = param_4;
  cVar5 = FUN_180108eb0();
  if (cVar5 == '\0') {
    if (0xf < (ulonglong)param_4[3]) {
      operator_delete((void *)*param_4);
    }
    param_4[3] = 0xf;
    param_4[2] = 0;
    *(undefined1 *)param_4 = 0;
    uVar6 = 0xe0000316;
  }
  else {
    cVar5 = FUN_180110a00(param_1,local_b8[0]);
    if (cVar5 == '\0') {
      local_b0 = operator_new(0x1c0);
      uVar6 = 0;
      if (local_b0 != (void *)0x0) {
        uVar6 = FUN_1800abf10(local_b0);
      }
      local_b0 = (void *)0x0;
      plStack_a8 = (longlong *)0x0;
      FUN_18011c5e0(&local_b0,uVar6);
      pvVar9 = local_b0;
      *(undefined4 *)((longlong)local_b0 + 0x28) = local_a0[0];
      *(undefined4 *)((longlong)local_b0 + 0x2c) = local_b8[0];
      if ((undefined8 *)((longlong)local_b0 + 200) != param_4) {
        FUN_180006470((undefined8 *)((longlong)local_b0 + 200),param_4,0,0xffffffffffffffff);
      }
      lVar7 = FUN_1800dab80(local_58,L"IMVSLoopControl");
      lVar2 = (longlong)pvVar9 + 0x88;
      if (lVar2 != lVar7) {
        FUN_180006470(lVar2,lVar7,0,0xffffffffffffffff);
      }
      if (0xf < local_40) {
        operator_delete(local_58[0]);
      }
      plVar8 = (longlong *)FUN_1800854d0(param_1 + 0xa0,local_b8);
      if (plStack_a8 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_a8 + 1) = (int)plStack_a8[1] + 1;
        UNLOCK();
        pvVar9 = local_b0;
      }
      plVar4 = (longlong *)plVar8[1];
      plVar8[1] = (longlong)plStack_a8;
      *plVar8 = (longlong)pvVar9;
      local_90 = plVar4;
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar8 = plVar4 + 1;
        lVar2 = *plVar8;
        *(int *)plVar8 = (int)*plVar8 + -1;
        UNLOCK();
        pvVar9 = local_b0;
        if ((int)lVar2 == 1) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar1 = (int *)((longlong)plVar4 + 0xc);
          iVar3 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          pvVar9 = local_b0;
          if (iVar3 == 1) {
            (**(code **)(*local_90 + 8))();
            pvVar9 = local_b0;
          }
        }
      }
      plVar8 = plStack_a8;
      uVar6 = FUN_18009e380(param_1 + 0x20,local_a0);
      local_c8 = DAT_1802b2205;
      FUN_180071bb0(uVar6,local_70,0,local_b8);
      local_88 = 0;
      uStack_80 = 0;
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar8 + 1) = (int)plVar8[1] + 1;
        UNLOCK();
        plVar8 = plStack_a8;
        pvVar9 = local_b0;
      }
      uVar10 = FUN_180015c40(&local_88,pvVar9,plVar8);
      FUN_1801175c0(uVar10,&local_88);
      plVar4 = plStack_a8;
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar8 = plVar8 + 1;
        lVar2 = *plVar8;
        *(int *)plVar8 = (int)*plVar8 + -1;
        UNLOCK();
        if ((int)lVar2 == 1) {
          (**(code **)*plStack_a8)(plStack_a8);
          LOCK();
          piVar1 = (int *)((longlong)plVar4 + 0xc);
          iVar3 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar3 == 1) {
            (**(code **)(*plStack_a8 + 8))();
          }
        }
      }
      if (0xf < (ulonglong)param_4[3]) {
        operator_delete((void *)*param_4);
      }
      param_4[3] = 0xf;
      param_4[2] = 0;
      *(undefined1 *)param_4 = 0;
      uVar6 = 0;
    }
    else {
      if (0xf < (ulonglong)param_4[3]) {
        operator_delete((void *)*param_4);
      }
      param_4[3] = 0xf;
      param_4[2] = 0;
      *(undefined1 *)param_4 = 0;
      uVar6 = 0xe0000319;
    }
  }
  return uVar6;
}

