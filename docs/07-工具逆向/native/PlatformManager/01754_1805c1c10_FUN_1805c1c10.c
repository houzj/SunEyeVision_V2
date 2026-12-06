
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c1c10(undefined8 param_1,int param_2,longlong *param_3,longlong *param_4,
                  longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 **ppuVar11;
  longlong lVar12;
  undefined8 *puVar13;
  longlong *plVar14;
  longlong *plVar15;
  longlong **pplVar16;
  longlong *plVar17;
  uint uVar18;
  longlong *plVar19;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar20;
  undefined4 extraout_XMM0_Da_01;
  undefined1 auStack_148 [32];
  undefined8 uStack_128;
  undefined4 uStack_120;
  char cStack_118;
  uint uStack_114;
  int aiStack_110 [2];
  longlong *plStack_108;
  longlong lStack_100;
  longlong *plStack_f8;
  undefined8 *puStack_f0;
  undefined8 *puStack_e8;
  int *piStack_e0;
  undefined8 *puStack_d8;
  undefined8 *puStack_d0;
  longlong *plStack_c8;
  undefined8 *puStack_c0;
  undefined8 uStack_b8;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  longlong *plStack_90;
  longlong lStack_88;
  undefined4 uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  longlong *plStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_b8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_148;
  plStack_c8 = param_5;
  plStack_f8 = param_4;
  if (param_2 == 1) {
    if (param_5 != param_3) {
      lVar12 = *param_5;
      *param_5 = *param_3;
      *param_3 = lVar12;
      lVar12 = param_5[1];
      param_5[1] = param_3[1];
      param_3[1] = lVar12;
    }
  }
  else {
    uStack_114 = 0;
    aiStack_110[0] = -1;
    param_3 = (longlong *)*param_3;
    plVar17 = (longlong *)*param_3;
    if (plVar17 != param_3) {
      do {
        puVar3 = (undefined8 *)*plStack_f8;
        puVar13 = puVar3;
        if (*(char *)((longlong)puVar3[1] + 0x19) == '\0') {
          puVar5 = (undefined8 *)puVar3[1];
          do {
            if (*(int *)(puVar5 + 4) < (int)plVar17[4]) {
              puVar6 = (undefined8 *)puVar5[2];
            }
            else {
              puVar6 = (undefined8 *)*puVar5;
              puVar13 = puVar5;
            }
            puVar5 = puVar6;
          } while (*(char *)((longlong)puVar6 + 0x19) == '\0');
        }
        if ((puVar13 == puVar3) || ((int)plVar17[4] < *(int *)(puVar13 + 4))) {
          puStack_d8 = puVar3;
          ppuVar11 = &puStack_d8;
        }
        else {
          puStack_c0 = puVar13;
          ppuVar11 = &puStack_c0;
        }
        if (*ppuVar11 == puVar3) {
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar7 = FUN_18057a310();
            uStack_120 = (undefined4)plVar17[4];
            uStack_128 = CONCAT44(uStack_128._4_4_,0x1be);
            FUN_18057a4b0(uVar7,4);
          }
          uVar18 = 0xe0000302;
          uStack_114 = 0xe0000302;
        }
        else {
          aiStack_110[0] = *(int *)(*ppuVar11 + 5);
          plStack_108 = (longlong *)0x0;
          lStack_100 = 0;
          plStack_108 = (longlong *)FUN_1805a1900(aiStack_110[0],0,0);
          puVar3 = (undefined8 *)plVar17[5];
          uVar20 = extraout_XMM0_Da;
          uVar18 = uStack_114;
          for (puVar13 = (undefined8 *)*puVar3; puVar13 != puVar3; puVar13 = (undefined8 *)*puVar13)
          {
            uStack_98 = 0xf;
            uStack_a0 = 0;
            uStack_b0 = 0;
            plStack_90 = (longlong *)0x0;
            lStack_88 = 0;
            plStack_90 = (longlong *)FUN_180596c10(uVar20,0,0);
            uStack_a0 = 0;
            puVar8 = &uStack_b0;
            if (0xf < uStack_98) {
              puVar8 = (undefined1 *)CONCAT71(uStack_af,uStack_b0);
            }
            *puVar8 = 0;
            plVar15 = (longlong *)*plStack_90;
            *plStack_90 = (longlong)plStack_90;
            plStack_90[1] = (longlong)plStack_90;
            lStack_88 = 0;
            uVar20 = extraout_XMM0_Da_00;
            if (plVar15 != plStack_90) {
              do {
                plVar14 = (longlong *)*plVar15;
                if (0xf < (ulonglong)plVar15[6]) {
                  __3_YAXPEAX_Z(plVar15[3]);
                }
                plVar15[6] = 0xf;
                plVar15[5] = 0;
                *(undefined1 *)(plVar15 + 3) = 0;
                uVar20 = __3_YAXPEAX_Z(plVar15);
                plVar15 = plVar14;
              } while (plVar14 != plStack_90);
            }
            plVar15 = (longlong *)puVar13[6];
            plVar14 = (longlong *)*plVar15;
            if (plVar14 == plVar15) {
              plVar19 = (longlong *)(ulonglong)uStack_114;
            }
            else {
              do {
                uStack_60 = 0xf;
                uStack_68 = 0;
                uStack_78 = 0;
                uStack_80 = 0xffffffff;
                uVar20 = FUN_180577de0(&uStack_78,&UNK_1807c90ad,0);
                puVar5 = (undefined8 *)*plStack_f8;
                puVar6 = puVar5;
                if (*(char *)((longlong)puVar5[1] + 0x19) == '\0') {
                  puVar9 = (undefined8 *)puVar5[1];
                  do {
                    if (*(int *)(puVar9 + 4) < (int)plVar14[2]) {
                      puVar10 = (undefined8 *)puVar9[2];
                    }
                    else {
                      puVar10 = (undefined8 *)*puVar9;
                      puVar6 = puVar9;
                    }
                    puVar9 = puVar10;
                  } while (*(char *)((longlong)puVar10 + 0x19) == '\0');
                }
                if ((puVar6 == puVar5) || ((int)plVar14[2] < *(int *)(puVar6 + 4))) {
                  puStack_f0 = puVar5;
                  ppuVar11 = &puStack_f0;
                }
                else {
                  puStack_d0 = puVar6;
                  ppuVar11 = &puStack_d0;
                }
                if (*ppuVar11 == puVar5) {
                  if ((uRam00000001808793b0 & 1) == 0) {
                    uRam00000001808793b0 = uRam00000001808793b0 | 1;
                    uRam0000000180879360 = 1;
                    lRam0000000180879368 = 0;
                    plRam0000000180879370 = (longlong *)0x0;
                    uRam0000000180879378 = 0;
                    uRam0000000180879380 = 0;
                    uRam0000000180879388 = 0;
                    uRam0000000180879390 = 0;
                    uRam0000000180879398 = 0;
                    uRam00000001808793a0 = 0;
                    uVar20 = FUN_180745c88(&UNK_18075e4e0);
                  }
                  plVar19 = plRam0000000180879370;
                  lVar12 = lRam0000000180879368;
                  if (plRam0000000180879370 != (longlong *)0x0) {
                    LOCK();
                    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
                    UNLOCK();
                  }
                  if (lVar12 == 0) {
                    if (plVar19 != (longlong *)0x0) {
                      LOCK();
                      plVar1 = plVar19 + 1;
                      *(int *)plVar1 = (int)*plVar1 + -1;
                      UNLOCK();
                      if ((int)*plVar1 == 0) {
                        uVar20 = (**(code **)*plVar19)(plVar19);
                        LOCK();
                        piVar2 = (int *)((longlong)plVar19 + 0xc);
                        *piVar2 = *piVar2 + -1;
                        UNLOCK();
                        if (*piVar2 == 0) {
                          uVar20 = (**(code **)(*plVar19 + 8))(plVar19);
                        }
                      }
                    }
                  }
                  else {
                    cStack_118 = *(int *)(lVar12 + 0x40) < 5;
                    if (plVar19 != (longlong *)0x0) {
                      LOCK();
                      plVar1 = plVar19 + 1;
                      *(int *)plVar1 = (int)*plVar1 + -1;
                      UNLOCK();
                      if ((int)*plVar1 == 0) {
                        uVar20 = (**(code **)*plVar19)(plVar19);
                        LOCK();
                        piVar2 = (int *)((longlong)plVar19 + 0xc);
                        *piVar2 = *piVar2 + -1;
                        UNLOCK();
                        if (*piVar2 == 0) {
                          uVar20 = (**(code **)(*plVar19 + 8))(plVar19);
                        }
                      }
                    }
                    if (cStack_118 != '\0') {
                      if ((uRam00000001808793b0 & 1) == 0) {
                        uRam00000001808793b0 = uRam00000001808793b0 | 1;
                        uRam0000000180879360 = 1;
                        lRam0000000180879368 = 0;
                        plRam0000000180879370 = (longlong *)0x0;
                        uRam0000000180879378 = 0;
                        uRam0000000180879380 = 0;
                        uRam0000000180879388 = 0;
                        uRam0000000180879390 = 0;
                        uRam0000000180879398 = 0;
                        uRam00000001808793a0 = 0;
                        FUN_180745c88(&UNK_18075e4e0);
                      }
                      uStack_120 = (undefined4)plVar14[2];
                      uStack_128 = CONCAT44(uStack_128._4_4_,0x1d0);
                      uVar20 = FUN_18057a4b0(0x180879360,4);
                    }
                  }
                  plVar19 = (longlong *)0xe0000302;
                  uStack_114 = 0xe0000302;
                  if (0xf < uStack_60) {
code_r0x0001805c20b9:
                    uVar20 = __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
                    goto code_r0x0001805c20c3;
                  }
                }
                else {
                  uStack_80 = *(undefined4 *)(*ppuVar11 + 5);
                  if ((longlong *)&uStack_78 != plVar14 + 3) {
                    uVar20 = FUN_180577f30(&uStack_78,plVar14 + 3,0,0xffffffffffffffff);
                  }
                  plVar19 = plStack_90;
                  lVar12 = FUN_1805a3c60(uVar20,plStack_90);
                  if (lStack_88 == 0x492492492492491) {
                    __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
                    goto code_r0x0001805c22fb;
                  }
                  lStack_88 = lStack_88 + 1;
                  plVar19[1] = lVar12;
                  **(longlong **)(lVar12 + 8) = lVar12;
                  uVar20 = extraout_XMM0_Da_01;
                  if (0xf < uStack_60) goto code_r0x0001805c20b9;
code_r0x0001805c20c3:
                  plVar19 = (longlong *)(ulonglong)uStack_114;
                }
                plVar14 = (longlong *)*plVar14;
              } while (plVar14 != plVar15);
            }
            uVar18 = (uint)plVar19;
            if ((undefined8 *)&uStack_b0 != puVar13 + 2) {
              uVar20 = FUN_180577f30(&uStack_b0,puVar13 + 2,0,0xffffffffffffffff);
            }
            plVar14 = plStack_108;
            lVar12 = FUN_1805a3ce0(uVar20,plStack_108);
            if (lStack_100 == 0x3fffffffffffffe) {
code_r0x0001805c22fb:
              uVar18 = (uint)plVar19;
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
              goto code_r0x0001805c2309;
            }
            lStack_100 = lStack_100 + 1;
            plVar14[1] = lVar12;
            **(longlong **)(lVar12 + 8) = lVar12;
            plVar15 = (longlong *)*plStack_90;
            *plStack_90 = (longlong)plStack_90;
            plStack_90[1] = (longlong)plStack_90;
            lStack_88 = 0;
            if (plVar15 != plStack_90) {
              do {
                plVar14 = (longlong *)*plVar15;
                if (0xf < (ulonglong)plVar15[6]) {
                  __3_YAXPEAX_Z(plVar15[3]);
                }
                plVar15[6] = 0xf;
                plVar15[5] = 0;
                *(undefined1 *)(plVar15 + 3) = 0;
                __3_YAXPEAX_Z(plVar15);
                plVar15 = plVar14;
              } while (plVar14 != plStack_90);
            }
            uVar20 = __3_YAXPEAX_Z();
            if (0xf < uStack_98) {
              uVar20 = __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
            }
            param_5 = plStack_c8;
          }
          puVar3 = (undefined8 *)*param_5;
          cVar4 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar13 = puVar3;
          puVar5 = (undefined8 *)puVar3[1];
          while (cVar4 == '\0') {
            if (*(int *)(puVar5 + 4) < aiStack_110[0]) {
              puVar6 = (undefined8 *)puVar5[2];
              puVar5 = puVar13;
            }
            else {
              puVar6 = (undefined8 *)*puVar5;
            }
            puVar13 = puVar5;
            puVar5 = puVar6;
            cVar4 = *(char *)((longlong)puVar6 + 0x19);
          }
          if ((puVar13 == puVar3) || (aiStack_110[0] < *(int *)(puVar13 + 4))) {
            piStack_e0 = aiStack_110;
            uStack_128 = FUN_1805a3670(param_5,aiStack_110[0],&piStack_e0);
            FUN_1805a36f0(param_5,&puStack_e8);
            puVar13 = puStack_e8;
          }
          pplVar16 = (longlong **)(puVar13 + 5);
          if (pplVar16 != &plStack_108) {
            __Swap_all__Container_base0_std__QEAAXAEAU12__Z(pplVar16,&plStack_108);
            plVar15 = *pplVar16;
            *pplVar16 = plStack_108;
            lVar12 = puVar13[6];
            puVar13[6] = lStack_100;
            plStack_108 = plVar15;
            lStack_100 = lVar12;
          }
          FUN_18059f090(&plStack_108);
          __3_YAXPEAX_Z(plStack_108);
        }
        plVar14 = (longlong *)0x0;
        if (*(char *)((longlong)plVar17 + 0x19) == '\0') {
          plVar15 = (longlong *)plVar17[2];
          if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
            cVar4 = *(char *)(*plVar15 + 0x19);
            plVar17 = plVar15;
            plVar15 = (longlong *)*plVar15;
            while (cVar4 == '\0') {
              cVar4 = *(char *)(*plVar15 + 0x19);
              plVar17 = plVar15;
              plVar15 = (longlong *)*plVar15;
            }
          }
          else {
            cVar4 = *(char *)(plVar17[1] + 0x19);
            plVar19 = (longlong *)plVar17[1];
            plVar15 = plVar17;
            while ((plVar17 = plVar19, cVar4 == '\0' && (plVar15 == (longlong *)plVar17[2]))) {
              cVar4 = *(char *)(plVar17[1] + 0x19);
              plVar19 = (longlong *)plVar17[1];
              plVar15 = plVar17;
            }
          }
        }
      } while (plVar17 != param_3);
code_r0x0001805c2309:
      if (uVar18 != 0) {
        uStack_40 = 0xf;
        uStack_58 = 0;
        plStack_48 = plVar14;
        FUN_180577de0(&uStack_58,&UNK_1807d1938,0x12);
        if ((uRam0000000180879578 & 1) == 0) {
          uRam0000000180879578 = uRam0000000180879578 | 1;
          FUN_1805a6e80();
          FUN_180745c88(&UNK_18075e9f0);
        }
        (**(code **)(lRam0000000180879460 + 0x30))(0x180879460,0xffffffff,uVar18,&uStack_58);
        if (0xf < uStack_40) {
          __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
        }
      }
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_148);
  return;
}

