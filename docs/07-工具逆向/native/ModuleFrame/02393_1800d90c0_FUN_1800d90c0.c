
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800d90c0(longlong param_1,undefined4 param_2)

{
  int *piVar1;
  longlong *plVar2;
  undefined4 uVar3;
  longlong lVar4;
  __time64_t *p_Var5;
  longlong *plVar6;
  longlong *plVar7;
  char cVar8;
  int iVar9;
  undefined8 *puVar10;
  char *pcVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  longlong *plVar16;
  longlong *plVar17;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_118 [32];
  longlong **local_f8;
  undefined4 local_f0;
  undefined8 *local_e8;
  char *local_e0;
  longlong *local_d8;
  undefined8 local_d0;
  int local_c8 [2];
  longlong *local_c0;
  undefined8 local_b8;
  longlong *local_b0;
  undefined8 local_a8;
  undefined8 *local_a0;
  int *local_98;
  undefined8 local_90;
  longlong local_88;
  longlong *local_80;
  __time64_t local_78;
  __time64_t _Stack_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_90 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_d0 = 0;
  local_d8 = (longlong *)FUN_18001f150(param_1,0,0);
  local_a8 = 0;
  local_b0 = (longlong *)FUN_18001f150(extraout_XMM0_Da,0,0);
  local_b8 = 0;
  local_c0 = (longlong *)FUN_18001f150(extraout_XMM0_Da_00,0,0);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  local_f8 = &local_c0;
  iVar9 = FUN_180115850(&DAT_1802b2890,param_2,&local_d8,&local_b0);
  if ((iVar9 == 0) && (plVar16 = (longlong *)*local_d8, plVar16 != local_d8)) {
    do {
      plVar17 = (longlong *)plVar16[3];
      lVar4 = plVar16[2];
      if (plVar17 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar17 + 1) = (int)plVar17[1] + 1;
        UNLOCK();
      }
      local_88 = lVar4;
      local_80 = plVar17;
      if (lVar4 != 0) {
        local_c8[0] = *(int *)(plVar16[2] + 0x2c);
        puVar10 = *(undefined8 **)(param_1 + 0x10);
        cVar8 = *(char *)((longlong)puVar10[1] + 0x19);
        puVar15 = puVar10;
        puVar14 = (undefined8 *)puVar10[1];
        while (cVar8 == '\0') {
          if (*(int *)(puVar14 + 4) < local_c8[0]) {
            puVar13 = (undefined8 *)puVar14[2];
            puVar14 = puVar15;
          }
          else {
            puVar13 = (undefined8 *)*puVar14;
          }
          puVar15 = puVar14;
          puVar14 = puVar13;
          cVar8 = *(char *)((longlong)puVar13 + 0x19);
        }
        if ((puVar15 == puVar10) || (local_c8[0] < *(int *)(puVar15 + 4))) {
          local_98 = local_c8;
          local_f8 = (longlong **)FUN_180085750(param_1 + 0x10,local_c8[0],&local_98);
          FUN_180085790(param_1 + 0x10,&local_a0,puVar15,local_f8 + 4);
          puVar15 = local_a0;
        }
        p_Var5 = (__time64_t *)puVar15[5];
        if ((p_Var5 != (__time64_t *)0x0) && ((int)p_Var5[4] == 1)) {
          local_78 = *p_Var5;
          _Stack_70 = p_Var5[1];
          cVar8 = FUN_18001dbc0(2);
          if (cVar8 != '\0') {
            puVar10 = (undefined8 *)FUN_18001ec50(lVar4,local_68);
            pcVar11 = _ctime64(&local_78);
            if (0xf < (ulonglong)puVar10[3]) {
              puVar10 = (undefined8 *)*puVar10;
            }
            uVar3 = *(undefined4 *)(lVar4 + 0x2c);
            uVar12 = FUN_18001db50();
            local_f8 = (longlong **)CONCAT44(local_f8._4_4_,0x5e);
            local_f0 = uVar3;
            local_e8 = puVar10;
            local_e0 = pcVar11;
            FUN_180015b40(uVar12,2,"[%s@%d] module [%d, %s] is busy, begin time: %s",
                          "CModuleStatusRecord::LogBusyModuleInfo");
            if (0xf < local_50) {
              operator_delete(local_68[0]);
            }
          }
        }
      }
      if (plVar17 != (longlong *)0x0) {
        LOCK();
        plVar6 = plVar17 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*plVar17)(plVar17);
          LOCK();
          piVar1 = (int *)((longlong)plVar17 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar17 + 8))(plVar17);
          }
        }
      }
      plVar16 = (longlong *)*plVar16;
    } while (plVar16 != local_d8);
  }
  plVar16 = (longlong *)*local_c0;
  *local_c0 = (longlong)local_c0;
  local_c0[1] = (longlong)local_c0;
  plVar17 = local_c0;
  if (plVar16 != local_c0) {
    do {
      plVar6 = (longlong *)*plVar16;
      plVar7 = (longlong *)plVar16[3];
      if (plVar7 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar7 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        plVar17 = local_c0;
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar7)(plVar7);
          LOCK();
          piVar1 = (int *)((longlong)plVar7 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar17 = local_c0;
          if (*piVar1 == 0) {
            (**(code **)(*plVar7 + 8))(plVar7);
            plVar17 = local_c0;
          }
        }
      }
      operator_delete(plVar16);
      plVar16 = plVar6;
    } while (plVar6 != plVar17);
  }
  operator_delete(plVar17);
  plVar16 = (longlong *)*local_b0;
  *local_b0 = (longlong)local_b0;
  local_b0[1] = (longlong)local_b0;
  plVar17 = local_b0;
  if (plVar16 != local_b0) {
    do {
      plVar6 = (longlong *)*plVar16;
      plVar7 = (longlong *)plVar16[3];
      if (plVar7 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar7 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        plVar17 = local_b0;
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar7)(plVar7);
          LOCK();
          piVar1 = (int *)((longlong)plVar7 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar17 = local_b0;
          if (*piVar1 == 0) {
            (**(code **)(*plVar7 + 8))(plVar7);
            plVar17 = local_b0;
          }
        }
      }
      operator_delete(plVar16);
      plVar16 = plVar6;
    } while (plVar6 != plVar17);
  }
  operator_delete(plVar17);
  plVar16 = (longlong *)*local_d8;
  *local_d8 = (longlong)local_d8;
  local_d8[1] = (longlong)local_d8;
  if (plVar16 != local_d8) {
    do {
      plVar17 = (longlong *)*plVar16;
      plVar6 = (longlong *)plVar16[3];
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar7 = plVar6 + 1;
        *(int *)plVar7 = (int)*plVar7 + -1;
        UNLOCK();
        if ((int)*plVar7 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar1 = (int *)((longlong)plVar6 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
          }
        }
      }
      operator_delete(plVar16);
      plVar16 = plVar17;
    } while (plVar17 != local_d8);
  }
  operator_delete(local_d8);
  return;
}

