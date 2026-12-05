
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18006aa60(longlong param_1,undefined8 param_2,longlong *param_3,longlong param_4,int param_5
                 )

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  longlong lVar8;
  ulonglong uVar9;
  char cVar10;
  uint uVar11;
  int iVar12;
  undefined8 **ppuVar13;
  undefined8 uVar14;
  undefined8 uVar15;
  undefined8 *puVar16;
  undefined8 *puVar17;
  undefined1 *puVar18;
  undefined8 *puVar19;
  longlong *plVar20;
  longlong lVar21;
  ulonglong uVar23;
  ulonglong uVar24;
  undefined1 *puVar25;
  undefined1 auStack_1d8 [32];
  longlong local_1b8;
  undefined8 local_1b0;
  undefined4 local_1a8;
  longlong *local_1a0;
  int local_198;
  longlong local_190;
  longlong *local_188;
  longlong local_180;
  undefined8 local_178;
  int local_170 [2];
  longlong *local_168;
  longlong local_160;
  undefined8 *local_158;
  undefined8 *local_150;
  undefined8 *local_148;
  int *local_140;
  undefined8 *local_138;
  undefined1 local_130 [8];
  undefined8 local_128;
  longlong local_120;
  longlong *local_118;
  undefined1 local_110;
  undefined7 uStack_10f;
  ulonglong local_100;
  ulonglong local_f8;
  void *local_f0 [3];
  ulonglong local_d8;
  undefined8 local_c8;
  ulonglong local_48;
  longlong lVar22;
  
  local_128 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1d8;
  local_198 = 0;
  param_3 = (longlong *)*param_3;
  plVar20 = (longlong *)*param_3;
  local_180 = param_1;
  local_178 = param_2;
  local_168 = param_3;
  local_160 = param_4;
  iVar12 = 0;
  if (plVar20 != param_3) {
    do {
      uVar3 = *(undefined4 *)((longlong)plVar20 + 0x1c);
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_180108f30(&DAT_1802b2890,&local_190,uVar3);
      plVar6 = local_188;
      if ((local_190 == 0) || (iVar12 = *(int *)(local_190 + 0x50), iVar12 == 100000)) {
        if (local_188 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_188 + 1;
          lVar22 = *plVar1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)lVar22 == 1) {
            (**(code **)*local_188)(local_188);
            LOCK();
            piVar2 = (int *)((longlong)plVar6 + 0xc);
            iVar12 = *piVar2;
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (iVar12 == 1) {
              (**(code **)(*local_188 + 8))();
            }
          }
        }
      }
      else {
        if (param_5 == 2) {
          puVar4 = *(undefined8 **)(param_1 + 0x3d0);
          cVar10 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar7 = puVar4;
          puVar19 = (undefined8 *)puVar4[1];
          while (cVar10 == '\0') {
            if (*(int *)(puVar19 + 4) < iVar12) {
              puVar17 = (undefined8 *)puVar19[2];
              puVar19 = puVar7;
            }
            else {
              puVar17 = (undefined8 *)*puVar19;
            }
            puVar7 = puVar19;
            puVar19 = puVar17;
            cVar10 = *(char *)((longlong)puVar17 + 0x19);
          }
          if ((puVar7 == puVar4) || (iVar12 < *(int *)(puVar7 + 4))) {
            local_138 = puVar4;
            ppuVar13 = &local_138;
          }
          else {
            local_148 = puVar7;
            ppuVar13 = &local_148;
          }
          if (*ppuVar13 != puVar4) {
            cVar10 = *(char *)((longlong)puVar4[1] + 0x19);
            puVar7 = puVar4;
            puVar17 = (undefined8 *)puVar4[1];
            while (cVar10 == '\0') {
              if (*(int *)(puVar17 + 4) < iVar12) {
                puVar16 = (undefined8 *)puVar17[2];
                puVar17 = puVar7;
              }
              else {
                puVar16 = (undefined8 *)*puVar17;
              }
              puVar7 = puVar17;
              puVar17 = puVar16;
              cVar10 = *(char *)((longlong)puVar16 + 0x19);
            }
            local_170[0] = iVar12;
            if ((puVar7 == puVar4) || (iVar12 < *(int *)(puVar7 + 4))) {
              local_140 = local_170;
              local_1b8 = FUN_180072340(param_1 + 0x3d0,puVar19,&local_140);
              FUN_180072390(param_1 + 0x3d0,local_130,puVar7,local_1b8 + 0x20);
            }
          }
        }
        lVar22 = -1;
        local_c8._0_1_ = '\0';
        memset((void *)((longlong)&local_c8 + 1),0,0x7f);
        sprintf_s((char *)&local_c8,0x80,"procedure-%d-data");
        local_f8 = 0xf;
        local_100 = 0;
        local_110 = 0;
        if ((char)local_c8 == '\0') {
          lVar21 = 0;
        }
        else {
          do {
            lVar21 = lVar22 + 1;
            lVar8 = lVar22 + 1;
            lVar22 = lVar21;
          } while (*(char *)((longlong)&local_c8 + lVar8) != '\0');
        }
        FUN_180006300(&local_110,&local_c8,lVar21);
        uVar9 = local_100;
        puVar4 = *(undefined8 **)(param_4 + 8);
        puVar25 = (undefined1 *)CONCAT71(uStack_10f,local_110);
        cVar10 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar7 = puVar4;
        puVar19 = (undefined8 *)puVar4[1];
        uVar24 = local_f8;
        while (cVar10 == '\0') {
          puVar17 = puVar19 + 4;
          puVar18 = &local_110;
          if (0xf < uVar24) {
            puVar18 = puVar25;
          }
          uVar5 = puVar19[6];
          if (0xf < (ulonglong)puVar19[7]) {
            puVar17 = (undefined8 *)*puVar17;
          }
          uVar23 = uVar9;
          if (uVar5 < uVar9) {
            uVar23 = uVar5;
          }
          if (uVar23 == 0) {
            uVar11 = 0;
          }
          else {
            uVar11 = memcmp(puVar17,puVar18,uVar23);
            puVar25 = (undefined1 *)CONCAT71(uStack_10f,local_110);
            uVar24 = local_f8;
          }
          if (uVar11 == 0) {
            if (uVar5 < uVar9) {
              uVar11 = 0xffffffff;
            }
            else {
              uVar11 = (uint)(uVar5 != uVar9);
            }
          }
          if ((int)uVar11 < 0) {
            puVar17 = (undefined8 *)puVar19[2];
            puVar19 = puVar7;
          }
          else {
            puVar17 = (undefined8 *)*puVar19;
          }
          puVar7 = puVar19;
          puVar19 = puVar17;
          param_3 = local_168;
          cVar10 = *(char *)((longlong)puVar17 + 0x19);
        }
        if (puVar7 == puVar4) {
LAB_18006ad7c:
          local_150 = puVar4;
          ppuVar13 = &local_150;
        }
        else {
          puVar19 = puVar7 + 4;
          uVar5 = puVar7[6];
          if (0xf < (ulonglong)puVar7[7]) {
            puVar19 = (undefined8 *)*puVar19;
          }
          puVar18 = &local_110;
          if (0xf < uVar24) {
            puVar18 = puVar25;
          }
          uVar23 = uVar5;
          if (uVar9 < uVar5) {
            uVar23 = uVar9;
          }
          if (uVar23 == 0) {
            uVar11 = 0;
          }
          else {
            uVar11 = memcmp(puVar18,puVar19,uVar23);
            puVar25 = (undefined1 *)CONCAT71(uStack_10f,local_110);
            uVar24 = local_f8;
          }
          if (uVar11 == 0) {
            if (uVar9 < uVar5) {
              uVar11 = 0xffffffff;
            }
            else {
              uVar11 = (uint)(uVar9 != uVar5);
            }
          }
          if ((int)uVar11 < 0) goto LAB_18006ad7c;
          local_158 = puVar7;
          ppuVar13 = &local_158;
        }
        puVar4 = *ppuVar13;
        if (0xf < uVar24) {
          operator_delete(puVar25);
        }
        param_4 = local_160;
        lVar22 = local_190;
        local_f8 = 0xf;
        local_100 = 0;
        local_110 = 0;
        if (puVar4 == *(undefined8 **)(local_160 + 8)) {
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
          plVar20 = DAT_1802b2240;
          lVar22 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar22 == 0) {
            if (plVar20 != (longlong *)0x0) {
              LOCK();
              plVar6 = plVar20 + 1;
              *(int *)plVar6 = (int)*plVar6 + -1;
              UNLOCK();
              if ((int)*plVar6 == 0) {
                (**(code **)*plVar20)(plVar20);
                LOCK();
                piVar2 = (int *)((longlong)plVar20 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar20 + 8))(plVar20);
                }
              }
            }
          }
          else {
            iVar12 = *(int *)(lVar22 + 0x40);
            if (plVar20 != (longlong *)0x0) {
              LOCK();
              plVar6 = plVar20 + 1;
              *(int *)plVar6 = (int)*plVar6 + -1;
              UNLOCK();
              if ((int)*plVar6 == 0) {
                (**(code **)*plVar20)(plVar20);
                LOCK();
                piVar2 = (int *)((longlong)plVar20 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar20 + 8))(plVar20);
                }
              }
            }
            if (iVar12 < 5) {
              uVar3 = *(undefined4 *)(local_190 + 0x50);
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
              local_1b0 = FUN_180006450(local_178);
              local_1a0 = &local_c8;
              local_1b8 = CONCAT44(local_1b8._4_4_,0x1e34);
              local_1a8 = uVar3;
              FUN_180015b40(&DAT_1802b2230,4,
                            "[%s@%d] %s Can not find any data for procedure[%d], name=%s",
                            "CControlDelegate::LoadProcedureDataFromMem");
            }
          }
          plVar20 = local_188;
          if (local_188 == (longlong *)0x0) {
            return -0x1fffffe8;
          }
          LOCK();
          plVar6 = local_188 + 1;
          lVar22 = *plVar6;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          if ((int)lVar22 != 1) {
            return -0x1fffffe8;
          }
          (**(code **)*local_188)(local_188);
          LOCK();
          piVar2 = (int *)((longlong)plVar20 + 0xc);
          iVar12 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
