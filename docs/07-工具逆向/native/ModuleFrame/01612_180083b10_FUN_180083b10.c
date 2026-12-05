
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180083b10(longlong param_1,undefined8 *param_2)

{
  int *piVar1;
  longlong *plVar2;
  uint *puVar3;
  float fVar4;
  char cVar5;
  undefined4 uVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  longlong *plVar9;
  code *pcVar10;
  longlong lVar11;
  undefined8 uVar12;
  undefined4 *puVar13;
  longlong *plVar14;
  undefined8 **ppuVar15;
  undefined8 *puVar16;
  undefined8 *puVar17;
  undefined8 *puVar18;
  longlong *plVar19;
  uint *puVar20;
  ulonglong uVar21;
  int iVar22;
  ulonglong uVar23;
  uint uVar24;
  longlong lVar25;
  uint *puVar26;
  ulonglong uVar27;
  longlong lVar28;
  uint *puVar29;
  int iVar30;
  longlong lVar31;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined1 auStack_fa8 [32];
  longlong **local_f88;
  undefined8 *local_f80;
  int local_f78;
  uint *local_f70;
  longlong local_f68;
  uint local_f60;
  longlong local_f58;
  uint *local_f50;
  uint *puStack_f48;
  uint *local_f40;
  uint local_f38 [2];
  uint *local_f30;
  longlong *local_f28;
  undefined8 local_f20;
  longlong *local_f18;
  undefined8 local_f10;
  longlong local_f08;
  longlong *local_f00;
  longlong *local_ef8;
  undefined8 local_ef0;
  longlong *local_ee8;
  undefined8 local_ee0;
  longlong *local_ed8;
  undefined8 local_ed0;
  undefined4 local_ec8;
  undefined4 local_ec4;
  undefined4 local_ec0;
  undefined8 local_eb8;
  int local_eb0;
  void *local_ea8;
  longlong lStack_ea0;
  undefined8 local_e98;
  undefined1 local_e90;
  char local_e8f;
  undefined4 local_e88;
  undefined4 local_e84;
  undefined4 local_e80;
  undefined8 local_e78;
  int local_e70;
  void *local_e68;
  longlong local_e60;
  undefined1 local_e50;
  char local_e4f;
  void *local_e48;
  undefined8 local_e40;
  undefined8 *local_e38;
  undefined8 *local_e30;
  undefined8 *local_e28;
  undefined8 *local_e20;
  undefined8 *local_e18;
  undefined8 *local_e10;
  undefined8 *local_e08;
  undefined8 *local_e00;
  undefined8 *local_df8;
  undefined8 *local_df0;
  undefined8 *local_de8;
  longlong local_de0;
  longlong *local_dd8;
  longlong local_dd0;
  uint *local_dc8;
  undefined8 local_dc0;
  undefined8 *local_db8;
  void *local_db0 [3];
  ulonglong local_d98;
  void *local_d90 [3];
  ulonglong local_d78;
  void *local_d70 [3];
  ulonglong local_d58;
  void *local_d50 [3];
  ulonglong local_d38;
  void *local_d30 [3];
  ulonglong local_d18;
  void *local_d10 [3];
  ulonglong local_cf8;
  undefined1 local_ce8 [1000];
  undefined1 local_900 [272];
  longlong local_7f0;
  undefined8 local_678;
  undefined8 uStack_670;
  undefined8 local_668;
  longlong lStack_660;
  longlong local_658;
  undefined8 uStack_650;
  char local_648;
  undefined1 local_647 [255];
  char local_548;
  undefined1 local_547 [255];
  char local_448;
  undefined1 local_447 [255];
  char local_348;
  undefined1 local_347 [255];
  char local_248;
  undefined1 local_247 [255];
  char local_148;
  undefined1 local_147 [255];
  ulonglong local_48;
  
  local_dc0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_fa8;
  local_f58 = param_1;
  local_de8 = param_2;
  local_db8 = param_2;
  if (DAT_1802b229e == '\0') {
    FUN_180022300(local_ce8);
    FUN_1800270f0(local_900);
    local_678 = 0;
    uStack_670 = 0;
    local_668 = 0;
    lStack_660 = 0;
    local_658 = 0;
    uStack_650 = 0;
    FUN_18002d7e0(local_ce8);
    FUN_18002e430(local_ce8,&DAT_18021da54,"Summary Info");
    FUN_18002e430(local_ce8,"Sheet2","Procedure Time");
    FUN_18002e430(local_ce8,"Sheet3","Module Time");
    local_f50 = (uint *)0x0;
    puStack_f48 = (uint *)0x0;
    local_f40 = (uint *)0x0;
    lVar11 = FUN_18002de40(local_ce8,"Summary Info");
    local_f68 = lVar11;
    if (lVar11 != 0) {
      uVar12 = FUN_1800303a0(lVar11,0,1);
      FUN_180030be0(uVar12,"Maximum");
      uVar12 = FUN_1800303a0(lVar11,0,2);
      FUN_180030be0(uVar12,"Minimum");
      uVar12 = FUN_1800303a0(lVar11,0,3);
      FUN_180030be0(uVar12,"Average");
      uVar12 = FUN_1800303a0(lVar11,0,4);
      FUN_180030be0(uVar12,"Execute Count");
      uVar12 = FUN_1800303a0(lVar11,1);
      FUN_180030be0(uVar12,"***[1]***");
      iVar30 = 2;
      puVar18 = *(undefined8 **)(param_1 + 8);
      puVar7 = (undefined8 *)*puVar18;
      while (puVar7 != puVar18) {
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_180108f30(&DAT_1802b2890,&local_f08,*(undefined4 *)(puVar7 + 4));
        lVar28 = local_f08;
        if (local_f08 != 0) {
          uVar24 = *(uint *)(local_f08 + 0x50);
          local_f38[0] = uVar24;
          if ((local_f38 < puStack_f48) && (local_f50 <= local_f38)) {
            lVar25 = (longlong)local_f38 - (longlong)local_f50;
            if ((puStack_f48 == local_f40) &&
               ((longlong)local_f40 - (longlong)puStack_f48 >> 2 == 0)) {
              if ((longlong)puStack_f48 - (longlong)local_f50 >> 2 == 0x3fffffffffffffff) {
                std::_Xlength_error("vector<T> too long");
                pcVar10 = (code *)swi(3);
                (*pcVar10)();
                return;
              }
              FUN_18001f0a0(&local_f50);
            }
            if (puStack_f48 != (uint *)0x0) {
              *puStack_f48 = local_f50[lVar25 >> 2];
            }
          }
          else {
            if ((puStack_f48 == local_f40) &&
               ((longlong)local_f40 - (longlong)puStack_f48 >> 2 == 0)) {
              if ((longlong)puStack_f48 - (longlong)local_f50 >> 2 == 0x3fffffffffffffff) {
                std::_Xlength_error("vector<T> too long");
                break;
              }
              FUN_18001f0a0(&local_f50);
            }
            if (puStack_f48 != (uint *)0x0) {
              *puStack_f48 = uVar24;
            }
          }
          puStack_f48 = puStack_f48 + 1;
          local_248 = '\0';
          memset(local_247,0,0xff);
          sprintf_s(&local_248,0x100,"(%d)",(ulonglong)*(uint *)(lVar28 + 0x50));
          lVar28 = (longlong)iVar30;
          uVar12 = FUN_1800303a0(lVar11,lVar28,0);
          FUN_180030be0(uVar12,&local_248);
          fVar4 = *(float *)(puVar7[5] + 4);
          puVar13 = (undefined4 *)FUN_1800303a0(lVar11,lVar28,1);
          *puVar13 = 2;
          *(double *)(puVar13 + 2) = (double)fVar4;
          fVar4 = *(float *)puVar7[5];
          puVar13 = (undefined4 *)FUN_1800303a0(lVar11,lVar28,2);
          *puVar13 = 2;
          *(double *)(puVar13 + 2) = (double)fVar4;
          fVar4 = *(float *)(puVar7[5] + 8);
          puVar13 = (undefined4 *)FUN_1800303a0(lVar11,lVar28,3);
          *puVar13 = 2;
          *(double *)(puVar13 + 2) = (double)fVar4;
          uVar6 = *(undefined4 *)(puVar7[5] + 0x10);
          puVar13 = (undefined4 *)FUN_1800303a0(lVar11,lVar28,4);
          *puVar13 = 1;
          puVar13[1] = uVar6;
          iVar30 = iVar30 + 1;
        }
        plVar19 = local_f00;
        if (local_f00 != (longlong *)0x0) {
          LOCK();
          plVar14 = local_f00 + 1;
          *(int *)plVar14 = (int)*plVar14 + -1;
          UNLOCK();
          if ((int)*plVar14 == 0) {
            (**(code **)*local_f00)(local_f00);
            LOCK();
            piVar1 = (int *)((longlong)plVar19 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*local_f00 + 8))();
            }
          }
        }
        if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
          puVar17 = (undefined8 *)puVar7[2];
          if (*(char *)((longlong)puVar17 + 0x19) == '\0') {
            cVar5 = *(char *)((longlong)*puVar17 + 0x19);
            puVar7 = puVar17;
            puVar17 = (undefined8 *)*puVar17;
            while (cVar5 == '\0') {
              cVar5 = *(char *)((longlong)*puVar17 + 0x19);
              puVar7 = puVar17;
              puVar17 = (undefined8 *)*puVar17;
            }
          }
          else {
            cVar5 = *(char *)((longlong)puVar7[1] + 0x19);
            puVar16 = (undefined8 *)puVar7[1];
            puVar17 = puVar7;
            while ((puVar7 = puVar16, cVar5 == '\0' && (puVar17 == (undefined8 *)puVar7[2]))) {
              cVar5 = *(char *)((longlong)puVar7[1] + 0x19);
              puVar16 = (undefined8 *)puVar7[1];
              puVar17 = puVar7;
            }
          }
        }
      }
      uVar12 = FUN_1800303a0(lVar11,(longlong)iVar30,0);
      FUN_180030be0(uVar12,"***[2]***");
      local_f78 = iVar30 + 1;
      local_f70 = local_f50;
      local_f30 = puStack_f48;
      puVar26 = local_f50;
      puVar20 = puStack_f48;
      if (local_f50 != puStack_f48) {
        do {
          uVar24 = *puVar26;
          local_f10 = 0;
          local_f70 = puVar26;
          local_f60 = uVar24;
          local_f18 = (longlong *)FUN_18001f150();
          local_ee0 = 0;
          local_ee8 = (longlong *)FUN_18001f150(extraout_XMM0_Da,0,0);
          local_ef0 = 0;
          local_ef8 = (longlong *)FUN_18001f150(extraout_XMM0_Da_00,0,0);
          if ((DAT_1802b2888 & 1) == 0) {
            DAT_1802b2888 = DAT_1802b2888 | 1;
            FUN_180108350();
            atexit(thunk_FUN_180108610);
          }
          local_f88 = &local_ef8;
          FUN_180115850(&DAT_1802b2890,uVar24,&local_f18,&local_ee8);
          lVar11 = local_f58;
          plVar19 = (longlong *)*local_f18;
          plVar14 = local_f18;
          iVar30 = local_f78;
          if (plVar19 != local_f18) {
            do {
              lVar28 = plVar19[2];
              if (lVar28 != 0) {
                iVar22 = *(int *)(lVar28 + 0x2c);
                puVar18 = *(undefined8 **)(lVar11 + 0x18);
                cVar5 = *(char *)((longlong)puVar18[1] + 0x19);
                puVar7 = puVar18;
                puVar17 = (undefined8 *)puVar18[1];
                while (cVar5 == '\0') {
                  if (*(int *)(puVar17 + 4) < iVar22) {
                    puVar16 = (undefined8 *)puVar17[2];
                    puVar17 = puVar7;
                  }
                  else {
                    puVar16 = (undefined8 *)*puVar17;
                  }
                  puVar7 = puVar17;
                  puVar17 = puVar16;
                  cVar5 = *(char *)((longlong)puVar16 + 0x19);
                }
                if ((puVar7 == puVar18) || (iVar22 < *(int *)(puVar7 + 4))) {
                  local_e00 = puVar18;
                  ppuVar15 = &local_e00;
                }
                else {
                  local_e38 = puVar7;
                  ppuVar15 = &local_e38;
                }
                puVar7 = *ppuVar15;
                if (puVar7 != puVar18) {
                  local_648 = '\0';
                  memset(local_647,0,0xff);
                  local_f80 = (undefined8 *)FUN_18001ec50(lVar28,local_d50);
                  if (0xf < (ulonglong)local_f80[3]) {
                    local_f80 = (undefined8 *)*local_f80;
                  }
                  local_f88 = (longlong **)CONCAT44(local_f88._4_4_,iVar22);
                  sprintf_s(&local_648,0x100,"(%d, %d, %s, module)",(ulonglong)uVar24);
                  if (0xf < local_d38) {
                    operator_delete(local_d50[0]);
                  }
                  lVar28 = local_f68;
                  lVar25 = (longlong)iVar30;
                  uVar12 = FUN_1800303a0(local_f68,lVar25,0);
                  FUN_180030be0(uVar12,&local_648);
                  fVar4 = *(float *)(puVar7[5] + 4);
                  puVar13 = (undefined4 *)FUN_1800303a0(lVar28,lVar25,1);
                  *puVar13 = 2;
                  *(double *)(puVar13 + 2) = (double)fVar4;
                  fVar4 = *(float *)puVar7[5];
                  puVar13 = (undefined4 *)FUN_1800303a0(lVar28,lVar25,2);
                  *puVar13 = 2;
                  *(double *)(puVar13 + 2) = (double)fVar4;
                  fVar4 = *(float *)(puVar7[5] + 8);
                  puVar13 = (undefined4 *)FUN_1800303a0(lVar28,lVar25,3);
                  *puVar13 = 2;
                  *(double *)(puVar13 + 2) = (double)fVar4;
                  uVar6 = *(undefined4 *)(puVar7[5] + 0x10);
                  puVar13 = (undefined4 *)FUN_1800303a0(local_f68,lVar25,4);
                  *puVar13 = 1;
                  puVar13[1] = uVar6;
                  local_f80 = (undefined8 *)FUN_18001ec50(plVar19[2],local_d10);
                  uVar24 = local_f60;
                  if (0xf < (ulonglong)local_f80[3]) {
                    local_f80 = (undefined8 *)*local_f80;
                  }
                  local_f88 = (longlong **)CONCAT44(local_f88._4_4_,iVar22);
                  sprintf_s(&local_648,0x100,"(%d, %d, %s, process)",(ulonglong)local_f60);
                  if (0xf < local_cf8) {
                    operator_delete(local_d10[0]);
                  }
                  lVar28 = local_f68;
                  lVar25 = (longlong)(iVar30 + 1);
                  uVar12 = FUN_1800303a0(local_f68,lVar25,0);
                  FUN_180030be0(uVar12,&local_648);
                  fVar4 = *(float *)(puVar7[5] + 0x44);
                  puVar13 = (undefined4 *)FUN_1800303a0(lVar28,lVar25,1);
                  *puVar13 = 2;
                  *(double *)(puVar13 + 2) = (double)fVar4;
                  fVar4 = *(float *)(puVar7[5] + 0x40);
                  puVar13 = (undefined4 *)FUN_1800303a0(lVar28,lVar25,2);
                  *puVar13 = 2;
                  *(double *)(puVar13 + 2) = (double)fVar4;
                  fVar4 = *(float *)(puVar7[5] + 0x48);
                  puVar13 = (undefined4 *)FUN_1800303a0(lVar28,lVar25,3);
                  *puVar13 = 2;
                  *(double *)(puVar13 + 2) = (double)fVar4;
                  uVar6 = *(undefined4 *)(puVar7[5] + 0x50);
                  puVar13 = (undefined4 *)FUN_1800303a0(lVar28,lVar25,4);
                  *puVar13 = 1;
                  puVar13[1] = uVar6;
                  iVar30 = iVar30 + 2;
                  plVar14 = local_f18;
                }
              }
              plVar19 = (longlong *)*plVar19;
              puVar26 = local_f70;
              puVar20 = local_f30;
            } while (plVar19 != plVar14);
          }
          local_f78 = iVar30;
          plVar14 = local_ef8;
          uVar24 = local_f60;
          lVar11 = local_f68;
          for (plVar19 = (longlong *)*local_ef8; plVar19 != plVar14; plVar19 = (longlong *)*plVar19)
          {
            lVar28 = plVar19[2];
            if (lVar28 != 0) {
              iVar30 = *(int *)(lVar28 + 0x2c);
              puVar18 = *(undefined8 **)(local_f58 + 0x28);
              cVar5 = *(char *)((longlong)puVar18[1] + 0x19);
              puVar7 = puVar18;
              puVar17 = (undefined8 *)puVar18[1];
              while (cVar5 == '\0') {
                if (*(int *)(puVar17 + 4) < iVar30) {
                  puVar16 = (undefined8 *)puVar17[2];
                  puVar17 = puVar7;
                }
                else {
                  puVar16 = (undefined8 *)*puVar17;
                }
                puVar7 = puVar17;
                puVar17 = puVar16;
                cVar5 = *(char *)((longlong)puVar16 + 0x19);
              }
              if ((puVar7 == puVar18) || (iVar30 < *(int *)(puVar7 + 4))) {
                local_e08 = puVar18;
                ppuVar15 = &local_e08;
              }
              else {
                local_df8 = puVar7;
                ppuVar15 = &local_df8;
              }
              puVar7 = *ppuVar15;
              if (puVar7 != puVar18) {
                local_148 = '\0';
                memset(local_147,0,0xff);
                local_f80 = (undefined8 *)FUN_18001ec50(lVar28,local_d70);
                if (0xf < (ulonglong)local_f80[3]) {
                  local_f80 = (undefined8 *)*local_f80;
                }
                local_f88 = (longlong **)CONCAT44(local_f88._4_4_,iVar30);
                sprintf_s(&local_148,0x100,"(%d, %d, %s)",(ulonglong)uVar24);
                if (0xf < local_d58) {
                  operator_delete(local_d70[0]);
                }
                lVar28 = (longlong)local_f78;
                uVar12 = FUN_1800303a0(lVar11,lVar28,0);
                FUN_180030be0(uVar12,&local_148);
                fVar4 = *(float *)(puVar7[5] + 4);
                puVar13 = (undefined4 *)FUN_1800303a0(lVar11,lVar28,1);
                *puVar13 = 2;
                *(double *)(puVar13 + 2) = (double)fVar4;
                fVar4 = *(float *)puVar7[5];
                puVar13 = (undefined4 *)FUN_1800303a0(lVar11,lVar28,2);
                *puVar13 = 2;
                *(double *)(puVar13 + 2) = (double)fVar4;
                fVar4 = *(float *)(puVar7[5] + 8);
                puVar13 = (undefined4 *)FUN_1800303a0(lVar11,lVar28,3);
                *puVar13 = 2;
                *(double *)(puVar13 + 2) = (double)fVar4;
                iVar30 = *(int *)(puVar7[5] + 0x10);
                puVar13 = (undefined4 *)FUN_1800303a0(lVar11);
                *puVar13 = 2;
                *(double *)(puVar13 + 2) = (double)iVar30;
                local_f78 = local_f78 + 1;
              }
            }
            puVar26 = local_f70;
            puVar20 = local_f30;
          }
          plVar19 = (longlong *)*plVar14;
          *plVar14 = (longlong)plVar14;
          plVar14[1] = (longlong)plVar14;
          local_ef0 = 0;
          if (plVar19 != plVar14) {
            do {
              plVar8 = (longlong *)*plVar19;
              plVar9 = (longlong *)plVar19[3];
              if (plVar9 != (longlong *)0x0) {
                LOCK();
                plVar2 = plVar9 + 1;
                *(int *)plVar2 = (int)*plVar2 + -1;
                UNLOCK();
                plVar14 = local_ef8;
                if ((int)*plVar2 == 0) {
                  (**(code **)*plVar9)(plVar9);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar9 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  plVar14 = local_ef8;
                  if (*piVar1 == 0) {
                    (**(code **)(*plVar9 + 8))(plVar9);
                    plVar14 = local_ef8;
                  }
                }
              }
              operator_delete(plVar19);
              plVar19 = plVar8;
            } while (plVar8 != plVar14);
          }
          operator_delete(plVar14);
          plVar19 = (longlong *)*local_ee8;
          *local_ee8 = (longlong)local_ee8;
          local_ee8[1] = (longlong)local_ee8;
          local_ee0 = 0;
          plVar14 = local_ee8;
          if (plVar19 != local_ee8) {
            do {
              plVar8 = (longlong *)*plVar19;
              plVar9 = (longlong *)plVar19[3];
              if (plVar9 != (longlong *)0x0) {
                LOCK();
                plVar2 = plVar9 + 1;
                *(int *)plVar2 = (int)*plVar2 + -1;
                UNLOCK();
                plVar14 = local_ee8;
                if ((int)*plVar2 == 0) {
                  (**(code **)*plVar9)(plVar9);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar9 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  plVar14 = local_ee8;
                  if (*piVar1 == 0) {
                    (**(code **)(*plVar9 + 8))(plVar9);
                    plVar14 = local_ee8;
                  }
                }
              }
              operator_delete(plVar19);
              plVar19 = plVar8;
            } while (plVar8 != plVar14);
          }
          operator_delete(plVar14);
          plVar19 = (longlong *)*local_f18;
          *local_f18 = (longlong)local_f18;
          local_f18[1] = (longlong)local_f18;
          local_f10 = 0;
          if (plVar19 != local_f18) {
            do {
              plVar14 = (longlong *)*plVar19;
              plVar8 = (longlong *)plVar19[3];
              if (plVar8 != (longlong *)0x0) {
                LOCK();
                plVar9 = plVar8 + 1;
                *(int *)plVar9 = (int)*plVar9 + -1;
                UNLOCK();
                if ((int)*plVar9 == 0) {
                  (**(code **)*plVar8)(plVar8);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar8 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  if (*piVar1 == 0) {
                    (**(code **)(*plVar8 + 8))(plVar8);
                  }
                }
              }
              operator_delete(plVar19);
              plVar19 = plVar14;
            } while (plVar14 != local_f18);
          }
          operator_delete(local_f18);
          local_f70 = puVar26 + 1;
          puVar26 = local_f70;
        } while (local_f70 != puVar20);
      }
    }
    lVar25 = local_658;
    lVar28 = lStack_660;
    puVar3 = puStack_f48;
    puVar26 = local_f50;
    lVar11 = local_658 - lStack_660 >> 0x3f;
    lVar31 = (local_658 - lStack_660) / 0x38 + lVar11;
    uVar21 = 0;
    puVar20 = puVar26;
    puVar29 = puVar3;
    if (lVar31 != lVar11) {
      puVar18 = (undefined8 *)(local_7f0 + 0x60);
      do {
        if (((*(byte *)(puVar18 + 1) & 1) == 0) &&
           (iVar30 = strcmp("Procedure Time",(char *)*puVar18), iVar30 == 0)) {
          local_f68 = uVar21 * 0x38 + lVar28;
          if (local_f68 != 0) {
            local_f78 = 0;
            lVar11 = local_f68;
            lVar31 = local_f58;
            for (; puVar26 != puVar3; puVar26 = puVar26 + 1) {
              uVar24 = *puVar26;
              puVar18 = *(undefined8 **)(lVar31 + 8);
              cVar5 = *(char *)((longlong)puVar18[1] + 0x19);
              puVar7 = puVar18;
              puVar17 = (undefined8 *)puVar18[1];
              while (cVar5 == '\0') {
                if (*(int *)(puVar17 + 4) < (int)uVar24) {
                  puVar16 = (undefined8 *)puVar17[2];
                  puVar17 = puVar7;
                }
                else {
                  puVar16 = (undefined8 *)*puVar17;
                }
                puVar7 = puVar17;
                puVar17 = puVar16;
                cVar5 = *(char *)((longlong)puVar16 + 0x19);
              }
              if ((puVar7 == puVar18) || ((int)uVar24 < *(int *)(puVar7 + 4))) {
                local_e20 = puVar18;
                ppuVar15 = &local_e20;
              }
              else {
                local_df0 = puVar7;
                ppuVar15 = &local_df0;
              }
              puVar7 = *ppuVar15;
              if (puVar7 != puVar18) {
                local_448 = '\0';
                memset(local_447,0,0xff);
                sprintf_s(&local_448,0x100,"(%d)",(ulonglong)uVar24);
                uVar12 = FUN_1800303a0(lVar11,0,(longlong)local_f78);
                FUN_180030be0(uVar12,&local_448);
                iVar30 = 1;
                plVar19 = (longlong *)puVar7[6];
                lVar11 = puVar7[5];
                if (plVar19 != (longlong *)0x0) {
                  LOCK();
                  *(int *)(plVar19 + 1) = (int)plVar19[1] + 1;
                  UNLOCK();
                }
                local_de0 = lVar11;
                local_dd8 = plVar19;
                if ((*(char *)(lVar11 + 0x39) != '\0') &&
                   (uVar23 = (ulonglong)*(int *)(lVar11 + 0x18), uVar21 = uVar23,
                   uVar23 < (ulonglong)
                            (*(longlong *)(lVar11 + 0x28) - *(longlong *)(lVar11 + 0x20) >> 2))) {
                  do {
                    if ((ulonglong)
                        (*(longlong *)(lVar11 + 0x28) - *(longlong *)(lVar11 + 0x20) >> 2) <= uVar21
                       ) {
                      std::_Xout_of_range("invalid vector<T> subscript");
                      pcVar10 = (code *)swi(3);
                      (*pcVar10)();
                      return;
                    }
                    fVar4 = *(float *)(*(longlong *)(lVar11 + 0x20) + uVar21 * 4);
                    puVar13 = (undefined4 *)
                              FUN_1800303a0(local_f68,(longlong)iVar30,(longlong)local_f78);
                    *puVar13 = 2;
                    *(double *)(puVar13 + 2) = (double)fVar4;
                    iVar30 = iVar30 + 1;
                    uVar24 = (int)uVar23 + 1;
                    uVar23 = (ulonglong)uVar24;
                    uVar21 = uVar21 + 1;
                  } while ((ulonglong)(longlong)(int)uVar24 <
                           (ulonglong)
                           (*(longlong *)(lVar11 + 0x28) - *(longlong *)(lVar11 + 0x20) >> 2));
                }
                iVar22 = 0;
                uVar21 = 0;
                if (0 < *(int *)(lVar11 + 0x18)) {
                  do {
                    if ((ulonglong)
                        (*(longlong *)(lVar11 + 0x28) - *(longlong *)(lVar11 + 0x20) >> 2) <= uVar21
                       ) {
                      std::_Xout_of_range("invalid vector<T> subscript");
                      puVar20 = local_f50;
                      lVar25 = local_658;
                      lVar28 = lStack_660;
                      puVar29 = puStack_f48;
                      goto LAB_1800849e4;
                    }
                    fVar4 = *(float *)(*(longlong *)(lVar11 + 0x20) + uVar21 * 4);
                    puVar13 = (undefined4 *)
                              FUN_1800303a0(local_f68,(longlong)iVar30,(longlong)local_f78);
                    *puVar13 = 2;
                    *(double *)(puVar13 + 2) = (double)fVar4;
                    iVar30 = iVar30 + 1;
                    iVar22 = iVar22 + 1;
                    uVar21 = uVar21 + 1;
                  } while (iVar22 < *(int *)(lVar11 + 0x18));
                }
                local_f78 = local_f78 + 1;
                lVar31 = local_f58;
                lVar11 = local_f68;
                if (plVar19 != (longlong *)0x0) {
                  LOCK();
                  plVar14 = plVar19 + 1;
                  *(int *)plVar14 = (int)*plVar14 + -1;
                  UNLOCK();
                  if ((int)*plVar14 == 0) {
                    (**(code **)*plVar19)(plVar19);
                    LOCK();
                    piVar1 = (int *)((longlong)plVar19 + 0xc);
                    *piVar1 = *piVar1 + -1;
                    UNLOCK();
                    lVar31 = local_f58;
                    lVar11 = local_f68;
                    if (*piVar1 == 0) {
                      (**(code **)(*plVar19 + 8))(plVar19);
                      lVar31 = local_f58;
                      lVar11 = local_f68;
                    }
                  }
                }
              }
              puVar20 = local_f50;
              puVar29 = puStack_f48;
              lVar28 = lStack_660;
              lVar25 = local_658;
            }
          }
          break;
        }
        uVar21 = uVar21 + 1;
        puVar18 = puVar18 + 0xe;
      } while (uVar21 < (ulonglong)(lVar31 - lVar11));
    }
