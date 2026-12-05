
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d9760(longlong param_1,undefined8 param_2,int param_3,int param_4,int *param_5,
                  int *param_6,longlong *param_7,undefined **param_8)

{
  longlong *plVar1;
  longlong lVar2;
  byte bVar3;
  int iVar4;
  char cVar5;
  int iVar6;
  int iVar7;
  int iVar8;
  int iVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  undefined1 *puVar13;
  char *pcVar14;
  undefined8 *puVar15;
  undefined **ppuVar16;
  int *piVar17;
  longlong lVar18;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar19;
  undefined1 auStack_328 [32];
  undefined **ppuStack_308;
  longlong *plStack_300;
  int iStack_2f8;
  longlong *plStack_2f0;
  undefined **ppuStack_2e8;
  uint uStack_2e0;
  undefined1 *puStack_2d8;
  int iStack_2d0;
  byte bStack_2c8;
  int iStack_2c4;
  int *piStack_2c0;
  longlong lStack_2b8;
  undefined8 *puStack_2b0;
  undefined8 uStack_2a8;
  int aiStack_2a0 [2];
  undefined **ppuStack_298;
  int *piStack_290;
  int iStack_288;
  undefined **ppuStack_280;
  longlong lStack_278;
  longlong *plStack_270;
  undefined8 *puStack_268;
  longlong lStack_260;
  undefined8 uStack_258;
  longlong *plStack_250;
  undefined *puStack_248;
  undefined8 uStack_240;
  undefined8 uStack_238;
  undefined *puStack_230;
  longlong *plStack_228;
  longlong *plStack_220;
  undefined1 auStack_218 [8];
  undefined1 auStack_210 [8];
  undefined8 uStack_208;
  undefined1 auStack_200 [8];
  longlong *plStack_1f8;
  undefined1 auStack_1f0 [8];
  longlong *plStack_1e8;
  undefined1 auStack_1e0 [8];
  longlong *plStack_1d8;
  undefined1 auStack_1d0 [8];
  longlong *plStack_1c8;
  undefined1 auStack_1c0 [8];
  undefined1 uStack_1b8;
  undefined7 uStack_1b7;
  undefined8 uStack_1a8;
  ulonglong uStack_1a0;
  longlong alStack_198 [2];
  undefined8 uStack_188;
  ulonglong uStack_180;
  undefined1 uStack_178;
  undefined7 uStack_177;
  undefined8 uStack_168;
  ulonglong uStack_160;
  undefined8 auStack_158 [3];
  ulonglong uStack_140;
  undefined8 auStack_138 [3];
  ulonglong uStack_120;
  int aiStack_118 [2];
  int iStack_110;
  undefined4 uStack_10c;
  undefined4 uStack_108;
  int iStack_104;
  longlong alStack_100 [4];
  undefined *apuStack_e0 [12];
  undefined1 auStack_80 [40];
  ulonglong uStack_58;
  
  uStack_208 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_328;
  piStack_2c0 = param_5;
  piStack_290 = param_6;
  ppuStack_280 = param_8;
  lStack_2b8 = param_1;
  iStack_288 = param_4;
  if (param_3 < 1) goto code_r0x0001805da39f;
  puStack_268 = (undefined8 *)0x0;
  lStack_260 = 0;
  uStack_258 = 0;
  iVar6 = FUN_18058ce70(param_2,param_3,&UNK_1807cc60c,&puStack_268);
  puVar15 = puStack_268;
  if ((iVar6 == 0) && (4 < (ulonglong)(lStack_260 - (longlong)puStack_268 >> 5))) {
    puVar11 = puStack_268;
    if (0xf < (ulonglong)puStack_268[3]) {
      puVar11 = (undefined8 *)*puStack_268;
    }
    iVar6 = atoi(puVar11);
    plVar12 = puVar15 + 4;
    if (0xf < (ulonglong)puVar15[7]) {
      plVar12 = (longlong *)*plVar12;
    }
    iStack_2c4 = iVar6;
    iVar7 = atoi(plVar12);
    plStack_250 = (longlong *)(param_1 + 0x7d490);
    puStack_248 = &UNK_1807ea4f0;
    puStack_230 = &UNK_1807ea270;
    ppuStack_298 = &puStack_248;
    lStack_278 = 0;
    plStack_270 = (longlong *)0x0;
    plStack_228 = (longlong *)0x0;
    plStack_220 = (longlong *)0x0;
    if (iVar6 == 1) {
      if (iVar7 - 10000U < 999) {
        uVar10 = FUN_1805dd580(param_1,auStack_1f0,iVar7);
        FUN_180581950(&lStack_278,uVar10);
        if (plStack_1e8 != (longlong *)0x0) {
          LOCK();
          plVar12 = plStack_1e8 + 1;
          *(int *)plVar12 = (int)*plVar12 + -1;
          UNLOCK();
          puVar15 = puStack_268;
          if ((int)*plVar12 == 0) {
            (**(code **)*plStack_1e8)(plStack_1e8);
            LOCK();
            piVar17 = (int *)((longlong)plStack_1e8 + 0xc);
            *piVar17 = *piVar17 + -1;
            UNLOCK();
            puVar15 = puStack_268;
            if (*piVar17 == 0) {
              (**(code **)(*plStack_1e8 + 8))(plStack_1e8);
              puVar15 = puStack_268;
            }
          }
        }
        iVar8 = iVar7;
        if (lStack_278 == 0) {
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 != '\0') {
            uVar10 = FUN_18057a310();
            plStack_300 = (longlong *)CONCAT44(plStack_300._4_4_,iVar7);
            ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x745);
            FUN_18057a4b0(uVar10,4,&UNK_1807ce940,&UNK_1807d6770);
          }
          goto code_r0x0001805da2f0;
        }
      }
      else {
        iVar6 = iStack_2c4;
        iVar8 = 10999;
        if (iVar7 != 10999) goto code_r0x0001805da2ab;
      }
code_r0x0001805d9b79:
      lVar2 = lStack_278;
      GetTickCount64();
      if (param_7 != puVar15 + 8) {
        FUN_180577f30(param_7,puVar15 + 8,0,0xffffffffffffffff);
      }
      uStack_160 = 0xf;
      uStack_168 = 0;
      uStack_178 = 0;
      FUN_180577de0(&uStack_178,&UNK_1807c90ad,0);
      plVar12 = param_7;
      if (0xf < (ulonglong)param_7[3]) {
        plVar12 = (longlong *)*param_7;
      }
      iVar6 = FUN_1805e4560(lStack_2b8,plVar12,piStack_290,&uStack_178);
      plVar12 = plStack_250;
      if (iVar6 == 0) {
        cVar5 = (**(code **)(*plStack_250 + 0x10))(plStack_250,*piStack_290);
        if (cVar5 == '\0') {
          iVar6 = FUN_1806976e0(plVar12,*piStack_290,piStack_2c0);
          if (iVar6 == 0) {
            FUN_18058c670(alStack_198);
            if (*piStack_290 - 3U < 6) {
              uVar10 = FUN_18069efe0(&puStack_248,auStack_158,puVar15 + 0xc);
              ppuVar16 = ppuStack_280;
              FUN_1805814e0(ppuStack_280,uVar10);
              auStack_138[0] = auStack_158[0];
              uStack_120 = uStack_140;
            }
            else {
              ppuStack_308 = (undefined **)(puVar15 + 0xc);
              plStack_300 = (longlong *)((ulonglong)plStack_300 & 0xffffffffffffff00);
              uVar10 = FUN_18069cba0(ppuStack_298,auStack_138,iStack_2c4,iVar7);
              ppuVar16 = ppuStack_280;
              FUN_1805814e0(ppuStack_280,uVar10);
            }
            if (0xf < uStack_120) {
              __3_YAXPEAX_Z(auStack_138[0]);
            }
            bStack_2c8 = iStack_2c4 == 0x14;
            plVar12 = puVar15 + 0x10;
            if (0xf < (ulonglong)puVar15[0x13]) {
              plVar12 = (longlong *)*plVar12;
            }
            atoi(plVar12);
            cVar5 = FUN_18057a5b0(2);
            bVar3 = bStack_2c8;
            piVar17 = piStack_2c0;
            if (cVar5 != '\0') {
              ppuStack_298 = ppuVar16;
              if ((undefined *)0xf < ppuVar16[3]) {
                ppuStack_298 = (undefined **)*ppuVar16;
              }
              plVar12 = param_7;
              if (0xf < (ulonglong)param_7[3]) {
                plVar12 = (longlong *)*param_7;
              }
              uVar10 = FUN_18057a310();
              piVar17 = piStack_2c0;
              puStack_2d8 = (undefined1 *)CONCAT44(puStack_2d8._4_4_,iStack_2c4);
              uStack_2e0 = (uint)bVar3;
              ppuStack_2e8 = ppuStack_298;
              iStack_2f8 = *piStack_2c0;
              plStack_300 = (longlong *)CONCAT44(plStack_300._4_4_,iVar8);
              ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x7a1);
              plStack_2f0 = plVar12;
              iStack_2d0 = iVar7;
              FUN_18057a4b0(uVar10,2,&UNK_1807d6930,&UNK_1807d6770);
            }
            uStack_1a0 = 0xf;
            uStack_1a8 = 0;
            uStack_1b8 = 0;
            FUN_180577de0(&uStack_1b8,&UNK_1807c90ad,0);
            ppuVar16 = ppuStack_280;
            ppuStack_308 = ppuStack_280;
            if ((undefined *)0xf < ppuStack_280[3]) {
              ppuStack_308 = (undefined **)*ppuStack_280;
            }
            plVar12 = param_7;
            if (0xf < (ulonglong)param_7[3]) {
              plVar12 = (longlong *)*param_7;
            }
            puStack_2d8 = &uStack_1b8;
            ppuStack_2e8 = (undefined **)CONCAT44(ppuStack_2e8._4_4_,iVar7);
            plStack_2f0 = (longlong *)CONCAT44(plStack_2f0._4_4_,iStack_2c4);
            iStack_2f8 = CONCAT31(iStack_2f8._1_3_,bStack_2c8);
            plStack_300 = alStack_198;
            iVar6 = FUN_1805f1da0(lStack_2b8,iVar8,*piVar17,plVar12);
            if (iVar6 == 0) {
              if (iStack_288 < 10000) {
                aiStack_2a0[0] = 0;
                puStack_2b0 = (undefined8 *)0x0;
                uStack_2a8 = 0;
                puStack_2b0 = (undefined8 *)FUN_180596d80(&puStack_2b0);
                iVar9 = FUN_1805f52f0(lStack_2b8,aiStack_2a0,&puStack_2b0);
                iVar4 = iStack_288;
                iVar6 = aiStack_2a0[0];
                if (iVar9 == 0) {
                  if (aiStack_2a0[0] <= iStack_288) {
                    FUN_180596730(&puStack_2b0,auStack_218,*puStack_2b0,puStack_2b0);
                    __3_YAXPEAX_Z(puStack_2b0);
                    ppuVar16 = ppuStack_280;
                    goto code_r0x0001805da07a;
                  }
                  cVar5 = FUN_18057a5b0(4);
                  if (cVar5 != '\0') {
                    uVar10 = FUN_18057a310();
                    iStack_2f8 = iVar4;
                    plStack_300 = (longlong *)CONCAT44(plStack_300._4_4_,iVar6);
                    ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x7bc);
                    FUN_18057a4b0(uVar10,4,&UNK_1807d68c8,&UNK_1807d6770);
                  }
                  puVar13 = auStack_210;
                }
                else {
                  cVar5 = FUN_18057a5b0(4);
                  if (cVar5 != '\0') {
                    uVar10 = FUN_18057a310();
                    ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x7b7);
                    FUN_18057a4b0(uVar10,4,&UNK_1807cc0d0,&UNK_1807d6770);
                  }
                  puVar13 = auStack_1c0;
                }
                FUN_180596730(&puStack_2b0,puVar13,*puStack_2b0,puStack_2b0);
                __3_YAXPEAX_Z(puStack_2b0);
              }
              else {
code_r0x0001805da07a:
                FUN_1805971d0(aiStack_118);
                iStack_104 = *piStack_2c0;
                iStack_110 = iVar8;
                aiStack_118[0] = *piStack_290;
                uStack_108 = 1;
                uStack_10c = 1;
                if (apuStack_e0 != ppuVar16) {
                  FUN_180577f30(apuStack_e0,ppuVar16,0,0xffffffffffffffff);
                }
                if (alStack_100 != param_7) {
                  FUN_180577f30(alStack_100,param_7,0,0xffffffffffffffff);
                }
                pcVar14 = (char *)alStack_198;
                if (0xf < uStack_180) {
                  pcVar14 = (char *)CONCAT71(alStack_198[0]._1_7_,(char)alStack_198[0]);
                }
                if (*pcVar14 == '\0') {
                  lVar18 = 0;
                }
                else {
                  lVar18 = -1;
                  do {
                    lVar18 = lVar18 + 1;
                  } while (pcVar14[lVar18] != '\0');
                }
                FUN_180577de0(auStack_80,pcVar14,lVar18);
                iVar6 = FUN_180697dc0(plStack_250,aiStack_118);
                piVar17 = piStack_2c0;
                if (iVar6 == 0) {
                  uVar19 = extraout_XMM0_Da;
                  if (lVar2 != 0) {
                    uVar19 = FUN_1806a3820(lVar2,*piStack_2c0);
                  }
                  if (iStack_2c4 == 0x14) {
                    uStack_238 = 0;
                    uStack_240 = FUN_1805a18b0(uVar19,0,0);
                    FUN_18059ef80(&uStack_240,piVar17);
                    iVar6 = FUN_1805ec5a0(lStack_2b8,iVar7,&uStack_240);
                    if (iVar6 != 0) {
                      FUN_18059eef0(&uStack_240);
                      goto code_r0x0001805da1e7;
                    }
                    FUN_18059eef0(&uStack_240);
                  }
                  FUN_18059dba0(aiStack_118);
                  goto code_r0x0001805da219;
                }
                cVar5 = FUN_18057a5b0(4);
                if (cVar5 != '\0') {
                  uVar10 = FUN_18057a310();
                  ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,2000);
                  FUN_18057a4b0(uVar10,4,&UNK_1807d68a8,&UNK_1807d6770);
                }
code_r0x0001805da1e7:
                FUN_18059dba0(aiStack_118);
              }
              FUN_1805e53f0(lStack_2b8,*piStack_2c0);
            }
            else {
              cVar5 = FUN_18057a5b0(4);
              if (cVar5 != '\0') {
                uVar10 = FUN_18057a310();
                iStack_2f8 = *piStack_2c0;
                plStack_300 = (longlong *)CONCAT44(plStack_300._4_4_,iVar6);
                ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x7a9);
                FUN_18057a4b0(uVar10,4,&UNK_1807d68f8,&UNK_1807d6770);
              }
              FUN_1805df790(lStack_2b8,*piStack_2c0);
            }