LAB_18006b0fc:
          if (iVar12 != 1) {
            return -0x1fffffe8;
          }
          (**(code **)(*local_188 + 8))();
          return -0x1fffffe8;
        }
        plVar6 = (longlong *)puVar4[9];
        local_120 = puVar4[8];
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar6 + 1) = (int)plVar6[1] + 1;
          UNLOCK();
        }
        local_118 = plVar6;
        if (local_120 == 0) {
          cVar10 = FUN_18001dbc0(4);
          if (cVar10 != '\0') {
            uVar3 = *(undefined4 *)(local_190 + 0x50);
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
            local_1b0 = FUN_180006450(local_178);
            local_1b8 = CONCAT44(local_1b8._4_4_,0x1e3c);
            local_1a8 = uVar3;
            FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] %s Procedure[%d] data is empty",
                          "CControlDelegate::LoadProcedureDataFromMem");
          }
          if (plVar6 != (longlong *)0x0) {
            LOCK();
            plVar20 = plVar6 + 1;
            *(int *)plVar20 = (int)*plVar20 + -1;
            UNLOCK();
            if ((int)*plVar20 == 0) {
              (**(code **)*plVar6)(plVar6);
              LOCK();
              piVar2 = (int *)((longlong)plVar6 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar6 + 8))(plVar6);
              }
            }
          }
          plVar20 = local_188;
          if (local_188 == (longlong *)0x0) {
            return -0x1fffffe8;
          }
          LOCK();
          plVar6 = local_188 + 1;
          lVar22 = *plVar6;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          if ((int)lVar22 != 1) {
            return -0x1fffffe8;
          }
          (**(code **)*local_188)(local_188);
          LOCK();
          piVar2 = (int *)((longlong)plVar20 + 0xc);
          iVar12 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          goto LAB_18006b0fc;
        }
        if ((0 < *(int *)(puVar4 + 10)) &&
           (iVar12 = FUN_1800e19b0(local_190), local_198 = iVar12, iVar12 != 0)) {
          cVar10 = FUN_18001dbc0(4);
          if (cVar10 != '\0') {
            local_1a0 = (longlong *)FUN_18008f870(local_f0,iVar12);
            if (0xf < (ulonglong)local_1a0[3]) {
              local_1a0 = (longlong *)*local_1a0;
            }
            uVar3 = *(undefined4 *)(lVar22 + 0x50);
            uVar14 = FUN_180006450(local_178);
            uVar15 = FUN_18001db50();
            local_1b8 = CONCAT44(local_1b8._4_4_,0x1e47);
            local_1b0 = uVar14;
            local_1a8 = uVar3;
            FUN_180015b40(uVar15,4,"[%s@%d] %s Import procedure[%d] data failed, error code=%s",
                          "CControlDelegate::LoadProcedureDataFromMem");
            if (0xf < local_d8) {
              operator_delete(local_f0[0]);
            }
          }
          if (plVar6 != (longlong *)0x0) {
            LOCK();
            plVar20 = plVar6 + 1;
            *(int *)plVar20 = (int)*plVar20 + -1;
            UNLOCK();
            if ((int)*plVar20 == 0) {
              (**(code **)*plVar6)(plVar6);
              LOCK();
              piVar2 = (int *)((longlong)plVar6 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar6 + 8))(plVar6);
              }
            }
          }
          plVar20 = local_188;
          if (local_188 == (longlong *)0x0) {
            return local_198;
          }
          LOCK();
          plVar6 = local_188 + 1;
          lVar22 = *plVar6;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          if ((int)lVar22 != 1) {
            return local_198;
          }
          (**(code **)*local_188)(local_188);
          LOCK();
          piVar2 = (int *)((longlong)plVar20 + 0xc);
          iVar12 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar12 != 1) {
            return local_198;
          }
          (**(code **)(*local_188 + 8))();
          return local_198;
        }
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar6 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar6)(plVar6);
            LOCK();
            piVar2 = (int *)((longlong)plVar6 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar6 + 8))(plVar6);
            }
          }
        }
        plVar6 = local_188;
        param_1 = local_180;
        if (local_188 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_188 + 1;
          lVar22 = *plVar1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)lVar22 == 1) {
            (**(code **)*local_188)(local_188);
            LOCK();
            piVar2 = (int *)((longlong)plVar6 + 0xc);
            iVar12 = *piVar2;
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            param_1 = local_180;
            if (iVar12 == 1) {
              (**(code **)(*local_188 + 8))();
              param_1 = local_180;
            }
          }
        }
      }
      if (*(char *)((longlong)plVar20 + 0x19) == '\0') {
        plVar6 = (longlong *)plVar20[2];
        if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
          cVar10 = *(char *)(*plVar6 + 0x19);
          plVar20 = plVar6;
          plVar6 = (longlong *)*plVar6;
          while (cVar10 == '\0') {
            cVar10 = *(char *)(*plVar6 + 0x19);
            plVar20 = plVar6;
            plVar6 = (longlong *)*plVar6;
          }
        }
        else {
          cVar10 = *(char *)(plVar20[1] + 0x19);
          plVar1 = (longlong *)plVar20[1];
          plVar6 = plVar20;
          while ((plVar20 = plVar1, cVar10 == '\0' && (plVar6 == (longlong *)plVar20[2]))) {
            cVar10 = *(char *)(plVar20[1] + 0x19);
            plVar1 = (longlong *)plVar20[1];
            plVar6 = plVar20;
          }
        }
      }
      iVar12 = local_198;
    } while (plVar20 != param_3);
  }
  return iVar12;
}

