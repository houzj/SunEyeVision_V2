
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_180113340(longlong param_1,undefined4 param_2,int param_3,undefined8 *param_4,
                       undefined8 *param_5,undefined4 param_6,undefined8 *param_7)

{
  int *piVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  int iVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined1 *puVar8;
  undefined8 uVar9;
  undefined8 **ppuVar10;
  ushort *****pppppuVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  wchar_t *pwVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  longlong *plVar17;
  uint uVar18;
  ulonglong uVar19;
  longlong *plVar20;
  longlong *plVar21;
  longlong lVar22;
  undefined1 auStack_2a8 [32];
  undefined1 *local_288;
  undefined1 *local_280;
  int local_278 [2];
  undefined1 *local_270;
  undefined4 local_268 [2];
  longlong local_260;
  longlong *plStack_258;
  undefined8 *local_250;
  undefined8 *local_248;
  undefined8 *local_240;
  undefined8 local_238;
  longlong *plStack_230;
  undefined8 *local_228;
  undefined8 *local_220;
  longlong local_218;
  longlong local_210;
  undefined8 *local_208;
  int *local_200;
  longlong local_1f8;
  undefined8 *local_1f0;
  undefined8 *local_1e8;
  longlong local_1e0;
  int *local_1d8;
  undefined8 *local_1d0;
  undefined8 *local_1c8;
  undefined8 *local_1c0;
  int *local_1b8;
  undefined1 local_1b0 [16];
  undefined8 local_1a0;
  undefined8 local_198;
  undefined1 local_190 [16];
  undefined8 local_180;
  undefined8 local_178;
  longlong *local_168;
  undefined1 local_160 [16];
  undefined8 local_150;
  undefined8 local_148;
  longlong *local_138;
  undefined1 local_130 [16];
  undefined8 local_120;
  undefined8 local_118;
  undefined1 local_110 [16];
  undefined8 local_100;
  undefined8 local_f8;
  undefined1 local_f0 [16];
  undefined8 local_e0;
  undefined8 local_d8;
  undefined1 local_d0 [16];
  undefined8 local_c0;
  undefined8 local_b8;
  longlong local_b0;
  undefined8 local_a8;
  undefined1 *local_a0;
  longlong local_98;
  longlong *local_90;
  undefined1 local_88 [16];
  undefined8 *local_78;
  undefined8 *local_70;
  undefined8 *local_68;
  ushort ****local_60 [2];
  ulonglong local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_a8 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_2a8;
  local_248 = param_5;
  local_70 = param_5;
  local_250 = param_7;
  local_68 = param_7;
  puVar7 = (undefined8 *)0x0;
  local_270 = (undefined1 *)((ulonglong)local_270 & 0xffffffff00000000);
  local_d8 = 0xf;
  local_e0 = 0;
  local_f0[0] = 0;
  local_278[0] = param_3;
  local_268[0] = param_2;
  local_240 = param_4;
  local_218 = param_1;
  local_210 = param_1;
  local_78 = param_4;
  FUN_180006470(local_f0,param_4,0,0xffffffffffffffff);
  FUN_1800daaf0(local_60,local_f0,DAT_1802a66c4 == 1);
  pppppuVar11 = local_60;
  if (7 < local_48) {
    pppppuVar11 = (ushort *****)local_60[0];
  }
  uVar19 = 0xf;
  if (local_50 < 0xf) {
    uVar19 = local_50;
  }
  puVar16 = puVar7;
  if (uVar19 != 0) {
    pwVar14 = L"BranchEndModule";
    do {
      if (*(wchar_t *)pppppuVar11 != *pwVar14) {
        puVar16 = (undefined8 *)0x1;
        if ((ushort)*(wchar_t *)pppppuVar11 < (ushort)*pwVar14) {
          puVar16 = (undefined8 *)0xffffffff;
        }
        break;
      }
      pppppuVar11 = (ushort *****)((longlong)pppppuVar11 + 2);
      pwVar14 = pwVar14 + 1;
      uVar19 = uVar19 - 1;
    } while (uVar19 != 0);
  }
  uVar18 = (uint)puVar16;
  if (uVar18 == 0) {
    if (local_50 < 0xf) {
      uVar18 = 0xffffffff;
    }
    else {
      uVar18 = (uint)(local_50 != 0xf);
    }
  }
  if (uVar18 == 0) {
    puVar6 = operator_new(0x168);
    puVar16 = puVar7;
    local_220 = puVar6;
    if (puVar6 != (undefined8 *)0x0) {
      FUN_18001dc50(puVar6);
      *puVar6 = CModuleNode::vftable;
      puVar6[0x25] = 0;
      *(undefined1 *)(puVar6 + 0x26) = 0;
      iVar4 = _Mtx_init(puVar6 + 0x27,2);
      if (iVar4 != 0) {
        std::_Throw_C_error(iVar4);
      }
      LOCK();
      *(undefined4 *)(puVar6 + 0x28) = 0;
      UNLOCK();
      puVar6[0x29] = 0;
      puVar6[0x2b] = 0;
      *puVar6 = CBranchEndNode::vftable;
      puVar6[0x2a] = CBranchEndNode::vftable;
      *(undefined4 *)(puVar6 + 0x2c) = 0xffffffff;
      *(undefined4 *)(puVar6 + 6) = 3;
      puVar16 = puVar6;
    }
    local_260 = 0;
    plStack_258 = (longlong *)0x0;
    FUN_18011c6c0(&local_260,puVar16);
    plVar20 = plStack_258;
    lVar22 = local_260;
    if (plStack_258 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_258 + 1) = (int)plStack_258[1] + 1;
      UNLOCK();
    }
    local_90 = plStack_258;
    local_98 = local_260;
    local_1e0 = param_1 + 0x118;
    iVar4 = _Mtx_lock(local_1e0);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    plVar21 = (longlong *)(param_1 + 0x40);
    puVar16 = (undefined8 *)*plVar21;
    cVar3 = *(char *)((longlong)puVar16[1] + 0x19);
    puVar6 = puVar16;
    puVar15 = (undefined8 *)puVar16[1];
    while (cVar3 == '\0') {
      if (*(int *)(puVar15 + 4) < local_278[0]) {
        puVar12 = (undefined8 *)puVar15[2];
        puVar15 = puVar6;
      }
      else {
        puVar12 = (undefined8 *)*puVar15;
      }
      puVar6 = puVar15;
      puVar15 = puVar12;
      cVar3 = *(char *)((longlong)puVar12 + 0x19);
    }
    if ((puVar6 == puVar16) || (local_278[0] < *(int *)(puVar6 + 4))) {
      local_1b8 = local_278;
      local_288 = (undefined1 *)FUN_180085750(plVar21,local_278[0],&local_1b8);
      FUN_180085790(plVar21,&local_1c8,puVar6,(longlong)local_288 + 0x20);
      puVar6 = local_1c8;
    }
    if (plVar20 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar20 + 1) = (int)plVar20[1] + 1;
      UNLOCK();
      plVar20 = plStack_258;
      lVar22 = local_260;
    }
    plVar21 = (longlong *)puVar6[6];
    puVar6[6] = plVar20;
    puVar6[5] = lVar22;
    local_138 = plVar21;
    if (plVar21 != (longlong *)0x0) {
      LOCK();
      plVar17 = plVar21 + 1;
      *(int *)plVar17 = (int)*plVar17 + -1;
      UNLOCK();
      plVar20 = plStack_258;
      lVar22 = local_260;
      if ((int)*plVar17 == 0) {
        (**(code **)*plVar21)(plVar21);
        LOCK();
        piVar1 = (int *)((longlong)plVar21 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        plVar20 = plStack_258;
        lVar22 = local_260;
        if (*piVar1 == 0) {
          (**(code **)(*local_138 + 8))();
          plVar20 = plStack_258;
          lVar22 = local_260;
        }
      }
    }
    iVar4 = _Mtx_unlock(local_1e0);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    local_220 = (undefined8 *)local_130;
    local_a0 = local_1b0;
    local_118 = 0xf;
    local_120 = 0;
    local_130[0] = 0;
    FUN_180006470(local_130,local_250,0,0xffffffffffffffff);
    local_198 = 0xf;
    local_1a0 = 0;
    local_1b0[0] = 0;
    FUN_180006470(local_1b0,local_248,0,0xffffffffffffffff);
    local_f8 = 0xf;
    local_100 = 0;
    local_110[0] = 0;
    FUN_180006470(local_110,local_240,0,0xffffffffffffffff);
    local_280 = local_130;
    local_288 = local_1b0;
    FUN_1800b8830(lVar22,local_268[0],local_278[0],local_110);
    plVar21 = plStack_258;
    if (lVar22 != 0) {
      puVar7 = (undefined8 *)(lVar22 + 0x150);
    }
    plVar17 = (longlong *)0x0;
    if (plVar20 != (longlong *)0x0) {
      LOCK();
      plVar20 = plVar20 + 1;
      *(int *)plVar20 = (int)*plVar20 + -1;
      UNLOCK();
      plVar17 = plStack_258;
      if ((int)*plVar20 == 0) {
        (**(code **)*plStack_258)(plStack_258);
        plVar17 = plStack_258;
        LOCK();
        piVar1 = (int *)((longlong)plVar21 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_258 + 8))(plStack_258);
        }
      }
    }
    plVar20 = plStack_258;
    if (plVar17 == (longlong *)0x0) goto LAB_180113c52;
    LOCK();
    plVar17 = plVar17 + 1;
    *(int *)plVar17 = (int)*plVar17 + -1;
    UNLOCK();
    if ((int)*plVar17 != 0) goto LAB_180113c52;
    (**(code **)*plStack_258)(plStack_258);
    LOCK();
    piVar1 = (int *)((longlong)plVar20 + 0xc);
    *piVar1 = *piVar1 + -1;
    iVar4 = *piVar1;
    UNLOCK();
    plVar20 = plStack_258;
  }
  else {
    puVar6 = operator_new(0x150);
    puVar16 = puVar7;
    local_228 = puVar6;
    if (puVar6 != (undefined8 *)0x0) {
      FUN_18001dc50(puVar6);
      *puVar6 = CModuleNode::vftable;
      puVar6[0x25] = 0;
      *(undefined1 *)(puVar6 + 0x26) = 0;
      iVar4 = _Mtx_init(puVar6 + 0x27,2);
      if (iVar4 != 0) {
        std::_Throw_C_error(iVar4);
      }
      LOCK();
      *(undefined4 *)(puVar6 + 0x28) = 0;
      UNLOCK();
      puVar6[0x29] = 0;
      *(undefined4 *)(puVar6 + 6) = 3;
      puVar16 = puVar6;
    }
    local_238 = 0;
    plStack_230 = (longlong *)0x0;
    FUN_1800eb860(&local_238,puVar16);
    local_1f8 = param_1 + 0x118;
    iVar4 = _Mtx_lock(local_1f8);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    plVar20 = (longlong *)(param_1 + 0x40);
    puVar16 = (undefined8 *)*plVar20;
    cVar3 = *(char *)((longlong)puVar16[1] + 0x19);
    puVar6 = puVar16;
    puVar15 = (undefined8 *)puVar16[1];
    while (cVar3 == '\0') {
      if (*(int *)(puVar15 + 4) < local_278[0]) {
        puVar12 = (undefined8 *)puVar15[2];
        puVar15 = puVar6;
      }
      else {
        puVar12 = (undefined8 *)*puVar15;
      }
      puVar6 = puVar15;
      puVar15 = puVar12;
      cVar3 = *(char *)((longlong)puVar12 + 0x19);
    }
    if ((puVar6 == puVar16) || (local_278[0] < *(int *)(puVar6 + 4))) {
      local_200 = local_278;
      local_288 = (undefined1 *)FUN_180085750(plVar20,local_278[0],&local_200);
      FUN_180085790(plVar20,&local_1d0,puVar6,(longlong)local_288 + 0x20);
      puVar6 = local_1d0;
    }
    if (plStack_230 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_230 + 1) = (int)plStack_230[1] + 1;
      UNLOCK();
    }
    plVar20 = (longlong *)puVar6[6];
    puVar6[6] = plStack_230;
    puVar6[5] = local_238;
    local_168 = plVar20;
    if (plVar20 != (longlong *)0x0) {
      LOCK();
      plVar21 = plVar20 + 1;
      *(int *)plVar21 = (int)*plVar21 + -1;
      UNLOCK();
      if ((int)*plVar21 == 0) {
        (**(code **)*plVar20)(plVar20);
        LOCK();
        piVar1 = (int *)((longlong)plVar20 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_168 + 8))();
        }
      }
    }
    plVar20 = plStack_230;
    iVar4 = _Mtx_unlock(local_1f8);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    local_270 = local_190;
    local_220 = (undefined8 *)local_160;
    local_178 = 0xf;
    local_180 = 0;
    local_190[0] = 0;
    FUN_180006470(local_190,local_250,0,0xffffffffffffffff);
    local_148 = 0xf;
    local_150 = 0;
    local_160[0] = 0;
    FUN_180006470(local_160,local_248,0,0xffffffffffffffff);
    puVar16 = local_240;
    local_b8 = 0xf;
    local_c0 = 0;
    local_d0[0] = 0;
    FUN_180006470(local_d0,local_240,0,0xffffffffffffffff);
    local_280 = local_190;
    local_288 = local_160;
    FUN_1800b8830(local_238,local_268[0],local_278[0],local_d0);
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    local_288 = (undefined1 *)CONCAT44(local_288._4_4_,param_6);
    iVar4 = FUN_1800b56b0(&DAT_1802b3ad0,local_60,local_248,local_278[0]);
    local_270 = (undefined1 *)CONCAT44(local_270._4_4_,iVar4);
    if (iVar4 == 0) {
      if ((DAT_1802b3ac8 & 1) == 0) {
        DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
        FUN_1800b5450();
        atexit((_func_5014 *)&LAB_180202e80);
      }
      puVar7 = (undefined8 *)FUN_1800b6d40(&DAT_1802b3ad0,local_278[0]);
      if (puVar7 == (undefined8 *)0x0) {
        cVar3 = FUN_18001dbc0(4);
        if (cVar3 != '\0') {
          puVar8 = (undefined1 *)FUN_180006450(puVar16);
          uVar9 = FUN_18001db50();
          local_288 = (undefined1 *)CONCAT44(local_288._4_4_,0x84a);
          local_280 = puVar8;
          FUN_180015b40(uVar9,4,"[%s@%d] Load %s finished, but user implemented module is null",
                        "CTopoDataMgr::AddOneModuleImpl");
        }
        local_270 = (undefined1 *)CONCAT44(local_270._4_4_,0xe0000318);
      }
    }
    else {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = 0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        local_280 = (undefined1 *)FUN_180006450(puVar16);
        local_288 = (undefined1 *)CONCAT44(local_288._4_4_,0x841);
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Load %s failed","CTopoDataMgr::AddOneModuleImpl");
        puVar7 = (undefined8 *)0x0;
      }
    }
    plVar21 = plStack_230;
    if (plVar20 == (longlong *)0x0) goto LAB_180113c52;
    LOCK();
    plVar20 = plVar20 + 1;
    *(int *)plVar20 = (int)*plVar20 + -1;
    UNLOCK();
    if ((int)*plVar20 != 0) goto LAB_180113c52;
    (**(code **)*plStack_230)(plStack_230);
    LOCK();
    piVar1 = (int *)((longlong)plVar21 + 0xc);
    *piVar1 = *piVar1 + -1;
    iVar4 = *piVar1;
    UNLOCK();
    plVar20 = plStack_230;
  }
  if (iVar4 == 0) {
    (**(code **)(*plVar20 + 8))();
  }
