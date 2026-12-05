
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b1840(undefined8 param_1,int param_2,longlong *param_3,undefined8 param_4,
                  undefined8 param_5,longlong *param_6,undefined8 param_7)

{
  int *piVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  code *pcVar4;
  bool bVar5;
  char cVar6;
  int iVar7;
  uint uVar8;
  undefined8 uVar9;
  undefined1 *puVar10;
  longlong lVar11;
  undefined4 *puVar12;
  longlong lVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  undefined8 **ppuVar16;
  longlong *plVar17;
  undefined8 *puVar18;
  longlong *plVar19;
  undefined8 *puVar20;
  longlong *plVar21;
  ulonglong *puVar22;
  longlong *plVar23;
  longlong *plVar24;
  ulonglong uVar25;
  longlong *plVar26;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar27;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 extraout_XMM0_Da_04;
  undefined4 extraout_XMM0_Da_05;
  undefined4 extraout_XMM0_Da_06;
  undefined1 auStack_268 [32];
  undefined4 uStack_248;
  ulonglong uStack_240;
  undefined1 *puStack_238;
  longlong *plStack_230;
  longlong *plStack_228;
  longlong *plStack_220;
  longlong *plStack_218;
  undefined4 uStack_210;
  uint uStack_208;
  longlong *plStack_200;
  undefined8 uStack_1f8;
  undefined8 uStack_1f0;
  undefined8 *puStack_1e8;
  longlong lStack_1e0;
  undefined8 *puStack_1d8;
  undefined8 uStack_1d0;
  int iStack_1c8;
  longlong *plStack_1c0;
  undefined8 uStack_1b8;
  longlong *plStack_1b0;
  undefined8 uStack_1a8;
  undefined8 *puStack_1a0;
  undefined8 *puStack_198;
  undefined1 auStack_190 [8];
  undefined1 auStack_188 [8];
  undefined8 uStack_180;
  undefined1 auStack_178 [16];
  undefined1 uStack_168;
  undefined7 uStack_167;
  longlong lStack_158;
  ulonglong uStack_150;
  undefined4 auStack_148 [2];
  longlong alStack_140 [2];
  undefined8 uStack_130;
  ulonglong uStack_128;
  longlong alStack_120 [2];
  undefined8 uStack_110;
  ulonglong uStack_108;
  undefined4 auStack_f8 [2];
  longlong alStack_f0 [2];
  undefined8 uStack_e0;
  ulonglong uStack_d8;
  longlong alStack_d0 [2];
  undefined8 uStack_c0;
  ulonglong uStack_b8;
  undefined8 auStack_a8 [3];
  ulonglong uStack_90;
  undefined8 auStack_88 [3];
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined8 uStack_58;
  undefined8 uStack_50;
  ulonglong uStack_48;
  
  uStack_180 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_268;
  uStack_1a8 = param_5;
  plStack_1c0 = param_6;
  uStack_1f0 = param_7;
  uStack_208 = 0;
  iStack_1c8 = param_2;
  uStack_1b8 = param_4;
  plStack_1b0 = param_3;
  if (param_3[1] == 0) {
    cVar6 = FUN_18057a5b0(2);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      uStack_248 = 0x573;
      FUN_18057a4b0(uVar9,2,&UNK_1807cef60,&UNK_1807cf460);
    }
  }
  else {
    uStack_1f8 = 0;
    plStack_200 = (longlong *)FUN_1805a1a20(param_1,0,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_18069b240(0x1808f6a10,&plStack_200);
    puStack_1e8 = (undefined8 *)0x0;
    lStack_1e0 = 0;
    puStack_1e8 = (undefined8 *)FUN_180596d80(&puStack_1e8);
    puStack_1d8 = (undefined8 *)0x0;
    uStack_1d0 = 0;
    puStack_1d8 = (undefined8 *)FUN_1805b3340();
    FUN_1805b1310(extraout_XMM0_Da,&plStack_200,&puStack_1d8);
    uStack_150 = 0xf;
    lStack_158 = 0;
    uStack_168 = 0;
    uVar27 = FUN_180577de0(&uStack_168,&UNK_1807c90ad,0);
    plVar24 = *(longlong **)*param_3;
    plVar26 = plStack_200;
    if (plVar24 != (longlong *)*param_3) {
      do {
        if ((int)plVar24[2] == 6) {
          puVar10 = (undefined1 *)
                    FUN_1805b15a0(uVar27,auStack_a8,*(undefined4 *)((longlong)plVar24 + 0x24),
                                  param_4);
          if (&uStack_168 != puVar10) {
            if (0xf < uStack_150) {
              __3_YAXPEAX_Z(CONCAT71(uStack_167,uStack_168));
            }
            uStack_150 = 0xf;
            lStack_158 = 0;
            uStack_168 = 0;
            FUN_180581c90(&uStack_168,puVar10);
          }
          if (0xf < uStack_90) {
            __3_YAXPEAX_Z(auStack_a8[0]);
          }
          cVar6 = FUN_18057a5b0(2);
          uVar27 = extraout_XMM0_Da_00;
          if (cVar6 != '\0') {
            puVar10 = &uStack_168;
            if (0xf < uStack_150) {
              puVar10 = (undefined1 *)CONCAT71(uStack_167,uStack_168);
            }
            uVar9 = FUN_18057a310();
            uStack_240 = CONCAT44(uStack_240._4_4_,*(undefined4 *)((longlong)plVar24 + 0x24));
            uStack_248 = 0x58a;
            puStack_238 = puVar10;
            uVar27 = FUN_18057a4b0(uVar9,2,&UNK_1807cf498,&UNK_1807cf460);
          }
          iVar7 = FUN_1805b16c0(uVar27,&uStack_168,(int)plVar24[2],&puStack_1d8);
          if (iVar7 != -1) {
            for (plVar21 = (longlong *)*plVar26; plVar21 != plVar26; plVar21 = (longlong *)*plVar21)
            {
              if (*(int *)((longlong)plVar21 + 0x24) == iVar7) {
                cVar6 = FUN_18057a5b0(2);
                if (cVar6 != '\0') {
                  uVar9 = FUN_18057a310();
                  uStack_240 = CONCAT44(uStack_240._4_4_,iVar7);
                  uStack_248 = 0x593;
                  FUN_18057a4b0(uVar9,2,&UNK_1807cf508,&UNK_1807cf460);
                }
                goto code_r0x0001805b1caa;
              }
            }
          }
          uVar27 = extraout_XMM0_Da_01;
          if ((lStack_158 == 0) && (plVar21 = (longlong *)*plVar26, plVar21 != plVar26)) {
code_r0x0001805b1b00:
            plVar19 = plVar21 + 0x15;
            uVar2 = plVar21[0x17];
            if (0xf < (ulonglong)plVar21[0x18]) {
              plVar19 = (longlong *)*plVar19;
            }
            uVar3 = plVar24[0x17];
            if ((ulonglong)plVar24[0x18] < 0x10) {
              plVar17 = plVar24 + 0x15;
            }
            else {
              plVar17 = (longlong *)plVar24[0x15];
            }
            uVar25 = uVar2;
            if (uVar3 < uVar2) {
              uVar25 = uVar3;
            }
            if (uVar25 == 0) {
              uVar8 = 0;
            }
            else {
              uVar8 = func_0x00018074660a(plVar17,plVar19);
              uVar27 = extraout_XMM0_Da_02;
            }
            if (uVar8 == 0) {
              if (uVar3 < uVar2) {
                uVar8 = 0xffffffff;
              }
              else {
                uVar8 = (uint)(uVar3 != uVar2);
              }
            }
            if (uVar8 == 0) {
              lVar11 = FUN_1805b15a0(uVar27,auStack_88,*(undefined4 *)((longlong)plVar21 + 0x24),
                                     &puStack_1d8);
              uStack_208 = uStack_208 | 1;
              uVar27 = extraout_XMM0_Da_03;
              if (*(longlong *)(lVar11 + 0x10) != 0) goto code_r0x0001805b1ba3;
              bVar5 = true;
            }
            else {
code_r0x0001805b1ba3:
              bVar5 = false;
            }
            if (((uStack_208 & 1) != 0) && (uStack_208 = uStack_208 & 0xfffffffe, 0xf < uStack_70))
            {
              uVar27 = __3_YAXPEAX_Z(auStack_88[0]);
            }
            if (!bVar5) goto code_r0x0001805b1bd1;
            cVar6 = FUN_18057a5b0(2);
            param_7 = uStack_1f0;
            if (cVar6 != '\0') {
              puVar10 = &uStack_168;
              if (0xf < uStack_150) {
                puVar10 = (undefined1 *)CONCAT71(uStack_167,uStack_168);
              }
              puVar22 = (ulonglong *)(plVar21 + 0x15);
              if (0xf < (ulonglong)plVar21[0x18]) {
                puVar22 = (ulonglong *)*puVar22;
              }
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
              plStack_230 = (longlong *)
                            CONCAT44(plStack_230._4_4_,*(undefined4 *)((longlong)plVar21 + 0x24));
              uStack_248 = 0x5a3;
              uStack_240 = (ulonglong)puVar22;
              puStack_238 = puVar10;
              FUN_18057a4b0(0x180879360,2,&UNK_1807cf540,&UNK_1807cf460);
              param_7 = uStack_1f0;
            }
code_r0x0001805b1caa:
            uStack_50 = 0xf;
            uStack_58 = 0;
            uStack_68 = 0;
            if (iStack_1c8 == 0) {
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
              plVar19 = plRam0000000180879370;
              lVar11 = lRam0000000180879368;
              if (plRam0000000180879370 != (longlong *)0x0) {
                LOCK();
                *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
                UNLOCK();
                plVar26 = plStack_200;
              }
              if (lVar11 == 0) {
                if (plVar19 != (longlong *)0x0) {
                  LOCK();
                  plVar17 = plVar19 + 1;
                  *(int *)plVar17 = (int)*plVar17 + -1;
                  UNLOCK();
                  plVar26 = plStack_200;
                  if ((int)*plVar17 == 0) {
                    (**(code **)*plVar19)(plVar19);
                    LOCK();
                    piVar1 = (int *)((longlong)plVar19 + 0xc);
                    *piVar1 = *piVar1 + -1;
                    UNLOCK();
                    plVar26 = plStack_200;
                    if (*piVar1 == 0) {
                      (**(code **)(*plVar19 + 8))(plVar19);
                      plVar26 = plStack_200;
                    }
                  }
                }
              }
              else {
                iVar7 = *(int *)(lVar11 + 0x40);
                if (plVar19 != (longlong *)0x0) {
                  LOCK();
                  plVar26 = plVar19 + 1;
                  *(int *)plVar26 = (int)*plVar26 + -1;
                  UNLOCK();
                  if ((int)*plVar26 == 0) {
                    (**(code **)*plVar19)(plVar19);
                    LOCK();
                    piVar1 = (int *)((longlong)plVar19 + 0xc);
                    *piVar1 = *piVar1 + -1;
                    UNLOCK();
                    if (*piVar1 == 0) {
                      (**(code **)(*plVar19 + 8))(plVar19);
                    }
                  }
                }
                plVar26 = plStack_200;
                if (iVar7 < 4) {
                  plVar26 = plVar24 + 9;
                  if (0xf < (ulonglong)plVar24[0xc]) {
                    plVar26 = (longlong *)*plVar26;
                  }
                  plVar19 = plVar24 + 5;
                  if (0xf < (ulonglong)plVar24[8]) {
                    plVar19 = (longlong *)*plVar19;
                  }
                  plVar17 = plVar24 + 0x15;
                  if (0xf < (ulonglong)plVar24[0x18]) {
                    plVar17 = (longlong *)*plVar17;
                  }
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
                  uStack_210 = *(undefined4 *)((longlong)plVar21 + 0x24);
                  plStack_230 = (longlong *)
                                CONCAT44(plStack_230._4_4_,*(undefined4 *)((longlong)plVar24 + 0x24)
                                        );
                  puStack_238 = (undefined1 *)CONCAT44(puStack_238._4_4_,(int)plVar24[2]);
                  uStack_240 = uStack_240 & 0xffffffff00000000;
                  uStack_248 = 0x5c0;
                  plStack_228 = plVar17;
                  plStack_220 = plVar19;
                  plStack_218 = plVar26;
                  FUN_18057a4b0(0x180879360,3,&UNK_1807cf040,&UNK_1807cf460);
                  plVar26 = plStack_200;
                }
              }
              uStack_248 = CONCAT31(uStack_248._1_3_,uRam000000018087934f);
              FUN_1805b34b0(&puStack_1e8,auStack_178,0,(longlong)plVar21 + 0x24);
              uStack_d8 = 0xf;
              uStack_e0 = 0;
              alStack_f0[0]._0_1_ = 0;
              uStack_b8 = 0xf;
              uStack_c0 = 0;
              alStack_d0[0]._0_1_ = 0;
              auStack_f8[0] = 0xffffffff;
              FUN_180577de0(alStack_f0,&UNK_1807c90ad,0);
              FUN_180577de0(alStack_d0,&UNK_1807c90ad,0);
              auStack_f8[0] = *(undefined4 *)((longlong)plVar21 + 0x24);
              if (alStack_d0 != plVar21 + 9) {
                FUN_180577f30(alStack_d0,plVar21 + 9,0,0xffffffffffffffff);
              }
              if (alStack_f0 != plVar21 + 0x15) {
                FUN_180577f30(alStack_f0,plVar21 + 0x15,0,0xffffffffffffffff);
              }
              param_7 = uStack_1f0;
              puVar12 = (undefined4 *)FUN_1805a65c0(uStack_1f0,(longlong)plVar24 + 0x24);
              uVar27 = extraout_XMM0_Da_04;
              if (auStack_f8 != puVar12) {
                *puVar12 = auStack_f8[0];
                if ((longlong *)(puVar12 + 2) != alStack_f0) {
                  uVar27 = FUN_180577f30(puVar12 + 2,alStack_f0,0,0xffffffffffffffff);
                }
                if ((longlong *)(puVar12 + 10) != alStack_d0) {
                  uVar27 = FUN_180577f30(puVar12 + 10,alStack_d0,0,0xffffffffffffffff);
                }
              }
              if (0xf < uStack_b8) {
                uVar27 = __3_YAXPEAX_Z(CONCAT71(alStack_d0[0]._1_7_,(undefined1)alStack_d0[0]));
              }
              uStack_b8 = 0xf;
              uStack_c0 = 0;
              alStack_d0[0]._0_1_ = 0;
              param_6 = plStack_1c0;
              if (0xf < uStack_d8) {
                uVar9 = CONCAT71(alStack_f0[0]._1_7_,(undefined1)alStack_f0[0]);
code_r0x0001805b2199:
                uVar27 = __3_YAXPEAX_Z(uVar9);
                param_6 = plStack_1c0;
              }
            }
            else {
              uStack_128 = 0xf;
              uStack_130 = 0;
              alStack_140[0]._0_1_ = 0;
              uStack_108 = 0xf;
              uStack_110 = 0;
              alStack_120[0]._0_1_ = 0;
              auStack_148[0] = 0xffffffff;
              FUN_180577de0(alStack_140,&UNK_1807c90ad,0);
              FUN_180577de0(alStack_120,&UNK_1807c90ad,0);
              auStack_148[0] = *(undefined4 *)((longlong)plVar21 + 0x24);
              if (alStack_120 != plVar21 + 9) {
                FUN_180577f30(alStack_120,plVar21 + 9,0,0xffffffffffffffff);
              }
              if (alStack_140 != plVar21 + 0x15) {
                FUN_180577f30(alStack_140,plVar21 + 0x15,0,0xffffffffffffffff);
              }
              puVar12 = (undefined4 *)FUN_1805a65c0(param_7,(longlong)plVar24 + 0x24);
              if (auStack_148 != puVar12) {
                *puVar12 = auStack_148[0];
                if ((longlong *)(puVar12 + 2) != alStack_140) {
                  FUN_180577f30(puVar12 + 2,alStack_140,0,0xffffffffffffffff);
                }
                if ((longlong *)(puVar12 + 10) != alStack_120) {
                  FUN_180577f30(puVar12 + 10,alStack_120,0,0xffffffffffffffff);
                }
              }
              cVar6 = FUN_18057a5b0(3);
              uVar27 = extraout_XMM0_Da_05;
              if (cVar6 != '\0') {
                plVar19 = plVar21 + 9;
                if (0xf < (ulonglong)plVar21[0xc]) {
                  plVar19 = (longlong *)*plVar19;
                }
                plVar17 = plVar24 + 9;
                if (0xf < (ulonglong)plVar24[0xc]) {
                  plVar17 = (longlong *)*plVar17;
                }
                plVar23 = plVar24 + 5;
                if (0xf < (ulonglong)plVar24[8]) {
                  plVar23 = (longlong *)*plVar23;
                }
                uVar9 = FUN_18057a310();
                plStack_220 = (longlong *)
                              CONCAT44(plStack_220._4_4_,*(undefined4 *)((longlong)plVar21 + 0x24));
                puStack_238 = (undefined1 *)
                              CONCAT44(puStack_238._4_4_,*(undefined4 *)((longlong)plVar24 + 0x24));
                uStack_240 = CONCAT44(uStack_240._4_4_,(int)plVar24[2]);
                uStack_248 = 0x5d7;
                plStack_230 = plVar23;
                plStack_228 = plVar17;
                plStack_218 = plVar19;
                uVar27 = FUN_18057a4b0(uVar9,3,&UNK_1807cf1a0,&UNK_1807cf460);
                param_7 = uStack_1f0;
              }
              if (0xf < uStack_108) {
                uVar27 = __3_YAXPEAX_Z(CONCAT71(alStack_120[0]._1_7_,(undefined1)alStack_120[0]));
              }
              uStack_108 = 0xf;
              uStack_110 = 0;
              alStack_120[0]._0_1_ = 0;
              param_6 = plStack_1c0;
              if (0xf < uStack_128) {
                uVar9 = CONCAT71(alStack_140[0]._1_7_,(undefined1)alStack_140[0]);
                goto code_r0x0001805b2199;
              }
            }
            goto code_r0x0001805b2396;
          }
        }
code_r0x0001805b21a9:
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
          uVar27 = FUN_180745c88(&UNK_18075e4e0);
        }
        plVar21 = plRam0000000180879370;
        lVar11 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
          plVar26 = plStack_200;
        }
        if (lVar11 == 0) {
          if (plVar21 != (longlong *)0x0) {
            LOCK();
            plVar19 = plVar21 + 1;
            *(int *)plVar19 = (int)*plVar19 + -1;
            UNLOCK();
            plVar26 = plStack_200;
            if ((int)*plVar19 == 0) {
              uVar27 = (**(code **)*plVar21)(plVar21);
              LOCK();
              piVar1 = (int *)((longlong)plVar21 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar26 = plStack_200;
              if (*piVar1 == 0) {
                uVar27 = (**(code **)(*plVar21 + 8))(plVar21);
                plVar26 = plStack_200;
              }
            }
          }
        }
        else {
          iVar7 = *(int *)(lVar11 + 0x40);
          if (plVar21 != (longlong *)0x0) {
            LOCK();
            plVar26 = plVar21 + 1;
            *(int *)plVar26 = (int)*plVar26 + -1;
            UNLOCK();
            if ((int)*plVar26 == 0) {
              uVar27 = (**(code **)*plVar21)(plVar21);
              LOCK();
              piVar1 = (int *)((longlong)plVar21 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                uVar27 = (**(code **)(*plVar21 + 8))(plVar21);
              }
            }
          }
          plVar26 = plStack_200;
          if (iVar7 < 3) {
            plVar26 = plVar24 + 9;
            if (0xf < (ulonglong)plVar24[0xc]) {
              plVar26 = (longlong *)*plVar26;
            }
            plVar21 = plVar24 + 5;
            if (0xf < (ulonglong)plVar24[8]) {
              plVar21 = (longlong *)*plVar21;
            }
            plVar19 = plVar24 + 0x15;
            if (0xf < (ulonglong)plVar24[0x18]) {
              plVar19 = (longlong *)*plVar19;
            }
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
            puStack_238 = (undefined1 *)
                          CONCAT44(puStack_238._4_4_,*(undefined4 *)((longlong)plVar24 + 0x24));
            uStack_240 = CONCAT44(uStack_240._4_4_,(int)plVar24[2]);
            uStack_248 = 0x5b6;
            plStack_230 = plVar19;
            plStack_228 = plVar21;
            plStack_220 = plVar26;
            uVar27 = FUN_18057a4b0(0x180879360,2,&UNK_1807cef80,&UNK_1807cf460);
            plVar26 = plStack_200;
          }
        }
        lVar11 = *param_6;
        lVar13 = FUN_1805a3050(uVar27,lVar11,*(undefined8 *)(lVar11 + 8),plVar24 + 2);
        if (param_6[1] == 0x147ae147ae147ad) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar4 = (code *)swi(3);
          (*pcVar4)();
          return;
        }
        param_6[1] = param_6[1] + 1;
        *(longlong *)(lVar11 + 8) = lVar13;
        **(longlong **)(lVar13 + 8) = lVar13;
        param_7 = uStack_1f0;
        uVar27 = extraout_XMM0_Da_06;
code_r0x0001805b2396:
        plVar24 = (longlong *)*plVar24;
        param_4 = uStack_1b8;
        param_5 = uStack_1a8;
      } while (plVar24 != (longlong *)*plStack_1b0);
    }
    if (lStack_1e0 != 0) {
      puVar20 = puStack_1e8;
      for (plVar24 = (longlong *)*plVar26; plVar24 != plVar26; plVar24 = (longlong *)*plVar24) {
        if (*(char *)((longlong)puVar20[1] + 0x19) == '\0') {
          puVar14 = (undefined8 *)puVar20[1];
          puVar18 = puVar20;
          do {
            if (*(int *)((longlong)puVar14 + 0x1c) < *(int *)((longlong)plVar24 + 0x24)) {
              puVar15 = (undefined8 *)puVar14[2];
            }
            else {
              puVar15 = (undefined8 *)*puVar14;
              puVar18 = puVar14;
            }
            puVar14 = puVar15;
          } while (*(char *)((longlong)puVar15 + 0x19) == '\0');
          if ((puVar18 == puVar20) ||
             (*(int *)((longlong)plVar24 + 0x24) < *(int *)((longlong)puVar18 + 0x1c)))
          goto code_r0x0001805b2410;
          puStack_198 = puVar18;
          ppuVar16 = &puStack_198;
        }
        else {
code_r0x0001805b2410:
          puStack_1a0 = puVar20;
          ppuVar16 = &puStack_1a0;
        }
        if (*ppuVar16 != puVar20) {
          FUN_18059f3f0(param_5,plVar24 + 2);
          puVar20 = puStack_1e8;
        }
      }
    }
    if (0xf < uStack_150) {
      __3_YAXPEAX_Z(CONCAT71(uStack_167,uStack_168));
    }
    uStack_150 = 0xf;
    lStack_158 = 0;
    uStack_168 = 0;
    FUN_1805b2c70(&puStack_1d8,auStack_190,*puStack_1d8,puStack_1d8);
    __3_YAXPEAX_Z(puStack_1d8);
    FUN_180596730(&puStack_1e8,auStack_188,*puStack_1e8,puStack_1e8);
    __3_YAXPEAX_Z(puStack_1e8);
    plVar24 = (longlong *)*plVar26;
    *plVar26 = (longlong)plVar26;
    plVar26[1] = (longlong)plVar26;
    while (plVar24 != plVar26) {
      plVar21 = (longlong *)*plVar24;
      FUN_18059dba0(plVar24 + 2);
      __3_YAXPEAX_Z(plVar24);
      plVar24 = plVar21;
    }
    __3_YAXPEAX_Z(plVar26);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_268);
  return;
code_r0x0001805b1bd1:
  plVar21 = (longlong *)*plVar21;
  param_6 = plStack_1c0;
  if (plVar21 == plVar26) goto code_r0x0001805b21a9;
  goto code_r0x0001805b1b00;
}

