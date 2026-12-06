
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001800bd96d) */
/* WARNING: Removing unreachable block (ram,0x0001800bd972) */
/* WARNING: Removing unreachable block (ram,0x0001800bd97b) */
/* WARNING: Removing unreachable block (ram,0x0001800bd99f) */
/* WARNING: Removing unreachable block (ram,0x0001800bd9b0) */
/* WARNING: Removing unreachable block (ram,0x0001800bd9b6) */
/* WARNING: Removing unreachable block (ram,0x0001800bd9c3) */
/* WARNING: Removing unreachable block (ram,0x0001800bd985) */
/* WARNING: Removing unreachable block (ram,0x0001800bd991) */
/* WARNING: Removing unreachable block (ram,0x0001800bd99d) */
/* WARNING: Removing unreachable block (ram,0x0001800bd9c6) */

int FUN_1800bd4a0(longlong param_1,undefined4 param_2,undefined8 *param_3,undefined4 param_4,
                 int *param_5)

{
  int *piVar1;
  rsize_t *prVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  int *piVar6;
  int iVar7;
  int iVar8;
  longlong *plVar9;
  longlong lVar10;
  longlong *plVar11;
  void *pvVar12;
  undefined4 *puVar13;
  int *piVar14;
  int *piVar15;
  longlong *plVar16;
  undefined1 auStack_2d8 [32];
  undefined8 *local_2b8;
  void **local_2b0;
  int *local_2a8;
  longlong *plStack_2a0;
  undefined4 local_298 [2];
  void *local_290;
  undefined8 local_288;
  longlong local_280;
  longlong *local_278;
  longlong local_270;
  longlong local_268;
  undefined8 local_260;
  longlong *plStack_258;
  undefined4 local_250;
  undefined8 local_248;
  longlong *plStack_240;
  undefined4 local_238;
  undefined8 local_230;
  longlong *plStack_228;
  longlong local_220;
  longlong local_218;
  int *local_210;
  undefined8 local_208;
  undefined8 uStack_200;
  undefined8 local_1f8;
  undefined4 local_1e8;
  undefined1 local_1e4 [204];
  int local_118;
  undefined1 local_114 [204];
  ulonglong local_48;
  
  local_1f8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_2d8;
  local_210 = param_5;
  local_298[0] = param_2;
  local_268 = param_1;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010aa90(&DAT_1802b2890,&local_280,local_298[0]);
  plVar9 = local_278;
  if (local_280 == 0) {
    if (local_278 != (longlong *)0x0) {
      LOCK();
      plVar11 = local_278 + 1;
      *(int *)plVar11 = (int)*plVar11 + -1;
      UNLOCK();
      if ((int)*plVar11 == 0) {
        (**(code **)*local_278)(local_278);
        LOCK();
        piVar1 = (int *)((longlong)plVar9 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_278 + 8))();
        }
      }
    }
    iVar7 = -0x1ffffcfe;
  }
  else {
    if (local_278 != (longlong *)0x0) {
      LOCK();
      plVar11 = local_278 + 1;
      *(int *)plVar11 = (int)*plVar11 + -1;
      UNLOCK();
      if ((int)*plVar11 == 0) {
        (**(code **)*local_278)(local_278);
        LOCK();
        piVar1 = (int *)((longlong)plVar9 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_278 + 8))();
        }
      }
    }
    local_270 = param_1 + 8;
    iVar7 = _Mtx_lock();
    if (iVar7 != 0) {
      std::_Throw_C_error(iVar7);
    }
    plVar9 = (longlong *)FUN_18007daa0(param_1 + 0x10,local_298);
    local_2a8 = (int *)0x0;
    plStack_2a0 = (longlong *)0x0;
    lVar10 = FUN_1800202d0(plVar9,param_3);
    if ((lVar10 == *plVar9) || (iVar7 = FUN_180020a60(param_3,lVar10 + 0x20), iVar7 < 0)) {
      local_218 = *plVar9;
      plVar11 = &local_218;
    }
    else {
      local_220 = lVar10;
      plVar11 = &local_220;
    }
    lVar10 = *plVar11;
    if (lVar10 == *plVar9) {
      pvVar12 = operator_new(0x110);
      local_260 = 0;
      plStack_258 = (longlong *)0x0;
      FUN_18007ea80(&local_260,pvVar12);
      FUN_18001d870(&local_2a8,&local_260);
      plVar11 = plStack_258;
      if (plStack_258 != (longlong *)0x0) {
        LOCK();
        plVar16 = plStack_258 + 1;
        lVar10 = *plVar16;
        *(int *)plVar16 = (int)*plVar16 + -1;
        UNLOCK();
        if ((int)lVar10 == 1) {
          (**(code **)*plStack_258)(plStack_258);
          LOCK();
          piVar1 = (int *)((longlong)plVar11 + 0xc);
          iVar7 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar7 == 1) {
            (**(code **)(*plStack_258 + 8))();
          }
        }
      }
      plVar11 = plStack_2a0;
      local_248 = 0;
      plStack_240 = (longlong *)0x0;
      if (plStack_2a0 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_2a0 + 1) = (int)plStack_2a0[1] + 1;
        UNLOCK();
      }
      local_250 = param_4;
      FUN_180015c40(&local_248,local_2a8,plStack_2a0);
      puVar13 = (undefined4 *)FUN_18007dc40(plVar9,param_3);
      *puVar13 = local_250;
      FUN_18001d870(puVar13 + 2,&local_248);
      plVar16 = plStack_240;
      if (plStack_240 != (longlong *)0x0) {
        LOCK();
        plVar11 = plStack_240 + 1;
        lVar10 = *plVar11;
        *(int *)plVar11 = (int)*plVar11 + -1;
        UNLOCK();
        plVar11 = plStack_2a0;
        if ((int)lVar10 == 1) {
          (**(code **)*plStack_240)(plStack_240);
          LOCK();
          piVar1 = (int *)((longlong)plVar16 + 0xc);
          iVar7 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar11 = plStack_2a0;
          if (iVar7 == 1) {
            (**(code **)(*plStack_240 + 8))();
            plVar11 = plStack_2a0;
          }
        }
      }
    }
    else {
      plStack_2a0 = *(longlong **)(lVar10 + 0x50);
      local_2a8 = *(int **)(lVar10 + 0x48);
      plVar11 = plStack_2a0;
      if (plStack_2a0 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_2a0 + 1) = (int)plStack_2a0[1] + 1;
        UNLOCK();
      }
    }
    *local_2a8 = *param_5;
    lVar10 = 2;
    piVar1 = local_2a8 + 1;
    piVar6 = param_5 + 1;
    do {
      piVar15 = piVar6;
      piVar14 = piVar1;
      uVar5 = *(undefined8 *)(piVar15 + 2);
      *(undefined8 *)piVar14 = *(undefined8 *)piVar15;
      *(undefined8 *)(piVar14 + 2) = uVar5;
      uVar5 = *(undefined8 *)(piVar15 + 6);
      *(undefined8 *)(piVar14 + 4) = *(undefined8 *)(piVar15 + 4);
      *(undefined8 *)(piVar14 + 6) = uVar5;
      uVar5 = *(undefined8 *)(piVar15 + 10);
      *(undefined8 *)(piVar14 + 8) = *(undefined8 *)(piVar15 + 8);
      *(undefined8 *)(piVar14 + 10) = uVar5;
      uVar5 = *(undefined8 *)(piVar15 + 0xe);
      *(undefined8 *)(piVar14 + 0xc) = *(undefined8 *)(piVar15 + 0xc);
      *(undefined8 *)(piVar14 + 0xe) = uVar5;
      uVar5 = *(undefined8 *)(piVar15 + 0x12);
      *(undefined8 *)(piVar14 + 0x10) = *(undefined8 *)(piVar15 + 0x10);
      *(undefined8 *)(piVar14 + 0x12) = uVar5;
      uVar5 = *(undefined8 *)(piVar15 + 0x16);
      *(undefined8 *)(piVar14 + 0x14) = *(undefined8 *)(piVar15 + 0x14);
      *(undefined8 *)(piVar14 + 0x16) = uVar5;
      uVar5 = *(undefined8 *)(piVar15 + 0x1a);
      *(undefined8 *)(piVar14 + 0x18) = *(undefined8 *)(piVar15 + 0x18);
      *(undefined8 *)(piVar14 + 0x1a) = uVar5;
      iVar7 = piVar15[0x1d];
      iVar8 = piVar15[0x1e];
      iVar4 = piVar15[0x1f];
      piVar14[0x1c] = piVar15[0x1c];
      piVar14[0x1d] = iVar7;
      piVar14[0x1e] = iVar8;
      piVar14[0x1f] = iVar4;
      lVar10 = lVar10 + -1;
      piVar1 = piVar14 + 0x20;
      piVar6 = piVar15 + 0x20;
    } while (lVar10 != 0);
    *(undefined8 *)(piVar14 + 0x20) = *(undefined8 *)(piVar15 + 0x20);
    piVar14[0x22] = piVar15[0x22];
    local_230 = 0;
    plStack_228 = (longlong *)0x0;
    plVar16 = (longlong *)0x0;
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar11 + 1) = (int)plVar11[1] + 1;
      UNLOCK();
      plVar16 = plStack_2a0;
    }
    local_238 = param_4;
    FUN_180015c40(&local_230,local_2a8,plVar16);
    puVar13 = (undefined4 *)FUN_18007dc40(plVar9,param_3);
    *puVar13 = local_238;
    FUN_18001d870(puVar13 + 2,&local_230);
    plVar9 = plStack_228;
    if (plStack_228 != (longlong *)0x0) {
      LOCK();
      plVar11 = plStack_228 + 1;
      lVar10 = *plVar11;
      *(int *)plVar11 = (int)*plVar11 + -1;
      UNLOCK();
      plVar16 = plStack_2a0;
      if ((int)lVar10 == 1) {
        (**(code **)*plStack_228)(plStack_228);
        LOCK();
        piVar1 = (int *)((longlong)plVar9 + 0xc);
        iVar7 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        plVar16 = plStack_2a0;
        if (iVar7 == 1) {
          (**(code **)(*plStack_228 + 8))();
          plVar16 = plStack_2a0;
        }
      }
    }
    local_290 = (void *)0x0;
    local_288 = 0;
    local_290 = (void *)FUN_180070510();
    local_208 = 0;
    uStack_200 = 0;
    plVar9 = (longlong *)0x0;
    if (plVar16 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar16 + 1) = (int)plVar16[1] + 1;
      UNLOCK();
      plVar9 = plStack_2a0;
    }
    FUN_180015c40(&local_208,local_2a8,plVar9);
    local_2b0 = &local_290;
    local_2b8 = &local_208;
    iVar7 = FUN_1800be3b0(local_268,local_298[0],param_3,param_4);
    cVar3 = *(char *)((longlong)*(longlong **)((longlong)local_290 + 8) + 0x19);
    plVar11 = *(longlong **)((longlong)local_290 + 8);
    lVar10 = local_268;
    while (local_268 = lVar10, cVar3 == '\0') {
      FUN_18003c700(&local_290);
      plVar16 = (longlong *)*plVar11;
      operator_delete(plVar11);
      plVar11 = plVar16;
      lVar10 = local_268;
      cVar3 = *(char *)((longlong)plVar16 + 0x19);
    }
    *(void **)((longlong)local_290 + 8) = local_290;
    *(void **)local_290 = local_290;
    *(void **)((longlong)local_290 + 0x10) = local_290;
    local_288 = 0;
    operator_delete(local_290);
    piVar1 = local_210;
    if ((iVar7 == 0) && (*local_210 == 3)) {
      memset(local_1e4,0,0xc0);
      local_1e8 = local_298[0];
      prVar2 = param_3 + 2;
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      memcpy_s(local_1e4,0x80,param_3,*prVar2);
      local_118 = piVar1[0x23];
      memcpy_s(local_114,0x80,piVar1 + 0x24,0x80);
      iVar7 = FUN_1800c0fe0(lVar10,&local_118,&local_1e8);
    }
    plVar11 = plStack_2a0;
    if (plVar9 != (longlong *)0x0) {
      LOCK();
      plVar9 = plVar9 + 1;
      lVar10 = *plVar9;
      *(int *)plVar9 = (int)*plVar9 + -1;
      UNLOCK();
      if ((int)lVar10 == 1) {
        (**(code **)*plStack_2a0)(plStack_2a0);
        LOCK();
        piVar1 = (int *)((longlong)plVar11 + 0xc);
        iVar8 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar8 == 1) {
          (**(code **)(*plStack_2a0 + 8))();
        }
      }
    }
    iVar8 = _Mtx_unlock(local_270);
    if (iVar8 != 0) {
      std::_Throw_C_error(iVar8);
    }
  }
  return iVar7;
}

