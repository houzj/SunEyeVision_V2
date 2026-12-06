
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18011a240(longlong param_1,int param_2,undefined4 *param_3,int param_4,int *param_5)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  code *pcVar6;
  undefined8 **ppuVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  undefined8 *******pppppppuVar12;
  longlong *plVar13;
  int iVar14;
  longlong lVar15;
  ulonglong uVar16;
  longlong lVar17;
  undefined8 *puVar18;
  ulonglong uVar19;
  longlong *plVar20;
  undefined1 auStack_108 [32];
  undefined4 local_e8;
  undefined8 ******local_e0;
  longlong *local_d8;
  longlong *plStack_d0;
  longlong *local_c8;
  undefined8 local_c0;
  undefined8 *local_b8;
  undefined8 *local_b0;
  int *local_a8;
  undefined8 *local_a0;
  undefined8 *local_98;
  undefined8 local_90;
  undefined8 *local_88;
  undefined8 ******local_80 [3];
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_90 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  local_a8 = param_5;
  local_d8 = (longlong *)0x0;
  plStack_d0 = (longlong *)0x0;
  plVar11 = (longlong *)0x0;
  local_c8 = (longlong *)0x0;
  plVar20 = (longlong *)0x0;
  local_c0._0_4_ = param_2;
  local_c0._4_4_ = param_2;
  while( true ) {
    puVar4 = *(undefined8 **)(param_1 + 0x80);
    cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
    puVar5 = puVar4;
    puVar10 = (undefined8 *)puVar4[1];
    while (cVar3 == '\0') {
      if (*(int *)((longlong)puVar10 + 0x1c) < param_2) {
        puVar9 = (undefined8 *)puVar10[2];
        puVar10 = puVar5;
      }
      else {
        puVar9 = (undefined8 *)*puVar10;
      }
      puVar5 = puVar10;
      puVar10 = puVar9;
      cVar3 = *(char *)((longlong)puVar9 + 0x19);
    }
    if ((puVar5 == puVar4) || (param_2 < *(int *)((longlong)puVar5 + 0x1c))) {
      local_a0 = puVar4;
      ppuVar7 = &local_a0;
    }
    else {
      local_b0 = puVar5;
      ppuVar7 = &local_b0;
    }
    local_88 = *ppuVar7;
    if (local_88 == *(undefined8 **)(param_1 + 0x80)) break;
    param_2 = *(int *)(local_88 + 4);
    local_c0._0_4_ = param_2;
    if ((&local_c0 < plStack_d0) && (plVar20 <= &local_c0)) {
      lVar17 = (longlong)&local_c0 - (longlong)plVar20;
      if ((plStack_d0 == plVar11) && ((longlong)plVar11 - (longlong)plStack_d0 >> 2 == 0)) {
        lVar15 = (longlong)plStack_d0 - (longlong)plVar20 >> 2;
        if (lVar15 == 0x3fffffffffffffff) {
          std::_Xlength_error("vector<T> too long");
          pcVar6 = (code *)swi(3);
          (*pcVar6)();
          return;
        }
        uVar16 = lVar15 + 1;
        uVar19 = (longlong)plVar11 - (longlong)plVar20 >> 2;
        if (0x3fffffffffffffff - (uVar19 >> 1) < uVar19) {
          uVar19 = 0;
        }
        else {
          uVar19 = uVar19 + (uVar19 >> 1);
        }
        if (uVar19 < uVar16) {
          uVar19 = uVar16;
        }
        FUN_18001f0a0(&local_d8,uVar19);
        plVar11 = local_c8;
        plVar20 = local_d8;
      }
      if (plStack_d0 != (longlong *)0x0) {
        *(int *)plStack_d0 = *(int *)((longlong)plVar20 + (lVar17 >> 2) * 4);
      }
      plStack_d0 = (longlong *)((longlong)plStack_d0 + 4);
    }
    else {
      if ((plStack_d0 == plVar11) && ((longlong)plVar11 - (longlong)plStack_d0 >> 2 == 0)) {
        lVar17 = (longlong)plStack_d0 - (longlong)plVar20 >> 2;
        if (lVar17 == 0x3fffffffffffffff) {
          std::_Xlength_error("vector<T> too long");
          pcVar6 = (code *)swi(3);
          (*pcVar6)();
          return;
        }
        uVar16 = lVar17 + 1;
        uVar19 = (longlong)plVar11 - (longlong)plVar20 >> 2;
        if (0x3fffffffffffffff - (uVar19 >> 1) < uVar19) {
          uVar19 = 0;
        }
        else {
          uVar19 = uVar19 + (uVar19 >> 1);
        }
        if (uVar19 < uVar16) {
          uVar19 = uVar16;
        }
        FUN_18001f0a0(&local_d8,uVar19);
        plVar11 = local_c8;
        plVar20 = local_d8;
      }
      if (plStack_d0 != (longlong *)0x0) {
        *(int *)plStack_d0 = param_2;
      }
      plStack_d0 = (longlong *)((longlong)plStack_d0 + 4);
    }
  }
  plVar13 = (longlong *)(param_1 + 0x10);
  if (param_2 != local_c0._4_4_) {
    plVar13 = (longlong *)(param_1 + 0x30);
  }
  puVar4 = *(undefined8 **)*plVar13;
  do {
    if (puVar4 == (undefined8 *)*plVar13) {
LAB_18011a64c:
      iVar14 = (int)((longlong)plStack_d0 - (longlong)plVar20 >> 2);
      *local_a8 = iVar14;
      if (iVar14 < param_4) {
        param_4 = iVar14;
      }
      lVar17 = (longlong)param_4;
      if (0 < param_4) {
        lVar15 = (longlong)plVar20 - (longlong)param_3;
        do {
          *param_3 = *(undefined4 *)(lVar15 + (longlong)param_3);
          param_3 = param_3 + 1;
          lVar17 = lVar17 + -1;
        } while (lVar17 != 0);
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
      plVar11 = DAT_1802b2240;
      lVar17 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
        plVar20 = local_d8;
      }
      if (lVar17 == 0) {
        if (plVar11 != (longlong *)0x0) {
          LOCK();
          plVar13 = plVar11 + 1;
          *(int *)plVar13 = (int)*plVar13 + -1;
          UNLOCK();
          plVar20 = local_d8;
          if ((int)*plVar13 == 0) {
            (**(code **)*plVar11)(plVar11);
            LOCK();
            piVar2 = (int *)((longlong)plVar11 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            plVar20 = local_d8;
            if (*piVar2 == 0) {
              (**(code **)(*plVar11 + 8))(plVar11);
              plVar20 = local_d8;
            }
          }
        }
      }
      else {
        iVar14 = *(int *)(lVar17 + 0x40);
        if (plVar11 != (longlong *)0x0) {
          LOCK();
          plVar20 = plVar11 + 1;
          *(int *)plVar20 = (int)*plVar20 + -1;
          UNLOCK();
          if ((int)*plVar20 == 0) {
            (**(code **)*plVar11)(plVar11);
            LOCK();
            piVar2 = (int *)((longlong)plVar11 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar11 + 8))(plVar11);
            }
          }
        }
        plVar20 = local_d8;
        if (iVar14 < 1) {
          FUN_1800e3920(local_80,local_c0._4_4_);
          plVar13 = plStack_d0;
          plVar20 = local_d8;
          for (plVar11 = local_d8; plVar11 != plVar13; plVar11 = (longlong *)((longlong)plVar11 + 4)
              ) {
            lVar17 = *plVar11;
            FUN_18001f5e0(local_80,&DAT_1802316a8,2);
            uVar8 = FUN_1800e3920(local_60,(int)lVar17);
            FUN_18001f7a0(local_80,uVar8,0,0xffffffffffffffff);
            if (0xf < local_48) {
              operator_delete(local_60[0]);
            }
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
          plVar11 = DAT_1802b2240;
          lVar17 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
            plVar20 = local_d8;
          }
          if (lVar17 == 0) {
            if (plVar11 != (longlong *)0x0) {
              LOCK();
              plVar13 = plVar11 + 1;
              *(int *)plVar13 = (int)*plVar13 + -1;
              UNLOCK();
              plVar20 = local_d8;
              if ((int)*plVar13 == 0) {
                (**(code **)*plVar11)(plVar11);
                LOCK();
                piVar2 = (int *)((longlong)plVar11 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                plVar20 = local_d8;
                if (*piVar2 == 0) {
                  (**(code **)(*plVar11 + 8))(plVar11);
                  plVar20 = local_d8;
                }
              }
            }
          }
          else {
            iVar14 = *(int *)(lVar17 + 0x40);
            if (plVar11 != (longlong *)0x0) {
              LOCK();
              plVar20 = plVar11 + 1;
              *(int *)plVar20 = (int)*plVar20 + -1;
              UNLOCK();
              if ((int)*plVar20 == 0) {
                (**(code **)*plVar11)(plVar11);
                LOCK();
                piVar2 = (int *)((longlong)plVar11 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar11 + 8))(plVar11);
                }
              }
            }
            plVar20 = local_d8;
            if (iVar14 < 1) {
              pppppppuVar12 = local_80;
              if (0xf < local_68) {
                pppppppuVar12 = (undefined8 *******)local_80[0];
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
              local_e8 = 0xd4a;
              local_e0 = pppppppuVar12;
              FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] Module container link %s",
                            "CTopoDataMgr::GetModuleContainerLink");
              plVar20 = local_d8;
            }
          }
          if (0xf < local_68) {
            operator_delete(local_80[0]);
          }
        }
      }
      if (plVar20 != (longlong *)0x0) {
        operator_delete(plVar20);
      }
      return;
    }
    plVar1 = puVar4 + 4;
    puVar5 = (undefined8 *)puVar4[5];
    cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
    puVar10 = puVar5;
    puVar9 = (undefined8 *)puVar5[1];
    while (cVar3 == '\0') {
      if (*(int *)((longlong)puVar9 + 0x1c) < param_2) {
        puVar18 = (undefined8 *)puVar9[2];
        puVar9 = puVar10;
      }
      else {
        puVar18 = (undefined8 *)*puVar9;
      }
      puVar10 = puVar9;
      puVar9 = puVar18;
      cVar3 = *(char *)((longlong)puVar18 + 0x19);
    }
    if ((puVar10 == puVar5) || (param_2 < *(int *)((longlong)puVar10 + 0x1c))) {
      local_b8 = puVar5;
      ppuVar7 = &local_b8;
    }
    else {
      local_98 = puVar10;
      ppuVar7 = &local_98;
    }
    if (*ppuVar7 != puVar5) {
      if ((plVar1 < plStack_d0) && (plVar20 <= plVar1)) {
        lVar17 = (longlong)plVar1 - (longlong)plVar20;
        if ((plStack_d0 == plVar11) && ((longlong)plVar11 - (longlong)plStack_d0 >> 2 == 0)) {
          lVar15 = (longlong)plStack_d0 - (longlong)plVar20 >> 2;
          if (lVar15 == 0x3fffffffffffffff) {
            std::_Xlength_error("vector<T> too long");
            pcVar6 = (code *)swi(3);
            (*pcVar6)();
            return;
          }
          uVar16 = lVar15 + 1;
          uVar19 = (longlong)plVar11 - (longlong)plVar20 >> 2;
          if (0x3fffffffffffffff - (uVar19 >> 1) < uVar19) {
            uVar19 = 0;
          }
          else {
            uVar19 = uVar19 + (uVar19 >> 1);
          }
          if (uVar19 < uVar16) {
            uVar19 = uVar16;
          }
          FUN_18001f0a0(&local_d8,uVar19);
          plVar20 = local_d8;
        }
        if (plStack_d0 != (longlong *)0x0) {
          iVar14 = *(int *)((longlong)plVar20 + (lVar17 >> 2) * 4);
LAB_18011a641:
          *(int *)plStack_d0 = iVar14;
        }
      }
      else {
        if ((plStack_d0 == plVar11) && ((longlong)plVar11 - (longlong)plStack_d0 >> 2 == 0)) {
          lVar17 = (longlong)plStack_d0 - (longlong)plVar20 >> 2;
          if (lVar17 == 0x3fffffffffffffff) {
            std::_Xlength_error("vector<T> too long");
            pcVar6 = (code *)swi(3);
            (*pcVar6)();
            return;
          }
          uVar16 = lVar17 + 1;
          uVar19 = (longlong)plVar11 - (longlong)plVar20 >> 2;
          if (0x3fffffffffffffff - (uVar19 >> 1) < uVar19) {
            uVar19 = 0;
          }
          else {
            uVar19 = uVar19 + (uVar19 >> 1);
          }
          if (uVar19 < uVar16) {
            uVar19 = uVar16;
          }
          FUN_18001f0a0(&local_d8,uVar19);
          plVar20 = local_d8;
        }
        if (plStack_d0 != (longlong *)0x0) {
          iVar14 = (int)*plVar1;
          goto LAB_18011a641;
        }
      }
      plStack_d0 = (longlong *)((longlong)plStack_d0 + 4);
      goto LAB_18011a64c;
    }
    if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
      puVar5 = (undefined8 *)puVar4[2];
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        cVar3 = *(char *)((longlong)*puVar5 + 0x19);
        puVar4 = puVar5;
        puVar5 = (undefined8 *)*puVar5;
        while (cVar3 == '\0') {
          cVar3 = *(char *)((longlong)*puVar5 + 0x19);
          puVar4 = puVar5;
          puVar5 = (undefined8 *)*puVar5;
        }
      }
      else {
        cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar10 = (undefined8 *)puVar4[1];
        puVar5 = puVar4;
        while ((puVar4 = puVar10, cVar3 == '\0' && (puVar5 == (undefined8 *)puVar4[2]))) {
          cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar10 = (undefined8 *)puVar4[1];
          puVar5 = puVar4;
        }
      }
    }
  } while( true );
}

