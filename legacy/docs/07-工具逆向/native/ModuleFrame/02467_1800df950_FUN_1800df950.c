
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800df950(longlong param_1,undefined4 param_2)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined1 auVar6 [16];
  bool bVar7;
  bool bVar8;
  longlong lVar9;
  longlong lVar10;
  char cVar11;
  undefined8 uVar12;
  longlong *plVar13;
  char *pcVar14;
  int iVar15;
  undefined1 auStack_118 [32];
  undefined4 local_f8;
  undefined4 local_f0;
  char *local_e8;
  undefined8 *local_e0;
  undefined4 local_d8;
  int local_d4;
  void *local_d0;
  longlong local_c8;
  longlong *local_c0;
  longlong local_b8;
  undefined4 local_b0;
  undefined8 local_a8;
  undefined8 uStack_a0;
  undefined1 local_98 [8];
  longlong *local_90;
  undefined8 local_88;
  undefined1 local_80 [8];
  longlong *local_78;
  undefined1 local_70 [8];
  longlong *local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_88 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_b0 = 0;
  local_b8 = param_1;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_1801115d0(&DAT_1802b2890,&local_c8,param_2);
  lVar9 = local_c8;
  if (local_c8 == 0) {
    cVar11 = FUN_18001dbc0(4);
    if (cVar11 != '\0') {
      uVar12 = FUN_18001db50();
      local_f8 = 0x37b;
      local_f0 = param_2;
      FUN_180015b40(uVar12,4,"[%s@%d] get group object by groupId =%d failed",
                    "CProcedure::ReportModulesStateInGroup");
    }
    goto LAB_1800dfd57;
  }
  iVar15 = 0;
  plVar13 = (longlong *)FUN_1800dc5d0(local_c8,local_98);
  bVar7 = false;
  if (*plVar13 == 0) {
LAB_1800dfa58:
    bVar8 = true;
  }
  else {
    plVar13 = (longlong *)FUN_1800dc5d0(lVar9,local_70);
    bVar7 = true;
    iVar15 = (int)*(undefined8 *)(*plVar13 + 0x30);
    if (iVar15 == 0) goto LAB_1800dfa58;
    bVar8 = false;
  }
  if ((bVar7) && (local_68 != (longlong *)0x0)) {
    LOCK();
    plVar13 = local_68 + 1;
    *(int *)plVar13 = (int)*plVar13 + -1;
    UNLOCK();
    if ((int)*plVar13 == 0) {
      (**(code **)*local_68)(local_68);
      LOCK();
      piVar2 = (int *)((longlong)local_68 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_68 + 8))(local_68);
      }
    }
  }
  if (local_90 != (longlong *)0x0) {
    LOCK();
    plVar13 = local_90 + 1;
    *(int *)plVar13 = (int)*plVar13 + -1;
    UNLOCK();
    if ((int)*plVar13 == 0) {
      (**(code **)*local_90)(local_90);
      LOCK();
      piVar2 = (int *)((longlong)local_90 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_90 + 8))(local_90);
      }
    }
  }
  if (bVar8) {
    cVar11 = FUN_18001dbc0(4);
    if (cVar11 != '\0') {
      uVar12 = FUN_18001db50();
      local_e8 = (char *)CONCAT44(local_e8._4_4_,iVar15);
      local_f8 = 0x381;
      local_f0 = param_2;
      FUN_180015b40(uVar12,4,"[%s@%d] group object  topology  is null ,groupId =%d, modules num[%d]"
                    ,"CProcedure::ReportModulesStateInGroup");
    }
  }
  else {
    plVar13 = (longlong *)FUN_1800dc5d0(local_c8,local_80);
    lVar9 = *plVar13;
    if (local_78 != (longlong *)0x0) {
      LOCK();
      plVar13 = local_78 + 1;
      *(int *)plVar13 = (int)*plVar13 + -1;
      UNLOCK();
      if ((int)*plVar13 == 0) {
        (**(code **)*local_78)(local_78);
        LOCK();
        piVar2 = (int *)((longlong)local_78 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_78 + 8))(local_78);
        }
      }
    }
    auVar6._8_8_ = 0;
    auVar6._0_8_ = (longlong)iVar15;
    uVar12 = SUB168(ZEXT816(0x28) * auVar6,0);
    if (SUB168(ZEXT816(0x28) * auVar6,8) != 0) {
      uVar12 = 0xffffffffffffffff;
    }
    local_d0 = (void *)thunk_FUN_1801e90b0(uVar12,&DAT_1802b1a11);
    lVar10 = local_b8;
    if (local_d0 == (void *)0x0) {
      cVar11 = FUN_18001dbc0(4);
      if (cVar11 != '\0') {
        uVar12 = FUN_18001db50();
        local_f8 = 0x38b;
        FUN_180015b40(uVar12,4,"[%s@%d] Alloc memory fail","CProcedure::ReportModulesStateInGroup");
      }
    }
    else {
      iVar15 = 0;
      local_d4 = 0;
      local_d8 = *(undefined4 *)(param_1 + 0x50);
      puVar4 = *(undefined8 **)(lVar9 + 0x28);
      for (puVar5 = (undefined8 *)*puVar4; puVar5 != puVar4; puVar5 = (undefined8 *)*puVar5) {
        if (puVar5[2] != 0) {
          local_a8 = 0;
          uStack_a0 = 0;
          if (puVar5[3] != 0) {
            LOCK();
            piVar2 = (int *)(puVar5[3] + 8);
            *piVar2 = *piVar2 + 1;
            UNLOCK();
          }
          FUN_180015c40(&local_a8);
          FUN_1800dfdc0(lVar10,&local_a8,1,(void *)((longlong)local_d0 + (longlong)iVar15 * 0x28));
          uVar3 = *(undefined4 *)(puVar5[2] + 0x2c);
          if ((DAT_1802b3d98 & 1) == 0) {
            DAT_1802b3d98 = DAT_1802b3d98 | 1;
            FUN_1800d8ff0();
            atexit((_func_5014 *)&LAB_180203090);
          }
          FUN_1800d97d0(&DAT_1802b3da0,uVar3,(void *)((longlong)local_d0 + (longlong)iVar15 * 0x28))
          ;
          iVar15 = iVar15 + 1;
          local_d4 = local_d4 + 1;
        }
        param_1 = local_b8;
      }
      iVar15 = FUN_18001f8c0();
      if ((iVar15 == 0) && (cVar11 = FUN_18001dbc0(0), cVar11 != '\0')) {
        local_e0 = (undefined8 *)FUN_180108040(&local_60,&local_d8);
        if (0xf < (ulonglong)local_e0[3]) {
          local_e0 = (undefined8 *)*local_e0;
        }
        pcVar14 = "false";
        if (*(char *)(param_1 + 400) != '\0') {
          pcVar14 = "true";
        }
        uVar12 = FUN_18001db50();
        local_f8 = 0x39f;
        local_f0 = param_2;
        local_e8 = pcVar14;
        FUN_180015b40(uVar12,0,"[%s@%d] Report  module state for groups[%d, %s], %s",
                      "CProcedure::ReportModulesStateInGroup");
        if (0xf < local_48) {
          operator_delete((void *)CONCAT71(uStack_5f,local_60));
        }
        local_48 = 0xf;
        local_50 = 0;
        local_60 = 0;
      }
      if (PTR_FUN_1802a6258 != (undefined *)0x0) {
        (*(code *)PTR_FUN_1802a6258)(0xe,&local_d8,DAT_1802b2180);
      }
      operator_delete__(local_d0);
      local_d0 = (void *)0x0;
    }
  }
LAB_1800dfd57:
  plVar13 = local_c0;
  if (local_c0 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_c0 + 1;
    lVar9 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar9 == 1) {
      (**(code **)*local_c0)(local_c0);
      LOCK();
      piVar2 = (int *)((longlong)plVar13 + 0xc);
      iVar15 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar15 == 1) {
        (**(code **)(*local_c0 + 8))();
      }
    }
  }
  return;
}

