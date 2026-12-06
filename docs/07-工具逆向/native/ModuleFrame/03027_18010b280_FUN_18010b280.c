
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018010bb67) */
/* WARNING: Removing unreachable block (ram,0x00018010bb70) */
/* WARNING: Removing unreachable block (ram,0x00018010bb79) */
/* WARNING: Removing unreachable block (ram,0x00018010bb9e) */
/* WARNING: Removing unreachable block (ram,0x00018010bba8) */
/* WARNING: Removing unreachable block (ram,0x00018010bbae) */
/* WARNING: Removing unreachable block (ram,0x00018010bbbb) */
/* WARNING: Removing unreachable block (ram,0x00018010bb83) */
/* WARNING: Removing unreachable block (ram,0x00018010bb90) */
/* WARNING: Removing unreachable block (ram,0x00018010bb9c) */
/* WARNING: Removing unreachable block (ram,0x00018010bbbe) */
/* WARNING: Removing unreachable block (ram,0x00018010b9a6) */
/* WARNING: Removing unreachable block (ram,0x00018010b9ab) */
/* WARNING: Removing unreachable block (ram,0x00018010b9b0) */
/* WARNING: Removing unreachable block (ram,0x00018010b9b9) */
/* WARNING: Removing unreachable block (ram,0x00018010b9de) */
/* WARNING: Removing unreachable block (ram,0x00018010b9e8) */
/* WARNING: Removing unreachable block (ram,0x00018010b9ee) */
/* WARNING: Removing unreachable block (ram,0x00018010b9fb) */
/* WARNING: Removing unreachable block (ram,0x00018010b9c3) */
/* WARNING: Removing unreachable block (ram,0x00018010b9d0) */
/* WARNING: Removing unreachable block (ram,0x00018010b9dc) */
/* WARNING: Removing unreachable block (ram,0x00018010b9fe) */
/* WARNING: Removing unreachable block (ram,0x00018010ba84) */
/* WARNING: Removing unreachable block (ram,0x00018010ba90) */
/* WARNING: Removing unreachable block (ram,0x00018010ba99) */
/* WARNING: Removing unreachable block (ram,0x00018010babe) */
/* WARNING: Removing unreachable block (ram,0x00018010bac8) */
/* WARNING: Removing unreachable block (ram,0x00018010bace) */
/* WARNING: Removing unreachable block (ram,0x00018010badb) */
/* WARNING: Removing unreachable block (ram,0x00018010baa3) */
/* WARNING: Removing unreachable block (ram,0x00018010bab0) */
/* WARNING: Removing unreachable block (ram,0x00018010babc) */
/* WARNING: Removing unreachable block (ram,0x00018010bade) */

