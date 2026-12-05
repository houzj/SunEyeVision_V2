
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180069330(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  undefined4 uVar4;
  longlong lVar5;
  char *pcVar6;
  bool bVar7;
  longlong lVar8;
  char cVar9;
  uint uVar10;
  int iVar11;
  int *piVar12;
  undefined8 *puVar13;
  undefined8 uVar14;
  char *pcVar15;
  ulonglong uVar16;
  size_t sVar17;
  longlong *plVar18;
  uint uVar19;
  uint uVar20;
  ulonglong uVar21;
  undefined1 auStack_178 [32];
  undefined4 local_158;
  char *local_150;
  undefined8 *local_148;
  uint local_138;
  int *local_130;
  longlong local_128;
  longlong local_120;
  longlong *local_118;
  longlong local_110;
  longlong local_108;
  undefined8 local_100;
  undefined1 local_f8;
  undefined7 uStack_f7;
  undefined8 local_e8;
  ulonglong local_e0;
  undefined1 local_d8;
  undefined7 uStack_d7;
  undefined8 local_c8;
  ulonglong local_c0;
  void *local_b8 [3];
  ulonglong local_a0;
  void *local_98 [3];
  ulonglong local_80;
  void *local_78 [3];
  ulonglong local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_100 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_178;
  uVar20 = 0;
  local_138 = 0;
  iVar11 = 0;
  local_128 = 0;
  iVar3 = *(int *)(param_1 + 0x530);
  if (0 < iVar3) {
    local_110 = param_1;
    piVar12 = operator_new(0x58484);
    local_128 = 0;
    local_130 = piVar12;
    local_108 = (longlong)iVar3;
    if (0 < iVar3) {
      do {
        lVar5 = *(longlong *)(*(longlong *)(param_1 + 0x538) + 8 + local_128 * 8);
        uVar4 = *(undefined4 *)(lVar5 + 0x30);
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_18010ab20(&DAT_1802b2890,&local_120,uVar4);
        lVar8 = local_120;
        if (local_120 != 0) {
          puVar13 = (undefined8 *)FUN_18001ec50(local_120,local_78);
          uVar19 = uVar20 | 1;
          uVar21 = puVar13[2];
          if (0xf < (ulonglong)puVar13[3]) {
            puVar13 = (undefined8 *)*puVar13;
          }
          sVar17 = 0x14;
          if (uVar21 < 0x14) {
            sVar17 = uVar21;
          }
          local_138 = uVar19;
          if (sVar17 == 0) {
            uVar10 = 0;
          }
          else {
            uVar10 = memcmp(puVar13,"GlobalVariableModule",sVar17);
          }
          if (uVar10 == 0) {
            if (uVar21 < 0x14) {
              uVar10 = 0xffffffff;
            }
            else {
              uVar10 = (uint)(uVar21 != 0x14);
            }
          }
          if (uVar10 == 0) {
LAB_180069564:
            uVar20 = uVar19;
            bVar7 = true;
          }
          else {
            puVar13 = (undefined8 *)FUN_18001ec50(lVar8,&local_f8);
            uVar19 = uVar20 | 3;
            uVar21 = puVar13[2];
            if (0xf < (ulonglong)puVar13[3]) {
              puVar13 = (undefined8 *)*puVar13;
            }
            sVar17 = 0x13;
            if (uVar21 < 0x13) {
              sVar17 = uVar21;
            }
            local_138 = uVar19;
            if (sVar17 == 0) {
              uVar10 = 0;
            }
            else {
              uVar10 = memcmp(puVar13,"LocalVariableModule",sVar17);
            }
            if (uVar10 == 0) {
              if (uVar21 < 0x13) {
                uVar10 = 0xffffffff;
              }
              else {
                uVar10 = (uint)(uVar21 != 0x13);
              }
            }
            if (uVar10 == 0) goto LAB_180069564;
            puVar13 = (undefined8 *)FUN_18001ec50(lVar8,&local_d8);
            uVar20 = uVar20 | 7;
            uVar21 = puVar13[2];
            if (0xf < (ulonglong)puVar13[3]) {
              puVar13 = (undefined8 *)*puVar13;
            }
            sVar17 = 0xd;
            if (uVar21 < 0xd) {
              sVar17 = uVar21;
            }
            local_138 = uVar20;
            if (sVar17 == 0) {
              uVar10 = 0;
            }
            else {
              uVar10 = memcmp(puVar13,"ProcedureComm",sVar17);
            }
            if (uVar10 == 0) {
              if (uVar21 < 0xd) {
                uVar10 = 0xffffffff;
              }
              else {
                uVar10 = (uint)(uVar21 != 0xd);
              }
            }
            uVar19 = uVar20;
            if (uVar10 == 0) goto LAB_180069564;
            bVar7 = false;
          }
          if ((uVar20 & 4) != 0) {
            uVar20 = uVar20 & 0xfffffffb;
            local_138 = uVar20;
            if (0xf < local_c0) {
              operator_delete((void *)CONCAT71(uStack_d7,local_d8));
            }
            local_c0 = 0xf;
            local_c8 = 0;
            local_d8 = 0;
          }
          if ((uVar20 & 2) != 0) {
            uVar20 = uVar20 & 0xfffffffd;
            local_138 = uVar20;
            if (0xf < local_e0) {
              operator_delete((void *)CONCAT71(uStack_f7,local_f8));
            }
            local_e0 = 0xf;
            local_e8 = 0;
            local_f8 = 0;
          }
          if (((uVar20 & 1) != 0) &&
             (uVar20 = uVar20 & 0xfffffffe, local_138 = uVar20, 0xf < local_60)) {
            operator_delete(local_78[0]);
          }
          if (bVar7) {
            puVar13 = (undefined8 *)FUN_18001ec50(lVar8,local_b8);
            uVar21 = puVar13[2];
            if (0xf < (ulonglong)puVar13[3]) {
              puVar13 = (undefined8 *)*puVar13;
            }
            sVar17 = 0xd;
            if (uVar21 < 0xd) {
              sVar17 = uVar21;
            }
            if (sVar17 == 0) {
              uVar19 = 0;
            }
            else {
              uVar19 = memcmp(puVar13,"ProcedureComm",sVar17);
            }
            if (uVar19 == 0) {
              if (uVar21 < 0xd) {
                uVar19 = 0xffffffff;
              }
              else {
                uVar19 = (uint)(uVar21 != 0xd);
              }
            }
            if (0xf < local_a0) {
              operator_delete(local_b8[0]);
            }
            pcVar15 = "##ImportModuleData##";
            if (uVar19 != 0) {
              pcVar15 = "GlobalValueList-str";
            }
            piVar12 = local_130;
            if (0 < *(int *)(lVar5 + 0x20)) {
              lVar5 = *(longlong *)(*(longlong *)(lVar5 + 0x28) + 8);
              cVar9 = FUN_18001dbc0(2);
              if (cVar9 != '\0') {
                pcVar6 = *(char **)(*(longlong *)(lVar5 + 0x20) + 0x10);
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
                local_158 = 0x1d4b;
                local_150 = pcVar6;
                FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Global value data size is %d",
                              "CControlDelegate::UpdateCurrentConfigOfSolution");
              }
              plVar18 = *(longlong **)(lVar5 + 0x20);
              plVar1 = plVar18 + 2;
              if (0xf < (ulonglong)plVar18[3]) {
                plVar18 = (longlong *)*plVar18;
              }
              local_158 = (undefined4)*plVar1;
              iVar11 = FUN_180043110(local_110,uVar4,pcVar15,plVar18);
              piVar12 = local_130;
              if ((iVar11 != 0) && (cVar9 = FUN_18001dbc0(4), piVar12 = local_130, cVar9 != '\0')) {
                puVar13 = (undefined8 *)FUN_18008f870(local_98,iVar11);
                if (0xf < (ulonglong)puVar13[3]) {
                  puVar13 = (undefined8 *)*puVar13;
                }
                uVar14 = FUN_18001db50();
                local_158 = 0x1d4f;
                local_150 = pcVar15;
                local_148 = puVar13;
                FUN_180015b40(uVar14,4,
                              "[%s@%d] Set %s for global varialble module failed, error code=%s",
                              "CControlDelegate::UpdateCurrentConfigOfSolution");
                piVar12 = local_130;
                if (0xf < local_80) {
                  operator_delete(local_98[0]);
                  piVar12 = local_130;
                }
              }
            }
          }
          else {
            uVar16 = 0;
            *piVar12 = 0;
            iVar3 = *(int *)(lVar5 + 0x20);
            uVar21 = uVar16;
            if (0 < (longlong)iVar3) {
              do {
                iVar11 = (int)uVar21;
                sprintf_s((char *)(piVar12 + (longlong)iVar11 * 0x161 + 1),0x104,"%s");
                sprintf_s((char *)(piVar12 + (longlong)iVar11 * 0x161 + 0x42),0x400,"%s");
                *local_130 = *local_130 + 1;
                uVar21 = (ulonglong)(iVar11 + 1);
                uVar16 = uVar16 + 1;
                piVar12 = local_130;
              } while ((longlong)uVar16 < (longlong)iVar3);
            }
            iVar11 = FUN_180042760(local_110,*(undefined4 *)(lVar5 + 0x30),piVar12);
            if (iVar11 != 0) {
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
              plVar1 = DAT_1802b2240;
              lVar8 = DAT_1802b2238;
              if (DAT_1802b2240 != (longlong *)0x0) {
                LOCK();
                *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
                UNLOCK();
                uVar20 = local_138;
              }
              if (lVar8 == 0) {
                if (plVar1 != (longlong *)0x0) {
                  LOCK();
                  plVar18 = plVar1 + 1;
                  *(int *)plVar18 = (int)*plVar18 + -1;
                  UNLOCK();
                  uVar20 = local_138;
                  if ((int)*plVar18 == 0) {
                    (**(code **)*plVar1)(plVar1);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar1 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    uVar20 = local_138;
                    if (*piVar2 == 0) {
                      (**(code **)(*plVar1 + 8))(plVar1);
                      uVar20 = local_138;
                    }
                  }
                }
                bVar7 = false;
              }
              else {
                bVar7 = *(int *)(lVar8 + 0x40) < 5;
                uVar20 = local_138;
                if (plVar1 != (longlong *)0x0) {
                  LOCK();
                  plVar18 = plVar1 + 1;
                  *(int *)plVar18 = (int)*plVar18 + -1;
                  UNLOCK();
                  if ((int)*plVar18 == 0) {
                    (**(code **)*plVar1)(plVar1);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar1 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    uVar20 = local_138;
                    if (*piVar2 == 0) {
                      (**(code **)(*plVar1 + 8))(plVar1);
                      uVar20 = local_138;
                    }
                  }
                }
              }
              if (bVar7) {
                puVar13 = (undefined8 *)FUN_18008f870(local_58,iVar11);
                if (0xf < (ulonglong)puVar13[3]) {
                  puVar13 = (undefined8 *)*puVar13;
                }
                uVar4 = *(undefined4 *)(lVar5 + 0x30);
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
                local_150 = (char *)CONCAT44(local_150._4_4_,uVar4);
                local_158 = 0x1d65;
                local_148 = puVar13;
                FUN_180015b40(&DAT_1802b2230,4,
                              "[%s@%d] Set modudle param failed, module id=%d, error code=%s",
                              "CControlDelegate::UpdateCurrentConfigOfSolution");
                if (0xf < local_40) {
                  operator_delete(local_58[0]);
                }
              }
            }
          }
        }
        plVar1 = local_118;
        if (local_118 != (longlong *)0x0) {
          LOCK();
          plVar18 = local_118 + 1;
          *(int *)plVar18 = (int)*plVar18 + -1;
          UNLOCK();
          uVar20 = local_138;
          if ((int)*plVar18 == 0) {
            (**(code **)*local_118)(local_118);
            LOCK();
            piVar2 = (int *)((longlong)plVar1 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            uVar20 = local_138;
            if (*piVar2 == 0) {
              (**(code **)(*local_118 + 8))();
              uVar20 = local_138;
            }
          }
        }
        local_128 = local_128 + 1;
        param_1 = local_110;
      } while (local_128 < local_108);
    }
    if (piVar12 != (int *)0x0) {
      operator_delete(piVar12);
    }
  }
  return iVar11;
}

