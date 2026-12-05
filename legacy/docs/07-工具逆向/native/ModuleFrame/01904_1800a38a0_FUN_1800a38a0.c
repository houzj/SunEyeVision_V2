
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_1800a38a0(longlong param_1,longlong param_2)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  bool bVar6;
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  longlong lVar10;
  longlong *plVar11;
  ulonglong uVar12;
  __uint64 _Var13;
  void *pvVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  ulonglong uVar17;
  ulonglong uVar18;
  int iVar19;
  longlong *plVar20;
  longlong lVar21;
  uint uVar22;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  undefined4 local_d0;
  uint local_c8;
  longlong local_c0;
  undefined8 *local_b8;
  undefined4 local_b0;
  uint local_a8;
  uint local_a4;
  longlong local_a0;
  longlong local_98;
  longlong local_90;
  undefined8 local_88;
  undefined8 local_80;
  undefined8 local_78;
  void *local_70 [3];
  ulonglong local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_78 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  if (param_2 == 0) {
    uVar12 = 0xe0000001;
  }
  else {
    local_98 = param_1;
    local_90 = param_2;
    uVar12 = FUN_1800a36a0();
    local_a4 = (uint)uVar12;
    if (local_a4 == 0) {
      local_88 = *(undefined8 *)(param_1 + 0x178);
      uVar3 = *(undefined8 *)(param_1 + 0x188);
      local_80 = uVar3;
      if (0 < (int)local_88) {
        auVar7._8_8_ = 0;
        auVar7._0_8_ = (longlong)(int)local_88;
        _Var13 = SUB168(ZEXT816(0x84) * auVar7,0);
        if (SUB168(ZEXT816(0x84) * auVar7,8) != 0) {
          _Var13 = 0xffffffffffffffff;
        }
        pvVar14 = operator_new(_Var13);
        *(void **)(param_1 + 400) = pvVar14;
      }
      iVar19 = (int)uVar3;
      if (0 < iVar19) {
        auVar8._8_8_ = 0;
        auVar8._0_8_ = (longlong)iVar19;
        _Var13 = SUB168(ZEXT816(0x84) * auVar8,0);
        if (SUB168(ZEXT816(0x84) * auVar8,8) != 0) {
          _Var13 = 0xffffffffffffffff;
        }
        pvVar14 = operator_new(_Var13);
        *(void **)(param_1 + 0x198) = pvVar14;
        auVar9._8_8_ = 0;
        auVar9._0_8_ = (longlong)iVar19;
        _Var13 = SUB168(ZEXT816(4) * auVar9,0);
        if (SUB168(ZEXT816(4) * auVar9,8) != 0) {
          _Var13 = 0xffffffffffffffff;
        }
        pvVar14 = operator_new(_Var13);
        *(void **)(param_1 + 0x1a0) = pvVar14;
      }
      uVar18 = 0;
      local_a8 = 0;
      puVar16 = *(undefined8 **)(param_1 + 0x170);
      uVar12 = uVar18;
      uVar17 = uVar18;
      for (puVar4 = (undefined8 *)*puVar16; puVar4 != puVar16; puVar4 = (undefined8 *)*puVar4) {
        *(undefined4 *)(uVar12 + *(longlong *)(param_1 + 400)) = *(undefined4 *)(puVar4 + 2);
        local_a0 = (longlong)(int)uVar17 * 0x84;
        sprintf_s((char *)(local_a0 + *(longlong *)(param_1 + 400) + 4),0x80,"%s");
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
        plVar5 = DAT_1802b2240;
        lVar10 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar10 == 0) {
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar20 = plVar5 + 1;
            lVar10 = *plVar20;
            *(int *)plVar20 = (int)*plVar20 + -1;
            UNLOCK();
            if ((int)lVar10 == 1) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              iVar19 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar19 == 1) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
          bVar6 = false;
        }
        else {
          bVar6 = *(int *)(lVar10 + 0x40) < 3;
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar20 = plVar5 + 1;
            *(int *)plVar20 = (int)*plVar20 + -1;
            UNLOCK();
            if ((int)*plVar20 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
        }
        if (bVar6) {
          puVar15 = (undefined8 *)
                    FUN_180107710(local_70,*(undefined4 *)(*(longlong *)(param_1 + 400) + uVar12));
          if (0xf < (ulonglong)puVar15[3]) {
            puVar15 = (undefined8 *)*puVar15;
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
          local_c0 = local_a0 + 4 + *(longlong *)(param_1 + 400);
          local_b0 = *(undefined4 *)((longlong)puVar4 + 0x14);
          local_c8 = local_a8;
          local_d0 = *(undefined4 *)(param_1 + 0x2c);
          local_d8 = 0x283;
          local_b8 = puVar15;
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] [Group %d] Input[%d]-->(%s : %s : %d)",
                        "CGroupNode::SaveModuleData");
          if (0xf < local_58) {
            operator_delete(local_70[0]);
          }
        }
        local_a8 = local_a8 + 1;
        uVar17 = (ulonglong)local_a8;
        uVar12 = uVar12 + 0x84;
      }
      local_a8 = 0;
      plVar5 = *(longlong **)(param_1 + 0x180);
      plVar20 = (longlong *)*plVar5;
      if (plVar20 != plVar5) {
        local_a0 = 0;
        uVar12 = uVar18;
        do {
          lVar10 = local_a0;
          *(int *)(uVar12 + *(longlong *)(param_1 + 0x198)) = (int)plVar20[2];
          local_98 = (longlong)(int)uVar18 * 0x84;
          sprintf_s((char *)(local_98 + *(longlong *)(param_1 + 0x198) + 4),0x80,"%s");
          *(undefined4 *)(lVar10 + *(longlong *)(param_1 + 0x1a0)) =
               *(undefined4 *)((longlong)plVar20 + 0x14);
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
          lVar10 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar10 == 0) {
            if (plVar11 != (longlong *)0x0) {
              LOCK();
              plVar2 = plVar11 + 1;
              *(int *)plVar2 = (int)*plVar2 + -1;
              UNLOCK();
              if ((int)*plVar2 == 0) {
                (**(code **)*plVar11)(plVar11);
                LOCK();
                piVar1 = (int *)((longlong)plVar11 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar11 + 8))(plVar11);
                }
              }
            }
            bVar6 = false;
          }
          else {
            bVar6 = *(int *)(lVar10 + 0x40) < 3;
            if (plVar11 != (longlong *)0x0) {
              LOCK();
              plVar2 = plVar11 + 1;
              *(int *)plVar2 = (int)*plVar2 + -1;
              UNLOCK();
              if ((int)*plVar2 == 0) {
                (**(code **)*plVar11)(plVar11);
                LOCK();
                piVar1 = (int *)((longlong)plVar11 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar11 + 8))(plVar11);
                }
              }
            }
          }
          if (bVar6) {
            puVar16 = (undefined8 *)
                      FUN_180107710(local_50,*(undefined4 *)
                                              (*(longlong *)(param_1 + 0x198) + uVar12));
            if (0xf < (ulonglong)puVar16[3]) {
              puVar16 = (undefined8 *)*puVar16;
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
            local_c0 = local_98 + 4 + *(longlong *)(param_1 + 0x198);
            local_b0 = *(undefined4 *)((longlong)plVar20 + 0x14);
            local_c8 = local_a8;
            local_d0 = *(undefined4 *)(param_1 + 0x2c);
            local_d8 = 0x28f;
            local_b8 = puVar16;
            FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] [Group %d] Output[%d]-->(%s : %s : %d)",
                          "CGroupNode::SaveModuleData");
            if (0xf < local_38) {
              operator_delete(local_50[0]);
            }
          }
          local_a8 = local_a8 + 1;
          uVar18 = (ulonglong)local_a8;
          local_a0 = local_a0 + 4;
          uVar12 = uVar12 + 0x84;
          plVar20 = (longlong *)*plVar20;
        } while (plVar20 != plVar5);
      }
      lVar10 = local_90;
      *(code **)(local_90 + 0x61118) = FUN_1800a7670;
      *(longlong *)(local_90 + 0x61120) = param_1;
      *(undefined4 *)(local_90 + 0x58488) = 1;
      *(undefined4 *)(local_90 + 0x58490) = 0;
      iVar19 = (int)local_88;
      bVar6 = 0 < iVar19;
      if (bVar6) {
        sprintf_s((char *)(local_90 + 0x58498),0x104,"InputField");
        *(undefined8 *)(lVar10 + 0x585a0) = *(undefined8 *)(param_1 + 400);
        *(int *)(lVar10 + 0x585a8) = iVar19 * 0x84;
        *(int *)(lVar10 + 0x58490) = *(int *)(lVar10 + 0x58490) + 1;
      }
      uVar22 = (uint)bVar6;
      iVar19 = (int)local_80;
      if (0 < iVar19) {
        uVar22 = (uint)bVar6;
        lVar21 = (longlong)(int)uVar22 * 0x118;
        sprintf_s((char *)(lVar10 + 0x58498 + lVar21),0x104,"OutputField");
        *(undefined8 *)(lVar21 + 0x585a0 + lVar10) = *(undefined8 *)(param_1 + 0x198);
        *(int *)(lVar21 + 0x585a8 + lVar10) = iVar19 * 0x84;
        *(int *)(lVar10 + 0x58490) = *(int *)(lVar10 + 0x58490) + 1;
        lVar21 = (longlong)(int)(uVar22 + 1) * 0x118;
        sprintf_s((char *)(lVar10 + 0x58498 + lVar21),0x104,"OutputFieldStatus");
        *(undefined8 *)(lVar21 + 0x585a0 + lVar10) = *(undefined8 *)(param_1 + 0x1a0);
        *(int *)(lVar21 + 0x585a8 + lVar10) = iVar19 * 4;
        *(int *)(lVar10 + 0x58490) = *(int *)(lVar10 + 0x58490) + 1;
        uVar22 = uVar22 + 2;
      }
      if (0 < *(int *)(param_1 + 0x1d0)) {
        lVar21 = (longlong)(int)uVar22 * 0x118;
        sprintf_s((char *)(lVar10 + 0x58498 + lVar21),0x104,"DynamicInData");
        *(undefined8 *)(lVar21 + 0x585a0 + lVar10) = *(undefined8 *)(param_1 + 0x1c0);
        *(undefined4 *)(lVar21 + 0x585a8 + lVar10) = *(undefined4 *)(param_1 + 0x1d0);
        *(int *)(lVar10 + 0x58490) = *(int *)(lVar10 + 0x58490) + 1;
        uVar22 = uVar22 + 1;
      }
      if (0 < *(int *)(param_1 + 0x1e8)) {
        lVar21 = (longlong)(int)uVar22 * 0x118;
        sprintf_s((char *)(lVar10 + 0x58498 + lVar21),0x104,"DynamicOutData");
        *(undefined8 *)(lVar21 + 0x585a0 + lVar10) = *(undefined8 *)(param_1 + 0x1d8);
        *(undefined4 *)(lVar21 + 0x585a8 + lVar10) = *(undefined4 *)(param_1 + 0x1e8);
        *(int *)(lVar10 + 0x58490) = *(int *)(lVar10 + 0x58490) + 1;
      }
      uVar12 = (ulonglong)local_a4;
    }
  }
  return uVar12;
}