undefined8 FUN_18010b280(longlong param_1,int param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  undefined4 uVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  char cVar9;
  int iVar10;
  undefined8 uVar11;
  longlong *plVar12;
  longlong lVar13;
  undefined8 uVar14;
  undefined8 *puVar15;
  undefined8 **ppuVar16;
  undefined4 *puVar17;
  undefined8 *puVar18;
  undefined8 *puVar19;
  undefined8 uVar20;
  undefined8 *puVar21;
  longlong *plVar22;
  bool bVar23;
  undefined1 auStack_358 [32];
  longlong **local_338;
  int local_330;
  undefined8 local_328;
  int local_318 [2];
  longlong local_310;
  longlong local_308;
  longlong *local_300;
  undefined8 local_2f8;
  longlong *local_2f0;
  undefined8 local_2e8;
  undefined8 *local_2e0;
  undefined8 local_2d8;
  undefined8 local_2d0;
  undefined8 local_2c8;
  longlong *local_2c0;
  undefined8 *local_2b8;
  undefined8 local_2b0;
  undefined1 local_2a8 [8];
  longlong *local_2a0;
  undefined8 local_298;
  longlong *local_290 [2];
  undefined1 local_280 [8];
  longlong *local_278;
  longlong *local_270 [2];
  longlong *local_260 [2];
  undefined8 local_250;
  undefined8 local_248;
  longlong local_240;
  longlong *local_238;
  longlong local_230;
  longlong *local_228;
  longlong local_220;
  longlong *local_218;
  longlong local_210;
  undefined1 local_208 [16];
  longlong *local_1f8 [2];
  undefined1 local_1e8 [16];
  undefined1 local_1d8 [8];
  undefined8 *local_1d0;
  undefined8 *local_1c8;
  undefined8 *local_1c0;
  undefined8 *local_1b8;
  undefined1 local_1b0 [8];
  undefined8 *local_1a8;
  undefined1 local_1a0 [16];
  undefined8 *local_190;
  undefined8 *local_188;
  undefined8 *local_180;
  void *local_178;
  int *local_170;
  undefined8 *local_168;
  undefined8 *local_160;
  undefined8 *local_158;
  undefined1 local_150 [40];
  undefined1 local_128 [16];
  undefined1 local_118 [8];
  longlong local_110;
  longlong *local_108;
  undefined1 local_100 [8];
  longlong local_f8;
  longlong *local_f0;
  undefined1 local_e8 [8];
  longlong local_e0;
  longlong *local_d8;
  undefined1 local_d0 [8];
  undefined1 local_c8 [8];
  undefined1 local_c0 [16];
  undefined8 local_b0;
  undefined1 local_98 [16];
  undefined1 local_88 [16];
  undefined1 local_78 [16];
  undefined1 local_68 [16];
  undefined1 local_58 [32];
  ulonglong local_38;
  
  local_b0 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_358;
  lVar3 = param_1 + 0x120;
  local_318[0] = param_2;
  local_210 = lVar3;
  iVar10 = _Mtx_lock(lVar3);
  if (iVar10 != 0) {
    std::_Throw_C_error(iVar10);
  }
  puVar18 = *(undefined8 **)(param_1 + 0x10);
  cVar9 = *(char *)((longlong)puVar18[1] + 0x19);
  puVar19 = puVar18;
  puVar15 = (undefined8 *)puVar18[1];
  while (cVar9 == '\0') {
    if (*(int *)(puVar15 + 4) < local_318[0]) {
      puVar21 = (undefined8 *)puVar15[2];
      puVar15 = puVar19;
    }
    else {
      puVar21 = (undefined8 *)*puVar15;
    }
    puVar19 = puVar15;
    puVar15 = puVar21;
    cVar9 = *(char *)((longlong)puVar21 + 0x19);
  }
  if ((puVar19 == puVar18) || (local_318[0] < *(int *)(puVar19 + 4))) {
    local_168 = puVar18;
    ppuVar16 = &local_168;
  }
  else {
    local_188 = puVar19;
    ppuVar16 = &local_188;
  }
  if (*ppuVar16 == puVar18) {
    cVar9 = FUN_18001dbc0(4);
    if (cVar9 != '\0') {
      uVar11 = FUN_18001db50();
      local_330 = local_318[0];
      local_338 = (longlong **)CONCAT44(local_338._4_4_,0x21b);
      FUN_180015b40(uVar11,4,"[%s@%d] Procedure[id=%d] contains none modules",
                    "CTopoDataMgr::UpdateProcedureTopology");
    }
    iVar10 = _Mtx_unlock(lVar3);
    if (iVar10 != 0) {
      std::_Throw_C_error(iVar10);
    }
    uVar11 = 0xe0000304;
  }
  else {
    FUN_18010fa40(param_1,local_318[0]);
    FUN_18010d940(param_1,local_318[0]);
    FUN_18010e0c0(param_1,local_318[0]);
    FUN_18010e900(param_1,local_318[0]);
    FUN_18010eda0(param_1,local_260,local_318[0]);
    FUN_18010ef70(param_1,local_270,local_318[0]);
    uVar11 = 0;
    local_308 = 0;
    local_310 = FUN_18001f150();
    plVar22 = (longlong *)*local_270[0];
    bVar23 = plVar22 == local_270[0];
    while (!bVar23) {
      puVar18 = *(undefined8 **)(param_1 + 0xc0);
      puVar19 = puVar18;
      if (*(char *)((longlong)puVar18[1] + 0x19) == '\0') {
        puVar15 = (undefined8 *)puVar18[1];
        do {
          if (*(int *)(puVar15 + 4) < *(int *)((longlong)plVar22 + 0x1c)) {
            puVar21 = (undefined8 *)puVar15[2];
          }
          else {
            puVar21 = (undefined8 *)*puVar15;
            puVar19 = puVar15;
          }
          puVar15 = puVar21;
        } while (*(char *)((longlong)puVar21 + 0x19) == '\0');
      }
      if ((puVar19 == puVar18) || (*(int *)((longlong)plVar22 + 0x1c) < *(int *)(puVar19 + 4))) {
        local_1c8 = puVar18;
        ppuVar16 = &local_1c8;
      }
      else {
        local_158 = puVar19;
        ppuVar16 = &local_158;
      }
      if (*ppuVar16 != puVar18) {
        plVar12 = (longlong *)FUN_1800854d0(param_1 + 0xc0,(longlong)plVar22 + 0x1c);
        lVar3 = local_310;
        plVar5 = (longlong *)plVar12[1];
        local_110 = *plVar12;
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
          UNLOCK();
        }
        local_108 = plVar5;
        if (local_110 != 0) {
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
            UNLOCK();
          }
          local_240 = local_110;
          local_238 = plVar5;
          lVar13 = FUN_180072ee0(local_110,local_310,*(undefined8 *)(local_310 + 8),&local_240);
          plVar12 = local_238;
          if (local_308 == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            break;
          }
          local_308 = local_308 + 1;
          *(longlong *)(lVar3 + 8) = lVar13;
          **(longlong **)(lVar13 + 8) = lVar13;
          if (local_238 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_238 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_238)(local_238);
              LOCK();
              piVar2 = (int *)((longlong)plVar12 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_238 + 8))();
              }
            }
          }
        }
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar12 = plVar5 + 1;
          *(int *)plVar12 = (int)*plVar12 + -1;
          UNLOCK();
          if ((int)*plVar12 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
      }
      if (*(char *)((longlong)plVar22 + 0x19) == '\0') {
        plVar5 = (longlong *)plVar22[2];
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          cVar9 = *(char *)(*plVar5 + 0x19);
          plVar22 = plVar5;
          plVar5 = (longlong *)*plVar5;
          while (cVar9 == '\0') {
            cVar9 = *(char *)(*plVar5 + 0x19);
            plVar22 = plVar5;
            plVar5 = (longlong *)*plVar5;
          }
        }
        else {
          cVar9 = *(char *)(plVar22[1] + 0x19);
          plVar12 = (longlong *)plVar22[1];
          plVar5 = plVar22;
          while ((plVar22 = plVar12, cVar9 == '\0' && (plVar5 == (longlong *)plVar22[2]))) {
            cVar9 = *(char *)(plVar22[1] + 0x19);
            plVar12 = (longlong *)plVar22[1];
            plVar5 = plVar22;
          }
        }
      }
      bVar23 = plVar22 == local_270[0];
    }
    local_2b8 = (undefined8 *)0x0;
    local_2b0 = 0;
    local_2b8 = (undefined8 *)FUN_180079120(&local_2b8);
    local_2a0 = (longlong *)0x0;
    local_298 = 0;
    local_2a0 = (longlong *)FUN_180079120(&local_2a0);
    local_2d0 = 0;
    local_2c8 = 0;
    local_2d0 = FUN_180079120(&local_2d0);
    puVar18 = *(undefined8 **)(param_1 + 0x30);
    cVar9 = *(char *)((longlong)puVar18[1] + 0x19);
    puVar19 = puVar18;
    puVar15 = (undefined8 *)puVar18[1];
    while (cVar9 == '\0') {
      if (*(int *)(puVar15 + 4) < local_318[0]) {
        puVar21 = (undefined8 *)puVar15[2];
        puVar15 = puVar19;
      }
      else {
        puVar21 = (undefined8 *)*puVar15;
      }
      puVar19 = puVar15;
      puVar15 = puVar21;
      cVar9 = *(char *)((longlong)puVar21 + 0x19);
    }
    if ((puVar19 == puVar18) || (local_318[0] < *(int *)(puVar19 + 4))) {
      local_170 = local_318;
      local_338 = (longlong **)FUN_18009f6e0(param_1 + 0x30,local_318[0],&local_170);
      FUN_18009f760(param_1 + 0x30,&local_1b8,puVar19,local_338 + 4);
      puVar19 = local_1b8;
    }
    plVar22 = *(longlong **)puVar19[5];
    if (plVar22 != (longlong *)puVar19[5]) {
      do {
        local_2e0 = (undefined8 *)0x0;
        local_2d8 = 0;
        local_2e0 = (undefined8 *)FUN_180079120(&local_2e0);
        local_2f0 = (longlong *)0x0;
        local_2e8 = 0;
        local_2f0 = (longlong *)FUN_180079120(&local_2f0);
        local_300 = (longlong *)0x0;
        local_2f8 = 0;
        local_300 = (longlong *)FUN_180079120(&local_300);
        local_338 = &local_300;
        iVar10 = FUN_1801120c0(param_1,*(undefined4 *)((longlong)plVar22 + 0x1c),&local_2b8,
                               &local_2f0);
        puVar18 = local_2e0;
        if (iVar10 == 0) {
          puVar15 = (undefined8 *)*local_2e0;
          plVar5 = local_2f0;
          while (local_2f0 = plVar5, puVar15 != puVar18) {
            local_338 = (longlong **)FUN_180073700(&local_2b8,(longlong)puVar15 + 0x1c);
            FUN_180073730(&local_2b8,local_98,0,(longlong)local_338 + 0x1c);
            plVar5 = local_2f0;
            if (*(char *)((longlong)puVar15 + 0x19) == '\0') {
              puVar21 = (undefined8 *)puVar15[2];
              if (*(char *)((longlong)puVar21 + 0x19) == '\0') {
                cVar9 = *(char *)((longlong)*puVar21 + 0x19);
                puVar15 = puVar21;
                puVar21 = (undefined8 *)*puVar21;
                while (cVar9 == '\0') {
                  cVar9 = *(char *)((longlong)*puVar21 + 0x19);
                  puVar15 = puVar21;
                  puVar21 = (undefined8 *)*puVar21;
                }
              }
              else {
                cVar9 = *(char *)((longlong)puVar15[1] + 0x19);
                puVar7 = (undefined8 *)puVar15[1];
                puVar21 = puVar15;
                while ((puVar15 = puVar7, cVar9 == '\0' && (puVar21 == (undefined8 *)puVar15[2]))) {
                  cVar9 = *(char *)((longlong)puVar15[1] + 0x19);
                  puVar7 = (undefined8 *)puVar15[1];
                  puVar21 = puVar15;
                }
              }
            }
          }
          plVar12 = (longlong *)*plVar5;
          plVar1 = local_300;
          while (local_300 = plVar1, plVar12 != plVar5) {
            local_338 = (longlong **)FUN_180073700(&local_2a0,(longlong)plVar12 + 0x1c);
            FUN_180073730(&local_2a0,local_78,0,(longlong)local_338 + 0x1c);
            plVar1 = local_300;
            if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
              plVar6 = (longlong *)plVar12[2];
              if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
                cVar9 = *(char *)(*plVar6 + 0x19);
                plVar12 = plVar6;
                plVar6 = (longlong *)*plVar6;
                while (cVar9 == '\0') {
                  cVar9 = *(char *)(*plVar6 + 0x19);
                  plVar12 = plVar6;
                  plVar6 = (longlong *)*plVar6;
                }
              }
              else {
                cVar9 = *(char *)(plVar12[1] + 0x19);
                plVar8 = (longlong *)plVar12[1];
                plVar6 = plVar12;
                while ((plVar12 = plVar8, cVar9 == '\0' && (plVar6 == (longlong *)plVar12[2]))) {
                  cVar9 = *(char *)(plVar12[1] + 0x19);
                  plVar8 = (longlong *)plVar12[1];
                  plVar6 = plVar12;
                }
              }
            }
          }
          plVar5 = (longlong *)*plVar1;
          while (plVar5 != plVar1) {
            local_338 = (longlong **)FUN_180073700(&local_2d0,(longlong)plVar5 + 0x1c);
            FUN_180073730(&local_2d0,local_68,0,(longlong)local_338 + 0x1c);
            if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
              plVar12 = (longlong *)plVar5[2];
              if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
                cVar9 = *(char *)(*plVar12 + 0x19);
                plVar5 = plVar12;
                plVar12 = (longlong *)*plVar12;
                while (cVar9 == '\0') {
                  cVar9 = *(char *)(*plVar12 + 0x19);
                  plVar5 = plVar12;
                  plVar12 = (longlong *)*plVar12;
                }
              }
              else {
                cVar9 = *(char *)(plVar5[1] + 0x19);
                plVar6 = (longlong *)plVar5[1];
                plVar12 = plVar5;
                while ((plVar5 = plVar6, cVar9 == '\0' && (plVar12 == (longlong *)plVar5[2]))) {
                  cVar9 = *(char *)(plVar5[1] + 0x19);
                  plVar6 = (longlong *)plVar5[1];
                  plVar12 = plVar5;
                }
              }
            }
          }
        }
        cVar9 = *(char *)(local_300[1] + 0x19);
        plVar5 = (longlong *)local_300[1];
        while (cVar9 == '\0') {
          FUN_18003c700(&local_300,plVar5[2]);
          plVar12 = (longlong *)*plVar5;
          operator_delete(plVar5);
          plVar5 = plVar12;
          cVar9 = *(char *)((longlong)plVar12 + 0x19);
        }
        local_300[1] = (longlong)local_300;
        *local_300 = (longlong)local_300;
        local_300[2] = (longlong)local_300;
        local_2f8 = 0;
        operator_delete(local_300);
        cVar9 = *(char *)(local_2f0[1] + 0x19);
        plVar5 = (longlong *)local_2f0[1];
        while (cVar9 == '\0') {
          FUN_18003c700(&local_2f0,plVar5[2]);
          plVar12 = (longlong *)*plVar5;
          operator_delete(plVar5);
          plVar5 = plVar12;
          cVar9 = *(char *)((longlong)plVar12 + 0x19);
        }
        local_2f0[1] = (longlong)local_2f0;
        *local_2f0 = (longlong)local_2f0;
        local_2f0[2] = (longlong)local_2f0;
        local_2e8 = 0;
        operator_delete(local_2f0);
        cVar9 = *(char *)((longlong)local_2e0[1] + 0x19);
        plVar5 = (longlong *)local_2e0[1];
        while (cVar9 == '\0') {
          FUN_18003c700(&local_2e0,plVar5[2]);
          plVar12 = (longlong *)*plVar5;
          operator_delete(plVar5);
          plVar5 = plVar12;
          cVar9 = *(char *)((longlong)plVar12 + 0x19);
        }
        local_2e0[1] = local_2e0;
        *local_2e0 = local_2e0;
        local_2e0[2] = local_2e0;
        local_2d8 = 0;
        operator_delete(local_2e0);
        if (*(char *)((longlong)plVar22 + 0x19) == '\0') {
          plVar5 = (longlong *)plVar22[2];
          if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
            cVar9 = *(char *)(*plVar5 + 0x19);
            plVar22 = plVar5;
            plVar5 = (longlong *)*plVar5;
            while (cVar9 == '\0') {
              cVar9 = *(char *)(*plVar5 + 0x19);
              plVar22 = plVar5;
              plVar5 = (longlong *)*plVar5;
            }
          }
          else {
            cVar9 = *(char *)(plVar22[1] + 0x19);
            plVar12 = (longlong *)plVar22[1];
            plVar5 = plVar22;
            while ((plVar22 = plVar12, cVar9 == '\0' && (plVar5 == (longlong *)plVar22[2]))) {
              cVar9 = *(char *)(plVar22[1] + 0x19);
              plVar12 = (longlong *)plVar22[1];
              plVar5 = plVar22;
            }
          }
        }
      } while (plVar22 != (longlong *)puVar19[5]);
    }
    FUN_180071840(&local_2d0,*local_2b8,local_2b8);
    plVar22 = (longlong *)*local_2a0;
    if (plVar22 != local_2a0) {
      do {
        FUN_18006ded0(local_260,(longlong)plVar22 + 0x1c);
        if (*(char *)((longlong)plVar22 + 0x19) == '\0') {
          plVar5 = (longlong *)plVar22[2];
          if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
            cVar9 = *(char *)(*plVar5 + 0x19);
            plVar22 = plVar5;
            plVar5 = (longlong *)*plVar5;
            while (cVar9 == '\0') {
              cVar9 = *(char *)(*plVar5 + 0x19);
              plVar22 = plVar5;
              plVar5 = (longlong *)*plVar5;
            }
          }
          else {
            cVar9 = *(char *)(plVar22[1] + 0x19);
            plVar12 = (longlong *)plVar22[1];
            plVar5 = plVar22;
            while ((plVar22 = plVar12, cVar9 == '\0' && (plVar5 == (longlong *)plVar22[2]))) {
              cVar9 = *(char *)(plVar22[1] + 0x19);
              plVar12 = (longlong *)plVar22[1];
              plVar5 = plVar22;
            }
          }
        }
      } while (plVar22 != local_2a0);
    }
    plVar22 = (longlong *)*local_260[0];
    bVar23 = plVar22 == local_260[0];
    while (!bVar23) {
      puVar18 = *(undefined8 **)(param_1 + 0xa0);
      puVar19 = puVar18;
      if (*(char *)((longlong)puVar18[1] + 0x19) == '\0') {
        puVar15 = (undefined8 *)puVar18[1];
        do {
          if (*(int *)(puVar15 + 4) < *(int *)((longlong)plVar22 + 0x1c)) {
            puVar21 = (undefined8 *)puVar15[2];
          }
          else {
            puVar21 = (undefined8 *)*puVar15;
            puVar19 = puVar15;
          }
          puVar15 = puVar21;
        } while (*(char *)((longlong)puVar21 + 0x19) == '\0');
      }
      if ((puVar19 == puVar18) || (*(int *)((longlong)plVar22 + 0x1c) < *(int *)(puVar19 + 4))) {
        local_1a8 = puVar18;
        ppuVar16 = &local_1a8;
      }
      else {
        local_180 = puVar19;
        ppuVar16 = &local_180;
      }
      if (*ppuVar16 != puVar18) {
        plVar12 = (longlong *)FUN_1800854d0(param_1 + 0xa0,(longlong)plVar22 + 0x1c);
        lVar3 = local_310;
        plVar5 = (longlong *)plVar12[1];
        local_f8 = *plVar12;
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
          UNLOCK();
        }
        local_f0 = plVar5;
        if (local_f8 != 0) {
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
            UNLOCK();
          }
          local_230 = local_f8;
          local_228 = plVar5;
          lVar13 = FUN_180072ee0(local_f8,local_310,*(undefined8 *)(local_310 + 8),&local_230);
          plVar12 = local_228;
          if (local_308 == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            break;
          }
          local_308 = local_308 + 1;
          *(longlong *)(lVar3 + 8) = lVar13;
          **(longlong **)(lVar13 + 8) = lVar13;
          if (local_228 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_228 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_228)(local_228);
              LOCK();
              piVar2 = (int *)((longlong)plVar12 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_228 + 8))();
              }
            }
          }
        }
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar12 = plVar5 + 1;
          *(int *)plVar12 = (int)*plVar12 + -1;
          UNLOCK();
          if ((int)*plVar12 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
      }
      if (*(char *)((longlong)plVar22 + 0x19) == '\0') {
        plVar5 = (longlong *)plVar22[2];
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          cVar9 = *(char *)(*plVar5 + 0x19);
          plVar22 = plVar5;
          plVar5 = (longlong *)*plVar5;
          while (cVar9 == '\0') {
            cVar9 = *(char *)(*plVar5 + 0x19);
            plVar22 = plVar5;
            plVar5 = (longlong *)*plVar5;
          }
        }
        else {
          cVar9 = *(char *)(plVar22[1] + 0x19);
          plVar12 = (longlong *)plVar22[1];
          plVar5 = plVar22;
          while ((plVar22 = plVar12, cVar9 == '\0' && (plVar5 == (longlong *)plVar22[2]))) {
            cVar9 = *(char *)(plVar22[1] + 0x19);
            plVar12 = (longlong *)plVar22[1];
            plVar5 = plVar22;
          }
        }
      }
      bVar23 = plVar22 == local_260[0];
    }
    uVar14 = FUN_18009e380(param_1 + 0x10,local_318);
    FUN_18010f140(param_1,local_1f8,uVar14,local_260);
    plVar22 = (longlong *)*local_1f8[0];
    bVar23 = plVar22 == local_1f8[0];
    while (!bVar23) {
      puVar18 = *(undefined8 **)(param_1 + 0x40);
      puVar19 = puVar18;
      if (*(char *)((longlong)puVar18[1] + 0x19) == '\0') {
        puVar15 = (undefined8 *)puVar18[1];
        do {
          if (*(int *)(puVar15 + 4) < *(int *)((longlong)plVar22 + 0x1c)) {
            puVar21 = (undefined8 *)puVar15[2];
          }
          else {
            puVar21 = (undefined8 *)*puVar15;
            puVar19 = puVar15;
          }
          puVar15 = puVar21;
        } while (*(char *)((longlong)puVar21 + 0x19) == '\0');
      }
      if ((puVar19 == puVar18) || (*(int *)((longlong)plVar22 + 0x1c) < *(int *)(puVar19 + 4))) {
        local_190 = puVar18;
        ppuVar16 = &local_190;
      }
      else {
        local_160 = puVar19;
        ppuVar16 = &local_160;
      }
      if (*ppuVar16 != puVar18) {
        plVar12 = (longlong *)FUN_1800854d0(param_1 + 0x40,(longlong)plVar22 + 0x1c);
        lVar3 = local_310;
        plVar5 = (longlong *)plVar12[1];
        local_e0 = *plVar12;
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
          UNLOCK();
        }
        local_d8 = plVar5;
        if (local_e0 != 0) {
          puVar18 = (undefined8 *)local_2b8[1];
          puVar19 = local_2b8;
          if (*(char *)((longlong)local_2b8[1] + 0x19) == '\0') {
            do {
              if (*(int *)((longlong)puVar18 + 0x1c) < *(int *)(local_e0 + 0x2c)) {
                puVar15 = (undefined8 *)puVar18[2];
              }
              else {
                puVar15 = (undefined8 *)*puVar18;
                puVar19 = puVar18;
              }
              puVar18 = puVar15;
            } while (*(char *)((longlong)puVar15 + 0x19) == '\0');
            if ((puVar19 == local_2b8) ||
               (*(int *)(local_e0 + 0x2c) < *(int *)((longlong)puVar19 + 0x1c))) goto LAB_18010bfd3;
            local_1d0 = puVar19;
            ppuVar16 = &local_1d0;
          }
          else {
LAB_18010bfd3:
            local_1c0 = local_2b8;
            ppuVar16 = &local_1c0;
          }
          if (*ppuVar16 == local_2b8) {
            if (plVar5 != (longlong *)0x0) {
              LOCK();
              *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
              UNLOCK();
            }
            local_220 = local_e0;
            local_218 = plVar5;
            lVar13 = FUN_180072ee0(puVar19,local_310,*(undefined8 *)(local_310 + 8),&local_220);
            plVar12 = local_218;
            if (local_308 == 0x7fffffffffffffe) {
              std::_Xlength_error("list<T> too long");
              break;
            }
            local_308 = local_308 + 1;
            *(longlong *)(lVar3 + 8) = lVar13;
            **(longlong **)(lVar13 + 8) = lVar13;
            if (local_218 != (longlong *)0x0) {
              LOCK();
              plVar1 = local_218 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*local_218)(local_218);
                LOCK();
                piVar2 = (int *)((longlong)plVar12 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*local_218 + 8))();
                }
              }
            }
          }
        }
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar12 = plVar5 + 1;
          *(int *)plVar12 = (int)*plVar12 + -1;
          UNLOCK();
          if ((int)*plVar12 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
      }
      if (*(char *)((longlong)plVar22 + 0x19) == '\0') {
        plVar5 = (longlong *)plVar22[2];
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          cVar9 = *(char *)(*plVar5 + 0x19);
          plVar22 = plVar5;
          plVar5 = (longlong *)*plVar5;
          while (cVar9 == '\0') {
            cVar9 = *(char *)(*plVar5 + 0x19);
            plVar22 = plVar5;
            plVar5 = (longlong *)*plVar5;
          }
        }
        else {
          cVar9 = *(char *)(plVar22[1] + 0x19);
          plVar12 = (longlong *)plVar22[1];
          plVar5 = plVar22;
          while ((plVar22 = plVar12, cVar9 == '\0' && (plVar5 == (longlong *)plVar22[2]))) {
            cVar9 = *(char *)(plVar22[1] + 0x19);
            plVar12 = (longlong *)plVar22[1];
            plVar5 = plVar22;
          }
        }
      }
      bVar23 = plVar22 == local_1f8[0];
    }
    local_250 = 0;
    local_248 = 0;
    local_250 = FUN_18003c820();
    plVar22 = (longlong *)*local_270[0];
    local_278 = local_270[0];
    local_2c0 = plVar22;
    cVar9 = FUN_18001eff0(&local_2c0,&local_278);
    while (cVar9 != '\0') {
      FUN_18011b320(local_150);
      uVar14 = FUN_18006e0b0(&local_2c0);
      thunk_FUN_18011b570(local_150,uVar14);
      uVar14 = FUN_18009e380(&local_250,uVar14);
      cVar9 = FUN_18011b370(local_150);
      while (cVar9 == '\0') {
        FUN_1800791d0(local_1e8);
        FUN_1800791d0(local_208);
        FUN_1800791d0(local_290);
        puVar17 = (undefined4 *)FUN_18011b380(local_150);
        uVar4 = *puVar17;
        FUN_18011b3e0(local_150);
        local_338 = local_290;
        iVar10 = FUN_1801120c0(param_1,uVar4,local_1e8,local_208);
        if (iVar10 == 0) {
          puVar18 = (undefined8 *)FUN_18001ee10(local_1e8,local_100);
          puVar19 = (undefined8 *)FUN_18001ee00(local_1e8,local_c8);
          FUN_180071840(uVar14,*puVar19,*puVar18);
          puVar18 = (undefined8 *)FUN_18001ee10(local_208,local_e8);
          puVar19 = (undefined8 *)FUN_18001ee00(local_208,local_c0);
          FUN_180071840(uVar14,*puVar19,*puVar18);
          puVar18 = (undefined8 *)FUN_18001ee10(local_290,local_d0);
          puVar19 = (undefined8 *)FUN_18001ee00(local_290,local_118);
          FUN_180071840(uVar14,*puVar19,*puVar18);
          FUN_18001ee00(local_290,local_2a8);
          uVar20 = FUN_18001ee10(local_290,local_1b0);
          cVar9 = FUN_18001eff0(local_2a8,uVar20);
          while (cVar9 != '\0') {
            uVar20 = FUN_18006e0b0(local_2a8);
            thunk_FUN_18011b570(local_150,uVar20);
            FUN_180079170(local_2a8,&local_178,0);
            uVar20 = FUN_18001ee10(local_290,local_1b0);
            cVar9 = FUN_18001eff0(local_2a8,uVar20);
          }
        }
        FUN_180061590(local_290);
        FUN_180061590(local_208);
        FUN_180061590(local_1e8);
        cVar9 = FUN_18011b370(local_150);
      }
      FUN_18007fd00(local_150);
      if (*(char *)((longlong)plVar22 + 0x19) == '\0') {
        plVar5 = (longlong *)plVar22[2];
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          cVar9 = *(char *)(*plVar5 + 0x19);
          plVar22 = plVar5;
          plVar5 = (longlong *)*plVar5;
          while (local_2c0 = plVar22, cVar9 == '\0') {
            cVar9 = *(char *)(*plVar5 + 0x19);
            plVar22 = plVar5;
            plVar5 = (longlong *)*plVar5;
          }
        }
        else {
          cVar9 = *(char *)(plVar22[1] + 0x19);
          plVar12 = (longlong *)plVar22[1];
          plVar5 = plVar22;
          while ((plVar22 = plVar12, local_2c0 = plVar22, cVar9 == '\0' &&
                 (plVar5 == (longlong *)plVar22[2]))) {
            cVar9 = *(char *)(plVar22[1] + 0x19);
            plVar12 = (longlong *)plVar22[1];
            plVar5 = plVar22;
          }
        }
      }
      local_278 = local_270[0];
      cVar9 = FUN_18001eff0(&local_2c0,&local_278);
    }
    FUN_18011b260(param_1 + 0xe0,&local_250);
    cVar9 = FUN_18001dbc0(1);
    if (cVar9 != '\0') {
      uVar14 = FUN_180106dd0(local_58,&local_310);
      uVar14 = FUN_180006450(uVar14);
      uVar20 = FUN_18001db50();
      local_330 = local_318[0];
      local_338 = (longlong **)CONCAT44(local_338._4_4_,0x299);
      local_328 = uVar14;
      FUN_180015b40(uVar20,1,"[%s@%d] ##Procedure %d ## contains nodes, %s",
                    "CTopoDataMgr::UpdateProcedureTopology");
      FUN_1800062c0(local_58);
    }
    local_178 = operator_new(0x38);
    if (local_178 != (void *)0x0) {
      uVar11 = FUN_180020ae0(local_178,&local_310,local_318[0]);
    }
    FUN_1800eb840(local_128,uVar11);
    FUN_180108f30(param_1,local_1a0,local_318[0]);
    cVar9 = FUN_180070860(local_1a0);
    if (cVar9 != '\0') {
      uVar11 = FUN_18006e500(local_88,local_128);
      uVar14 = FUN_18001efe0(local_1a0);
      FUN_1800dcf30(uVar14,uVar11);
      FUN_1800e2760(uVar14,&local_2d0);
      FUN_18001ee00(&local_2d0,local_280);
      FUN_18001ee10(&local_2d0,local_1d8);
      while (cVar9 = FUN_18001eff0(local_280,local_1d8), cVar9 != '\0') {
        FUN_18006e0b0(local_280);
        uVar11 = FUN_1800e27b0(uVar14);
        uVar11 = FUN_18008e7e0(uVar11);
        FUN_1800900d0(uVar11);
        FUN_1800ce7c0();
        FUN_180079200(local_280);
      }
    }
    FUN_18001d910(local_1a0);
    FUN_18001d910(local_128);
    FUN_18009b570(&local_250);
    FUN_180061590(local_1f8);
    FUN_180061590(&local_2d0);
    FUN_180061590(&local_2a0);
    FUN_180061590(&local_2b8);
    FUN_18001ede0(&local_310);
    FUN_180061590(local_270);
    FUN_180061590(local_260);
    FUN_18001f940(&local_210);
    uVar11 = 0;
  }
  return uVar11;
}

