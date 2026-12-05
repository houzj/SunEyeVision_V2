
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800650f0(longlong param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  int *piVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  void *pvVar7;
  void *pvVar8;
  undefined8 *puVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  uint uVar12;
  __uint64 _Size;
  undefined8 *puVar13;
  undefined8 *puVar14;
  int *piVar15;
  ulonglong uVar16;
  longlong *plVar17;
  undefined4 uVar18;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_128 [32];
  uint *local_108;
  int local_100;
  int *local_f8;
  undefined8 *local_f0;
  undefined1 local_e8;
  uint local_e4;
  int local_e0;
  int local_dc;
  void *local_d8;
  longlong *plStack_d0;
  void *local_c8;
  longlong *plStack_c0;
  int *local_b8;
  void *local_b0;
  longlong *plStack_a8;
  ulonglong local_a0;
  undefined8 local_98;
  longlong *plStack_90;
  uint local_88;
  int *local_80;
  void *local_78;
  longlong *local_70;
  undefined8 *local_68;
  longlong local_60;
  undefined8 local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  iVar6 = 0;
  local_e4 = 0;
  local_a0 = 0x100000;
  plVar17 = (longlong *)(param_1 + 0x500);
  local_60 = param_1;
  FUN_18006e930(plVar17,*(undefined8 *)(*plVar17 + 8));
  *(longlong *)(*plVar17 + 8) = *plVar17;
  *(longlong *)*plVar17 = *plVar17;
  *(longlong *)(*plVar17 + 0x10) = *plVar17;
  *(undefined8 *)(param_1 + 0x508) = 0;
  pvVar7 = operator_new(0x100000);
  local_c8 = (void *)0x0;
  plStack_c0 = (longlong *)0x0;
  uVar18 = FUN_180071f20(&local_c8,pvVar7,local_e8);
  local_b8 = *(int **)(param_1 + 0x3e0);
  piVar3 = *(int **)(param_1 + 1000);
  uVar16 = 0x100000;
  do {
    plVar17 = plStack_c0;
    if (local_b8 == piVar3) {
      if (plStack_c0 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_c0 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plStack_c0)(plStack_c0);
          LOCK();
          piVar3 = (int *)((longlong)plVar17 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          if (*piVar3 == 0) {
            (**(code **)(*plStack_c0 + 8))();
          }
        }
      }
      return iVar6;
    }
    local_dc = *local_b8;
    while( true ) {
      pvVar7 = local_c8;
      local_108 = &local_e4;
      iVar6 = FUN_18005dcb0(uVar18,local_dc,local_c8,uVar16 & 0xffffffff);
      uVar12 = local_e4;
      local_e0 = iVar6;
      if (iVar6 == 0) break;
      if (iVar6 != -0x1fffffee) {
        cVar5 = FUN_18001dbc0(4);
        uVar18 = extraout_XMM0_Da;
        if (cVar5 != '\0') {
          puVar9 = (undefined8 *)FUN_18008f870(local_50,iVar6);
          if (0xf < (ulonglong)puVar9[3]) {
            puVar9 = (undefined8 *)*puVar9;
          }
          piVar15 = local_b8 + 2;
          if (0xf < *(ulonglong *)(local_b8 + 8)) {
            piVar15 = *(int **)piVar15;
          }
          uVar10 = FUN_18001db50();
          local_100 = local_dc;
          local_108 = (uint *)CONCAT44(local_108._4_4_,0x1aa6);
          local_f8 = piVar15;
          local_f0 = puVar9;
          uVar18 = FUN_180015b40(uVar10,4,
                                 "[%s@%d] Back up module[%d, %s] data failed, error code=%s",
                                 "CControlDelegate::BackupGlobalModuleData");
          iVar6 = local_e0;
          if (0xf < local_38) {
            operator_delete(local_50[0]);
            uVar18 = extraout_XMM0_Da_00;
            iVar6 = local_e0;
          }
        }
        goto LAB_1800654f1;
      }
      uVar16 = (ulonglong)local_e4;
      local_a0 = uVar16;
      pvVar7 = operator_new((longlong)(int)local_e4);
      local_b0 = (void *)0x0;
      plStack_a8 = (longlong *)0x0;
      uVar18 = FUN_180071f20(&local_b0,pvVar7,local_e8);
      plVar17 = plStack_a8;
      local_c8 = local_b0;
      plVar2 = plStack_c0;
      plStack_a8 = (longlong *)0x0;
      local_78 = local_b0;
      local_b0 = (void *)0x0;
      local_70 = plStack_c0;
      plStack_c0 = plVar17;
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar17 = plVar2 + 1;
        *(int *)plVar17 = (int)*plVar17 + -1;
        UNLOCK();
        if ((int)*plVar17 == 0) {
          uVar18 = (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar15 = (int *)((longlong)plVar2 + 0xc);
          *piVar15 = *piVar15 + -1;
          UNLOCK();
          if (*piVar15 == 0) {
            uVar18 = (**(code **)(*local_70 + 8))();
          }
        }
      }
    }
    _Size = (__uint64)(int)local_e4;
    pvVar8 = operator_new(_Size);
    local_d8 = (void *)0x0;
    plStack_d0 = (longlong *)0x0;
    FUN_180071f20(&local_d8,pvVar8,local_e8);
    pvVar8 = local_d8;
    memcpy(local_d8,pvVar7,_Size);
    plVar17 = plStack_d0;
    local_98 = 0;
    plStack_90 = (longlong *)0x0;
    if (plStack_d0 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_d0 + 1) = (int)plStack_d0[1] + 1;
      UNLOCK();
      pvVar8 = local_d8;
      uVar12 = local_e4;
    }
    FUN_180015c40(&local_98,pvVar8,plStack_d0);
    lVar4 = local_60;
    puVar9 = *(undefined8 **)(local_60 + 0x500);
    cVar5 = *(char *)((longlong)puVar9[1] + 0x19);
    puVar14 = puVar9;
    puVar13 = (undefined8 *)puVar9[1];
    while (cVar5 == '\0') {
      if (*(int *)(puVar13 + 4) < local_dc) {
        puVar11 = (undefined8 *)puVar13[2];
        puVar13 = puVar14;
      }
      else {
        puVar11 = (undefined8 *)*puVar13;
      }
      puVar14 = puVar13;
      puVar13 = puVar11;
      cVar5 = *(char *)((longlong)puVar11 + 0x19);
    }
    local_88 = uVar12;
    if ((puVar14 == puVar9) || (local_dc < *(int *)(puVar14 + 4))) {
      local_80 = &local_dc;
      local_108 = (uint *)FUN_1800725e0(local_60 + 0x500,local_dc,&local_80);
      FUN_180072620(lVar4 + 0x500,&local_68,puVar14,local_108 + 8);
      puVar14 = local_68;
    }
    uVar18 = FUN_18001d870(puVar14 + 5,&local_98);
    plVar2 = plStack_90;
    *(uint *)(puVar14 + 7) = local_88;
    if (plStack_90 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_90 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      plVar17 = plStack_d0;
      if ((int)*plVar1 == 0) {
        uVar18 = (**(code **)*plStack_90)(plStack_90);
        LOCK();
        piVar15 = (int *)((longlong)plVar2 + 0xc);
        *piVar15 = *piVar15 + -1;
        UNLOCK();
        plVar17 = plStack_d0;
        if (*piVar15 == 0) {
          uVar18 = (**(code **)(*plStack_90 + 8))();
          plVar17 = plStack_d0;
        }
      }
    }
    plVar2 = plStack_d0;
    iVar6 = local_e0;
    if (plVar17 != (longlong *)0x0) {
      LOCK();
      plVar17 = plVar17 + 1;
      *(int *)plVar17 = (int)*plVar17 + -1;
      UNLOCK();
      if ((int)*plVar17 == 0) {
        uVar18 = (**(code **)*plStack_d0)(plStack_d0);
        LOCK();
        piVar15 = (int *)((longlong)plVar2 + 0xc);
        *piVar15 = *piVar15 + -1;
        UNLOCK();
        iVar6 = local_e0;
        if (*piVar15 == 0) {
          uVar18 = (**(code **)(*plStack_d0 + 8))();
          iVar6 = local_e0;
        }
      }
    }
LAB_1800654f1:
    local_b8 = local_b8 + 10;
    uVar16 = local_a0;
  } while( true );
}

