
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805ae560(undefined8 param_1,uint param_2,longlong *param_3,undefined8 param_4,
                  longlong *param_5,longlong *param_6,undefined1 *param_7)

{
  int *piVar1;
  int iVar2;
  ulonglong uVar3;
  longlong lVar4;
  code *pcVar5;
  char cVar6;
  uint uVar7;
  undefined8 uVar8;
  undefined4 *puVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 **ppuVar13;
  longlong *plVar14;
  undefined1 *puVar15;
  undefined8 *puVar16;
  longlong *plVar17;
  longlong *plVar18;
  longlong *plVar19;
  longlong *plVar20;
  ulonglong uVar21;
  ulonglong uVar22;
  undefined8 *puVar23;
  longlong *plVar24;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 uVar25;
  undefined4 extraout_XMM0_Da_02;
  undefined1 auStack_1f8 [32];
  undefined8 uStack_1d8;
  undefined1 *puStack_1d0;
  undefined4 uStack_1c8;
  longlong *plStack_1c0;
  longlong *plStack_1b8;
  longlong *plStack_1b0;
  longlong *plStack_1a8;
  undefined4 uStack_1a0;
  uint uStack_198;
  longlong *plStack_190;
  undefined8 uStack_188;
  longlong *plStack_180;
  undefined8 *puStack_178;
  longlong lStack_170;
  longlong *plStack_168;
  undefined8 *puStack_160;
  undefined1 *puStack_158;
  undefined8 *puStack_150;
  undefined8 uStack_148;
  longlong *plStack_140;
  undefined8 *puStack_138;
  int *piStack_130;
  undefined1 auStack_128 [8];
  undefined8 uStack_120;
  undefined1 auStack_118 [16];
  undefined1 uStack_108;
  undefined7 uStack_107;
  ulonglong uStack_f8;
  ulonglong uStack_f0;
  undefined4 auStack_e8 [2];
  longlong alStack_e0 [2];
  undefined8 uStack_d0;
  ulonglong uStack_c8;
  longlong alStack_c0 [2];
  undefined8 uStack_b0;
  ulonglong uStack_a8;
  undefined4 auStack_98 [2];
  longlong alStack_90 [2];
  undefined8 uStack_80;
  ulonglong uStack_78;
  longlong alStack_70 [2];
  undefined8 uStack_60;
  ulonglong uStack_58;
  ulonglong uStack_48;
  
  uStack_120 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1f8;
  plStack_180 = param_5;
  plStack_168 = param_6;
  puStack_158 = param_7;
  uStack_198 = param_2;
  uStack_148 = param_4;
  plStack_140 = param_3;
  if (param_3[1] == 0) {
    cVar6 = FUN_18057a5b0(2);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      uStack_1d8 = CONCAT44(uStack_1d8._4_4_,0x330);
      FUN_18057a4b0(uVar8,2,&UNK_1807cef60,&UNK_1807cf000);
    }
  }
  else {
    uStack_188 = 0;
    plStack_190 = (longlong *)FUN_1805a1a20(param_1,0,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_18069b240(0x1808f6a10,&plStack_190);
    puStack_178 = (undefined8 *)0x0;
    lStack_170 = 0;
    puStack_178 = (undefined8 *)FUN_180596d80(&puStack_178);
    plVar20 = *(longlong **)*param_3;
    plVar24 = plStack_190;
    uVar25 = extraout_XMM0_Da;
    if (plVar20 != (longlong *)*param_3) {
code_r0x0001805ae696:
      uVar7 = *(uint *)(plVar20 + 2);
      if ((uVar7 < 9) && ((0x1a8U >> (uVar7 & 0x1f) & 1) != 0)) {
        for (plVar18 = (longlong *)*plVar24; plVar18 != plVar24; plVar18 = (longlong *)*plVar18) {
          if (uVar7 == *(uint *)(plVar18 + 2)) goto code_r0x0001805ae770;
        }
      }
      else {
        for (plVar18 = (longlong *)*plVar24; plVar18 != plVar24; plVar18 = (longlong *)*plVar18) {
          plVar17 = plVar18 + 0x15;
          uVar3 = plVar18[0x17];
          if (0xf < (ulonglong)plVar18[0x18]) {
            plVar17 = (longlong *)*plVar17;
          }
          uVar22 = plVar20[0x17];
          if ((ulonglong)plVar20[0x18] < 0x10) {
            plVar14 = plVar20 + 0x15;
          }
          else {
            plVar14 = (longlong *)plVar20[0x15];
          }
          uVar21 = uVar3;
          if (uVar22 < uVar3) {
            uVar21 = uVar22;
          }
          if (uVar21 == 0) {
            uVar7 = 0;
          }
          else {
            uVar7 = func_0x00018074660a(plVar14,plVar17);
            uVar25 = extraout_XMM0_Da_00;
          }
          if (uVar7 == 0) {
            if (uVar22 < uVar3) {
              uVar7 = 0xffffffff;
            }
            else {
              uVar7 = (uint)(uVar22 != uVar3);
            }
          }
          param_6 = plStack_168;
          param_2 = uStack_198;
          if (uVar7 == 0) goto code_r0x0001805ae770;
          param_5 = plStack_180;
        }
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
        uVar25 = FUN_180745c88(&UNK_18075e4e0);
      }
      plVar18 = plRam0000000180879370;
      lVar4 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
        plVar24 = plStack_190;
      }
      if (lVar4 == 0) {
        plVar17 = param_5;
        if (plVar18 != (longlong *)0x0) {
          LOCK();
          plVar14 = plVar18 + 1;
          *(int *)plVar14 = (int)*plVar14 + -1;
          UNLOCK();
          plVar17 = plStack_180;
          plVar24 = plStack_190;
          if ((int)*plVar14 == 0) {
            uVar25 = (**(code **)*plVar18)(plVar18);
            LOCK();
            piVar1 = (int *)((longlong)plVar18 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar17 = plStack_180;
            plVar24 = plStack_190;
            if (*piVar1 == 0) {
              uVar25 = (**(code **)(*plVar18 + 8))(plVar18);
              plVar17 = param_5;
              plVar24 = plStack_190;
            }
          }
        }
      }
      else {
        iVar2 = *(int *)(lVar4 + 0x40);
        if (plVar18 != (longlong *)0x0) {
          LOCK();
          plVar24 = plVar18 + 1;
          *(int *)plVar24 = (int)*plVar24 + -1;
          UNLOCK();
          if ((int)*plVar24 == 0) {
            uVar25 = (**(code **)*plVar18)(plVar18);
            LOCK();
            piVar1 = (int *)((longlong)plVar18 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              uVar25 = (**(code **)(*plVar18 + 8))(plVar18);
            }
          }
        }
        plVar17 = plStack_180;
        plVar24 = plStack_190;
        if (iVar2 < 3) {
          plVar24 = plVar20 + 9;
          if (0xf < (ulonglong)plVar20[0xc]) {
            plVar24 = (longlong *)*plVar24;
          }
          plVar18 = plVar20 + 5;
          if (0xf < (ulonglong)plVar20[8]) {
            plVar18 = (longlong *)*plVar18;
          }
          plVar17 = plVar20 + 0x15;
          if (0xf < (ulonglong)plVar20[0x18]) {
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
          uStack_1c8 = *(undefined4 *)((longlong)plVar20 + 0x24);
          puStack_1d0 = (undefined1 *)CONCAT44(puStack_1d0._4_4_,(int)plVar20[2]);
          uStack_1d8 = CONCAT44(uStack_1d8._4_4_,0x35a);
          plStack_1c0 = plVar17;
          plStack_1b8 = plVar18;
          plStack_1b0 = plVar24;
          uVar25 = FUN_18057a4b0(0x180879360,2,&UNK_1807cef80,&UNK_1807cf000);
          plVar17 = plStack_180;
          plVar24 = plStack_190;
        }
      }
      lVar4 = *plVar17;
      lVar10 = FUN_1805a3050(uVar25,lVar4);
      if (plVar17[1] == 0x147ae147ae147ad) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar5 = (code *)swi(3);
        (*pcVar5)();
        return;
      }
      plVar17[1] = plVar17[1] + 1;
      *(longlong *)(lVar4 + 8) = lVar10;
      **(longlong **)(lVar10 + 8) = lVar10;
      param_5 = plVar17;
      uVar25 = extraout_XMM0_Da_02;
      goto code_r0x0001805af097;
    }
code_r0x0001805af0cd:
    puVar23 = puStack_178;
    if (lStack_170 != 0) {
      for (plVar20 = (longlong *)*plVar24; plVar20 != plVar24; plVar20 = (longlong *)*plVar20) {
        if (*(char *)((longlong)puVar23[1] + 0x19) == '\0') {
          puVar11 = (undefined8 *)puVar23[1];
          puVar16 = puVar23;
          do {
            if (*(int *)((longlong)puVar11 + 0x1c) < *(int *)((longlong)plVar20 + 0x24)) {
              puVar12 = (undefined8 *)puVar11[2];
            }
            else {
              puVar12 = (undefined8 *)*puVar11;
              puVar16 = puVar11;
            }
            puVar11 = puVar12;
          } while (*(char *)((longlong)puVar12 + 0x19) == '\0');
          if ((puVar16 == puVar23) ||
             (*(int *)((longlong)plVar20 + 0x24) < *(int *)((longlong)puVar16 + 0x1c)))
          goto code_r0x0001805af11b;
          puStack_160 = puVar16;
          ppuVar13 = &puStack_160;
        }
        else {
code_r0x0001805af11b:
          puStack_150 = puVar23;
          ppuVar13 = &puStack_150;
        }
        if (*ppuVar13 != puVar23) {
          FUN_18059f3f0(param_4,plVar20 + 2);
          puVar23 = puStack_178;
        }
      }
    }
    FUN_180596730(&puStack_178,auStack_128,*puVar23,puVar23);
    __3_YAXPEAX_Z(puStack_178);
    plVar20 = (longlong *)*plVar24;
    *plVar24 = (longlong)plVar24;
    plVar24[1] = (longlong)plVar24;
    while (plVar20 != plVar24) {
      plVar18 = (longlong *)*plVar20;
      FUN_18059dba0(plVar20 + 2);
      __3_YAXPEAX_Z(plVar20);
      plVar20 = plVar18;
    }
    __3_YAXPEAX_Z(plVar24);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1f8);
  return;
code_r0x0001805ae770:
  uStack_f0 = 0xf;
  uStack_f8 = 0;
  uStack_108 = 0;
  if (param_2 == 1) {
    if ((*(uint *)(plVar20 + 2) < 9) && ((0x1a8U >> (*(uint *)(plVar20 + 2) & 0x1f) & 1) != 0)) {
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805e16f0(0x180879580,*(undefined4 *)((longlong)plVar18 + 0x24),&UNK_1807cf0b0,&uStack_108
                   );
      cVar6 = FUN_18057a5b0(2);
      if (cVar6 != '\0') {
        puVar15 = &uStack_108;
        if (0xf < uStack_f0) {
          puVar15 = (undefined1 *)CONCAT71(uStack_107,uStack_108);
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
        uStack_1d8 = CONCAT44(uStack_1d8._4_4_,0x364);
        puStack_1d0 = puVar15;
        FUN_18057a4b0(0x180879360,2,&UNK_1807cf0c8,&UNK_1807cf000);
      }
    }
code_r0x0001805ae896:
    uVar3 = uStack_f8;
    puVar15 = &uStack_108;
    if (0xf < uStack_f0) {
      puVar15 = (undefined1 *)CONCAT71(uStack_107,uStack_108);
    }
    uVar22 = 4;
    if (uStack_f8 < 4) {
      uVar22 = uStack_f8;
    }
    if (uVar22 == 0) {
      uVar7 = 0;
    }
    else {
      uVar7 = func_0x00018074660a(puVar15,&UNK_1807cf038);
    }
    if (uVar7 == 0) {
      if (uVar3 < 4) {
        uVar7 = 0xffffffff;
      }
      else {
        uVar7 = (uint)(uVar3 != 4);
      }
    }
    if (uVar7 != 0) {
      if ((int)plVar20[2] == 5) {
        *puStack_158 = 1;
      }
      else {
        uStack_c8 = 0xf;
        uStack_d0 = 0;
        alStack_e0[0]._0_1_ = 0;
        uStack_a8 = 0xf;
        uStack_b0 = 0;
        alStack_c0[0]._0_1_ = 0;
        auStack_e8[0] = 0xffffffff;
        FUN_180577de0(alStack_e0,&UNK_1807c90ad);
        FUN_180577de0(alStack_c0,&UNK_1807c90ad);
        auStack_e8[0] = *(undefined4 *)((longlong)plVar18 + 0x24);
        if (alStack_c0 != plVar18 + 9) {
          FUN_180577f30(alStack_c0,plVar18 + 9,0,0xffffffffffffffff);
        }
        if (alStack_e0 != plVar18 + 0x15) {
          FUN_180577f30(alStack_e0,plVar18 + 0x15,0,0xffffffffffffffff);
        }
        puVar9 = (undefined4 *)FUN_1805a65c0(param_6,(longlong)plVar20 + 0x24);
        if (auStack_e8 != puVar9) {
          *puVar9 = auStack_e8[0];
          if ((longlong *)(puVar9 + 2) != alStack_e0) {
            FUN_180577f30(puVar9 + 2,alStack_e0,0,0xffffffffffffffff);
          }
          if ((longlong *)(puVar9 + 10) != alStack_c0) {
            FUN_180577f30(puVar9 + 10,alStack_c0,0,0xffffffffffffffff);
          }
        }
        if (0xf < uStack_a8) {
          __3_YAXPEAX_Z(CONCAT71(alStack_c0[0]._1_7_,(undefined1)alStack_c0[0]));
        }
        uStack_a8 = 0xf;
        uStack_b0 = 0;
        alStack_c0[0]._0_1_ = 0;
        if (0xf < uStack_c8) {
          __3_YAXPEAX_Z(CONCAT71(alStack_e0[0]._1_7_,(undefined1)alStack_e0[0]));
        }
      }
      cVar6 = FUN_18057a5b0(3);
      uVar25 = extraout_XMM0_Da_01;
      if (cVar6 != '\0') {
        plVar17 = plVar18 + 9;
        if (0xf < (ulonglong)plVar18[0xc]) {
          plVar17 = (longlong *)*plVar17;
        }
        plVar14 = plVar20 + 9;
        if (0xf < (ulonglong)plVar20[0xc]) {
          plVar14 = (longlong *)*plVar14;
        }
        plVar19 = plVar20 + 5;
        if (0xf < (ulonglong)plVar20[8]) {
          plVar19 = (longlong *)*plVar19;
        }
        uVar8 = FUN_18057a310();
        plStack_1b0 = (longlong *)
                      CONCAT44(plStack_1b0._4_4_,*(undefined4 *)((longlong)plVar18 + 0x24));
        uStack_1c8 = *(undefined4 *)((longlong)plVar20 + 0x24);
        puStack_1d0 = (undefined1 *)CONCAT44(puStack_1d0._4_4_,(int)plVar20[2]);
        uStack_1d8 = CONCAT44(uStack_1d8._4_4_,0x396);
        plStack_1c0 = plVar19;
        plStack_1b8 = plVar14;
        plStack_1a8 = plVar17;
        uVar25 = FUN_18057a4b0(uVar8,3);
      }
      goto code_r0x0001805aee8a;
    }
  }
  else if ((param_2 & 0xfffffffd) != 0) goto code_r0x0001805ae896;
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
  plVar17 = plRam0000000180879370;
  lVar4 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
    plVar24 = plStack_190;
  }
  if (lVar4 == 0) {
    if (plVar17 != (longlong *)0x0) {
      LOCK();
      plVar14 = plVar17 + 1;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      plVar24 = plStack_190;
      if ((int)*plVar14 == 0) {
        (**(code **)*plVar17)(plVar17);
        LOCK();
        piVar1 = (int *)((longlong)plVar17 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        plVar24 = plStack_190;
        if (*piVar1 == 0) {
          (**(code **)(*plVar17 + 8))(plVar17);
          plVar24 = plStack_190;
        }
      }
    }
  }
  else {
    iVar2 = *(int *)(lVar4 + 0x40);
    if (plVar17 != (longlong *)0x0) {
      LOCK();
      plVar24 = plVar17 + 1;
      *(int *)plVar24 = (int)*plVar24 + -1;
      UNLOCK();
      if ((int)*plVar24 == 0) {
        (**(code **)*plVar17)(plVar17);
        LOCK();
        piVar1 = (int *)((longlong)plVar17 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar17 + 8))(plVar17);
        }
      }
    }
    plVar24 = plStack_190;
    param_2 = uStack_198;
    if (iVar2 < 4) {
      plVar24 = plVar20 + 9;
      if (0xf < (ulonglong)plVar20[0xc]) {
        plVar24 = (longlong *)*plVar24;
      }
      plVar17 = plVar20 + 5;
      if (0xf < (ulonglong)plVar20[8]) {
        plVar17 = (longlong *)*plVar17;
      }
      plVar14 = plVar20 + 0x15;
      if (0xf < (ulonglong)plVar20[0x18]) {
        plVar14 = (longlong *)*plVar14;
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
      param_2 = uStack_198;
      uStack_1a0 = *(undefined4 *)((longlong)plVar18 + 0x24);
      plStack_1c0 = (longlong *)
                    CONCAT44(plStack_1c0._4_4_,*(undefined4 *)((longlong)plVar20 + 0x24));
      uStack_1c8 = (undefined4)plVar20[2];
      puStack_1d0 = (undefined1 *)CONCAT44(puStack_1d0._4_4_,uStack_198);
      uStack_1d8 = CONCAT44(uStack_1d8._4_4_,0x36d);
      plStack_1b8 = plVar14;
      plStack_1b0 = plVar17;
      plStack_1a8 = plVar24;
      FUN_18057a4b0(0x180879360,3,&UNK_1807cf040,&UNK_1807cf000);
      plVar24 = plStack_190;
    }
  }
  if ((param_2 == 2) && ((int)plVar20[2] == 8)) {
    cVar6 = FUN_18057a5b0(3);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      uStack_1d8 = CONCAT44(uStack_1d8._4_4_,0x374);
      FUN_18057a4b0(uVar8,3,&UNK_1807cf150,&UNK_1807cf000);
    }
  }
  else {
    uStack_1d8 = CONCAT71(uStack_1d8._1_7_,uRam000000018087934f);
    FUN_1805b34b0(&puStack_178,auStack_118,0,(longlong)plVar18 + 0x24);
  }
  uStack_78 = 0xf;
  uStack_80 = 0;
  alStack_90[0]._0_1_ = 0;
  uStack_58 = 0xf;
  uStack_60 = 0;
  alStack_70[0]._0_1_ = 0;
  auStack_98[0] = 0xffffffff;
  FUN_180577de0(alStack_90,&UNK_1807c90ad,0);
  uVar25 = FUN_180577de0(alStack_70,&UNK_1807c90ad,0);
  auStack_98[0] = *(undefined4 *)((longlong)plVar18 + 0x24);
  if (alStack_70 != plVar18 + 9) {
    uVar25 = FUN_180577f30(alStack_70,plVar18 + 9,0,0xffffffffffffffff);
  }
  if (alStack_90 != plVar18 + 0x15) {
    uVar25 = FUN_180577f30(alStack_90,plVar18 + 0x15,0,0xffffffffffffffff);
  }
  plVar18 = plStack_168;
  piVar1 = (int *)((longlong)plVar20 + 0x24);
  puVar23 = (undefined8 *)*plStack_168;
  puVar11 = puVar23;
  if (*(char *)((longlong)puVar23[1] + 0x19) == '\0') {
    puVar16 = (undefined8 *)puVar23[1];
    do {
      if (*(int *)(puVar16 + 4) < *piVar1) {
        puVar12 = (undefined8 *)puVar16[2];
      }
      else {
        puVar12 = (undefined8 *)*puVar16;
        puVar11 = puVar16;
      }
      puVar16 = puVar12;
    } while (*(char *)((longlong)puVar12 + 0x19) == '\0');
  }
  if ((puVar11 == puVar23) || (*piVar1 < *(int *)(puVar11 + 4))) {
    piStack_130 = piVar1;
    uStack_1d8 = FUN_1805a6650(plStack_168);
    uVar25 = FUN_1805a66c0(plVar18,&puStack_138);
    puVar11 = puStack_138;
  }
  if ((undefined8 *)auStack_98 != puVar11 + 5) {
    *(undefined4 *)(puVar11 + 5) = auStack_98[0];
    if (puVar11 + 6 != alStack_90) {
      uVar25 = FUN_180577f30(puVar11 + 6,alStack_90,0,0xffffffffffffffff);
    }
    if (puVar11 + 10 != alStack_70) {
      uVar25 = FUN_180577f30(puVar11 + 10,alStack_70,0,0xffffffffffffffff);
    }
  }
  if (0xf < uStack_58) {
    uVar25 = __3_YAXPEAX_Z(CONCAT71(alStack_70[0]._1_7_,(undefined1)alStack_70[0]));
  }
  uStack_58 = 0xf;
  uStack_60 = 0;
  alStack_70[0]._0_1_ = 0;
  if (0xf < uStack_78) {
    uVar25 = __3_YAXPEAX_Z(CONCAT71(alStack_90[0]._1_7_,(undefined1)alStack_90[0]));
  }
code_r0x0001805aee8a:
  param_5 = plStack_180;
  if (0xf < uStack_f0) {
    uVar25 = __3_YAXPEAX_Z(CONCAT71(uStack_107,uStack_108));
    param_5 = plStack_180;
  }
code_r0x0001805af097:
  plVar20 = (longlong *)*plVar20;
  param_4 = uStack_148;
  param_6 = plStack_168;
  param_2 = uStack_198;
  if (plVar20 == (longlong *)*plStack_140) goto code_r0x0001805af0cd;
  goto code_r0x0001805ae696;
}

