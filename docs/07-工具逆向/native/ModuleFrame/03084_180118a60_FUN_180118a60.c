
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180118a60(longlong param_1)

{
  int *piVar1;
  uint *puVar2;
  int iVar3;
  char cVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  code *pcVar9;
  double dVar10;
  double dVar11;
  bool bVar12;
  longlong *plVar13;
  BOOL BVar14;
  longlong *plVar15;
  longlong lVar16;
  undefined8 **ppuVar17;
  longlong *plVar18;
  longlong lVar19;
  undefined8 *puVar20;
  undefined8 *puVar21;
  undefined8 *puVar22;
  undefined8 *puVar23;
  longlong *plVar24;
  undefined8 *puVar25;
  undefined8 *puVar26;
  undefined8 *puVar27;
  undefined4 uVar28;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  int local_res10 [2];
  int local_res18 [2];
  longlong *local_res20;
  longlong *plStack_150;
  longlong local_148;
  longlong *plStack_140;
  longlong local_138;
  longlong *plStack_130;
  undefined8 *local_128;
  undefined8 *local_120;
  int *local_118;
  undefined8 *local_110;
  undefined8 *local_108;
  undefined8 *local_100;
  LARGE_INTEGER local_f8;
  undefined8 *local_f0;
  LARGE_INTEGER local_e8;
  LARGE_INTEGER local_e0;
  uint *local_d8;
  int *local_d0;
  undefined8 *local_c8;
  uint *local_c0;
  undefined8 *local_b8;
  LARGE_INTEGER local_b0;
  uint *local_a8;
  undefined8 *local_a0;
  undefined8 local_98;
  undefined1 local_90 [8];
  longlong *local_88;
  undefined1 local_80 [8];
  longlong *local_78;
  
  local_98 = 0xfffffffffffffffe;
  BVar14 = QueryPerformanceFrequency(&local_b0);
  dVar11 = 0.0;
  if ((BVar14 != 0) && (BVar14 = QueryPerformanceCounter(&local_e0), dVar11 = 0.0, BVar14 != 0)) {
    dVar11 = ((double)local_e0.QuadPart / (double)local_b0.QuadPart) * DAT_18023a738;
  }
  plVar18 = (longlong *)(param_1 + 0x90);
  local_res20 = plVar18;
  FUN_1800b3990(plVar18,*(undefined8 *)(*plVar18 + 8));
  *(longlong *)(*plVar18 + 8) = *plVar18;
  *(longlong *)*plVar18 = *plVar18;
  *(longlong *)(*plVar18 + 0x10) = *plVar18;
  *(undefined8 *)(param_1 + 0x98) = 0;
  uVar28 = 0;
  plStack_150 = (longlong *)0x0;
  puVar5 = *(undefined8 **)(param_1 + 0x80);
  puVar27 = (undefined8 *)*puVar5;
  while (puVar27 != puVar5) {
    plVar15 = (longlong *)FUN_18010ab20(param_1,local_90,*(undefined4 *)((longlong)puVar27 + 0x1c));
    uVar28 = 0;
    local_138 = 0;
    if (&local_138 == plVar15) {
      plVar24 = (longlong *)0x0;
    }
    else {
      plVar24 = (longlong *)plVar15[1];
      plVar15[1] = 0;
      local_138 = *plVar15;
      *plVar15 = 0;
    }
    plStack_130 = plStack_150;
    if (plStack_150 != (longlong *)0x0) {
      LOCK();
      plVar15 = plStack_150 + 1;
      *(int *)plVar15 = (int)*plVar15 + -1;
      UNLOCK();
      if ((int)*plVar15 == 0) {
        uVar28 = (**(code **)*plStack_150)(plStack_150);
        LOCK();
        piVar1 = (int *)((longlong)plStack_150 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          uVar28 = (**(code **)(*plStack_130 + 8))();
        }
      }
    }
    plVar15 = local_88;
    if (local_88 != (longlong *)0x0) {
      LOCK();
      plVar6 = local_88 + 1;
      *(int *)plVar6 = (int)*plVar6 + -1;
      UNLOCK();
      if ((int)*plVar6 == 0) {
        uVar28 = (**(code **)*local_88)(local_88);
        LOCK();
        piVar1 = (int *)((longlong)plVar15 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          uVar28 = (**(code **)(*plVar15 + 8))(plVar15);
        }
      }
    }
    if ((local_138 != 0) && (*(int *)(local_138 + 0x30) == 5)) {
      plVar15 = (longlong *)FUN_18011b290(plVar18,(longlong)puVar27 + 0x1c);
      lVar19 = *plVar15;
      lVar16 = FUN_18011ca20(extraout_XMM0_Da,lVar19,*(undefined8 *)(lVar19 + 8),puVar27 + 4);
      if (plVar15[1] == 0xaaaaaaaaaaaaaa9) {
        std::_Xlength_error("list<T> too long");
        pcVar9 = (code *)swi(3);
        (*pcVar9)();
        return;
      }
      plVar15[1] = plVar15[1] + 1;
      *(longlong *)(lVar19 + 8) = lVar16;
      **(longlong **)(lVar16 + 8) = lVar16;
      uVar28 = extraout_XMM0_Da_00;
    }
    plStack_150 = plVar24;
    if (*(char *)((longlong)puVar27 + 0x19) == '\0') {
      puVar26 = (undefined8 *)puVar27[2];
      if (*(char *)((longlong)puVar26 + 0x19) == '\0') {
        cVar4 = *(char *)((longlong)*puVar26 + 0x19);
        puVar27 = puVar26;
        puVar26 = (undefined8 *)*puVar26;
        while (cVar4 == '\0') {
          cVar4 = *(char *)((longlong)*puVar26 + 0x19);
          puVar27 = puVar26;
          puVar26 = (undefined8 *)*puVar26;
        }
      }
      else {
        cVar4 = *(char *)((longlong)puVar27[1] + 0x19);
        puVar25 = (undefined8 *)puVar27[1];
        puVar26 = puVar27;
        while ((puVar27 = puVar25, cVar4 == '\0' && (puVar26 == (undefined8 *)puVar27[2]))) {
          cVar4 = *(char *)((longlong)puVar27[1] + 0x19);
          puVar25 = (undefined8 *)puVar27[1];
          puVar26 = puVar27;
        }
      }
    }
  }
  do {
    bVar12 = false;
    plVar15 = (longlong *)*plVar18;
    plVar24 = (longlong *)*plVar15;
    if (plVar24 == plVar15) break;
    do {
      lVar19 = *(longlong *)(plVar24[5] + 8);
      puVar5 = (undefined8 *)*plVar18;
      puVar27 = puVar5;
      if (*(char *)((longlong)puVar5[1] + 0x19) == '\0') {
        puVar26 = (undefined8 *)puVar5[1];
        do {
          if (*(int *)(puVar26 + 4) < *(int *)(lVar19 + 0x10)) {
            puVar25 = (undefined8 *)puVar26[2];
          }
          else {
            puVar25 = (undefined8 *)*puVar26;
            puVar27 = puVar26;
          }
          puVar26 = puVar25;
        } while (*(char *)((longlong)puVar25 + 0x19) == '\0');
      }
      if ((puVar27 == puVar5) || (*(int *)(lVar19 + 0x10) < *(int *)(puVar27 + 4))) {
        local_b8 = puVar5;
        ppuVar17 = &local_b8;
      }
      else {
        local_a0 = puVar27;
        ppuVar17 = &local_a0;
      }
      if (*ppuVar17 != (undefined8 *)*plVar18) {
        bVar12 = true;
        uVar28 = FUN_18011c8f0(plVar24 + 5,plVar24[5],*(undefined8 *)(*ppuVar17)[5]);
      }
      if (*(char *)((longlong)plVar24 + 0x19) == '\0') {
        plVar6 = (longlong *)plVar24[2];
        if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
          cVar4 = *(char *)(*plVar6 + 0x19);
          plVar24 = plVar6;
          plVar6 = (longlong *)*plVar6;
          while (cVar4 == '\0') {
            cVar4 = *(char *)(*plVar6 + 0x19);
            plVar24 = plVar6;
            plVar6 = (longlong *)*plVar6;
          }
        }
        else {
          cVar4 = *(char *)(plVar24[1] + 0x19);
          plVar13 = (longlong *)plVar24[1];
          plVar6 = plVar24;
          while ((plVar24 = plVar13, cVar4 == '\0' && (plVar6 == (longlong *)plVar24[2]))) {
            cVar4 = *(char *)(plVar24[1] + 0x19);
            plVar13 = (longlong *)plVar24[1];
            plVar6 = plVar24;
          }
        }
      }
    } while (plVar24 != plVar15);
  } while (bVar12);
  puVar5 = *(undefined8 **)(param_1 + 0x80);
  puVar27 = (undefined8 *)*puVar5;
  while (puVar27 != puVar5) {
    puVar2 = (uint *)((longlong)puVar27 + 0x1c);
    plVar18 = (longlong *)FUN_18010ab20(param_1,local_80);
    uVar28 = 0;
    local_148 = 0;
    if (&local_148 == plVar18) {
      plVar15 = (longlong *)0x0;
    }
    else {
      plVar15 = (longlong *)plVar18[1];
      plVar18[1] = 0;
      local_148 = *plVar18;
      *plVar18 = 0;
    }
    plStack_140 = plStack_150;
    if (plStack_150 != (longlong *)0x0) {
      LOCK();
      plVar18 = plStack_150 + 1;
      lVar19 = *plVar18;
      *(int *)plVar18 = (int)*plVar18 + -1;
      UNLOCK();
      if ((int)lVar19 == 1) {
        uVar28 = (**(code **)*plStack_150)(plStack_150);
        LOCK();
        piVar1 = (int *)((longlong)plStack_150 + 0xc);
        iVar3 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          uVar28 = (**(code **)(*plStack_140 + 8))();
        }
      }
    }
    plVar18 = local_78;
    if (local_78 != (longlong *)0x0) {
      LOCK();
      plVar24 = local_78 + 1;
      lVar19 = *plVar24;
      *(int *)plVar24 = (int)*plVar24 + -1;
      UNLOCK();
      if ((int)lVar19 == 1) {
        uVar28 = (**(code **)*local_78)(local_78);
        LOCK();
        piVar1 = (int *)((longlong)plVar18 + 0xc);
        iVar3 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          uVar28 = (**(code **)(*plVar18 + 8))(plVar18);
        }
      }
    }
    plVar18 = local_res20;
    if ((local_148 != 0) && (*(int *)(local_148 + 0x30) == 3)) {
      puVar26 = (undefined8 *)*local_res20;
      puVar25 = puVar26;
      if (*(char *)((longlong)puVar26[1] + 0x19) == '\0') {
        puVar20 = (undefined8 *)puVar26[1];
        do {
          if (*(int *)(puVar20 + 4) < (int)*puVar2) {
            puVar22 = (undefined8 *)puVar20[2];
          }
          else {
            puVar22 = (undefined8 *)*puVar20;
            puVar25 = puVar20;
          }
          puVar20 = puVar22;
        } while (*(char *)((longlong)puVar22 + 0x19) == '\0');
      }
      if ((puVar25 == puVar26) || ((int)*puVar2 < *(int *)(puVar25 + 4))) {
        local_c0 = puVar2;
        lVar19 = FUN_18011c9a0(local_res20);
        uVar28 = FUN_1800b24c0(plVar18,&local_110,puVar25,lVar19 + 0x20,lVar19);
        puVar25 = local_110;
      }
      lVar19 = puVar25[5];
      lVar16 = FUN_18011ca20(uVar28,lVar19,*(undefined8 *)(lVar19 + 8),puVar27 + 4);
      if (puVar25[6] == 0xaaaaaaaaaaaaaa9) {
        std::_Xlength_error("list<T> too long");
        pcVar9 = (code *)swi(3);
        (*pcVar9)();
        return;
      }
      puVar25[6] = puVar25[6] + 1;
      *(longlong *)(lVar19 + 8) = lVar16;
      **(longlong **)(lVar16 + 8) = lVar16;
      puVar26 = (undefined8 *)*plVar18;
      puVar25 = puVar26;
      if (*(char *)((longlong)puVar26[1] + 0x19) == '\0') {
        puVar20 = (undefined8 *)puVar26[1];
        do {
          if (*(int *)(puVar20 + 4) < *(int *)(puVar27 + 4)) {
            puVar22 = (undefined8 *)puVar20[2];
          }
          else {
            puVar22 = (undefined8 *)*puVar20;
            puVar25 = puVar20;
          }
          puVar20 = puVar22;
        } while (*(char *)((longlong)puVar22 + 0x19) == '\0');
      }
      if ((puVar25 == puVar26) || (*(int *)(puVar27 + 4) < *(int *)(puVar25 + 4))) {
        local_100 = puVar26;
        ppuVar17 = &local_100;
      }
      else {
        local_c8 = puVar25;
        ppuVar17 = &local_c8;
      }
      puVar20 = *ppuVar17;
      uVar28 = extraout_XMM0_Da_01;
      if (puVar20 != puVar26) {
        puVar22 = puVar26;
        if (*(char *)((longlong)puVar26[1] + 0x19) == '\0') {
          puVar25 = (undefined8 *)(ulonglong)*puVar2;
          puVar23 = (undefined8 *)puVar26[1];
          do {
            if (*(int *)(puVar23 + 4) < (int)*puVar2) {
              puVar21 = (undefined8 *)puVar23[2];
            }
            else {
              puVar21 = (undefined8 *)*puVar23;
              puVar22 = puVar23;
            }
            puVar23 = puVar21;
          } while (*(char *)((longlong)puVar21 + 0x19) == '\0');
        }
        if ((puVar22 == puVar26) || ((int)*puVar2 < *(int *)(puVar22 + 4))) {
          local_a8 = puVar2;
          lVar19 = FUN_18011c9a0(plVar18,puVar25,&local_a8);
          FUN_1800b24c0(plVar18,&local_f0,puVar22,lVar19 + 0x20,lVar19);
          puVar22 = local_f0;
        }
        uVar7 = puVar22[5];
        puVar26 = (undefined8 *)puVar20[5];
        uVar8 = *puVar26;
        puVar25 = (undefined8 *)*local_res20;
        puVar20 = puVar25;
        if (*(char *)((longlong)puVar25[1] + 0x19) == '\0') {
          puVar22 = (undefined8 *)puVar25[1];
          do {
            if (*(int *)(puVar22 + 4) < (int)*puVar2) {
              puVar23 = (undefined8 *)puVar22[2];
            }
            else {
              puVar23 = (undefined8 *)*puVar22;
              puVar20 = puVar22;
            }
            puVar22 = puVar23;
          } while (*(char *)((longlong)puVar23 + 0x19) == '\0');
        }
        if ((puVar20 == puVar25) || ((int)*puVar2 < *(int *)(puVar20 + 4))) {
          local_d8 = puVar2;
          lVar19 = FUN_18011c9a0(local_res20,local_res20,&local_d8);
          FUN_1800b24c0(local_res20,&local_128,puVar20,lVar19 + 0x20,lVar19);
          puVar20 = local_128;
        }
        uVar28 = FUN_18011c8f0(puVar20 + 5,uVar7,uVar8,puVar26);
      }
    }
    plVar18 = local_res20;
    plStack_150 = plVar15;
    if (*(char *)((longlong)puVar27 + 0x19) == '\0') {
      puVar26 = (undefined8 *)puVar27[2];
      if (*(char *)((longlong)puVar26 + 0x19) == '\0') {
        cVar4 = *(char *)((longlong)*puVar26 + 0x19);
        puVar27 = puVar26;
        puVar26 = (undefined8 *)*puVar26;
        while (cVar4 == '\0') {
          cVar4 = *(char *)((longlong)*puVar26 + 0x19);
          puVar27 = puVar26;
          puVar26 = (undefined8 *)*puVar26;
        }
      }
      else {
        cVar4 = *(char *)((longlong)puVar27[1] + 0x19);
        puVar25 = (undefined8 *)puVar27[1];
        puVar26 = puVar27;
        while ((puVar27 = puVar25, cVar4 == '\0' && (puVar26 == (undefined8 *)puVar27[2]))) {
          cVar4 = *(char *)((longlong)puVar27[1] + 0x19);
          puVar25 = (undefined8 *)puVar27[1];
          puVar26 = puVar27;
        }
      }
    }
  }
  puVar5 = *(undefined8 **)(param_1 + 0x10);
  puVar27 = (undefined8 *)*puVar5;
  while (puVar27 != puVar5) {
    puVar26 = (undefined8 *)puVar27[5];
    puVar25 = (undefined8 *)*puVar26;
    while (puVar25 != puVar26) {
      local_res10[0] = *(int *)((longlong)puVar25 + 0x1c);
      puVar20 = (undefined8 *)*plVar18;
      cVar4 = *(char *)((longlong)puVar20[1] + 0x19);
      puVar22 = puVar20;
      puVar23 = (undefined8 *)puVar20[1];
      while (cVar4 == '\0') {
        if (*(int *)(puVar23 + 4) < local_res10[0]) {
          puVar21 = (undefined8 *)puVar23[2];
          puVar23 = puVar22;
        }
        else {
          puVar21 = (undefined8 *)*puVar23;
        }
        puVar22 = puVar23;
        puVar23 = puVar21;
        cVar4 = *(char *)((longlong)puVar21 + 0x19);
      }
      if ((puVar22 == puVar20) || (local_res10[0] < *(int *)(puVar22 + 4))) {
        local_d0 = local_res10;
        lVar19 = FUN_18011c9a0(plVar18,local_res10[0],&local_d0);
        uVar28 = FUN_1800b24c0(plVar18,&local_120,puVar22,lVar19 + 0x20,lVar19);
        puVar22 = local_120;
      }
      lVar19 = puVar22[5];
      lVar16 = FUN_18011ca20(uVar28,lVar19,*(undefined8 *)(lVar19 + 8),puVar27 + 4);
      if (puVar22[6] == 0xaaaaaaaaaaaaaa9) {
        std::_Xlength_error("list<T> too long");
        pcVar9 = (code *)swi(3);
        (*pcVar9)();
        return;
      }
      puVar22[6] = puVar22[6] + 1;
      *(longlong *)(lVar19 + 8) = lVar16;
      **(longlong **)(lVar16 + 8) = lVar16;
      plVar18 = local_res20;
      uVar28 = extraout_XMM0_Da_02;
      if (*(char *)((longlong)puVar25 + 0x19) == '\0') {
        puVar20 = (undefined8 *)puVar25[2];
        if (*(char *)((longlong)puVar20 + 0x19) == '\0') {
          cVar4 = *(char *)((longlong)*puVar20 + 0x19);
          puVar25 = puVar20;
          puVar20 = (undefined8 *)*puVar20;
          while (cVar4 == '\0') {
            cVar4 = *(char *)((longlong)*puVar20 + 0x19);
            puVar25 = puVar20;
            puVar20 = (undefined8 *)*puVar20;
          }
        }
        else {
          cVar4 = *(char *)((longlong)puVar25[1] + 0x19);
          puVar22 = (undefined8 *)puVar25[1];
          puVar20 = puVar25;
          while ((puVar25 = puVar22, cVar4 == '\0' && (puVar20 == (undefined8 *)puVar25[2]))) {
            cVar4 = *(char *)((longlong)puVar25[1] + 0x19);
            puVar22 = (undefined8 *)puVar25[1];
            puVar20 = puVar25;
          }
        }
      }
    }
    plVar18 = local_res20;
    if (*(char *)((longlong)puVar27 + 0x19) == '\0') {
      puVar26 = (undefined8 *)puVar27[2];
      if (*(char *)((longlong)puVar26 + 0x19) == '\0') {
        cVar4 = *(char *)((longlong)*puVar26 + 0x19);
        puVar27 = puVar26;
        puVar26 = (undefined8 *)*puVar26;
        while (cVar4 == '\0') {
          cVar4 = *(char *)((longlong)*puVar26 + 0x19);
          puVar27 = puVar26;
          puVar26 = (undefined8 *)*puVar26;
        }
      }
      else {
        cVar4 = *(char *)((longlong)puVar27[1] + 0x19);
        puVar25 = (undefined8 *)puVar27[1];
        puVar26 = puVar27;
        while ((puVar27 = puVar25, cVar4 == '\0' && (puVar26 == (undefined8 *)puVar27[2]))) {
          cVar4 = *(char *)((longlong)puVar27[1] + 0x19);
          puVar25 = (undefined8 *)puVar27[1];
          puVar26 = puVar27;
        }
      }
    }
  }
  puVar5 = *(undefined8 **)(param_1 + 0x30);
  puVar27 = (undefined8 *)*puVar5;
  do {
    do {
      while( true ) {
        do {
          puVar26 = puVar27;
          if (puVar26 == puVar5) {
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
            plVar18 = DAT_1802b2240;
            lVar19 = DAT_1802b2238;
            if (DAT_1802b2240 != (longlong *)0x0) {
              LOCK();
              *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
              UNLOCK();
            }
            if (lVar19 == 0) {
              if (plVar18 != (longlong *)0x0) {
                LOCK();
                plVar15 = plVar18 + 1;
                *(int *)plVar15 = (int)*plVar15 + -1;
                UNLOCK();
                if ((int)*plVar15 == 0) {
                  (**(code **)*plVar18)(plVar18);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar18 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  if (*piVar1 == 0) {
                    (**(code **)(*plVar18 + 8))(plVar18);
                  }
                }
              }
            }
            else {
              iVar3 = *(int *)(lVar19 + 0x40);
              if (plVar18 != (longlong *)0x0) {
                LOCK();
                plVar15 = plVar18 + 1;
                *(int *)plVar15 = (int)*plVar15 + -1;
                UNLOCK();
                if ((int)*plVar15 == 0) {
                  (**(code **)*plVar18)(plVar18);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar18 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  if (*piVar1 == 0) {
                    (**(code **)(*plVar18 + 8))(plVar18);
                  }
                }
              }
              if (iVar3 < 2) {
                BVar14 = QueryPerformanceFrequency(&local_e8);
                dVar10 = 0.0;
                if ((BVar14 != 0) &&
                   (BVar14 = QueryPerformanceCounter(&local_f8), dVar10 = 0.0, BVar14 != 0)) {
                  dVar10 = ((double)local_f8.QuadPart / (double)local_e8.QuadPart) * DAT_18023a738;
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
                FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] UpdateProcedureHierarchy consum %lfms",
                              "CTopoDataMgr::UpdateProcedureHierarchy",0xc53,dVar10 - dVar11);
              }
            }
            if (plStack_150 != (longlong *)0x0) {
              LOCK();
              plVar18 = plStack_150 + 1;
              lVar19 = *plVar18;
              *(int *)plVar18 = (int)*plVar18 + -1;
              UNLOCK();
              if ((int)lVar19 == 1) {
                (**(code **)*plStack_150)(plStack_150);
                LOCK();
                piVar1 = (int *)((longlong)plStack_150 + 0xc);
                iVar3 = *piVar1;
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (iVar3 == 1) {
                  (**(code **)(*plStack_150 + 8))();
                }
              }
            }
            return;
          }
          puVar27 = (undefined8 *)puVar26[5];
          puVar25 = (undefined8 *)*puVar27;
          plVar18 = local_res20;
          while (local_res20 = plVar18, puVar25 != puVar27) {
            local_res18[0] = *(int *)((longlong)puVar25 + 0x1c);
            puVar20 = (undefined8 *)*plVar18;
            cVar4 = *(char *)((longlong)puVar20[1] + 0x19);
            puVar22 = puVar20;
            puVar23 = (undefined8 *)puVar20[1];
            while (cVar4 == '\0') {
              if (*(int *)(puVar23 + 4) < local_res18[0]) {
                puVar21 = (undefined8 *)puVar23[2];
                puVar23 = puVar22;
              }
              else {
                puVar21 = (undefined8 *)*puVar23;
              }
              puVar22 = puVar23;
              puVar23 = puVar21;
              cVar4 = *(char *)((longlong)puVar21 + 0x19);
            }
            if ((puVar22 == puVar20) || (local_res18[0] < *(int *)(puVar22 + 4))) {
              local_118 = local_res18;
              lVar19 = FUN_18011c9a0(plVar18,local_res18[0],&local_118);
              uVar28 = FUN_1800b24c0(plVar18,&local_108,puVar22,lVar19 + 0x20,lVar19);
              puVar22 = local_108;
            }
            lVar19 = puVar22[5];
            lVar16 = FUN_18011ca20(uVar28,lVar19,*(undefined8 *)(lVar19 + 8),puVar26 + 4);
            if (puVar22[6] == 0xaaaaaaaaaaaaaa9) {
              std::_Xlength_error("list<T> too long");
              pcVar9 = (code *)swi(3);
              (*pcVar9)();
              return;
            }
            puVar22[6] = puVar22[6] + 1;
            *(longlong *)(lVar19 + 8) = lVar16;
            **(longlong **)(lVar16 + 8) = lVar16;
            uVar28 = extraout_XMM0_Da_03;
            plVar18 = local_res20;
            if (*(char *)((longlong)puVar25 + 0x19) == '\0') {
              puVar20 = (undefined8 *)puVar25[2];
              if (*(char *)((longlong)puVar20 + 0x19) == '\0') {
                cVar4 = *(char *)((longlong)*puVar20 + 0x19);
                puVar25 = puVar20;
                puVar20 = (undefined8 *)*puVar20;
                while (cVar4 == '\0') {
                  cVar4 = *(char *)((longlong)*puVar20 + 0x19);
                  puVar25 = puVar20;
                  puVar20 = (undefined8 *)*puVar20;
                }
              }
              else {
                cVar4 = *(char *)((longlong)puVar25[1] + 0x19);
                puVar22 = (undefined8 *)puVar25[1];
                puVar20 = puVar25;
                while ((puVar25 = puVar22, cVar4 == '\0' && (puVar20 == (undefined8 *)puVar25[2])))
                {
                  cVar4 = *(char *)((longlong)puVar25[1] + 0x19);
                  puVar22 = (undefined8 *)puVar25[1];
                  puVar20 = puVar25;
                }
              }
            }
          }
          puVar27 = puVar26;
        } while (*(char *)((longlong)puVar26 + 0x19) != '\0');
        puVar27 = (undefined8 *)puVar26[2];
        if (*(char *)((longlong)puVar27 + 0x19) != '\0') break;
        cVar4 = *(char *)((longlong)*puVar27 + 0x19);
        puVar26 = (undefined8 *)*puVar27;
        while (cVar4 == '\0') {
          cVar4 = *(char *)((longlong)*puVar26 + 0x19);
          puVar27 = puVar26;
          puVar26 = (undefined8 *)*puVar26;
        }
      }
      puVar27 = (undefined8 *)puVar26[1];
    } while (*(char *)((longlong)puVar27 + 0x19) != '\0');
    do {
      puVar25 = puVar27;
      puVar27 = puVar25;
      if (puVar26 != (undefined8 *)puVar25[2]) break;
      puVar27 = (undefined8 *)puVar25[1];
      puVar26 = puVar25;
    } while (*(char *)((longlong)puVar27 + 0x19) == '\0');
  } while( true );
}

