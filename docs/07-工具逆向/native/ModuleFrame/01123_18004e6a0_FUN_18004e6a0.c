
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 *
FUN_18004e6a0(longlong param_1,undefined8 *param_2,longlong *param_3,int param_4,int param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 **ppuVar6;
  longlong lVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  int iVar13;
  undefined8 *puVar14;
  int iVar15;
  undefined1 auStack_308 [32];
  longlong local_2e8;
  undefined8 local_2e0;
  int local_2d8;
  int local_2d0;
  undefined4 local_2c8;
  int local_2c0;
  undefined8 *local_2b8;
  int local_2a8;
  int local_2a4;
  undefined4 local_2a0;
  undefined8 *local_298;
  undefined8 *local_290;
  int *local_288;
  undefined8 *local_280;
  undefined8 *local_278;
  undefined8 *local_270;
  undefined2 local_268 [8];
  undefined8 local_258;
  undefined8 local_250;
  undefined1 local_248 [16];
  undefined8 local_238;
  undefined8 local_230;
  longlong *local_228;
  undefined8 local_220;
  undefined8 *local_218;
  undefined1 local_210 [32];
  undefined1 local_1f0 [32];
  undefined1 local_1d0 [32];
  undefined1 local_1b0 [32];
  undefined2 local_190;
  undefined6 uStack_18e;
  undefined8 local_180;
  ulonglong local_178;
  undefined1 local_170;
  undefined7 uStack_16f;
  undefined8 local_160;
  ulonglong local_158;
  undefined2 local_150;
  undefined6 uStack_14e;
  undefined8 local_140;
  ulonglong local_138;
  undefined2 local_130;
  undefined6 uStack_12e;
  undefined8 local_120;
  ulonglong local_118;
  void *local_110 [3];
  ulonglong local_f8;
  void *local_f0 [3];
  ulonglong local_d8;
  void *local_d0 [3];
  ulonglong local_b8;
  void *local_b0 [3];
  ulonglong local_98;
  void *local_90 [3];
  ulonglong local_78;
  void *local_70 [3];
  ulonglong local_58;
  ulonglong local_50;
  
  local_220 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_308;
  local_298 = (undefined8 *)CONCAT44(local_298._4_4_,param_4);
  local_2a8 = param_5;
  local_2a0 = 0;
  param_2[3] = 7;
  param_2[2] = 0;
  *(undefined2 *)param_2 = 0;
  local_228 = param_3;
  local_218 = param_2;
  FUN_18003f2e0(param_2,&DAT_18021eee0,0);
  local_2a0 = 1;
  if (param_4 < 3) {
    iVar15 = 3;
LAB_18004e74a:
    if (param_5 != 1) goto LAB_18004e87a;
    local_2a8 = *(int *)(*param_3 + 0x2c);
    puVar8 = *(undefined8 **)(param_1 + 0x3d0);
    cVar5 = *(char *)((longlong)puVar8[1] + 0x19);
    puVar11 = (undefined8 *)puVar8[1];
    puVar14 = puVar8;
    while (puVar12 = puVar11, cVar5 == '\0') {
      if (*(int *)(puVar12 + 4) < local_2a8) {
        puVar11 = (undefined8 *)puVar12[2];
        puVar12 = puVar14;
      }
      else {
        puVar11 = (undefined8 *)*puVar12;
      }
      cVar5 = *(char *)((longlong)puVar11 + 0x19);
      puVar14 = puVar12;
    }
    if ((puVar14 == puVar8) || (local_2a8 < *(int *)(puVar14 + 4))) {
      local_270 = puVar8;
      ppuVar6 = &local_270;
    }
    else {
      local_298 = puVar14;
      ppuVar6 = &local_298;
    }
    if (*ppuVar6 == puVar8) {
      uVar9 = FUN_18001ecd0(*param_3,local_1d0);
      puVar8 = (undefined8 *)FUN_1800daaf0(local_d0,uVar9,DAT_1802a66c4 == 1);
      local_110[0] = local_d0[0];
      if (param_2 != puVar8) {
        FUN_1800790d0(param_2,puVar8);
        local_110[0] = local_d0[0];
      }
    }
    else {
      lVar7 = FUN_18006e190(param_1 + 0x3d0,&local_2a8);
      local_230 = 0xf;
      local_238 = 0;
      local_248[0] = 0;
      FUN_180006470(local_248,lVar7 + 8,0,0xffffffffffffffff);
      puVar8 = (undefined8 *)FUN_1800daaf0(local_70,local_248,DAT_1802a66c4 == 1);
      local_110[0] = local_70[0];
      local_b8 = local_58;
      if (param_2 != puVar8) {
        FUN_1800790d0(param_2,puVar8);
        local_110[0] = local_70[0];
        local_b8 = local_58;
      }
    }
    if (local_b8 < 8) goto LAB_18004ece5;
  }
  else {
    iVar15 = DAT_1802a66bc;
    if (DAT_1802a66bc < 5) goto LAB_18004e74a;
LAB_18004e87a:
    iVar13 = *(int *)(*param_3 + 0x2c);
    plVar4 = (longlong *)(param_1 + 0x3d0);
    puVar8 = (undefined8 *)*plVar4;
    cVar5 = *(char *)((longlong)puVar8[1] + 0x19);
    puVar11 = puVar8;
    puVar14 = (undefined8 *)puVar8[1];
    while (cVar5 == '\0') {
      if (*(int *)(puVar14 + 4) < iVar13) {
        puVar12 = (undefined8 *)puVar14[2];
        puVar14 = puVar11;
      }
      else {
        puVar12 = (undefined8 *)*puVar14;
      }
      puVar11 = puVar14;
      puVar14 = puVar12;
      cVar5 = *(char *)((longlong)puVar12 + 0x19);
    }
    if ((puVar11 == puVar8) || (iVar13 < *(int *)(puVar11 + 4))) {
      local_278 = puVar8;
      ppuVar6 = &local_278;
    }
    else {
      local_280 = puVar11;
      ppuVar6 = &local_280;
    }
    local_2a4 = iVar13;
    if (*ppuVar6 != puVar8) {
      cVar5 = *(char *)((longlong)puVar8[1] + 0x19);
      puVar11 = puVar8;
      puVar12 = (undefined8 *)puVar8[1];
      while (cVar5 == '\0') {
        if (*(int *)(puVar12 + 4) < iVar13) {
          puVar10 = (undefined8 *)puVar12[2];
          puVar12 = puVar11;
        }
        else {
          puVar10 = (undefined8 *)*puVar12;
        }
        puVar11 = puVar12;
        puVar12 = puVar10;
        cVar5 = *(char *)((longlong)puVar10 + 0x19);
      }
      if ((puVar11 == puVar8) || (iVar13 < *(int *)(puVar11 + 4))) {
        local_288 = &local_2a4;
        local_2e8 = FUN_180072340(plVar4,puVar14,&local_288);
        FUN_180072390(plVar4,&local_290,puVar11,local_2e8 + 0x20);
        puVar11 = local_290;
      }
      iVar13 = *(int *)(puVar11 + 5);
    }
    lVar7 = *param_3;
    iVar3 = *(int *)(lVar7 + 0x30);
    if (iVar3 == 3) {
      uVar9 = FUN_18001ecd0(lVar7,local_b0);
      local_2e8 = FUN_18001ec50(*param_3,&local_170);
      local_2d8 = local_2a8;
      local_2e0 = uVar9;
      local_2d0 = iVar15;
      uVar9 = FUN_18004e300(local_2e8,local_210,*(undefined4 *)(*param_3 + 0x28),iVar13);
      puVar8 = (undefined8 *)FUN_1800daaf0(&local_150,uVar9,DAT_1802a66c4 == 1);
      if (param_2 != puVar8) {
        if (7 < (ulonglong)param_2[3]) {
          operator_delete((void *)*param_2);
        }
        param_2[3] = 7;
        param_2[2] = 0;
        *(undefined2 *)param_2 = 0;
        FUN_18003ee10(param_2,puVar8);
      }
      if (7 < local_138) {
        operator_delete((void *)CONCAT62(uStack_14e,local_150));
      }
      local_138 = 7;
      local_140 = 0;
      local_150 = 0;
      if (0xf < local_158) {
        operator_delete((void *)CONCAT71(uStack_16f,local_170));
      }
      local_158 = 0xf;
      local_160 = 0;
      local_170 = 0;
      if (0xf < local_98) {
        operator_delete(local_b0[0]);
      }
    }
    else if (iVar3 == 4) {
      local_2e8 = FUN_18001ecd0(lVar7,local_f0);
      local_2e0 = CONCAT44(local_2e0._4_4_,local_2a8);
      local_2d8 = iVar15;
      uVar9 = FUN_18004e460(local_2e8,local_1b0,*(undefined4 *)(*param_3 + 0x28),iVar13);
      puVar8 = (undefined8 *)FUN_1800daaf0(&local_190,uVar9,DAT_1802a66c4 == 1);
      if (param_2 != puVar8) {
        if (7 < (ulonglong)param_2[3]) {
          operator_delete((void *)*param_2);
        }
        param_2[3] = 7;
        param_2[2] = 0;
        *(undefined2 *)param_2 = 0;
        FUN_18003ee10(param_2,puVar8);
      }
      if (7 < local_178) {
        operator_delete((void *)CONCAT62(uStack_18e,local_190));
      }
      local_178 = 7;
      local_180 = 0;
      local_190 = 0;
      if (0xf < local_d8) {
        operator_delete(local_f0[0]);
      }
    }
    else if (iVar3 == 5) {
      local_2e8 = FUN_18001ecd0(lVar7,local_90);
      local_2e0 = CONCAT44(local_2e0._4_4_,local_2a8);
      local_2d8 = iVar15;
      uVar9 = FUN_18004e580(local_2e8,local_1f0,*(undefined4 *)(*param_3 + 0x28),iVar13);
      puVar8 = (undefined8 *)FUN_1800daaf0(&local_130,uVar9,DAT_1802a66c4 == 1);
      if (param_2 != puVar8) {
        if (7 < (ulonglong)param_2[3]) {
          operator_delete((void *)*param_2);
        }
        param_2[3] = 7;
        param_2[2] = 0;
        *(undefined2 *)param_2 = 0;
        FUN_18003ee10(param_2,puVar8);
      }
      if (7 < local_118) {
        operator_delete((void *)CONCAT62(uStack_12e,local_130));
      }
      local_118 = 7;
      local_120 = 0;
      local_130 = 0;
      if (0xf < local_78) {
        operator_delete(local_90[0]);
      }
    }
    cVar5 = FUN_18001dbc0(1);
    if (cVar5 == '\0') goto LAB_18004ece5;
    local_250 = 7;
    local_258 = 0;
    local_268[0] = 0;
    FUN_18003efa0(local_268,param_2,0,0xffffffffffffffff);
    local_2b8 = (undefined8 *)FUN_1800dabb0(local_110,local_268,1);
    if (0xf < (ulonglong)local_2b8[3]) {
      local_2b8 = (undefined8 *)*local_2b8;
    }
    uVar9 = FUN_18001db50();
    local_2c8 = local_298._0_4_;
    local_2d8 = local_2a4;
    local_2e0 = CONCAT44(local_2e0._4_4_,iVar3);
    local_2e8 = CONCAT44(local_2e8._4_4_,0xc27);
    local_2d0 = iVar13;
    local_2c0 = iVar15;
    FUN_180015b40(uVar9,1,
                  "[%s@%d] nodeType=%d, nodeId=%d, formatId=%d, solVersion=%d, vmVersion=%d, dataFileName=%s"
                  ,"CControlDelegate::FormatCompatibleDataFileName");
    if (local_f8 < 0x10) goto LAB_18004ece5;
  }
  operator_delete(local_110[0]);
LAB_18004ece5:
  plVar4 = (longlong *)param_3[1];
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar4 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar4)(plVar4);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar4 + 8))(plVar4);
      }
    }
  }
  return param_2;
}

