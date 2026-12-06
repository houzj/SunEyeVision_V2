
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001800e991b) */
/* WARNING: Removing unreachable block (ram,0x0001800e9920) */
/* WARNING: Removing unreachable block (ram,0x0001800e9929) */
/* WARNING: Removing unreachable block (ram,0x0001800e994e) */
/* WARNING: Removing unreachable block (ram,0x0001800e9958) */
/* WARNING: Removing unreachable block (ram,0x0001800e995e) */
/* WARNING: Removing unreachable block (ram,0x0001800e996b) */
/* WARNING: Removing unreachable block (ram,0x0001800e9933) */
/* WARNING: Removing unreachable block (ram,0x0001800e9940) */
/* WARNING: Removing unreachable block (ram,0x0001800e994c) */
/* WARNING: Removing unreachable block (ram,0x0001800e996e) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800e9130(longlong param_1,int param_2,longlong *param_3)

{
  int iVar1;
  int iVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  void *pvVar6;
  undefined8 uVar7;
  longlong extraout_RAX;
  undefined8 *puVar8;
  longlong *plVar9;
  longlong lVar10;
  longlong extraout_RAX_00;
  undefined8 *puVar11;
  int *piVar12;
  undefined8 uVar13;
  longlong lVar14;
  undefined8 uVar15;
  longlong lVar16;
  undefined8 *puVar17;
  void **ppvVar18;
  undefined8 *puVar19;
  undefined8 *puVar20;
  undefined8 *puVar21;
  undefined8 *puVar22;
  longlong *plVar23;
  longlong *plVar24;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar25;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 extraout_XMM0_Da_04;
  undefined4 extraout_XMM0_Da_05;
  undefined4 extraout_XMM0_Da_06;
  undefined4 extraout_XMM0_Da_07;
  undefined1 auStack_338 [32];
  longlong **local_318;
  int local_310;
  int local_308;
  undefined8 *local_300;
  int local_2f8 [2];
  int local_2f0;
  int local_2ec;
  undefined8 *local_2e8;
  undefined8 local_2e0;
  undefined8 *local_2d8;
  undefined8 local_2d0;
  undefined8 local_2c8;
  longlong *plStack_2c0;
  undefined4 local_2b8 [2];
  undefined8 local_2b0;
  longlong *plStack_2a8;
  longlong *local_2a0;
  undefined8 local_298;
  longlong *local_290;
  undefined8 local_288;
  longlong *local_280;
  undefined8 local_278;
  longlong local_270;
  longlong *local_268;
  undefined1 local_260 [8];
  int local_258 [2];
  longlong local_250;
  longlong *local_248;
  undefined1 local_240 [8];
  undefined4 local_238 [2];
  undefined1 local_230 [8];
  void *local_228;
  longlong *local_220;
  void *local_218;
  undefined1 local_210 [16];
  undefined8 local_200;
  longlong *plStack_1f8;
  undefined8 *local_1f0;
  int *local_1e8;
  undefined1 local_1e0 [8];
  int *local_1d8;
  undefined1 local_1d0 [16];
  undefined8 *local_1c0;
  int *local_1b8;
  undefined1 local_1b0 [8];
  int *local_1a8;
  int *local_1a0;
  undefined8 *local_198;
  longlong local_190;
  undefined8 *local_188;
  undefined8 *local_180 [2];
  undefined8 *local_170;
  undefined1 local_168 [16];
  undefined1 local_158 [24];
  longlong *local_140;
  longlong *local_130;
  undefined8 local_128;
  undefined8 uStack_120;
  longlong *local_110;
  undefined1 local_108 [16];
  undefined1 local_f8 [8];
  void *local_f0 [2];
  undefined8 local_e0;
  undefined1 local_d8 [16];
  undefined1 local_c8 [16];
  undefined1 local_b8 [16];
  undefined1 local_a8 [32];
  void *local_88 [3];
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_e0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_338;
  local_2f8[0] = param_2;
  local_220 = param_3;
  local_190 = param_1;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180108f30(&DAT_1802b2890,&local_270,local_2f8[0]);
  plVar23 = local_268;
  lVar14 = local_270;
  if (local_270 == 0) {
    if (local_268 != (longlong *)0x0) {
      LOCK();
      plVar24 = local_268 + 1;
      *(int *)plVar24 = (int)*plVar24 + -1;
      UNLOCK();
      if ((int)*plVar24 == 0) {
        (**(code **)*local_268)(local_268);
        LOCK();
        piVar12 = (int *)((longlong)plVar23 + 0xc);
        *piVar12 = *piVar12 + -1;
        UNLOCK();
        if (*piVar12 == 0) {
          (**(code **)(*local_268 + 8))();
        }
      }
    }
    iVar5 = -0x1ffffcea;
  }
  else {
    pvVar6 = operator_new(0x250);
    local_228 = pvVar6;
    if (pvVar6 == (void *)0x0) {
      uVar7 = 0;
    }
    else {
      uVar7 = FUN_1800dcef0(lVar14,local_a8);
      uVar7 = FUN_1800dc690(pvVar6,local_2f8[0],uVar7);
    }
    local_200 = 0;
    plStack_1f8 = (longlong *)0x0;
    FUN_1800eb940(&local_200,uVar7);
    FUN_18001d870(param_3,&local_200);
    plVar23 = plStack_1f8;
    if (plStack_1f8 != (longlong *)0x0) {
      LOCK();
      plVar24 = plStack_1f8 + 1;
      *(int *)plVar24 = (int)*plVar24 + -1;
      UNLOCK();
      lVar14 = local_270;
      if ((int)*plVar24 == 0) {
        (**(code **)*plStack_1f8)(plStack_1f8);
        LOCK();
        piVar12 = (int *)((longlong)plVar23 + 0xc);
        *piVar12 = *piVar12 + -1;
        UNLOCK();
        lVar14 = local_270;
        if (*piVar12 == 0) {
          (**(code **)(*plStack_1f8 + 8))();
          lVar14 = local_270;
        }
      }
    }
    if (*param_3 + 0xa8 != lVar14 + 0xa8) {
      FUN_180006470(*param_3 + 0xa8,lVar14 + 0xa8,0,0xffffffffffffffff);
    }
    if ((undefined8 *)(*param_3 + 0x150) != (undefined8 *)(lVar14 + 0x150)) {
      puVar8 = *(undefined8 **)(lVar14 + 0x150);
      FUN_1800e2cd0((undefined8 *)(*param_3 + 0x150),*puVar8,puVar8);
    }
    if ((undefined8 *)(*param_3 + 0x160) != (undefined8 *)(lVar14 + 0x160)) {
      puVar8 = *(undefined8 **)(lVar14 + 0x160);
      FUN_1800e2cd0((undefined8 *)(*param_3 + 0x160),*puVar8,puVar8);
    }
    *(undefined4 *)(*param_3 + 0x170) = *(undefined4 *)(lVar14 + 0x170);
    *(undefined1 *)(*param_3 + 400) = 0;
    *(undefined1 *)(*param_3 + 0x1a9) = *(undefined1 *)(lVar14 + 0x1a9);
    lVar16 = *param_3;
    *(undefined1 *)(lVar16 + 0xe8) = *(undefined1 *)(lVar14 + 0xe8);
    local_290 = (longlong *)0x0;
    local_288 = 0;
    local_290 = (longlong *)FUN_18001f150(lVar16,0,0);
    local_280 = (longlong *)0x0;
    local_278 = 0;
    local_280 = (longlong *)FUN_18001f150(extraout_XMM0_Da,0,0);
    local_2a0 = (longlong *)0x0;
    local_298 = 0;
    local_2a0 = (longlong *)FUN_18001f150(extraout_XMM0_Da_00,0,0);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    local_318 = &local_2a0;
    iVar5 = FUN_180115850(&DAT_1802b2890,local_2f8[0],&local_290,&local_280);
    if (iVar5 == 0) {
      local_2e8 = (undefined8 *)0x0;
      local_2e0 = 0;
      local_2e8 = (undefined8 *)FUN_18003c820();
      local_2d8 = (undefined8 *)0x0;
      local_2d0 = 0;
      local_2d8 = (undefined8 *)FUN_18003c820();
      plVar24 = local_290;
      uVar25 = 0;
      local_2b0 = 0;
      plStack_2a8 = (longlong *)0x0;
      plVar23 = (longlong *)*local_290;
LAB_1800e9650:
      if (plVar23 != plVar24) {
        local_2ec = *(int *)(plVar23[2] + 0x2c);
        iVar5 = FUN_1800e8c10(uVar25,local_2ec,&local_2b0);
        if (iVar5 == 0) goto LAB_1800e9a15;
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = (longlong *)0x0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        plVar23 = DAT_1802b2240;
        lVar14 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar14 == 0) {
          if (plVar23 != (longlong *)0x0) {
            LOCK();
            plVar24 = plVar23 + 1;
            lVar14 = *plVar24;
            *(int *)plVar24 = (int)*plVar24 + -1;
            UNLOCK();
            if ((int)lVar14 == 1) {
              (**(code **)*plVar23)(plVar23);
              LOCK();
              piVar12 = (int *)((longlong)plVar23 + 0xc);
              iVar1 = *piVar12;
              *piVar12 = *piVar12 + -1;
              UNLOCK();
              if (iVar1 == 1) {
                (**(code **)(*plVar23 + 8))(plVar23);
              }
            }
          }
        }
        else {
          iVar1 = *(int *)(lVar14 + 0x40);
          if (plVar23 != (longlong *)0x0) {
            LOCK();
            plVar24 = plVar23 + 1;
            lVar14 = *plVar24;
            *(int *)plVar24 = (int)*plVar24 + -1;
            UNLOCK();
            if ((int)lVar14 == 1) {
              (**(code **)*plVar23)(plVar23);
              LOCK();
              piVar12 = (int *)((longlong)plVar23 + 0xc);
              iVar2 = *piVar12;
              *piVar12 = *piVar12 + -1;
              UNLOCK();
              if (iVar2 == 1) {
                (**(code **)(*plVar23 + 8))(plVar23);
              }
            }
          }
          if (iVar1 < 5) {
            local_300 = (undefined8 *)FUN_18008f870(local_88,iVar5);
            if (0xf < (ulonglong)local_300[3]) {
              local_300 = (undefined8 *)*local_300;
            }
            if ((DAT_1802b2218 & 1) == 0) {
              DAT_1802b2218 = DAT_1802b2218 | 1;
              _DAT_1802b2230 = 1;
              DAT_1802b2238 = 0;
              DAT_1802b2240 = (longlong *)0x0;
              uRam00000001802b2248 = 0;
              DAT_1802b2250 = 0;
              uRam00000001802b2258 = 0;
              DAT_1802b2260 = 0;
              uRam00000001802b2268 = 0;
              _DAT_1802b2270 = 0;
              atexit(thunk_FUN_18001da80);
            }
            local_308 = local_2f8[0];
            local_310 = local_2ec;
            local_318 = (longlong **)CONCAT44(local_318._4_4_,0xb0);
            FUN_180015b40(&DAT_1802b2230,4,
                          "[%s@%d] Duplicate module[%d] in procedure[%d] failed, error code=%s",
                          "CReentrantObjMgr::DuplicateProcedure");
            if (0xf < local_70) {
              operator_delete(local_88[0]);
            }
          }
        }
        plVar23 = plStack_2a8;
        if (iVar5 != 0) {
          if (plStack_2a8 != (longlong *)0x0) {
            LOCK();
            plVar24 = plStack_2a8 + 1;
            lVar14 = *plVar24;
            *(int *)plVar24 = (int)*plVar24 + -1;
            UNLOCK();
            if ((int)lVar14 == 1) {
              (**(code **)*plStack_2a8)(plStack_2a8);
              LOCK();
              piVar12 = (int *)((longlong)plVar23 + 0xc);
              iVar1 = *piVar12;
              *piVar12 = *piVar12 + -1;
              UNLOCK();
              if (iVar1 == 1) {
                (**(code **)(*plStack_2a8 + 8))();
              }
            }
          }
          cVar4 = *(char *)((longlong)local_2d8[1] + 0x19);
          plVar23 = (longlong *)local_2d8[1];
          while (cVar4 == '\0') {
            FUN_18006e930(&local_2d8,plVar23[2]);
            plVar24 = (longlong *)*plVar23;
            plVar9 = (longlong *)plVar23[6];
            if (plVar9 != (longlong *)0x0) {
              LOCK();
              plVar3 = plVar9 + 1;
              lVar14 = *plVar3;
              *(int *)plVar3 = (int)*plVar3 + -1;
              UNLOCK();
              if ((int)lVar14 == 1) {
                (**(code **)*plVar9)(plVar9);
                LOCK();
                piVar12 = (int *)((longlong)plVar9 + 0xc);
                iVar1 = *piVar12;
                *piVar12 = *piVar12 + -1;
                UNLOCK();
                if (iVar1 == 1) {
                  (**(code **)(*plVar9 + 8))(plVar9);
                }
              }
            }
            operator_delete(plVar23);
            plVar23 = plVar24;
            cVar4 = *(char *)((longlong)plVar24 + 0x19);
          }
          local_2d8[1] = local_2d8;
          *local_2d8 = local_2d8;
          local_2d8[2] = local_2d8;
          local_2d0 = 0;
          operator_delete(local_2d8);
          ppvVar18 = local_f0;
          goto LAB_1800e999c;
        }
      }
      plVar24 = local_2a0;
      uVar25 = 0;
      local_2c8 = 0;
      plStack_2c0 = (longlong *)0x0;
      plVar23 = (longlong *)*local_2a0;
LAB_1800e9bf5:
      if (plVar23 != plVar24) {
        local_2f0 = *(int *)(plVar23[2] + 0x2c);
        iVar5 = FUN_1800e8e40(uVar25,local_2f0,&local_2c8);
        if (iVar5 == 0) goto LAB_1800e9d5d;
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          puVar8 = (undefined8 *)FUN_18008f870(local_68,iVar5);
          if (0xf < (ulonglong)puVar8[3]) {
            puVar8 = (undefined8 *)*puVar8;
          }
          uVar7 = FUN_18001db50();
          local_308 = local_2f8[0];
          local_310 = local_2f0;
          local_318 = (longlong **)CONCAT44(local_318._4_4_,0xc3);
          local_300 = puVar8;
          FUN_180015b40(uVar7,4,"[%s@%d] Duplicate group[%d] in procedure[%d] failed, error code=%s"
                        ,"CReentrantObjMgr::DuplicateProcedure");
          if (0xf < local_50) {
            operator_delete(local_68[0]);
          }
        }
        plVar23 = plStack_2c0;
        if (iVar5 != 0) {
          if (plStack_2c0 != (longlong *)0x0) {
            LOCK();
            plVar24 = plStack_2c0 + 1;
            lVar14 = *plVar24;
            *(int *)plVar24 = (int)*plVar24 + -1;
            UNLOCK();
            if ((int)lVar14 == 1) {
              (**(code **)*plStack_2c0)(plStack_2c0);
              LOCK();
              piVar12 = (int *)((longlong)plVar23 + 0xc);
              iVar1 = *piVar12;
              *piVar12 = *piVar12 + -1;
              UNLOCK();
              if (iVar1 == 1) {
                (**(code **)(*plStack_2c0 + 8))();
              }
            }
          }
          plVar23 = plStack_2a8;
          if (plStack_2a8 != (longlong *)0x0) {
            LOCK();
            plVar24 = plStack_2a8 + 1;
            lVar14 = *plVar24;
            *(int *)plVar24 = (int)*plVar24 + -1;
            UNLOCK();
            if ((int)lVar14 == 1) {
              (**(code **)*plStack_2a8)(plStack_2a8);
              LOCK();
              piVar12 = (int *)((longlong)plVar23 + 0xc);
              iVar1 = *piVar12;
              *piVar12 = *piVar12 + -1;
              UNLOCK();
              if (iVar1 == 1) {
                (**(code **)(*plStack_2a8 + 8))();
              }
            }
          }
          FUN_18006ef40(&local_2d8,local_f8,*local_2d8,local_2d8);
          operator_delete(local_2d8);
          ppvVar18 = &local_218;
LAB_1800e999c:
          FUN_18006ef40(&local_2e8,ppvVar18,*local_2e8,local_2e8);
          operator_delete(local_2e8);
          FUN_18001ee90(&local_2a0);
          operator_delete(local_2a0);
          FUN_18001ee90(&local_280);
          operator_delete(local_280);
          FUN_18001ee90(&local_290);
          operator_delete(local_290);
          goto LAB_1800ea74b;
        }
      }
      puVar20 = local_2e8;
      puVar8 = (undefined8 *)*local_2e8;
      while (puVar8 != puVar20) {
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_18010ab20(&DAT_1802b2890,&local_250,*(undefined4 *)(puVar8 + 4));
        if (local_250 == 0) {
          cVar4 = FUN_18001dbc0(4);
          if (cVar4 != '\0') {
            uVar7 = FUN_18001db50();
            local_310 = *(int *)(puVar8 + 4);
            local_318 = (longlong **)CONCAT44(local_318._4_4_,0xd6);
            FUN_180015b40(uVar7,4,"[%s@%d] Get module node failed, module id=%d",
                          "CReentrantObjMgr::DuplicateProcedure");
          }
          plVar23 = local_248;
          iVar5 = -0x1fffffe8;
          if (local_248 != (longlong *)0x0) {
            LOCK();
            plVar24 = local_248 + 1;
            lVar14 = *plVar24;
            *(int *)plVar24 = (int)*plVar24 + -1;
            UNLOCK();
            if ((int)lVar14 == 1) {
              (**(code **)*local_248)(local_248);
              LOCK();
              piVar12 = (int *)((longlong)plVar23 + 0xc);
              iVar1 = *piVar12;
              *piVar12 = *piVar12 + -1;
              UNLOCK();
              if (iVar1 == 1) {
                (**(code **)(*local_248 + 8))();
              }
            }
          }
          goto LAB_1800ea6f2;
        }
        FUN_18001e310(local_250,local_180);
        puVar17 = local_180[0];
        for (puVar19 = (undefined8 *)*local_180[0]; puVar19 != puVar17;
            puVar19 = (undefined8 *)*puVar19) {
          local_258[0] = *(int *)(puVar19[2] + 0x2c);
          cVar4 = *(char *)((longlong)local_2e8[1] + 0x19);
          puVar11 = (undefined8 *)local_2e8[1];
          puVar22 = local_2e8;
          while (puVar21 = puVar11, cVar4 == '\0') {
            if (*(int *)(puVar21 + 4) < local_258[0]) {
              puVar11 = (undefined8 *)puVar21[2];
              puVar21 = puVar22;
            }
            else {
              puVar11 = (undefined8 *)*puVar21;
            }
            cVar4 = *(char *)((longlong)puVar11 + 0x19);
            puVar22 = puVar21;
          }
          if ((puVar22 == local_2e8) || (local_258[0] < *(int *)(puVar22 + 4))) {
            local_1e8 = local_258;
            local_318 = (longlong **)FUN_180085750(&local_2e8,local_2e8,&local_1e8);
            FUN_180085790(&local_2e8,&local_188,puVar22,local_318 + 4);
            puVar22 = local_188;
          }
          local_128 = 0;
          uStack_120 = 0;
          uVar7 = puVar22[5];
          if (puVar22[6] != 0) {
            LOCK();
            piVar12 = (int *)(puVar22[6] + 8);
            *piVar12 = *piVar12 + 1;
            UNLOCK();
          }
          FUN_180015c40(&local_128,uVar7);
          FUN_18001dfd0(puVar8[5],&local_128);
        }
        FUN_18001ee20(*local_220 + 0x118,puVar8 + 5);
        FUN_18001ee90(local_180);
        operator_delete(local_180[0]);
        plVar23 = local_248;
        if (local_248 != (longlong *)0x0) {
          LOCK();
          plVar24 = local_248 + 1;
          lVar14 = *plVar24;
          *(int *)plVar24 = (int)*plVar24 + -1;
          UNLOCK();
          if ((int)lVar14 == 1) {
            (**(code **)*local_248)(local_248);
            LOCK();
            piVar12 = (int *)((longlong)plVar23 + 0xc);
            iVar1 = *piVar12;
            *piVar12 = *piVar12 + -1;
            UNLOCK();
            if (iVar1 == 1) {
              (**(code **)(*local_248 + 8))();
            }
          }
        }
        if (*(char *)((longlong)puVar8 + 0x19) == '\0') {
          puVar19 = (undefined8 *)puVar8[2];
          if (*(char *)((longlong)puVar19 + 0x19) == '\0') {
            cVar4 = *(char *)((longlong)*puVar19 + 0x19);
            puVar8 = puVar19;
            puVar19 = (undefined8 *)*puVar19;
            while (cVar4 == '\0') {
              cVar4 = *(char *)((longlong)*puVar19 + 0x19);
              puVar8 = puVar19;
              puVar19 = (undefined8 *)*puVar19;
            }
          }
          else {
            cVar4 = *(char *)((longlong)puVar8[1] + 0x19);
            puVar17 = (undefined8 *)puVar8[1];
            puVar19 = puVar8;
            while ((puVar8 = puVar17, cVar4 == '\0' && (puVar19 == (undefined8 *)puVar8[2]))) {
              cVar4 = *(char *)((longlong)puVar8[1] + 0x19);
              puVar17 = (undefined8 *)puVar8[1];
              puVar19 = puVar8;
            }
          }
        }
      }
      if (iVar5 == 0) {
        FUN_18001ee00(&local_2d8,local_230);
        FUN_18001ee10(&local_2d8,local_1e0);
        uVar7 = 0;
        while (cVar4 = FUN_18001eff0(local_230,local_1e0), cVar4 != '\0') {
          piVar12 = (int *)FUN_1800eb830(local_230);
          uVar13 = FUN_18008e6f0();
          FUN_1801115d0(uVar13,local_210,*piVar12);
          cVar4 = FUN_180070850(local_210);
          if (cVar4 != '\0') {
            cVar4 = FUN_18001dbc0(4);
            if (cVar4 != '\0') {
              uVar7 = FUN_18001db50();
              local_310 = *piVar12;
              local_318 = (longlong **)CONCAT44(local_318._4_4_,0xee);
              FUN_180015b40(uVar7,4,"[%s@%d] Get group node failed, group id=%d",
                            "CReentrantObjMgr::DuplicateProcedure");
            }
            iVar5 = -0x1fffffe8;
            FUN_18001d910(local_210);
            goto LAB_1800ea6f2;
          }
          FUN_18001ed50(local_168);
          lVar14 = FUN_18001efe0(local_210);
          lVar14 = FUN_18001efe0(lVar14 + 0x158);
          FUN_18001ee00(lVar14 + 0x28,local_240);
          FUN_18001ee10(lVar14 + 0x28,local_1b0);
          while (cVar4 = FUN_18001eff0(local_240,local_1b0), cVar4 != '\0') {
            uVar13 = FUN_180020df0(local_240);
            uVar13 = FUN_18001efe0(uVar13);
            local_238[0] = FUN_18001e3f0(uVar13);
            uVar13 = FUN_1800854d0(&local_2e8,local_238);
            FUN_18001ee20(local_168,uVar13);
            FUN_18001f1a0(local_240);
          }
          pvVar6 = operator_new(0x38);
          uVar13 = uVar7;
          local_218 = pvVar6;
          if (pvVar6 != (void *)0x0) {
            uVar13 = FUN_18001efe0(local_210);
            uVar25 = FUN_18001e3e0(uVar13);
            uVar13 = FUN_180020ae0(pvVar6,local_168,uVar25);
          }
          FUN_1800eb840(local_108,uVar13);
          uVar13 = FUN_18006e500(local_b8,local_108);
          uVar15 = FUN_18001efe0(piVar12 + 2);
          FUN_1800a2330(uVar15,uVar13);
          FUN_18001d910(local_108);
          FUN_18001ede0(local_168);
          FUN_18001d910(local_210);
          FUN_180079200(local_230);
        }
        FUN_18001ed50(local_1d0);
        lVar14 = FUN_18001efe0(&local_270);
        lVar14 = FUN_18001efe0(lVar14 + 0x180);
        FUN_18001ee00(lVar14 + 0x28,local_260);
        FUN_18001ee10(lVar14 + 0x28,&local_228);
        while (cVar4 = FUN_18001eff0(local_260,&local_228), cVar4 != '\0') {
          uVar13 = FUN_180020df0(local_260);
          uVar13 = FUN_18001efe0(uVar13);
          local_2b8[0] = FUN_18001e3f0(uVar13);
          uVar13 = FUN_1800854d0(&local_2e8,local_2b8);
          FUN_18001ee20(local_1d0,uVar13);
          FUN_18001f1a0(local_260);
        }
        local_218 = operator_new(0x38);
        if (local_218 != (void *)0x0) {
          uVar7 = FUN_180020ae0(local_218,local_1d0,local_2f8[0]);
        }
        FUN_1800eb840(local_158,uVar7);
        uVar7 = FUN_18006e500(local_d8,local_158);
        plVar23 = local_220;
        uVar13 = FUN_18001efe0(local_220);
        FUN_1800dcf30(uVar13,uVar7);
        lVar14 = local_190;
        uVar7 = FUN_1800eb600(local_190 + 0x28,local_2f8);
        iVar5 = FUN_18006dec0(uVar7);
        uVar7 = FUN_1800eab70(extraout_XMM0_Da_07,local_2f8[0],iVar5 + 1);
        lVar16 = FUN_18001efe0(plVar23);
        *(undefined8 *)(lVar16 + 0x198) = uVar7;
        uVar7 = FUN_1800eb600(lVar14 + 0x28,local_2f8);
        FUN_18001ee20(uVar7,plVar23);
        lVar16 = FUN_18001efe0(plVar23);
        uVar7 = FUN_1800b4a90(lVar14 + 0x68,lVar16 + 0x198);
        FUN_18007dd70(uVar7,plVar23);
        uVar7 = FUN_18008e730();
        FUN_18015b150(uVar7);
        uVar7 = FUN_18006e500(local_c8,plVar23);
        iVar5 = FUN_1800eb020(lVar14,uVar7);
        FUN_18001d910(local_158);
        FUN_18001ede0(local_1d0);
      }
LAB_1800ea6f2:
      FUN_18001d910(&local_2c8);
      FUN_18001d910(&local_2b0);
      FUN_180040130(&local_2d8);
      FUN_180040130(&local_2e8);
      FUN_18001ede0(&local_2a0);
      FUN_18001ede0(&local_280);
      FUN_18001ede0(&local_290);
    }
    else {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = (longlong *)0x0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        local_310 = local_2f8[0];
        local_318 = (longlong **)CONCAT44(local_318._4_4_,0xa2);
        FUN_180015b40(&DAT_1802b2230,4,
                      "[%s@%d] Error occured get module list from procedure, procedureId=%d",
                      "CReentrantObjMgr::DuplicateProcedure");
      }
      plVar23 = (longlong *)*local_2a0;
      *local_2a0 = (longlong)local_2a0;
      local_2a0[1] = (longlong)local_2a0;
      plVar24 = local_2a0;
      if (plVar23 != local_2a0) {
        do {
          plVar9 = (longlong *)*plVar23;
          plVar3 = (longlong *)plVar23[3];
          if (plVar3 != (longlong *)0x0) {
            LOCK();
            plVar24 = plVar3 + 1;
            lVar14 = *plVar24;
            *(int *)plVar24 = (int)*plVar24 + -1;
            UNLOCK();
            plVar24 = local_2a0;
            if ((int)lVar14 == 1) {
              (**(code **)*plVar3)(plVar3);
              LOCK();
              piVar12 = (int *)((longlong)plVar3 + 0xc);
              iVar1 = *piVar12;
              *piVar12 = *piVar12 + -1;
              UNLOCK();
              plVar24 = local_2a0;
              if (iVar1 == 1) {
                (**(code **)(*plVar3 + 8))(plVar3);
                plVar24 = local_2a0;
              }
            }
          }
          operator_delete(plVar23);
          plVar23 = plVar9;
        } while (plVar9 != plVar24);
      }
      operator_delete(plVar24);
      plVar23 = (longlong *)*local_280;
      *local_280 = (longlong)local_280;
      local_280[1] = (longlong)local_280;
      plVar24 = local_280;
      if (plVar23 != local_280) {
        do {
          plVar9 = (longlong *)*plVar23;
          plVar3 = (longlong *)plVar23[3];
          if (plVar3 != (longlong *)0x0) {
            LOCK();
            plVar24 = plVar3 + 1;
            lVar14 = *plVar24;
            *(int *)plVar24 = (int)*plVar24 + -1;
            UNLOCK();
            plVar24 = local_280;
            if ((int)lVar14 == 1) {
              (**(code **)*plVar3)(plVar3);
              LOCK();
              piVar12 = (int *)((longlong)plVar3 + 0xc);
              iVar1 = *piVar12;
              *piVar12 = *piVar12 + -1;
              UNLOCK();
              plVar24 = local_280;
              if (iVar1 == 1) {
                (**(code **)(*plVar3 + 8))(plVar3);
                plVar24 = local_280;
              }
            }
          }
          operator_delete(plVar23);
          plVar23 = plVar9;
        } while (plVar9 != plVar24);
      }
      operator_delete(plVar24);
      plVar23 = (longlong *)*local_290;
      *local_290 = (longlong)local_290;
      local_290[1] = (longlong)local_290;
      plVar24 = local_290;
      if (plVar23 != local_290) {
        do {
          plVar9 = (longlong *)*plVar23;
          plVar3 = (longlong *)plVar23[3];
          if (plVar3 != (longlong *)0x0) {
            LOCK();
            plVar24 = plVar3 + 1;
            lVar14 = *plVar24;
            *(int *)plVar24 = (int)*plVar24 + -1;
            UNLOCK();
            plVar24 = local_290;
            if ((int)lVar14 == 1) {
              (**(code **)*plVar3)(plVar3);
              LOCK();
              piVar12 = (int *)((longlong)plVar3 + 0xc);
              iVar1 = *piVar12;
              *piVar12 = *piVar12 + -1;
              UNLOCK();
              plVar24 = local_290;
              if (iVar1 == 1) {
                (**(code **)(*plVar3 + 8))(plVar3);
                plVar24 = local_290;
              }
            }
          }
          operator_delete(plVar23);
          plVar23 = plVar9;
        } while (plVar9 != plVar24);
      }
      operator_delete(plVar24);
    }
LAB_1800ea74b:
    FUN_18001d910(&local_270);
  }
  return iVar5;
LAB_1800e9a15:
  puVar8 = *(undefined8 **)(param_1 + 8);
  cVar4 = *(char *)((longlong)puVar8[1] + 0x19);
  puVar20 = puVar8;
  puVar19 = (undefined8 *)puVar8[1];
  while (cVar4 == '\0') {
    if (*(int *)(puVar19 + 4) < local_2ec) {
      puVar17 = (undefined8 *)puVar19[2];
      puVar19 = puVar20;
    }
    else {
      puVar17 = (undefined8 *)*puVar19;
    }
    puVar20 = puVar19;
    puVar19 = puVar17;
    cVar4 = *(char *)((longlong)puVar17 + 0x19);
  }
  if ((puVar20 == puVar8) || (uVar25 = extraout_XMM0_Da_01, local_2ec < *(int *)(puVar20 + 4))) {
    local_1a0 = &local_2ec;
    local_318 = (longlong **)FUN_1800eba20(param_1 + 8,local_2ec,&local_1a0);
    uVar25 = FUN_1800ebaa0(param_1 + 8,&local_198,puVar20,local_318 + 4);
    puVar20 = local_198;
  }
  lVar14 = puVar20[5];
  lVar10 = FUN_18001f260(uVar25,lVar14,*(undefined8 *)(lVar14 + 8),&local_2b0);
  lVar16 = puVar20[6];
  uVar25 = extraout_XMM0_Da_02;
  if (lVar16 == 0x7fffffffffffffe) {
    std::_Xlength_error("list<T> too long");
    lVar16 = extraout_RAX;
    uVar25 = extraout_XMM0_Da_03;
  }
  puVar20[6] = lVar16 + 1;
  *(longlong *)(lVar14 + 8) = lVar10;
  **(longlong **)(lVar10 + 8) = lVar10;
  cVar4 = *(char *)((longlong)local_2e8[1] + 0x19);
  puVar8 = (undefined8 *)local_2e8[1];
  puVar20 = local_2e8;
  while (puVar19 = puVar8, cVar4 == '\0') {
    if (*(int *)(puVar19 + 4) < local_2ec) {
      puVar8 = (undefined8 *)puVar19[2];
      puVar19 = puVar20;
    }
    else {
      puVar8 = (undefined8 *)*puVar19;
    }
    cVar4 = *(char *)((longlong)puVar8 + 0x19);
    puVar20 = puVar19;
  }
  if ((puVar20 == local_2e8) || (local_2ec < *(int *)(puVar20 + 4))) {
    local_1b8 = &local_2ec;
    local_318 = (longlong **)FUN_180085750(&local_2e8,local_2e8,&local_1b8);
    uVar25 = FUN_180085790(&local_2e8,&local_170,puVar20,local_318 + 4);
    puVar20 = local_170;
  }
  if (plStack_2a8 != (longlong *)0x0) {
    LOCK();
    *(int *)(plStack_2a8 + 1) = (int)plStack_2a8[1] + 1;
    UNLOCK();
  }
  plVar9 = (longlong *)puVar20[6];
  puVar20[6] = plStack_2a8;
  puVar20[5] = local_2b0;
  local_130 = plVar9;
  if (plVar9 != (longlong *)0x0) {
    LOCK();
    plVar3 = plVar9 + 1;
    lVar14 = *plVar3;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)lVar14 == 1) {
      uVar25 = (**(code **)*plVar9)(plVar9);
      LOCK();
      piVar12 = (int *)((longlong)plVar9 + 0xc);
      iVar1 = *piVar12;
      *piVar12 = *piVar12 + -1;
      UNLOCK();
      if (iVar1 == 1) {
        uVar25 = (**(code **)(*local_130 + 8))();
      }
    }
  }
  plVar23 = (longlong *)*plVar23;
  goto LAB_1800e9650;
LAB_1800e9d5d:
  if ((DAT_1802b3980 & 1) == 0) {
    DAT_1802b3980 = DAT_1802b3980 | 1;
    FUN_18015adb0();
    atexit(FUN_180202e30);
  }
  FUN_18015b3c0(&DAT_1802b3990);
  plVar9 = (longlong *)FUN_1800eb600(param_1 + 0x18,&local_2f0);
  lVar14 = *plVar9;
  lVar10 = FUN_18001f260(extraout_XMM0_Da_04,lVar14,*(undefined8 *)(lVar14 + 8),&local_2c8);
  lVar16 = plVar9[1];
  uVar25 = extraout_XMM0_Da_05;
  if (lVar16 == 0x7fffffffffffffe) {
    std::_Xlength_error("list<T> too long");
    lVar16 = extraout_RAX_00;
    uVar25 = extraout_XMM0_Da_06;
  }
  plVar9[1] = lVar16 + 1;
  *(longlong *)(lVar14 + 8) = lVar10;
  **(longlong **)(lVar10 + 8) = lVar10;
  cVar4 = *(char *)((longlong)local_2e8[1] + 0x19);
  puVar8 = (undefined8 *)local_2e8[1];
  puVar20 = local_2e8;
  while (puVar19 = puVar8, cVar4 == '\0') {
    if (*(int *)(puVar19 + 4) < local_2f0) {
      puVar8 = (undefined8 *)puVar19[2];
      puVar19 = puVar20;
    }
    else {
      puVar8 = (undefined8 *)*puVar19;
    }
    cVar4 = *(char *)((longlong)puVar8 + 0x19);
    puVar20 = puVar19;
  }
  if ((puVar20 == local_2e8) || (local_2f0 < *(int *)(puVar20 + 4))) {
    local_1a8 = &local_2f0;
    local_318 = (longlong **)FUN_180085750(&local_2e8,local_2e8,&local_1a8);
    uVar25 = FUN_180085790(&local_2e8,&local_1f0,puVar20,local_318 + 4);
    puVar20 = local_1f0;
  }
  if (plStack_2c0 != (longlong *)0x0) {
    LOCK();
    *(int *)(plStack_2c0 + 1) = (int)plStack_2c0[1] + 1;
    UNLOCK();
  }
  plVar9 = (longlong *)puVar20[6];
  puVar20[6] = plStack_2c0;
  puVar20[5] = local_2c8;
  local_110 = plVar9;
  if (plVar9 != (longlong *)0x0) {
    LOCK();
    plVar3 = plVar9 + 1;
    lVar14 = *plVar3;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)lVar14 == 1) {
      uVar25 = (**(code **)*plVar9)(plVar9);
      LOCK();
      piVar12 = (int *)((longlong)plVar9 + 0xc);
      iVar1 = *piVar12;
      *piVar12 = *piVar12 + -1;
      UNLOCK();
      if (iVar1 == 1) {
        uVar25 = (**(code **)(*local_110 + 8))();
      }
    }
  }
  plVar9 = plStack_2c0;
  cVar4 = *(char *)((longlong)local_2d8[1] + 0x19);
  puVar8 = (undefined8 *)local_2d8[1];
  puVar20 = local_2d8;
  while (puVar19 = puVar8, cVar4 == '\0') {
    if (*(int *)(puVar19 + 4) < local_2f0) {
      puVar8 = (undefined8 *)puVar19[2];
      puVar19 = puVar20;
    }
    else {
      puVar8 = (undefined8 *)*puVar19;
    }
    cVar4 = *(char *)((longlong)puVar8 + 0x19);
    puVar20 = puVar19;
  }
  if ((puVar20 == local_2d8) || (local_2f0 < *(int *)(puVar20 + 4))) {
    local_1d8 = &local_2f0;
    local_318 = (longlong **)FUN_180085750(&local_2d8,local_2d8,&local_1d8);
    uVar25 = FUN_180085790(&local_2d8,&local_1c0,puVar20,local_318 + 4);
    puVar20 = local_1c0;
  }
  if (plVar9 != (longlong *)0x0) {
    LOCK();
    *(int *)(plVar9 + 1) = (int)plVar9[1] + 1;
    UNLOCK();
    plVar9 = plStack_2c0;
  }
  plVar3 = (longlong *)puVar20[6];
  puVar20[6] = plVar9;
  puVar20[5] = local_2c8;
  local_140 = plVar3;
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar9 = plVar3 + 1;
    lVar14 = *plVar9;
    *(int *)plVar9 = (int)*plVar9 + -1;
    UNLOCK();
    if ((int)lVar14 == 1) {
      uVar25 = (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar12 = (int *)((longlong)plVar3 + 0xc);
      iVar1 = *piVar12;
      *piVar12 = *piVar12 + -1;
      UNLOCK();
      if (iVar1 == 1) {
        uVar25 = (**(code **)(*local_140 + 8))();
      }
    }
  }
  plVar23 = (longlong *)*plVar23;
  goto LAB_1800e9bf5;
}

