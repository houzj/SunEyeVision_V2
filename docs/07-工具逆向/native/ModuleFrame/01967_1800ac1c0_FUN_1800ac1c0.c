
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001800ac91b) */
/* WARNING: Removing unreachable block (ram,0x0001800ac921) */
/* WARNING: Removing unreachable block (ram,0x0001800ac92f) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 FUN_1800ac1c0(longlong param_1)

{
  int *piVar1;
  int iVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  longlong *plVar5;
  longlong lVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  bool bVar9;
  longlong lVar10;
  undefined8 *puVar11;
  char cVar12;
  int iVar13;
  undefined8 uVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  undefined8 **ppuVar17;
  undefined8 *puVar18;
  undefined1 *puVar19;
  longlong *plVar20;
  longlong *plVar21;
  undefined4 uVar22;
  longlong *plVar23;
  undefined1 auStack_238 [32];
  undefined4 local_218;
  undefined4 local_210;
  undefined8 *local_208;
  undefined4 local_200;
  undefined4 local_1f8;
  int local_1e8;
  int local_1e4;
  undefined8 *local_1e0;
  undefined8 local_1d8;
  longlong local_1d0;
  int local_1c8;
  undefined1 local_1c4;
  longlong *local_1c0;
  undefined8 local_1b8;
  longlong local_1b0;
  longlong *local_1a8;
  longlong local_1a0;
  longlong *local_198;
  longlong local_190;
  longlong *local_188;
  longlong local_180;
  longlong *local_178;
  uint local_170;
  longlong *local_168;
  longlong *plStack_160;
  undefined4 local_158;
  undefined8 local_150;
  longlong *plStack_148;
  longlong *local_140;
  longlong local_138;
  longlong lStack_130;
  longlong local_128;
  longlong *local_120;
  undefined8 *local_118;
  longlong local_110;
  longlong *local_108;
  longlong local_100;
  longlong *local_f8;
  undefined8 *local_f0;
  longlong local_e8;
  longlong *local_e0;
  undefined1 local_d8 [8];
  undefined1 local_d0 [8];
  undefined1 local_c8 [8];
  undefined8 local_c0;
  undefined1 local_b8;
  undefined7 uStack_b7;
  undefined8 local_a8;
  ulonglong local_a0;
  undefined1 local_98;
  undefined7 uStack_97;
  undefined8 local_88;
  ulonglong local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_c0 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_238;
  local_1d0 = param_1;
  if (*(char *)(param_1 + 0x82) == '\0') {
    cVar12 = FUN_18001dbc0(1);
    if (cVar12 != '\0') {
      uVar14 = FUN_18001db50();
      local_210 = *(undefined4 *)(param_1 + 0x2c);
      local_218 = 0x24;
      FUN_180015b40(uVar14,1,"[%s@%d] ##[Loop %d]## is disabled","CLoopNode::DoWork");
    }
    *(undefined4 *)(param_1 + 0x84) = 4;
    uVar22 = 4;
  }
  else {
    iVar13 = FUN_1800adb50();
    if (iVar13 != 0) {
      *(undefined8 *)(param_1 + 0x160) = 0;
      cVar12 = FUN_18001dbc0(4);
      if (cVar12 != '\0') {
        local_208 = (undefined8 *)FUN_18008f870(local_58,iVar13);
        if (0xf < (ulonglong)local_208[3]) {
          local_208 = (undefined8 *)*local_208;
        }
        uVar14 = FUN_18001db50();
        local_210 = *(undefined4 *)(param_1 + 0x2c);
        local_218 = 0x2e;
        FUN_180015b40(uVar14,4,
                      "[%s@%d] Get loop range failed, use 0 instead, loopId=%d, error code=%s",
                      "CLoopNode::DoWork");
        if (0xf < local_40) {
          operator_delete(local_58[0]);
        }
      }
    }
    cVar12 = FUN_18001dbc0(1);
    if (cVar12 != '\0') {
      uVar14 = FUN_18001db50();
      local_1f8 = *(undefined4 *)(param_1 + 0x168);
      local_200 = *(undefined4 *)(param_1 + 0x164);
      local_208 = (undefined8 *)CONCAT44(local_208._4_4_,*(undefined4 *)(param_1 + 0x160));
      local_210 = *(undefined4 *)(param_1 + 0x2c);
      local_218 = 0x31;
      FUN_180015b40(uVar14,1,"[%s@%d] ##[Loop %d]##, [start=%d, stop=%d, interval=%d]",
                    "CLoopNode::DoWork");
    }
    bVar9 = true;
    plVar20 = (longlong *)**(longlong **)(param_1 + 400);
    if (plVar20 != *(longlong **)(param_1 + 400)) {
      do {
        cVar12 = FUN_18001e5c0(plVar20[2]);
        if (cVar12 != '\0') {
          bVar9 = false;
          break;
        }
        plVar20 = (longlong *)*plVar20;
      } while (plVar20 != (longlong *)*(longlong *)(param_1 + 400));
    }
    local_170 = *(uint *)(param_1 + 0x58) >> 2 & 0xffffff01;
    if (bVar9) {
      cVar12 = FUN_18001dbc0(1);
      if (cVar12 != '\0') {
        uVar14 = FUN_18001db50();
        local_210 = *(undefined4 *)(param_1 + 0x2c);
        local_218 = 0x37;
        FUN_180015b40(uVar14,1,"[%s@%d] [loop %d] all inner heads are branch ignored",
                      "CLoopNode::DoWork");
      }
      *(undefined1 *)(param_1 + 0x81) = 1;
      FUN_18001e400(param_1,4);
    }
    local_168 = (longlong *)0x0;
    plStack_160 = (longlong *)0x0;
    local_158 = 1;
    local_150 = 0;
    plStack_148 = (longlong *)0x0;
    uVar14 = *(undefined8 *)(param_1 + 0x130);
    if (*(longlong *)(param_1 + 0x138) != 0) {
      LOCK();
      piVar1 = (int *)(*(longlong *)(param_1 + 0x138) + 8);
      *piVar1 = *piVar1 + 1;
      UNLOCK();
    }
    FUN_180015c40(&local_150,uVar14);
    FUN_18007dd70(&local_168,&local_150);
    plVar20 = plStack_148;
    if (plStack_148 != (longlong *)0x0) {
      LOCK();
      plVar23 = plStack_148 + 1;
      *(int *)plVar23 = (int)*plVar23 + -1;
      UNLOCK();
      if ((int)*plVar23 == 0) {
        (**(code **)*plStack_148)(plStack_148);
        LOCK();
        piVar1 = (int *)((longlong)plVar20 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_148 + 8))();
        }
      }
    }
    *(undefined4 *)(param_1 + 0x16c) = 0;
    iVar13 = *(int *)(param_1 + 0x160);
    if (iVar13 < *(int *)(param_1 + 0x164)) {
      do {
        cVar12 = FUN_18001dbc0(1);
        if (cVar12 != '\0') {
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
          local_208 = (undefined8 *)CONCAT44(local_208._4_4_,iVar13);
          local_210 = *(undefined4 *)(param_1 + 0x2c);
          local_218 = 0x42;
          FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] ##[Loop %d]##, currentIndex=%d",
                        "CLoopNode::DoWork");
        }
        local_a0 = 0xf;
        local_a8 = 0;
        local_b8 = 0;
        FUN_180006300(&local_b8,"StartIndex",10);
        uVar22 = *(undefined4 *)(param_1 + 0x160);
        uVar3 = *(undefined4 *)(param_1 + 0x2c);
        uVar14 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0xf8));
        FUN_1800cb190(uVar14,&local_190,uVar3);
        if (local_190 != 0) {
          FUN_1800f7840(local_190,&local_e8,&local_b8);
          if (local_e8 != 0) {
            FUN_1800f4270(local_e8,0,uVar22);
          }
          plVar20 = local_e0;
          if (local_e0 != (longlong *)0x0) {
            LOCK();
            plVar23 = local_e0 + 1;
            *(int *)plVar23 = (int)*plVar23 + -1;
            UNLOCK();
            if ((int)*plVar23 == 0) {
              (**(code **)*local_e0)(local_e0);
              LOCK();
              piVar1 = (int *)((longlong)plVar20 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar20 + 8))(plVar20);
              }
            }
          }
        }
        plVar20 = local_188;
        if (local_188 != (longlong *)0x0) {
          LOCK();
          plVar23 = local_188 + 1;
          *(int *)plVar23 = (int)*plVar23 + -1;
          UNLOCK();
          if ((int)*plVar23 == 0) {
            (**(code **)*local_188)(local_188);
            LOCK();
            piVar1 = (int *)((longlong)plVar20 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*local_188 + 8))();
            }
          }
        }
        if (0xf < local_a0) {
          operator_delete((void *)CONCAT71(uStack_b7,local_b8));
        }
        local_60 = 0xf;
        local_68 = 0;
        local_78 = 0;
        FUN_180006300(&local_78,"EndIndex",8);
        uVar22 = *(undefined4 *)(param_1 + 0x164);
        uVar3 = *(undefined4 *)(param_1 + 0x2c);
        uVar14 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0xf8));
        FUN_1800cb190(uVar14,&local_1a0,uVar3);
        if (local_1a0 != 0) {
          FUN_1800f7840(local_1a0,&local_110,&local_78);
          if (local_110 != 0) {
            FUN_1800f4270(local_110,0,uVar22);
          }
          plVar20 = local_108;
          if (local_108 != (longlong *)0x0) {
            LOCK();
            plVar23 = local_108 + 1;
            *(int *)plVar23 = (int)*plVar23 + -1;
            UNLOCK();
            if ((int)*plVar23 == 0) {
              (**(code **)*local_108)(local_108);
              LOCK();
              piVar1 = (int *)((longlong)plVar20 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar20 + 8))(plVar20);
              }
            }
          }
        }
        plVar20 = local_198;
        if (local_198 != (longlong *)0x0) {
          LOCK();
          plVar23 = local_198 + 1;
          *(int *)plVar23 = (int)*plVar23 + -1;
          UNLOCK();
          if ((int)*plVar23 == 0) {
            (**(code **)*local_198)(local_198);
            LOCK();
            piVar1 = (int *)((longlong)plVar20 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*local_198 + 8))();
            }
          }
        }
        if (0xf < local_60) {
          operator_delete((void *)CONCAT71(uStack_77,local_78));
        }
        local_80 = 0xf;
        local_88 = 0;
        local_98 = 0;
        FUN_180006300(&local_98,"LoopIndex",9);
        uVar22 = *(undefined4 *)(param_1 + 0x2c);
        uVar14 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0xf8));
        FUN_1800cb190(uVar14,&local_180,uVar22);
        if (local_180 != 0) {
          FUN_1800f7840(local_180,&local_100,&local_98);
          if (local_100 != 0) {
            FUN_1800f4270(local_100,0,iVar13);
          }
          plVar20 = local_f8;
          if (local_f8 != (longlong *)0x0) {
            LOCK();
            plVar23 = local_f8 + 1;
            *(int *)plVar23 = (int)*plVar23 + -1;
            UNLOCK();
            if ((int)*plVar23 == 0) {
              (**(code **)*local_f8)(local_f8);
              LOCK();
              piVar1 = (int *)((longlong)plVar20 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar20 + 8))(plVar20);
              }
            }
          }
        }
        plVar20 = local_178;
        if (local_178 != (longlong *)0x0) {
          LOCK();
          plVar23 = local_178 + 1;
          *(int *)plVar23 = (int)*plVar23 + -1;
          UNLOCK();
          if ((int)*plVar23 == 0) {
            (**(code **)*local_178)(local_178);
            LOCK();
            piVar1 = (int *)((longlong)plVar20 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*local_178 + 8))();
            }
          }
        }
        if (0xf < local_80) {
          operator_delete((void *)CONCAT71(uStack_97,local_98));
        }
        cVar12 = FUN_1800adef0(param_1);
        if (cVar12 != '\0') {
          cVar12 = FUN_18001dbc0(1);
          if (cVar12 != '\0') {
            uVar14 = FUN_18001db50();
            local_208 = (undefined8 *)CONCAT44(local_208._4_4_,iVar13);
            local_210 = *(undefined4 *)(param_1 + 0x2c);
            local_218 = 0x4a;
            FUN_180015b40(uVar14,1,"[%s@%d] ##[Loop %d]## break, currentIndex=%d",
                          "CLoopNode::DoWork");
          }
          break;
        }
        cVar12 = FUN_18001e5c0(param_1);
        if ((cVar12 == '\0') &&
           (plVar20 = (longlong *)**(longlong **)(param_1 + 400),
           plVar20 != *(longlong **)(param_1 + 400))) {
          do {
            if (((*(byte *)(param_1 + 0x58) & 4) != 0) &&
               (cVar12 = FUN_18001dbc0(1), cVar12 != '\0')) {
              uVar22 = *(undefined4 *)(plVar20[2] + 0x2c);
              uVar3 = *(undefined4 *)(param_1 + 0x2c);
              uVar14 = FUN_18001db50();
              local_208 = (undefined8 *)CONCAT44(local_208._4_4_,uVar22);
              local_218 = 0x56;
              local_210 = uVar3;
              FUN_180015b40(uVar14,1,"[%s@%d] ##[loop %d] add branch ignore flag to ##[module %d]",
                            "CLoopNode::DoWork");
            }
            if (((*(byte *)(param_1 + 0x58) & 2) != 0) &&
               (cVar12 = FUN_18001dbc0(1), cVar12 != '\0')) {
              uVar22 = *(undefined4 *)(plVar20[2] + 0x2c);
              uVar3 = *(undefined4 *)(param_1 + 0x2c);
              uVar14 = FUN_18001db50();
              local_208 = (undefined8 *)CONCAT44(local_208._4_4_,uVar22);
              local_218 = 0x5b;
              local_210 = uVar3;
              FUN_180015b40(uVar14,1,
                            "[%s@%d] ##[loop %d] add exception ignore flag to ##[module %d]",
                            "CLoopNode::DoWork");
            }
            FUN_18001e400(plVar20[2],*(uint *)(param_1 + 0x58) & 4);
            FUN_18001e400(plVar20[2],*(uint *)(param_1 + 0x58) & 2);
            plVar20 = (longlong *)*plVar20;
          } while (plVar20 != (longlong *)*(longlong *)(param_1 + 400));
        }
        *(int *)(param_1 + 0x16c) = *(int *)(param_1 + 0x16c) + 1;
        uVar22 = *(undefined4 *)(param_1 + 0xec);
        local_158 = 2;
        lStack_130 = local_168[2];
        local_138 = local_168[1];
        if (lStack_130 != 0) {
          LOCK();
          *(int *)(lStack_130 + 8) = *(int *)(lStack_130 + 8) + 1;
          UNLOCK();
        }
        FUN_1800ffe30(&local_168,&local_138,uVar22);
        (**(code **)(*local_168 + 8))();
        param_1 = local_1d0;
        local_158 = 1;
        if (0 < (int)*(DWORD *)(local_1d0 + 0x168)) {
          Sleep(*(DWORD *)(local_1d0 + 0x168));
        }
        iVar13 = iVar13 + 1;
      } while (iVar13 < *(int *)(param_1 + 0x164));
    }
    if (((*(uint *)(param_1 + 0x58) >> 2 & 1) == 0) || (bVar9)) {
      plVar20 = *(longlong **)(param_1 + 0x180);
      plVar23 = (longlong *)*plVar20;
      local_140 = plVar20;
      if (plVar23 != plVar20) {
        do {
          plVar5 = (longlong *)plVar23[3];
          lVar6 = plVar23[2];
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
            UNLOCK();
          }
          bVar9 = false;
          for (puVar7 = (undefined8 *)**(undefined8 **)(param_1 + 0x48);
              puVar7 != *(undefined8 **)(param_1 + 0x48); puVar7 = (undefined8 *)*puVar7) {
            if (puVar7[2] == lVar6) {
              bVar9 = true;
              break;
            }
          }
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar21 = plVar5 + 1;
            lVar6 = *plVar21;
            *(int *)plVar21 = (int)*plVar21 + -1;
            UNLOCK();
            if ((int)lVar6 == 1) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              iVar13 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar13 == 1) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
          lVar6 = local_1d0;
          if (bVar9) {
            if (*(int *)(param_1 + 0x160) < *(int *)(param_1 + 0x164)) {
              iVar13 = 0;
              local_1e8 = 0;
              local_1e4 = 0;
              puVar7 = *(undefined8 **)(param_1 + 0x1a0);
              for (puVar8 = (undefined8 *)*puVar7; puVar8 != puVar7; puVar8 = (undefined8 *)*puVar8)
              {
                local_1c8 = 0;
                local_1e0 = (undefined8 *)0x0;
                local_1d8 = 0;
                local_1e0 = (undefined8 *)FUN_180079120(&local_1e0);
                iVar2 = *(int *)(puVar8[2] + 0x2c);
                if ((DAT_1802b2888 & 1) == 0) {
                  DAT_1802b2888 = DAT_1802b2888 | 1;
                  FUN_180108350();
                  atexit(thunk_FUN_180108610);
                }
                FUN_18010aa90(&DAT_1802b2890,&local_1b0,iVar2);
                plVar20 = local_1a8;
                if (local_1b0 == 0) {
                  if (local_1a8 != (longlong *)0x0) {
                    LOCK();
                    plVar5 = local_1a8 + 1;
                    *(int *)plVar5 = (int)*plVar5 + -1;
                    UNLOCK();
                    if ((int)*plVar5 == 0) {
                      (**(code **)*local_1a8)(local_1a8);
                      LOCK();
                      piVar1 = (int *)((longlong)plVar20 + 0xc);
                      *piVar1 = *piVar1 + -1;
                      UNLOCK();
                      if (*piVar1 == 0) {
                        (**(code **)(*local_1a8 + 8))();
                      }
                    }
                  }
                  uVar14 = *local_1e0;
                  puVar19 = local_d8;
                }
                else {
                  if (local_1a8 != (longlong *)0x0) {
                    LOCK();
                    plVar5 = local_1a8 + 1;
                    *(int *)plVar5 = (int)*plVar5 + -1;
                    UNLOCK();
                    if ((int)*plVar5 == 0) {
                      (**(code **)*local_1a8)(local_1a8);
                      LOCK();
                      piVar1 = (int *)((longlong)plVar20 + 0xc);
                      *piVar1 = *piVar1 + -1;
                      UNLOCK();
                      if (*piVar1 == 0) {
                        (**(code **)(*local_1a8 + 8))();
                      }
                    }
                  }
                  puVar15 = (undefined8 *)DAT_1802b28f0[1];
                  puVar18 = DAT_1802b28f0;
                  if (*(char *)((longlong)DAT_1802b28f0[1] + 0x19) == '\0') {
                    do {
                      if (*(int *)(puVar15 + 4) < iVar2) {
                        puVar16 = (undefined8 *)puVar15[2];
                      }
                      else {
                        puVar16 = (undefined8 *)*puVar15;
                        puVar18 = puVar15;
                      }
                      puVar15 = puVar16;
                    } while (*(char *)((longlong)puVar16 + 0x19) == '\0');
                    if ((puVar18 == DAT_1802b28f0) || (iVar2 < *(int *)(puVar18 + 4)))
                    goto LAB_1800acf1b;
                    local_118 = puVar18;
                    ppuVar17 = &local_118;
                  }
                  else {
LAB_1800acf1b:
                    local_f0 = DAT_1802b28f0;
                    ppuVar17 = &local_f0;
                  }
                  if ((*ppuVar17 != DAT_1802b28f0) &&
                     (ppuVar17 = (undefined8 **)(*ppuVar17 + 5), iVar13 = local_1e8,
                     &local_1e0 != ppuVar17)) {
                    cVar12 = *(char *)((longlong)local_1e0[1] + 0x19);
                    plVar20 = (longlong *)local_1e0[1];
                    while (cVar12 == '\0') {
                      FUN_18003c700(&local_1e0,plVar20[2]);
                      plVar5 = (longlong *)*plVar20;
                      operator_delete(plVar20);
                      plVar20 = plVar5;
                      cVar12 = *(char *)((longlong)plVar5 + 0x19);
                    }
                    local_1e0[1] = local_1e0;
                    *local_1e0 = local_1e0;
                    local_1e0[2] = local_1e0;
                    local_1d8 = 0;
                    local_1c4 = 0;
                    FUN_180077c20(&local_1e0,ppuVar17,0);
                    iVar13 = local_1e8;
                  }
                  puVar18 = local_1e0;
                  puVar15 = (undefined8 *)*local_1e0;
                  while (puVar15 != puVar18) {
                    cVar12 = FUN_18001dbc0(1);
                    if (cVar12 != '\0') {
                      uVar22 = *(undefined4 *)(puVar8[2] + 0x2c);
                      uVar14 = FUN_18001db50();
                      local_200 = *(undefined4 *)((longlong)puVar15 + 0x1c);
                      local_208 = (undefined8 *)CONCAT44(local_208._4_4_,local_1c8);
                      local_218 = 0x90;
                      local_210 = uVar22;
                      FUN_180015b40(uVar14,1,"[%s@%d] inner tail module[%d]--->successor[%d]: [%d]",
                                    "CLoopNode::DoWork");
                      local_1c8 = local_1c8 + 1;
                    }
                    if (*(int *)((longlong)puVar15 + 0x1c) == *(int *)(plVar23[2] + 0x2c)) {
                      local_1e8 = local_1e8 + 1;
                    }
                    iVar13 = local_1e8;
                    if (*(char *)((longlong)puVar15 + 0x19) == '\0') {
                      puVar16 = (undefined8 *)puVar15[2];
                      if (*(char *)((longlong)puVar16 + 0x19) == '\0') {
                        cVar12 = *(char *)((longlong)*puVar16 + 0x19);
                        puVar15 = puVar16;
                        puVar16 = (undefined8 *)*puVar16;
                        while (cVar12 == '\0') {
                          cVar12 = *(char *)((longlong)*puVar16 + 0x19);
                          puVar15 = puVar16;
                          puVar16 = (undefined8 *)*puVar16;
                        }
                      }
                      else {
                        cVar12 = *(char *)((longlong)puVar15[1] + 0x19);
                        puVar11 = (undefined8 *)puVar15[1];
                        puVar16 = puVar15;
                        while ((puVar15 = puVar11, cVar12 == '\0' &&
                               (puVar16 == (undefined8 *)puVar15[2]))) {
                          cVar12 = *(char *)((longlong)puVar15[1] + 0x19);
                          puVar11 = (undefined8 *)puVar15[1];
                          puVar16 = puVar15;
                        }
                      }
                    }
                  }
                  uVar14 = *local_1e0;
                  puVar19 = local_d0;
                }
                FUN_18006f0c0(&local_1e0,puVar19,uVar14,local_1e0);
                operator_delete(local_1e0);
                plVar20 = local_140;
              }
              plVar5 = *(longlong **)(local_1d0 + 0x1a0);
              plVar21 = (longlong *)*plVar5;
              param_1 = local_1d0;
              if (plVar21 != plVar5) {
                do {
                  uVar22 = *(undefined4 *)(plVar23[2] + 0x2c);
                  uVar3 = *(undefined4 *)(plVar21[2] + 0x2c);
                  if ((DAT_1802b2888 & 1) == 0) {
                    DAT_1802b2888 = DAT_1802b2888 | 1;
                    FUN_180108350();
                    atexit(thunk_FUN_180108610);
                  }
                  cVar12 = FUN_1801125b0(&DAT_1802b2890,uVar3,uVar22);
                  if ((cVar12 != '\0') && (*(int *)(plVar21[2] + 0x84) == 2)) {
                    local_1e4 = local_1e4 + 1;
                  }
                  plVar21 = (longlong *)*plVar21;
                } while (plVar21 != plVar5);
                param_1 = local_1d0;
                if ((0 < local_1e4) && (local_1e4 == iVar13)) {
                  cVar12 = FUN_18001dbc0(1);
                  param_1 = local_1d0;
                  if (cVar12 != '\0') {
                    uVar22 = *(undefined4 *)(plVar23[2] + 0x2c);
                    uVar3 = *(undefined4 *)(local_1d0 + 0x2c);
                    uVar14 = FUN_18001db50();
                    local_208 = (undefined8 *)CONCAT44(local_208._4_4_,uVar22);
                    local_218 = 0xa5;
                    local_210 = uVar3;
                    FUN_180015b40(uVar14,1,
                                  "[%s@%d] ##[loop %d] interTail add branch ignore flag to ##[module %d]"
                                  ,"CLoopNode::DoWork");
                  }
                  FUN_18001e400(plVar23[2],4);
                }
              }
            }
            else {
              puVar7 = *(undefined8 **)(param_1 + 400);
              for (puVar8 = (undefined8 *)*puVar7; puVar8 != puVar7; puVar8 = (undefined8 *)*puVar8)
              {
                if ((*(uint *)(puVar8[2] + 0x58) >> 2 & 1) != 0) {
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
                  lVar10 = DAT_1802b2238;
                  if (DAT_1802b2240 != (longlong *)0x0) {
                    LOCK();
                    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
                    UNLOCK();
                  }
                  if (lVar10 == 0) {
                    if (plVar20 != (longlong *)0x0) {
                      LOCK();
                      plVar5 = plVar20 + 1;
                      lVar10 = *plVar5;
                      *(int *)plVar5 = (int)*plVar5 + -1;
                      UNLOCK();
                      if ((int)lVar10 == 1) {
                        (**(code **)*plVar20)(plVar20);
                        LOCK();
                        piVar1 = (int *)((longlong)plVar20 + 0xc);
                        iVar13 = *piVar1;
                        *piVar1 = *piVar1 + -1;
                        UNLOCK();
                        if (iVar13 == 1) {
                          (**(code **)(*plVar20 + 8))(plVar20);
                        }
                      }
                    }
                  }
                  else {
                    iVar13 = *(int *)(lVar10 + 0x40);
                    if (plVar20 != (longlong *)0x0) {
                      LOCK();
                      plVar5 = plVar20 + 1;
                      lVar10 = *plVar5;
                      *(int *)plVar5 = (int)*plVar5 + -1;
                      UNLOCK();
                      if ((int)lVar10 == 1) {
                        (**(code **)*plVar20)(plVar20);
                        LOCK();
                        piVar1 = (int *)((longlong)plVar20 + 0xc);
                        iVar2 = *piVar1;
                        *piVar1 = *piVar1 + -1;
                        UNLOCK();
                        if (iVar2 == 1) {
                          (**(code **)(*plVar20 + 8))(plVar20);
                        }
                      }
                    }
                    if (iVar13 < 2) {
                      uVar22 = *(undefined4 *)(plVar23[2] + 0x2c);
                      uVar3 = *(undefined4 *)(puVar8[2] + 0x2c);
                      uVar4 = *(undefined4 *)(lVar6 + 0x2c);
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
                      local_208 = (undefined8 *)CONCAT44(local_208._4_4_,uVar3);
                      local_218 = 0x7d;
                      local_210 = uVar4;
                      local_200 = uVar22;
                      FUN_180015b40(&DAT_1802b2230,1,
                                    "[%s@%d] ##[loop %d] [module %d] add branch ignore flag to ##[module %d]"
                                    ,"CLoopNode::DoWork");
                    }
                  }
                  FUN_18001e400(plVar23[2],4);
                }
                plVar20 = local_140;
                param_1 = local_1d0;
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
            }
            plVar5 = DAT_1802b2240;
            lVar6 = DAT_1802b2238;
            if (DAT_1802b2240 != (longlong *)0x0) {
              LOCK();
              *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
              UNLOCK();
            }
            if (lVar6 == 0) {
              if (plVar5 != (longlong *)0x0) {
                LOCK();
                plVar21 = plVar5 + 1;
                lVar6 = *plVar21;
                *(int *)plVar21 = (int)*plVar21 + -1;
                UNLOCK();
                if ((int)lVar6 == 1) {
                  (**(code **)*plVar5)(plVar5);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar5 + 0xc);
                  iVar13 = *piVar1;
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  if (iVar13 == 1) {
                    (**(code **)(*plVar5 + 8))(plVar5);
                  }
                }
              }
            }
            else {
              iVar13 = *(int *)(lVar6 + 0x40);
              if (plVar5 != (longlong *)0x0) {
                LOCK();
                plVar21 = plVar5 + 1;
                lVar6 = *plVar21;
                *(int *)plVar21 = (int)*plVar21 + -1;
                UNLOCK();
                if ((int)lVar6 == 1) {
                  (**(code **)*plVar5)(plVar5);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar5 + 0xc);
                  iVar2 = *piVar1;
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  if (iVar2 == 1) {
                    (**(code **)(*plVar5 + 8))(plVar5);
                  }
                }
              }
              if (iVar13 < 2) {
                uVar22 = *(undefined4 *)(plVar23[2] + 0x2c);
                uVar3 = *(undefined4 *)(param_1 + 0x2c);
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
                local_208 = (undefined8 *)CONCAT44(local_208._4_4_,uVar22);
                local_218 = 0x73;
                local_210 = uVar3;
                FUN_180015b40(&DAT_1802b2230,1,
                              "[%s@%d] ##[loop %d] ignore verbose outer tail node [module %d)]",
                              "CLoopNode::DoWork");
              }
            }
          }
          plVar23 = (longlong *)*plVar23;
        } while (plVar23 != plVar20);
      }
    }
    uVar22 = 0;
    if (*(int *)(param_1 + 0x164) <= *(int *)(param_1 + 0x160)) {
      local_1c0 = (longlong *)0x0;
      local_1b8 = 0;
      local_1c0 = (longlong *)FUN_180079120(&local_1c0);
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_180111c80(&DAT_1802b2890,*(undefined4 *)(param_1 + 0x2c),&local_1c0);
      plVar20 = (longlong *)*local_1c0;
      if (plVar20 != local_1c0) {
        do {
          if ((DAT_1802b2888 & 1) == 0) {
            DAT_1802b2888 = DAT_1802b2888 | 1;
            FUN_180108350();
            atexit(thunk_FUN_180108610);
          }
          FUN_18010aa90(&DAT_1802b2890,&local_128,*(undefined4 *)((longlong)plVar20 + 0x1c));
          lVar6 = local_128;
          if (local_128 != 0) {
            FUN_18001e4e0(local_128,0);
            *(undefined4 *)(lVar6 + 0x84) = 0;
          }
          plVar23 = local_120;
          if (local_120 != (longlong *)0x0) {
            LOCK();
            plVar5 = local_120 + 1;
            lVar6 = *plVar5;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)lVar6 == 1) {
              (**(code **)*local_120)(local_120);
              LOCK();
              piVar1 = (int *)((longlong)plVar23 + 0xc);
              iVar13 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar13 == 1) {
                (**(code **)(*local_120 + 8))();
              }
            }
          }
          if (*(char *)((longlong)plVar20 + 0x19) == '\0') {
            plVar23 = (longlong *)plVar20[2];
            if (*(char *)((longlong)plVar23 + 0x19) == '\0') {
              cVar12 = *(char *)(*plVar23 + 0x19);
              plVar20 = plVar23;
              plVar23 = (longlong *)*plVar23;
              while (cVar12 == '\0') {
                cVar12 = *(char *)(*plVar23 + 0x19);
                plVar20 = plVar23;
                plVar23 = (longlong *)*plVar23;
              }
            }
            else {
              cVar12 = *(char *)(plVar20[1] + 0x19);
              plVar5 = (longlong *)plVar20[1];
              plVar23 = plVar20;
              while ((plVar20 = plVar5, cVar12 == '\0' && (plVar23 == (longlong *)plVar20[2]))) {
                cVar12 = *(char *)(plVar20[1] + 0x19);
                plVar5 = (longlong *)plVar20[1];
                plVar23 = plVar20;
              }
            }
          }
        } while (plVar20 != local_1c0);
      }
      FUN_18006f0c0(&local_1c0,local_c8,*local_1c0,local_1c0);
      operator_delete(local_1c0);
    }
    if ((*(byte *)(param_1 + 0x58) & 1) == 0) {
      if ((*(uint *)(param_1 + 0x58) >> 1 & 1) == 0) {
        if ((*(uint *)(param_1 + 0x58) >> 2 & 1) != 0) {
          uVar22 = 0;
          if ((char)local_170 != '\0') {
            uVar22 = 2;
          }
        }
      }
      else {
        uVar22 = 1;
      }
    }
    FUN_18001e4e0(param_1,0);
    *(undefined4 *)(param_1 + 0x84) = uVar22;
    cVar12 = FUN_18001dbc0(1);
    if (cVar12 != '\0') {
      uVar14 = FUN_18001db50();
      local_210 = *(undefined4 *)(param_1 + 0x2c);
      local_218 = 0xcd;
      FUN_180015b40(uVar14,1,"[%s@%d] ##[Loop %d]##, finished","CLoopNode::DoWork");
    }
    plVar20 = plStack_160;
    if (plStack_160 != (longlong *)0x0) {
      LOCK();
      plVar23 = plStack_160 + 1;
      lVar6 = *plVar23;
      *(int *)plVar23 = (int)*plVar23 + -1;
      UNLOCK();
      if ((int)lVar6 == 1) {
        (**(code **)*plStack_160)(plStack_160);
        LOCK();
        piVar1 = (int *)((longlong)plVar20 + 0xc);
        iVar13 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar13 == 1) {
          (**(code **)(*plVar20 + 8))(plVar20);
        }
      }
    }
  }
  return uVar22;
}