LAB_1800849e4:
    lVar11 = lVar25 - lVar28 >> 0x3f;
    lVar28 = (lVar25 - lVar28) / 0x38 + lVar11;
    puVar26 = (uint *)0x0;
    uVar21 = 0;
    if (lVar28 != lVar11) {
      puVar18 = (undefined8 *)(local_7f0 + 0x60);
      do {
        if (((*(byte *)(puVar18 + 1) & 1) == 0) &&
           (iVar30 = strcmp("Module Time",(char *)*puVar18), iVar30 == 0)) {
          lVar11 = uVar21 * 0x38 + lStack_660;
          if (lVar11 != 0) {
            iVar30 = 0;
            local_f78 = 0;
            for (; puVar26 = (uint *)0x0, puVar20 != puVar29; puVar20 = puVar20 + 1) {
              uVar24 = *puVar20;
              local_f20 = 0;
              local_f60 = uVar24;
              local_f28 = (longlong *)FUN_18001f150();
              local_e40 = 0;
              local_e48 = (void *)FUN_18001f150(extraout_XMM0_Da_01,0,0);
              local_ed0 = 0;
              local_ed8 = (longlong *)FUN_18001f150(extraout_XMM0_Da_02,0,0);
              if ((DAT_1802b2888 & 1) == 0) {
                DAT_1802b2888 = DAT_1802b2888 | 1;
                FUN_180108350();
                atexit(thunk_FUN_180108610);
              }
              local_f88 = &local_ed8;
              FUN_180115850(&DAT_1802b2890,uVar24,&local_f28,&local_e48);
              plVar19 = (longlong *)*local_f28;
              plVar14 = local_f28;
              if (plVar19 != local_f28) {
                do {
                  lVar28 = plVar19[2];
                  if (lVar28 != 0) {
                    if (0xff < iVar30) break;
                    iVar22 = *(int *)(lVar28 + 0x2c);
                    local_f68 = CONCAT44(local_f68._4_4_,iVar22);
                    puVar18 = *(undefined8 **)(local_f58 + 0x18);
                    cVar5 = *(char *)((longlong)puVar18[1] + 0x19);
                    puVar7 = puVar18;
                    puVar17 = (undefined8 *)puVar18[1];
                    while (cVar5 == '\0') {
                      if (*(int *)(puVar17 + 4) < iVar22) {
                        puVar16 = (undefined8 *)puVar17[2];
                        puVar17 = puVar7;
                      }
                      else {
                        puVar16 = (undefined8 *)*puVar17;
                      }
                      puVar7 = puVar17;
                      puVar17 = puVar16;
                      cVar5 = *(char *)((longlong)puVar16 + 0x19);
                    }
                    if ((puVar7 == puVar18) || (iVar22 < *(int *)(puVar7 + 4))) {
                      local_e30 = puVar18;
                      ppuVar15 = &local_e30;
                    }
                    else {
                      local_e10 = puVar7;
                      ppuVar15 = &local_e10;
                    }
                    puVar7 = *ppuVar15;
                    plVar14 = local_f28;
                    iVar30 = local_f78;
                    if (puVar7 != puVar18) {
                      local_548 = '\0';
                      memset(local_547,0,0xff);
                      local_f80 = (undefined8 *)FUN_18001ec50(lVar28,local_d90);
                      if (0xf < (ulonglong)local_f80[3]) {
                        local_f80 = (undefined8 *)*local_f80;
                      }
                      local_f88 = (longlong **)CONCAT44(local_f88._4_4_,iVar22);
                      sprintf_s(&local_548,0x100,"(M: %d, %d, %s)",(ulonglong)local_f60);
                      if (0xf < local_d78) {
                        operator_delete(local_d90[0]);
                      }
                      uVar12 = FUN_1800303a0(lVar11,0,(longlong)local_f78);
                      FUN_180030be0(uVar12,&local_548);
                      iVar30 = 1;
                      puVar13 = (undefined4 *)puVar7[5];
                      local_e88 = *puVar13;
                      local_e84 = puVar13[1];
                      local_e80 = puVar13[2];
                      local_e78 = *(undefined8 *)(puVar13 + 4);
                      local_e70 = puVar13[6];
                      FUN_180085340(&local_e68,puVar13 + 8);
                      local_e50 = *(undefined1 *)(puVar13 + 0xe);
                      local_e4f = *(char *)((longlong)puVar13 + 0x39);
                      if (local_e4f != '\0') {
                        uVar23 = (ulonglong)local_e70;
                        local_f70 = (uint *)CONCAT44(local_f70._4_4_,local_e70);
                        uVar21 = local_e60 - (longlong)local_e68 >> 2;
                        if (uVar23 < uVar21) {
                          do {
                            if (uVar21 <= uVar23) {
                              std::_Xout_of_range("invalid vector<T> subscript");
                              pcVar10 = (code *)swi(3);
                              (*pcVar10)();
                              return;
                            }
                            fVar4 = *(float *)((longlong)local_e68 + uVar23 * 4);
                            puVar13 = (undefined4 *)
                                      FUN_1800303a0(lVar11,(longlong)iVar30,(longlong)local_f78);
                            *puVar13 = 2;
                            *(double *)(puVar13 + 2) = (double)fVar4;
                            iVar30 = iVar30 + 1;
                            iVar22 = (int)local_f70 + 1;
                            local_f70 = (uint *)CONCAT44(local_f70._4_4_,iVar22);
                            uVar23 = uVar23 + 1;
                            uVar21 = local_e60 - (longlong)local_e68 >> 2;
                          } while ((ulonglong)(longlong)iVar22 < uVar21);
                        }
                      }
                      local_f70 = (uint *)((ulonglong)local_f70 & 0xffffffff00000000);
                      uVar21 = 0;
                      if (0 < local_e70) {
                        do {
                          if ((ulonglong)(local_e60 - (longlong)local_e68 >> 2) <= uVar21) {
                            std::_Xout_of_range("invalid vector<T> subscript");
                            goto LAB_18008524d;
                          }
                          fVar4 = *(float *)((longlong)local_e68 + uVar21 * 4);
                          puVar13 = (undefined4 *)
                                    FUN_1800303a0(lVar11,(longlong)iVar30,(longlong)local_f78);
                          *puVar13 = 2;
                          *(double *)(puVar13 + 2) = (double)fVar4;
                          iVar30 = iVar30 + 1;
                          iVar22 = (int)local_f70 + 1;
                          local_f70 = (uint *)CONCAT44(local_f70._4_4_,iVar22);
                          uVar21 = uVar21 + 1;
                        } while (iVar22 < local_e70);
                      }
                      local_f78 = local_f78 + 1;
                      lVar28 = puVar7[5];
                      local_ec8 = *(undefined4 *)(lVar28 + 0x40);
                      local_ec4 = *(undefined4 *)(lVar28 + 0x44);
                      local_ec0 = *(undefined4 *)(lVar28 + 0x48);
                      local_eb8 = *(undefined8 *)(lVar28 + 0x50);
                      local_eb0 = *(int *)(lVar28 + 0x58);
                      FUN_180085340((_Container_base0 *)&local_ea8,lVar28 + 0x60);
                      local_e90 = *(undefined1 *)(lVar28 + 0x78);
                      local_e8f = *(char *)(lVar28 + 0x79);
                      local_f80 = (undefined8 *)FUN_18001ec50(plVar19[2],local_d30);
                      if (0xf < (ulonglong)local_f80[3]) {
                        local_f80 = (undefined8 *)*local_f80;
                      }
                      local_f88 = (longlong **)CONCAT44(local_f88._4_4_,(undefined4)local_f68);
                      sprintf_s(&local_548,0x100,"(P: %d, %d, %s)",(ulonglong)local_f60);
                      if (0xf < local_d18) {
                        operator_delete(local_d30[0]);
                      }
                      uVar12 = FUN_1800303a0(lVar11,0);
                      FUN_180030be0(uVar12,&local_548);
                      iVar30 = 1;
                      if (local_e8f != '\0') {
                        uVar27 = (ulonglong)local_eb0;
                        uVar23 = lStack_ea0 - (longlong)local_ea8 >> 2;
                        uVar21 = uVar27;
                        if (uVar27 < uVar23) {
                          do {
                            if (uVar23 <= uVar21) {
LAB_18008524d:
                              std::_Xout_of_range("invalid vector<T> subscript");
                              pcVar10 = (code *)swi(3);
                              (*pcVar10)();
                              return;
                            }
                            fVar4 = *(float *)((longlong)local_ea8 + uVar21 * 4);
                            puVar13 = (undefined4 *)FUN_1800303a0(lVar11,(longlong)iVar30);
                            *puVar13 = 2;
                            *(double *)(puVar13 + 2) = (double)fVar4;
                            iVar30 = iVar30 + 1;
                            uVar24 = (int)uVar27 + 1;
                            uVar27 = (ulonglong)uVar24;
                            uVar21 = uVar21 + 1;
                            uVar23 = lStack_ea0 - (longlong)local_ea8 >> 2;
                          } while ((ulonglong)(longlong)(int)uVar24 < uVar23);
                        }
                      }
                      local_f70 = (uint *)((ulonglong)local_f70 & 0xffffffff00000000);
                      uVar21 = 0;
                      if (0 < local_eb0) {
                        do {
                          if ((ulonglong)(lStack_ea0 - (longlong)local_ea8 >> 2) <= uVar21) {
                            std::_Xout_of_range("invalid vector<T> subscript");
                            goto LAB_180085269;
                          }
                          fVar4 = *(float *)((longlong)local_ea8 + uVar21 * 4);
                          puVar13 = (undefined4 *)FUN_1800303a0(lVar11,(longlong)iVar30);
                          *puVar13 = 2;
                          *(double *)(puVar13 + 2) = (double)fVar4;
                          iVar30 = iVar30 + 1;
                          iVar22 = (int)local_f70 + 1;
                          local_f70 = (uint *)CONCAT44(local_f70._4_4_,iVar22);
                          uVar21 = uVar21 + 1;
                        } while (iVar22 < local_eb0);
                      }
                      iVar30 = local_f78 + 1;
                      local_f78 = iVar30;
                      if (local_ea8 != (void *)0x0) {
                        std::_Container_base0::_Orphan_all((_Container_base0 *)&local_ea8);
                        operator_delete(local_ea8);
                        local_ea8 = (void *)0x0;
                        lStack_ea0 = 0;
                        local_e98 = 0;
                      }
                      plVar14 = local_f28;
                      if (local_e68 != (void *)0x0) {
                        std::_Container_base0::_Orphan_all((_Container_base0 *)&local_e68);
                        operator_delete(local_e68);
                        plVar14 = local_f28;
                      }
                    }
                  }
                  plVar19 = (longlong *)*plVar19;
                } while (plVar19 != plVar14);
              }
              plVar19 = (longlong *)*local_ed8;
              if (plVar19 != local_ed8) {
                do {
                  if (plVar19[2] != 0) {
                    iVar22 = *(int *)(plVar19[2] + 0x2c);
                    puVar18 = *(undefined8 **)(local_f58 + 0x28);
                    cVar5 = *(char *)((longlong)puVar18[1] + 0x19);
                    puVar7 = puVar18;
                    puVar17 = (undefined8 *)puVar18[1];
                    while (cVar5 == '\0') {
                      if (*(int *)(puVar17 + 4) < iVar22) {
                        puVar16 = (undefined8 *)puVar17[2];
                        puVar17 = puVar7;
                      }
                      else {
                        puVar16 = (undefined8 *)*puVar17;
                      }
                      puVar7 = puVar17;
                      puVar17 = puVar16;
                      cVar5 = *(char *)((longlong)puVar16 + 0x19);
                    }
                    if ((puVar7 == puVar18) || (iVar22 < *(int *)(puVar7 + 4))) {
                      local_e18 = puVar18;
                      ppuVar15 = &local_e18;
                    }
                    else {
                      local_e28 = puVar7;
                      ppuVar15 = &local_e28;
                    }
                    puVar18 = *ppuVar15;
                    iVar30 = local_f78;
                    if (puVar18 != *(undefined8 **)(local_f58 + 0x28)) {
                      local_f30 = (uint *)puVar18[6];
                      lVar28 = puVar18[5];
                      if (local_f30 != (uint *)0x0) {
                        LOCK();
                        local_f30[2] = local_f30[2] + 1;
                        UNLOCK();
                      }
                      local_348 = '\0';
                      local_dd0 = lVar28;
                      local_dc8 = local_f30;
                      memset(local_347,0,0xff);
                      local_f80 = (undefined8 *)FUN_18001ec50(plVar19[2],local_db0);
                      if (0xf < (ulonglong)local_f80[3]) {
                        local_f80 = (undefined8 *)*local_f80;
                      }
                      local_f88 = (longlong **)CONCAT44(local_f88._4_4_,iVar22);
                      sprintf_s(&local_348,0x100,"(M: %d, %d, %s)",(ulonglong)local_f60);
                      if (0xf < local_d98) {
                        operator_delete(local_db0[0]);
                      }
                      uVar12 = FUN_1800303a0(lVar11,0);
                      FUN_180030be0(uVar12);
                      iVar30 = 1;
                      if (*(char *)(lVar28 + 0x39) != '\0') {
                        uVar21 = (ulonglong)*(int *)(lVar28 + 0x18);
                        local_f70 = (uint *)CONCAT44(local_f70._4_4_,*(int *)(lVar28 + 0x18));
                        if (uVar21 < (ulonglong)
                                     (*(longlong *)(lVar28 + 0x28) - *(longlong *)(lVar28 + 0x20) >>
                                     2)) {
                          do {
                            if ((ulonglong)
                                (*(longlong *)(lVar28 + 0x28) - *(longlong *)(lVar28 + 0x20) >> 2)
                                <= uVar21) {
LAB_180085269:
                              std::_Xout_of_range("invalid vector<T> subscript");
                              pcVar10 = (code *)swi(3);
                              (*pcVar10)();
                              return;
                            }
                            fVar4 = *(float *)(*(longlong *)(lVar28 + 0x20) + uVar21 * 4);
                            puVar13 = (undefined4 *)FUN_1800303a0(lVar11,(longlong)iVar30);
                            *puVar13 = 2;
                            *(double *)(puVar13 + 2) = (double)fVar4;
                            iVar30 = iVar30 + 1;
                            iVar22 = (int)local_f70 + 1;
                            local_f70 = (uint *)CONCAT44(local_f70._4_4_,iVar22);
                            uVar21 = uVar21 + 1;
                          } while ((ulonglong)(longlong)iVar22 <
                                   (ulonglong)
                                   (*(longlong *)(lVar28 + 0x28) - *(longlong *)(lVar28 + 0x20) >> 2
                                   ));
                        }
                      }
                      local_f70 = (uint *)((ulonglong)local_f70 & 0xffffffff00000000);
                      puVar26 = (uint *)0x0;
                      if (0 < *(int *)(lVar28 + 0x18)) {
                        do {
                          if ((uint *)(*(longlong *)(lVar28 + 0x28) - *(longlong *)(lVar28 + 0x20)
                                      >> 2) <= puVar26) {
                            std::_Xout_of_range("invalid vector<T> subscript");
                            goto LAB_180085285;
                          }
                          fVar4 = *(float *)(*(longlong *)(lVar28 + 0x20) + (longlong)puVar26 * 4);
                          puVar13 = (undefined4 *)FUN_1800303a0(lVar11,(longlong)iVar30);
                          *puVar13 = 2;
                          *(double *)(puVar13 + 2) = (double)fVar4;
                          iVar30 = iVar30 + 1;
                          iVar22 = (int)local_f70 + 1;
                          local_f70 = (uint *)CONCAT44(local_f70._4_4_,iVar22);
                          puVar26 = (uint *)((longlong)puVar26 + 1);
                        } while (iVar22 < *(int *)(lVar28 + 0x18));
                      }
                      puVar26 = local_f30;
                      iVar30 = local_f78 + 1;
                      local_f78 = iVar30;
                      if (local_f30 != (uint *)0x0) {
                        LOCK();
                        puVar3 = local_f30 + 2;
                        *puVar3 = *puVar3 - 1;
                        UNLOCK();
                        if (*puVar3 == 0) {
                          (*(code *)**(undefined8 **)local_f30)(local_f30);
                          LOCK();
                          puVar3 = puVar26 + 3;
                          *puVar3 = *puVar3 - 1;
                          UNLOCK();
                          if (*puVar3 == 0) {
                            (**(code **)(*(longlong *)puVar26 + 8))(puVar26);
                          }
                        }
                      }
                    }
                  }
                  plVar19 = (longlong *)*plVar19;
                } while (plVar19 != local_ed8);
              }
              FUN_18001ee90(&local_ed8);
              operator_delete(local_ed8);
              FUN_18001ee90(&local_e48);
              operator_delete(local_e48);
              FUN_18001ee90(&local_f28);
              operator_delete(local_f28);
            }
          }
          break;
        }
        uVar21 = uVar21 + 1;
        puVar18 = puVar18 + 0xe;
      } while (uVar21 < (ulonglong)(lVar28 - lVar11));
    }
LAB_180085285:
    param_2 = local_de8;
    puVar18 = local_de8;
    if (0xf < (ulonglong)local_de8[3]) {
      puVar18 = (undefined8 *)*local_de8;
    }
    FUN_18002dd80(local_ce8,puVar18);
    if (local_f50 != (uint *)0x0) {
      std::_Container_base0::_Orphan_all((_Container_base0 *)&local_f50);
      operator_delete(local_f50);
      local_f50 = (uint *)0x0;
      puStack_f48 = (uint *)0x0;
      local_f40 = puVar26;
    }
    FUN_18002d6f0(local_ce8);
    if (0xf < (ulonglong)param_2[3]) {
      operator_delete((void *)*param_2);
    }
    param_2[2] = puVar26;
  }
  else {
    if (0xf < (ulonglong)param_2[3]) {
      operator_delete((void *)*param_2);
    }
    param_2[2] = 0;
  }
  param_2[3] = 0xf;
  *(undefined1 *)param_2 = 0;
  return;
}

