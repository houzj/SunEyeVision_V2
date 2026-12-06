
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001800d4ad5) */
/* WARNING: Removing unreachable block (ram,0x0001800d4ada) */
/* WARNING: Removing unreachable block (ram,0x0001800d4ae0) */
/* WARNING: Removing unreachable block (ram,0x0001800d4ae9) */
/* WARNING: Removing unreachable block (ram,0x0001800d4b0e) */
/* WARNING: Removing unreachable block (ram,0x0001800d4b18) */
/* WARNING: Removing unreachable block (ram,0x0001800d4b1e) */
/* WARNING: Removing unreachable block (ram,0x0001800d4b2b) */
/* WARNING: Removing unreachable block (ram,0x0001800d4af3) */
/* WARNING: Removing unreachable block (ram,0x0001800d4b00) */
/* WARNING: Removing unreachable block (ram,0x0001800d4b0c) */
/* WARNING: Removing unreachable block (ram,0x0001800d4b2e) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800d4940(longlong param_1)

{
  longlong **pplVar1;
  longlong *plVar2;
  int *piVar3;
  longlong **pplVar4;
  longlong *plVar5;
  bool bVar6;
  ulonglong uVar7;
  longlong *plVar8;
  longlong lVar9;
  char cVar10;
  DWORD DVar11;
  BOOL BVar12;
  int iVar13;
  int iVar14;
  undefined8 *puVar15;
  longlong lVar16;
  longlong *plVar17;
  undefined8 uVar18;
  undefined4 *puVar19;
  longlong *plVar20;
  undefined8 *puVar21;
  longlong *plVar22;
  undefined8 *puVar23;
  undefined8 *puVar24;
  undefined8 **ppuVar25;
  undefined4 uVar26;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar27;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 extraout_XMM0_Da_04;
  undefined4 extraout_XMM0_Da_05;
  undefined4 extraout_XMM0_Da_06;
  undefined1 auStack_198 [32];
  longlong local_178;
  undefined8 local_170;
  longlong *local_168;
  undefined4 local_160;
  longlong *local_158;
  undefined8 local_150;
  longlong *local_148;
  undefined8 local_140;
  undefined4 local_138;
  int local_130 [2];
  longlong local_128;
  undefined8 local_120;
  longlong *plStack_118;
  int local_110;
  undefined4 uStack_10c;
  undefined4 uStack_108;
  undefined4 uStack_104;
  longlong *local_100;
  undefined8 local_f8;
  longlong *local_f0;
  undefined8 *local_e8;
  longlong local_e0;
  int *local_d8;
  undefined8 *local_d0;
  undefined8 *local_c8;
  undefined8 *local_c0;
  undefined8 *local_b8;
  undefined4 local_b0;
  undefined4 uStack_ac;
  undefined4 uStack_a8;
  undefined4 uStack_a4;
  longlong *local_98;
  undefined8 local_90;
  longlong local_88;
  undefined1 local_80 [8];
  longlong local_78;
  longlong local_70;
  undefined1 local_68 [8];
  undefined1 local_60 [16];
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_90 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_198;
  local_128 = param_1;
  local_e0 = param_1;
  do {
    while( true ) {
      DVar11 = WaitForSingleObject(*(HANDLE *)(param_1 + 8),0);
      if (((DVar11 & 0xffffff7f) == 0) ||
         ((DVar11 != 0x102 && (DVar11 = GetLastError(), DVar11 == 0)))) {
        return;
      }
      DVar11 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x10),0xffffffff);
      uVar27 = extraout_XMM0_Da;
      if (((DVar11 != 0) && (DVar11 != 0x80)) && (DVar11 != 0x102)) {
        GetLastError();
        uVar27 = extraout_XMM0_Da_00;
      }
      local_140 = 0;
      local_148 = (longlong *)FUN_18001f150(uVar27,0,0);
      local_158 = (longlong *)0x0;
      local_150 = 0;
      local_158 = (longlong *)FUN_1800704c0();
      local_78 = param_1;
      FUN_1801e5810(param_1);
      if ((*(longlong *)(param_1 + 0x58) != 0) || (*(longlong *)(param_1 + 0x88) != 0)) break;
      BVar12 = ResetEvent(*(HANDLE *)(param_1 + 0x10));
      if (BVar12 == 0) {
        GetLastError();
      }
      FUN_1801e5770(param_1);
      cVar10 = *(char *)(local_158[1] + 0x19);
      plVar22 = (longlong *)local_158[1];
      while (cVar10 == '\0') {
        FUN_18006e740(&local_158);
        plVar20 = (longlong *)*plVar22;
        if (0xf < (ulonglong)plVar22[9]) {
          operator_delete((void *)plVar22[6]);
        }
        plVar22[9] = 0xf;
        plVar22[8] = 0;
        *(undefined1 *)(plVar22 + 6) = 0;
        operator_delete(plVar22);
        plVar22 = plVar20;
        cVar10 = *(char *)((longlong)plVar20 + 0x19);
      }
      local_158[1] = (longlong)local_158;
      *local_158 = (longlong)local_158;
      local_158[2] = (longlong)local_158;
      local_150 = 0;
      operator_delete(local_158);
      plVar22 = (longlong *)*local_148;
      *local_148 = (longlong)local_148;
      local_148[1] = (longlong)local_148;
      local_140 = 0;
      if (plVar22 != local_148) {
        do {
          plVar20 = (longlong *)*plVar22;
          operator_delete(plVar22);
          plVar22 = plVar20;
        } while (plVar20 != local_148);
      }
      operator_delete(local_148);
    }
    pplVar1 = (longlong **)(param_1 + 0x50);
    if (&local_148 != pplVar1) {
      plVar22 = *pplVar1;
      *pplVar1 = local_148;
      local_140 = *(undefined8 *)(param_1 + 0x58);
      *(undefined8 *)(param_1 + 0x58) = 0;
      local_148 = plVar22;
    }
    pplVar4 = (longlong **)(param_1 + 0x80);
    if (&local_158 != pplVar4) {
      plVar22 = *pplVar4;
      *pplVar4 = local_158;
      uVar18 = *(undefined8 *)(param_1 + 0x88);
      *(undefined8 *)(param_1 + 0x88) = local_150;
      local_158 = plVar22;
      local_150 = uVar18;
    }
    plVar22 = *pplVar1;
    plVar20 = (longlong *)*plVar22;
    *plVar22 = (longlong)plVar22;
    (*pplVar1)[1] = (longlong)*pplVar1;
    *(undefined8 *)(param_1 + 0x58) = 0;
    if (plVar20 != *pplVar1) {
      do {
        plVar22 = (longlong *)*plVar20;
        operator_delete(plVar20);
        plVar20 = plVar22;
      } while (plVar22 != *pplVar1);
    }
    FUN_18006e740(pplVar4,(*pplVar4)[1]);
    (*pplVar4)[1] = (longlong)*pplVar4;
    **pplVar4 = (longlong)*pplVar4;
    (*pplVar4)[2] = (longlong)*pplVar4;
    *(undefined8 *)(param_1 + 0x88) = 0;
    FUN_1801e5770(param_1);
    plVar20 = local_158;
    plVar22 = (longlong *)*local_158;
    lVar9 = param_1;
    lVar16 = local_88;
    while (local_88 = lVar9, plVar22 != plVar20) {
      plVar17 = plVar22 + 6;
      if (0xf < (ulonglong)plVar22[9]) {
        plVar17 = (longlong *)*plVar17;
      }
      if ((code *)PTR_FUN_1802a6260 != (code *)0x0) {
        (*(code *)PTR_FUN_1802a6260)(plVar17,(int)plVar22[8],DAT_1802b2188);
      }
      FUN_1801e5810(param_1);
      puVar15 = *(undefined8 **)(param_1 + 0x90);
      puVar24 = puVar15;
      if (*(char *)((longlong)puVar15[1] + 0x19) == '\0') {
        puVar23 = (undefined8 *)puVar15[1];
        do {
          if ((*(int *)(puVar23 + 4) < (int)plVar22[4]) ||
             ((*(int *)(puVar23 + 4) <= (int)plVar22[4] &&
              ((ulonglong)puVar23[5] < (ulonglong)plVar22[5])))) {
            puVar21 = (undefined8 *)puVar23[2];
          }
          else {
            puVar21 = (undefined8 *)*puVar23;
            puVar24 = puVar23;
          }
          puVar23 = puVar21;
        } while (*(char *)((longlong)puVar21 + 0x19) == '\0');
      }
      if (puVar24 == puVar15) {
LAB_1800d4d10:
        local_e8 = puVar15;
        ppuVar25 = &local_e8;
      }
      else {
        if (((int)plVar22[4] < *(int *)(puVar24 + 4)) ||
           (((int)plVar22[4] <= *(int *)(puVar24 + 4) &&
            ((ulonglong)plVar22[5] < (ulonglong)puVar24[5])))) goto LAB_1800d4d10;
        local_b8 = puVar24;
        ppuVar25 = &local_b8;
      }
      if (*ppuVar25 != puVar15) {
        FUN_18006fef0(param_1 + 0x90,local_80);
      }
      puVar15 = (undefined8 *)FUN_1800d66a0(param_1 + 0x30,plVar22 + 4);
      BVar12 = SetEvent((HANDLE)*puVar15);
      if (BVar12 == 0) {
        GetLastError();
      }
      FUN_1801e5770(param_1);
      lVar9 = local_88;
      lVar16 = local_88;
      if (*(char *)((longlong)plVar22 + 0x19) == '\0') {
        plVar17 = (longlong *)plVar22[2];
        if (*(char *)((longlong)plVar17 + 0x19) == '\0') {
          cVar10 = *(char *)(*plVar17 + 0x19);
          plVar22 = plVar17;
          plVar17 = (longlong *)*plVar17;
          while (cVar10 == '\0') {
            cVar10 = *(char *)(*plVar17 + 0x19);
            plVar22 = plVar17;
            plVar17 = (longlong *)*plVar17;
          }
        }
        else {
          cVar10 = *(char *)(plVar22[1] + 0x19);
          plVar8 = (longlong *)plVar22[1];
          plVar17 = plVar22;
          while ((plVar22 = plVar8, cVar10 == '\0' && (plVar17 == (longlong *)plVar22[2]))) {
            cVar10 = *(char *)(plVar22[1] + 0x19);
            plVar8 = (longlong *)plVar22[1];
            plVar17 = plVar22;
          }
        }
      }
    }
    local_88 = lVar16;
    (**(code **)(*(longlong *)(param_1 + 0xa0) + 0x30))();
    plVar20 = local_148;
    local_f8 = 0;
    local_138 = 0;
    uVar27 = 0;
    local_120 = 0;
    plStack_118 = (longlong *)0x0;
    plVar22 = (longlong *)*local_148;
    local_f0 = local_148;
    for (; local_100 = plVar22, plVar22 != plVar20; plVar22 = (longlong *)*plVar22) {
      uVar7 = plVar22[2];
      plVar8 = (longlong *)plVar22[3];
      iVar14 = (int)uVar7;
      local_130[0] = iVar14;
      lVar16 = FUN_18008e7e0(plVar8);
      plVar17 = (longlong *)(lVar16 + 0x60);
      puVar15 = (undefined8 *)*plVar17;
      cVar10 = *(char *)((longlong)puVar15[1] + 0x19);
      puVar24 = puVar15;
      puVar23 = (undefined8 *)puVar15[1];
      while (cVar10 == '\0') {
        if (*(int *)(puVar23 + 4) < local_130[0]) {
          puVar21 = (undefined8 *)puVar23[2];
          puVar23 = puVar24;
        }
        else {
          puVar21 = (undefined8 *)*puVar23;
        }
        puVar24 = puVar23;
        puVar23 = puVar21;
        cVar10 = *(char *)((longlong)puVar21 + 0x19);
      }
      if ((puVar24 == puVar15) ||
         (uVar27 = extraout_XMM0_Da_01, local_130[0] < *(int *)(puVar24 + 4))) {
        local_d8 = local_130;
        local_178 = FUN_1800d1320(plVar17,local_130[0],&local_d8);
        uVar27 = FUN_1800d13a0(plVar17,&local_c8,puVar24,local_178 + 0x20);
        puVar24 = local_c8;
      }
      plVar17 = plStack_118;
      if (puVar24[6] == 0) {
        iVar13 = -0x1ffffffd;
        uVar26 = local_138;
      }
      else {
        lVar16 = *(longlong *)puVar24[5];
        local_f8 = *(undefined8 *)(lVar16 + 0x30);
        uVar26 = *(undefined4 *)(lVar16 + 0x20);
        plVar5 = *(longlong **)(lVar16 + 0x18);
        local_120 = *(undefined8 *)(lVar16 + 0x10);
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
          UNLOCK();
        }
        local_98 = plStack_118;
        local_138 = uVar26;
        if (plStack_118 != (longlong *)0x0) {
          LOCK();
          plVar2 = plStack_118 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            puVar15 = (undefined8 *)*plStack_118;
            plStack_118 = plVar5;
            uVar27 = (*(code *)*puVar15)(plVar17);
            LOCK();
            piVar3 = (int *)((longlong)plVar17 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            plVar5 = plStack_118;
            if (*piVar3 == 0) {
              uVar27 = (**(code **)(*local_98 + 8))();
              plVar5 = plStack_118;
            }
          }
        }
        plStack_118 = plVar5;
        iVar13 = 0;
      }
      if (iVar13 == 0) {
        local_170 = local_120;
        local_178 = CONCAT44(local_178._4_4_,uVar26);
        iVar13 = FUN_1800d60b0(uVar27,local_128 + 0xa0,uVar7 & 0xffffffff,local_f8);
        uVar27 = extraout_XMM0_Da_02;
        if (iVar13 == 0) {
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
            uVar27 = extraout_XMM0_Da_04;
          }
          plVar17 = DAT_1802b2240;
          lVar16 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar16 == 0) {
            if (plVar17 != (longlong *)0x0) {
              LOCK();
              plVar8 = plVar17 + 1;
              *(int *)plVar8 = (int)*plVar8 + -1;
              UNLOCK();
              if ((int)*plVar8 == 0) {
                uVar27 = (**(code **)*plVar17)(plVar17);
                LOCK();
                piVar3 = (int *)((longlong)plVar17 + 0xc);
                *piVar3 = *piVar3 + -1;
                UNLOCK();
                if (*piVar3 == 0) {
                  uVar27 = (**(code **)(*plVar17 + 8))(plVar17);
                }
              }
            }
          }
          else {
            iVar13 = *(int *)(lVar16 + 0x40);
            if (plVar17 != (longlong *)0x0) {
              LOCK();
              plVar5 = plVar17 + 1;
              *(int *)plVar5 = (int)*plVar5 + -1;
              UNLOCK();
              if ((int)*plVar5 == 0) {
                uVar27 = (**(code **)*plVar17)(plVar17);
                LOCK();
                piVar3 = (int *)((longlong)plVar17 + 0xc);
                *piVar3 = *piVar3 + -1;
                UNLOCK();
                if (*piVar3 == 0) {
                  uVar27 = (**(code **)(*plVar17 + 8))(plVar17);
                }
              }
            }
            if (iVar13 < 2) {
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
              local_160 = local_138;
              local_170 = CONCAT44(local_170._4_4_,iVar14);
              local_178 = CONCAT44(local_178._4_4_,0x195);
              local_168 = plVar8;
              uVar27 = FUN_180015b40(&DAT_1802b2230,1,
                                     "[%s@%d] Call user result callback, module id=%d, cache=%d, PB data size=%d"
                                     ,"CModuleRstDispatcher::DoBatchDispatchWork");
            }
          }
        }
        else {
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
            uVar27 = extraout_XMM0_Da_03;
          }
          plVar17 = DAT_1802b2240;
          lVar16 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar16 == 0) {
            if (plVar17 != (longlong *)0x0) {
              LOCK();
              plVar8 = plVar17 + 1;
              *(int *)plVar8 = (int)*plVar8 + -1;
              UNLOCK();
              if ((int)*plVar8 == 0) {
                uVar27 = (**(code **)*plVar17)(plVar17);
                LOCK();
                piVar3 = (int *)((longlong)plVar17 + 0xc);
                *piVar3 = *piVar3 + -1;
                UNLOCK();
                if (*piVar3 == 0) {
                  uVar27 = (**(code **)(*plVar17 + 8))(plVar17);
                }
              }
            }
          }
          else {
            iVar14 = *(int *)(lVar16 + 0x40);
            if (plVar17 != (longlong *)0x0) {
              LOCK();
              plVar8 = plVar17 + 1;
              *(int *)plVar8 = (int)*plVar8 + -1;
              UNLOCK();
              if ((int)*plVar8 == 0) {
                uVar27 = (**(code **)*plVar17)(plVar17);
                LOCK();
                piVar3 = (int *)((longlong)plVar17 + 0xc);
                *piVar3 = *piVar3 + -1;
                UNLOCK();
                if (*piVar3 == 0) {
                  uVar27 = (**(code **)(*plVar17 + 8))(plVar17);
                }
              }
            }
            if (iVar14 < 5) {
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
              local_178 = CONCAT44(local_178._4_4_,0x192);
              uVar27 = FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] AddPbData2Pack fail.",
                                     "CModuleRstDispatcher::DoBatchDispatchWork");
            }
          }
        }
      }
      else {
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
          uVar27 = extraout_XMM0_Da_05;
        }
        plVar17 = DAT_1802b2240;
        lVar16 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar16 == 0) {
          if (plVar17 != (longlong *)0x0) {
            LOCK();
            plVar8 = plVar17 + 1;
            *(int *)plVar8 = (int)*plVar8 + -1;
            UNLOCK();
            if ((int)*plVar8 == 0) {
              uVar27 = (**(code **)*plVar17)(plVar17);
              LOCK();
              piVar3 = (int *)((longlong)plVar17 + 0xc);
              *piVar3 = *piVar3 + -1;
              UNLOCK();
              if (*piVar3 == 0) {
                uVar27 = (**(code **)(*plVar17 + 8))(plVar17);
              }
            }
          }
          bVar6 = false;
        }
        else {
          bVar6 = *(int *)(lVar16 + 0x40) < 5;
          if (plVar17 != (longlong *)0x0) {
            LOCK();
            plVar8 = plVar17 + 1;
            *(int *)plVar8 = (int)*plVar8 + -1;
            UNLOCK();
            if ((int)*plVar8 == 0) {
              uVar27 = (**(code **)*plVar17)(plVar17);
              LOCK();
              piVar3 = (int *)((longlong)plVar17 + 0xc);
              *piVar3 = *piVar3 + -1;
              UNLOCK();
              if (*piVar3 == 0) {
                uVar27 = (**(code **)(*plVar17 + 8))(plVar17);
              }
            }
          }
        }
        if (bVar6) {
          plVar17 = (longlong *)FUN_18008f870(local_50,iVar13);
          if (0xf < (ulonglong)plVar17[3]) {
            plVar17 = (longlong *)*plVar17;
          }
          uVar18 = FUN_18001db50();
          local_170 = CONCAT44(local_170._4_4_,iVar14);
          local_178 = CONCAT44(local_178._4_4_,0x199);
          local_168 = plVar17;
          uVar27 = FUN_180015b40(uVar18,4,
                                 "[%s@%d] Get result data failed, module id=%d, error code=%s",
                                 "CModuleRstDispatcher::DoBatchDispatchWork");
          if (0xf < local_38) {
            operator_delete(local_50[0]);
            uVar27 = extraout_XMM0_Da_06;
          }
        }
      }
      param_1 = local_128;
    }
    iVar14 = FUN_1800d63a0(uVar27,param_1 + 0xa0,param_1 + 0xd0,param_1 + 0xe0);
    if ((iVar14 != 0) && (cVar10 = FUN_18001dbc0(4), cVar10 != '\0')) {
      uVar18 = FUN_18001db50();
      local_170 = CONCAT44(local_170._4_4_,iVar14);
      local_178 = CONCAT44(local_178._4_4_,0x1a6);
      FUN_180015b40(uVar18,4,"[%s@%d] Report pb result fail, return[%x]",
                    "CModuleRstDispatcher::DoBatchDispatchWork");
    }
    local_70 = param_1;
    FUN_1801e5810(param_1);
    plVar22 = (longlong *)*local_148;
    if (plVar22 != local_148) {
      do {
        local_110 = (int)plVar22[2];
        uStack_10c = *(undefined4 *)((longlong)plVar22 + 0x14);
        uStack_108 = (undefined4)plVar22[3];
        uStack_104 = *(undefined4 *)((longlong)plVar22 + 0x1c);
        puVar19 = (undefined4 *)FUN_1800d68d0(param_1 + 0x70,&local_110);
        local_b0 = *puVar19;
        uStack_ac = puVar19[1];
        uStack_a8 = puVar19[2];
        uStack_a4 = puVar19[3];
        plVar20 = (longlong *)FUN_1800d6810(param_1 + 0x60,&local_b0);
        puVar15 = (undefined8 *)*plVar20;
        cVar10 = *(char *)((longlong)puVar15[1] + 0x19);
        puVar24 = puVar15;
        puVar23 = (undefined8 *)puVar15[1];
        while (cVar10 == '\0') {
          if ((*(int *)(puVar23 + 4) < local_110) ||
             ((*(int *)(puVar23 + 4) <= local_110 &&
              ((ulonglong)puVar23[5] < CONCAT44(uStack_104,uStack_108))))) {
            puVar21 = (undefined8 *)puVar23[2];
          }
          else {
            puVar21 = (undefined8 *)*puVar23;
            puVar24 = puVar23;
          }
          puVar23 = puVar21;
          cVar10 = *(char *)((longlong)puVar21 + 0x19);
        }
        if (((puVar24 == puVar15) || (local_110 < *(int *)(puVar24 + 4))) ||
           ((local_110 <= *(int *)(puVar24 + 4) &&
            (CONCAT44(uStack_104,uStack_108) < (ulonglong)puVar24[5])))) {
          local_d0 = puVar15;
          ppuVar25 = &local_d0;
        }
        else {
          local_c0 = puVar24;
          ppuVar25 = &local_c0;
        }
        if (*ppuVar25 != puVar15) {
          FUN_18006fef0(plVar20,local_60);
        }
        if (plVar20[1] == 0) {
          puVar15 = (undefined8 *)FUN_1800d66a0(param_1 + 0x30,&local_b0);
          BVar12 = SetEvent((HANDLE)*puVar15);
          if (BVar12 == 0) {
            GetLastError();
          }
        }
        puVar15 = (undefined8 *)FUN_1800d66a0(param_1 + 0x20,&local_110);
        BVar12 = SetEvent((HANDLE)*puVar15);
        if (BVar12 == 0) {
          GetLastError();
        }
        cVar10 = FUN_18001dbc0(2);
        if (cVar10 != '\0') {
          uVar18 = FUN_18001db50();
          local_170 = CONCAT44(local_170._4_4_,local_110);
          local_178 = CONCAT44(local_178._4_4_,0x1c1);
          FUN_180015b40(uVar18,2,"[%s@%d] Report result finish, module id=%d",
                        "CModuleRstDispatcher::DoBatchDispatchWork");
        }
        plVar22 = (longlong *)*plVar22;
      } while (plVar22 != local_148);
    }
    FUN_1801e5770(param_1);
    plVar22 = plStack_118;
    if (plStack_118 != (longlong *)0x0) {
      LOCK();
      plVar20 = plStack_118 + 1;
      *(int *)plVar20 = (int)*plVar20 + -1;
      UNLOCK();
      if ((int)*plVar20 == 0) {
        (**(code **)*plStack_118)(plStack_118);
        LOCK();
        piVar3 = (int *)((longlong)plVar22 + 0xc);
        *piVar3 = *piVar3 + -1;
        UNLOCK();
        if (*piVar3 == 0) {
          (**(code **)(*plStack_118 + 8))();
        }
      }
    }
    FUN_18006ed20(&local_158,local_68,*local_158,local_158);
    operator_delete(local_158);
    plVar22 = (longlong *)*local_148;
    *local_148 = (longlong)local_148;
    local_148[1] = (longlong)local_148;
    local_140 = 0;
    if (plVar22 != local_148) {
      do {
        plVar20 = (longlong *)*plVar22;
        operator_delete(plVar22);
        plVar22 = plVar20;
      } while (plVar20 != local_148);
    }
    operator_delete(local_148);
  } while( true );
}