LAB_180113c52:
  iVar4 = _Mtx_lock(param_1 + 0x118);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  puVar16 = *(undefined8 **)(param_1 + 0x40);
  cVar3 = *(char *)((longlong)puVar16[1] + 0x19);
  puVar6 = puVar16;
  puVar15 = (undefined8 *)puVar16[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar15 + 4) < local_278[0]) {
      puVar12 = (undefined8 *)puVar15[2];
      puVar15 = puVar6;
    }
    else {
      puVar12 = (undefined8 *)*puVar15;
    }
    puVar6 = puVar15;
    puVar15 = puVar12;
    cVar3 = *(char *)((longlong)puVar12 + 0x19);
  }
  if ((puVar6 == puVar16) || (local_278[0] < *(int *)(puVar6 + 4))) {
    local_1f0 = puVar16;
    ppuVar10 = &local_1f0;
  }
  else {
    local_1c0 = puVar6;
    ppuVar10 = &local_1c0;
  }
  if (*ppuVar10 != *(undefined8 **)(param_1 + 0x40)) {
    *(undefined8 **)((*ppuVar10)[5] + 0x128) = puVar7;
  }
  iVar4 = _Mtx_unlock(param_1 + 0x118);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  if (7 < local_48) {
    operator_delete(local_60[0]);
  }
  lVar2 = local_218;
  puVar16 = local_240;
  puVar7 = local_248;
  puVar8 = local_270;
  iVar4 = (int)local_270;
  lVar22 = local_218 + 0x118;
  local_b0 = lVar22;
  iVar5 = _Mtx_lock(lVar22);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  uVar9 = FUN_18009e380(lVar2 + 0x10,local_268);
  local_288 = (undefined1 *)CONCAT71(local_288._1_7_,DAT_1802b2205);
  FUN_180071bb0(uVar9,local_88,0,local_278);
  puVar6 = *(undefined8 **)(lVar2 + 0x40);
  cVar3 = *(char *)((longlong)puVar6[1] + 0x19);
  puVar15 = puVar6;
  puVar12 = (undefined8 *)puVar6[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar12 + 4) < local_278[0]) {
      puVar13 = (undefined8 *)puVar12[2];
      puVar12 = puVar15;
    }
    else {
      puVar13 = (undefined8 *)*puVar12;
    }
    puVar15 = puVar12;
    puVar12 = puVar13;
    cVar3 = *(char *)((longlong)puVar13 + 0x19);
  }
  if ((puVar15 == puVar6) || (local_278[0] < *(int *)(puVar15 + 4))) {
    local_208 = puVar6;
    ppuVar10 = &local_208;
  }
  else {
    local_1e8 = puVar15;
    ppuVar10 = &local_1e8;
  }
  if (*ppuVar10 != *(undefined8 **)(lVar2 + 0x40)) {
    puVar6 = *(undefined8 **)(lVar2 + 0x40);
    cVar3 = *(char *)((longlong)puVar6[1] + 0x19);
    puVar15 = puVar6;
    puVar12 = (undefined8 *)puVar6[1];
    while (cVar3 == '\0') {
      if (*(int *)(puVar12 + 4) < local_278[0]) {
        puVar13 = (undefined8 *)puVar12[2];
        puVar12 = puVar15;
      }
      else {
        puVar13 = (undefined8 *)*puVar12;
      }
      puVar15 = puVar12;
      puVar12 = puVar13;
      cVar3 = *(char *)((longlong)puVar13 + 0x19);
    }
    if ((puVar15 == puVar6) || (local_278[0] < *(int *)(puVar15 + 4))) {
      local_1d8 = local_278;
      local_288 = (undefined1 *)FUN_180085750(lVar2 + 0x40,local_278[0],&local_1d8);
      FUN_180085790(lVar2 + 0x40,&local_228,puVar15,(longlong)local_288 + 0x20);
      puVar15 = local_228;
    }
    lVar2 = puVar15[5];
    *(bool *)(lVar2 + 0x83) = iVar4 == 0;
    if (iVar4 != 0) {
      *(undefined1 *)(lVar2 + 0x82) = 0;
    }
  }
  iVar4 = _Mtx_unlock(lVar22);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  if (0xf < (ulonglong)puVar16[3]) {
    operator_delete((void *)*puVar16);
  }
  puVar16[3] = 0xf;
  puVar16[2] = 0;
  *(undefined1 *)puVar16 = 0;
  if (0xf < (ulonglong)puVar7[3]) {
    operator_delete((void *)*puVar7);
  }
  puVar16 = local_250;
  puVar7[3] = 0xf;
  puVar7[2] = 0;
  *(undefined1 *)puVar7 = 0;
  if (0xf < (ulonglong)local_250[3]) {
    operator_delete((void *)*local_250);
  }
  puVar16[3] = 0xf;
  puVar16[2] = 0;
  *(undefined1 *)puVar16 = 0;
  return (ulonglong)puVar8 & 0xffffffff;
}