code_r0x0001805da219:
            if (0xf < uStack_1a0) {
              __3_YAXPEAX_Z(CONCAT71(uStack_1b7,uStack_1b8));
            }
            uStack_1a0 = 0xf;
            uStack_1a8 = 0;
            uStack_1b8 = 0;
            if (0xf < uStack_180) {
              __3_YAXPEAX_Z(CONCAT71(alStack_198[0]._1_7_,(char)alStack_198[0]));
            }
            uStack_180 = 0xf;
            uStack_188 = 0;
            alStack_198[0]._0_1_ = '\0';
          }
          else {
            cVar5 = FUN_18057a5b0(4);
            if (cVar5 != '\0') {
              if (0xf < (ulonglong)param_7[3]) {
                param_7 = (longlong *)*param_7;
              }
              uVar10 = FUN_18057a310();
              ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x787);
              plStack_300 = param_7;
              FUN_18057a4b0(uVar10,4,&UNK_1807d66d0,&UNK_1807d6770);
            }
          }
        }
        else {
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 != '\0') {
            lVar2 = plVar12[8];
            if (0xf < (ulonglong)param_7[3]) {
              param_7 = (longlong *)*param_7;
            }
            uVar10 = FUN_18057a310();
            ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x77f);
            plStack_300 = param_7;
            iStack_2f8 = (int)lVar2;
            FUN_18057a4b0(uVar10,4,&UNK_1807d67e8,&UNK_1807d6770);
          }
        }
      }
      else {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          if (0xf < (ulonglong)param_7[3]) {
            param_7 = (longlong *)*param_7;
          }
          uVar10 = FUN_18057a310();
          ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x778);
          plStack_300 = param_7;
          iStack_2f8 = iVar6;
          FUN_18057a4b0(uVar10,4,&UNK_1807d6560,&UNK_1807d6770);
        }
      }
      if (0xf < uStack_160) {
        __3_YAXPEAX_Z(CONCAT71(uStack_177,uStack_178));
      }
      uStack_160 = 0xf;
      uStack_168 = 0;
      uStack_178 = 0;
    }
    else if (iVar6 == 0x14) {
      if (iVar7 - 21000U < 999) {
        uVar10 = FUN_1806985d0(plStack_250,auStack_1d0,iVar7);
        FUN_180581950(&plStack_228,uVar10);
        if (plStack_1c8 != (longlong *)0x0) {
          LOCK();
          plVar12 = plStack_1c8 + 1;
          *(int *)plVar12 = (int)*plVar12 + -1;
          UNLOCK();
          puVar15 = puStack_268;
          if ((int)*plVar12 == 0) {
            (**(code **)*plStack_1c8)(plStack_1c8);
            LOCK();
            piVar17 = (int *)((longlong)plStack_1c8 + 0xc);
            *piVar17 = *piVar17 + -1;
            UNLOCK();
            puVar15 = puStack_268;
            if (*piVar17 == 0) {
              (**(code **)(*plStack_1c8 + 8))(plStack_1c8);
              puVar15 = puStack_268;
            }
          }
        }
        if (plStack_228 == (longlong *)0x0) {
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 != '\0') {
            uVar10 = FUN_18057a310();
            plStack_300 = (longlong *)CONCAT44(plStack_300._4_4_,iVar7);
            ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x74f);
            FUN_18057a4b0(uVar10,4,&UNK_1807d6730,&UNK_1807d6770);
          }
        }
        else {
          iVar8 = (**(code **)(*plStack_228 + 0xf0))();
          uVar10 = FUN_1805dd580(param_1,auStack_200,iVar8);
          FUN_180581950(&lStack_278,uVar10);
          if (plStack_1f8 != (longlong *)0x0) {
            LOCK();
            plVar12 = plStack_1f8 + 1;
            *(int *)plVar12 = (int)*plVar12 + -1;
            UNLOCK();
            puVar15 = puStack_268;
            if ((int)*plVar12 == 0) {
              (**(code **)*plStack_1f8)(plStack_1f8);
              LOCK();
              piVar17 = (int *)((longlong)plStack_1f8 + 0xc);
              *piVar17 = *piVar17 + -1;
              UNLOCK();
              puVar15 = puStack_268;
              if (*piVar17 == 0) {
                (**(code **)(*plStack_1f8 + 8))(plStack_1f8);
                puVar15 = puStack_268;
              }
            }
          }
          if (lStack_278 != 0) goto code_r0x0001805d9b79;
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 != '\0') {
            uVar10 = FUN_18057a310();
            plStack_300 = (longlong *)CONCAT44(plStack_300._4_4_,iVar8);
            ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x756);
            iStack_2f8 = iVar7;
            FUN_18057a4b0(uVar10,4,&UNK_1807d6878,&UNK_1807d6770);
          }
        }
      }
      else {
        if (3999 < iVar7 - 0x18a88U) goto code_r0x0001805da2ab;
        uVar10 = FUN_1805a7250();
        puVar11 = (undefined8 *)FUN_1805a8080(uVar10,auStack_1e0);
        plVar12 = (longlong *)(**(code **)(*(longlong *)*puVar11 + 0x60))();
        plStack_250 = plVar12;
        if (plStack_1d8 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_1d8 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          puVar15 = puStack_268;
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_1d8)(plStack_1d8);
            LOCK();
            piVar17 = (int *)((longlong)plStack_1d8 + 0xc);
            *piVar17 = *piVar17 + -1;
            UNLOCK();
            puVar15 = puStack_268;
            if (*piVar17 == 0) {
              (**(code **)(*plStack_1d8 + 8))(plStack_1d8);
              puVar15 = puStack_268;
            }
          }
        }
        cVar5 = FUN_1806982f0(plVar12,iVar7);
        if (cVar5 != '\0') {
          ppuStack_298 = &puStack_230;
          iVar8 = 100000;
          goto code_r0x0001805d9b79;
        }
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar10 = FUN_18057a310();
          plStack_300 = (longlong *)CONCAT44(plStack_300._4_4_,iVar7);
          ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x763);
          FUN_18057a4b0(uVar10,4,&UNK_1807d6850,&UNK_1807d6770);
        }
      }
    }
    else {
code_r0x0001805da2ab:
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar10 = FUN_18057a310();
        plStack_300 = (longlong *)CONCAT44(plStack_300._4_4_,iVar6);
        ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x76d);
        iStack_2f8 = iVar7;
        FUN_18057a4b0(uVar10,4,&UNK_1807d6820,&UNK_1807d6770);
      }
    }
code_r0x0001805da2f0:
    plVar12 = plStack_220;
    if (plStack_220 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_220 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_220)(plStack_220);
        LOCK();
        piVar17 = (int *)((longlong)plVar12 + 0xc);
        *piVar17 = *piVar17 + -1;
        UNLOCK();
        if (*piVar17 == 0) {
          (**(code **)(*plStack_220 + 8))();
        }
      }
    }
    plVar12 = plStack_270;
    if (plStack_270 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_270 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_270)(plStack_270);
        LOCK();
        piVar17 = (int *)((longlong)plVar12 + 0xc);
        *piVar17 = *piVar17 + -1;
        UNLOCK();
        if (*piVar17 == 0) {
          (**(code **)(*plStack_270 + 8))();
        }
      }
    }
    puStack_230 = &UNK_1807ea080;
    puStack_248 = &UNK_1807ea080;
  }
  else {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar10 = FUN_18057a310();
      ppuStack_308 = (undefined **)CONCAT44(ppuStack_308._4_4_,0x730);
      FUN_18057a4b0(uVar10,4,&UNK_1807d6750,&UNK_1807d6770);
    }
  }
  FUN_18059f930(&puStack_268);
code_r0x0001805da39f:
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_328);
  return;
}

