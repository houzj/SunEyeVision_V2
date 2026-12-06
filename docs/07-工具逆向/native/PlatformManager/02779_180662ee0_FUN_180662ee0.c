
/* WARNING: Removing unreachable block (ram,0x000180663074) */
/* WARNING: Removing unreachable block (ram,0x0001806630cb) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180662ee0(undefined8 param_1,undefined4 param_2,longlong *param_3,undefined8 *param_4)

{
  int *piVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  ulonglong *puVar4;
  int iVar5;
  longlong lVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined4 uVar9;
  longlong *plVar10;
  char cVar11;
  ulonglong uVar12;
  undefined4 *puVar13;
  ulonglong uVar14;
  undefined8 uVar15;
  int iVar16;
  uint uVar17;
  longlong *plVar18;
  uint uVar19;
  longlong *plVar20;
  longlong lVar21;
  uint uVar22;
  undefined1 auStack_2a8 [32];
  undefined4 uStack_288;
  undefined4 uStack_280;
  int iStack_278;
  undefined8 *puStack_270;
  undefined8 uStack_268;
  undefined8 uStack_260;
  undefined8 uStack_258;
  undefined8 uStack_250;
  undefined8 uStack_248;
  undefined8 uStack_240;
  undefined8 uStack_238;
  undefined8 uStack_230;
  undefined8 uStack_228;
  undefined8 uStack_220;
  undefined8 uStack_218;
  undefined8 uStack_210;
  char *pcStack_208;
  undefined1 *puStack_200;
  longlong lStack_1f8;
  undefined8 uStack_1f0;
  undefined8 uStack_1e8;
  undefined8 uStack_1e0;
  undefined8 *puStack_1d8;
  longlong *plStack_1d0;
  undefined *puStack_1c8;
  undefined4 uStack_1c0;
  undefined *puStack_1b8;
  undefined4 uStack_1b0;
  undefined *puStack_1a8;
  undefined4 uStack_1a0;
  undefined *puStack_198;
  undefined4 uStack_190;
  undefined *puStack_188;
  undefined4 uStack_180;
  undefined8 *puStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
  undefined8 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined4 uStack_140;
  undefined1 uStack_13c;
  undefined *puStack_138;
  undefined4 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_100;
  ulonglong uStack_f8;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_c8;
  ulonglong uStack_c0;
  undefined8 *puStack_b8;
  undefined8 *puStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined4 uStack_78;
  undefined8 uStack_70;
  undefined8 auStack_68 [2];
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_2a8;
  uStack_c8 = 0;
  uStack_c0 = 0;
  puStack_b8 = (undefined8 *)0x0;
  puStack_b0 = (undefined8 *)0x0;
  uStack_a8 = 0;
  uStack_a0 = 0;
  uStack_98 = 0;
  uStack_90 = 0;
  uStack_88 = 0;
  uStack_80 = 0x400;
  uStack_78 = 0;
  uStack_70 = 0;
  puStack_1d8 = param_4;
  plStack_1d0 = param_3;
  puStack_270 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  if (puStack_270 == (undefined8 *)0x0) {
    puStack_270 = (undefined8 *)0x0;
  }
  else {
    *puStack_270 = 0;
    puStack_270[1] = 0x10000;
    puStack_270[2] = 0;
    puStack_270[3] = 0;
    puStack_270[4] = 0;
  }
  puVar3 = puStack_270;
  uStack_c8 = 0;
  uStack_c0 = 0x3000000000000;
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  uStack_220 = 0x4050001807d7650;
  uStack_228 = 7;
  uStack_1e8 = 0xbf3;
  uStack_1e0 = 0x1f6000000000000;
  uVar22 = 0x10;
  puStack_b8 = puStack_270;
  puStack_b0 = puStack_270;
  uVar12 = FUN_180697080(puStack_270,0,0,0x200);
  uStack_118 = uStack_118 & 0xffff000000000000 | uVar12;
  puVar2 = (undefined8 *)((uStack_120 & 0xffffffff) * 0x20 + (uVar12 & 0xffffffffffff));
  *puVar2 = uStack_228;
  puVar2[1] = uStack_220;
  puVar13 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uVar12 & 0xffffffffffff));
  *puVar13 = (undefined4)uStack_1e8;
  puVar13[1] = uStack_1e8._4_4_;
  puVar13[2] = (undefined4)uStack_1e0;
  puVar13[3] = uStack_1e0._4_4_;
  uStack_120._0_4_ = (uint)uStack_120 + 1;
  uStack_120._4_4_ = 0x10;
  uStack_d8 = 0xc05000000000000;
  uStack_e0 = 0x13;
  puVar13 = (undefined4 *)FUN_1805fdc00(puVar3,0x14);
  uVar9 = _UNK_1807e72a4;
  uVar8 = _UNK_1807e72a0;
  uVar7 = _UNK_1807e729c;
  uStack_d8 = uStack_d8 & 0xffff000000000000 | (ulonglong)puVar13;
  *puVar13 = _UNK_1807e7298;
  puVar13[1] = uVar7;
  puVar13[2] = uVar8;
  puVar13[3] = uVar9;
  *(undefined2 *)(puVar13 + 4) = _UNK_1807e72a8;
  *(undefined1 *)((longlong)puVar13 + 0x12) = UNK_1807e72aa;
  *(undefined1 *)((longlong)puVar13 + 0x13) = 0;
  uStack_240 = 0x4050001807e72b0;
  uStack_248 = 0xb;
  if ((uStack_120._4_4_ <= (uint)uStack_120) &&
     ((uVar17 = uVar22, uStack_120._4_4_ == 0 ||
      (uVar17 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_, uStack_120._4_4_ < uVar17)))) {
    uVar12 = FUN_180697080(puVar3,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                           (ulonglong)uVar17 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar12;
    uStack_120._4_4_ = uVar17;
  }
  puVar2 = (undefined8 *)((ulonglong)(uint)uStack_120 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar2 = uStack_248;
  puVar2[1] = uStack_240;
  puVar13 = (undefined4 *)
            ((ulonglong)(uint)uStack_120 * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar13 = (undefined4)uStack_e0;
  puVar13[1] = uStack_e0._4_4_;
  puVar13[2] = (undefined4)uStack_d8;
  puVar13[3] = uStack_d8._4_4_;
  uStack_d8 = uStack_d8 & 0xffffffffffff;
  uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
  puStack_138 = &UNK_1807e72c0;
  uStack_130 = 7;
  puStack_1c8 = &UNK_1807e71c4;
  uStack_1c0 = 4;
  FUN_180696d80(&uStack_120,&puStack_1c8,&puStack_138,puVar3);
  puStack_1b8 = &UNK_1807e7128;
  uStack_1b0 = 9;
  FUN_180697150(&uStack_120,&puStack_1b8,param_2,puVar3);
  uStack_260 = 0x4050001807d7690;
  uStack_268 = 4;
  uVar17 = (uint)uStack_c8;
  if ((uStack_c8._4_4_ <= (uint)uStack_c8) &&
     ((uStack_c8._4_4_ == 0 ||
      (uVar22 = (uStack_c8._4_4_ + 1 >> 1) + uStack_c8._4_4_, uStack_c8._4_4_ < uVar22)))) {
    uVar12 = FUN_180697080(puVar3,uStack_c0 & 0xffffffffffff,(ulonglong)uStack_c8._4_4_ << 5,
                           (ulonglong)uVar22 << 5);
    uStack_c0 = uStack_c0 & 0xffff000000000000 | uVar12;
    uStack_c8 = CONCAT44(uVar22,(uint)uStack_c8);
    uVar17 = (uint)uStack_c8;
  }
  puVar2 = (undefined8 *)((ulonglong)uVar17 * 0x20 + (uStack_c0 & 0xffffffffffff));
  *puVar2 = uStack_268;
  puVar2[1] = uStack_260;
  puVar13 = (undefined4 *)((uStack_c8 & 0xffffffff) * 0x20 + 0x10 + (uStack_c0 & 0xffffffffffff));
  *puVar13 = (uint)uStack_120;
  puVar13[1] = uStack_120._4_4_;
  puVar13[2] = (undefined4)uStack_118;
  puVar13[3] = uStack_118._4_4_;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_c8 = CONCAT44(uStack_c8._4_4_,(uint)uStack_c8 + 1);
  uStack_100 = 0;
  uStack_f8 = 0x3000000000000;
  iStack_278 = 0;
  uStack_110 = 0;
  uStack_108 = 0x4000000000000;
  uStack_f0 = 0;
  uStack_e8 = 0x3000000000000;
  plVar18 = *(longlong **)*param_3;
  if (plVar18 != (longlong *)*param_3) {
    uStack_110._4_4_ = 0;
    uStack_110._0_4_ = 0;
    uVar12 = uStack_108;
    uVar22 = uStack_110._4_4_;
    uVar17 = (uint)uStack_110;
    do {
      puVar2 = puStack_270;
      if (plVar18[6] == 0) {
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
        plVar20 = plRam0000000180879370;
        lVar21 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
          uVar12 = uStack_108;
          uVar22 = uStack_110._4_4_;
          uVar17 = (uint)uStack_110;
        }
        if (lVar21 == 0) {
          if (plVar20 == (longlong *)0x0) goto code_r0x000180663744;
          LOCK();
          plVar10 = plVar20 + 1;
          lVar21 = *plVar10;
          *(int *)plVar10 = (int)*plVar10 + -1;
          UNLOCK();
          if ((int)lVar21 == 1) {
            (**(code **)*plVar20)(plVar20);
            LOCK();
            piVar1 = (int *)((longlong)plVar20 + 0xc);
            iVar16 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (iVar16 == 1) {
              (**(code **)(*plVar20 + 8))(plVar20);
              uVar12 = uStack_108;
              uVar22 = uStack_110._4_4_;
              uVar17 = (uint)uStack_110;
              goto code_r0x000180663744;
            }
          }
        }
        else {
          iVar16 = *(int *)(lVar21 + 0x40);
          if (plVar20 != (longlong *)0x0) {
            LOCK();
            plVar10 = plVar20 + 1;
            lVar21 = *plVar10;
            *(int *)plVar10 = (int)*plVar10 + -1;
            UNLOCK();
            if ((int)lVar21 == 1) {
              (**(code **)*plVar20)(plVar20);
              LOCK();
              piVar1 = (int *)((longlong)plVar20 + 0xc);
              iVar5 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar5 == 1) {
                (**(code **)(*plVar20 + 8))(plVar20);
              }
            }
          }
          if (iVar16 < 1) {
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
            uStack_280 = (undefined4)plVar18[4];
            uStack_288 = 0xd8;
            FUN_18057a4b0(0x180879360,0,&UNK_1807e7230,&UNK_1807e7208);
          }
        }
        uVar12 = uStack_108;
        uVar22 = uStack_110._4_4_;
        uVar17 = (uint)uStack_110;
      }
      else {
        plVar20 = *(longlong **)plVar18[5];
        iVar16 = iStack_278;
        if (plVar20 != (longlong *)plVar18[5]) {
          do {
            lVar21 = plVar18[4];
            if ((999 < (int)plVar20[2] - 20000U) && (999 < (int)lVar21 - 20000U)) {
              iStack_278 = iVar16 + 1;
              uStack_f0 = 0;
              uStack_e8 = 0x3000000000000;
              puStack_1a8 = &UNK_1807e7278;
              uStack_1a0 = 0xb;
              FUN_180697150(&uStack_f0,&puStack_1a8,(int)plVar20[2],puVar2);
              puStack_188 = &UNK_1807e7288;
              uStack_180 = 0xb;
              FUN_180697150(&uStack_f0,&puStack_188,(int)lVar21,puVar2);
              if (uVar22 <= uVar17) {
                if (uVar22 == 0) {
                  uVar19 = 0x10;
                }
                else {
                  uVar19 = (uVar22 + 1 >> 1) + uVar22;
                  if (uVar19 <= uVar22) goto code_r0x0001806636f1;
                }
                uVar14 = FUN_180697080(puVar2,uVar12 & 0xffffffffffff,(ulonglong)uVar22 << 4,
                                       (ulonglong)uVar19 << 4);
                uVar12 = uVar12 & 0xffff000000000000 | uVar14;
                uStack_110 = (ulonglong)uVar19 << 0x20;
                uVar22 = uVar19;
                uStack_108 = uVar12;
              }
code_r0x0001806636f1:
              uVar14 = (ulonglong)uVar17;
              uVar17 = uVar17 + 1;
              uStack_110 = CONCAT44(uStack_110._4_4_,uVar17);
              puVar13 = (undefined4 *)((uVar12 & 0xffffffffffff) + uVar14 * 0x10);
              *puVar13 = (undefined4)uStack_f0;
              puVar13[1] = uStack_f0._4_4_;
              puVar13[2] = (undefined4)uStack_e8;
              puVar13[3] = uStack_e8._4_4_;
              uStack_e8 = uStack_e8 & 0xffffffffffff;
              iVar16 = iStack_278;
            }
            plVar20 = (longlong *)*plVar20;
          } while (plVar20 != (longlong *)plVar18[5]);
        }
      }
code_r0x000180663744:
      puVar2 = puStack_270;
      if (*(char *)((longlong)plVar18 + 0x19) == '\0') {
        plVar20 = (longlong *)plVar18[2];
        if (*(char *)((longlong)plVar20 + 0x19) == '\0') {
          cVar11 = *(char *)(*plVar20 + 0x19);
          plVar18 = plVar20;
          plVar20 = (longlong *)*plVar20;
          while (cVar11 == '\0') {
            cVar11 = *(char *)(*plVar20 + 0x19);
            plVar18 = plVar20;
            plVar20 = (longlong *)*plVar20;
          }
        }
        else {
          cVar11 = *(char *)(plVar18[1] + 0x19);
          plVar10 = (longlong *)plVar18[1];
          plVar20 = plVar18;
          while ((plVar18 = plVar10, cVar11 == '\0' && (plVar20 == (longlong *)plVar18[2]))) {
            cVar11 = *(char *)(plVar18[1] + 0x19);
            plVar10 = (longlong *)plVar18[1];
            plVar20 = plVar18;
          }
        }
      }
    } while (plVar18 != (longlong *)*plStack_1d0);
    if (iStack_278 != 0) {
      puStack_198 = &UNK_1807e7328;
      uStack_190 = 10;
      FUN_180697150(&uStack_100,&puStack_198,iStack_278,puStack_270);
      uStack_230 = 0x4050001807e7338;
      uStack_238 = 0xb;
      uVar22 = (uint)uStack_100;
      if (uStack_100._4_4_ <= (uint)uStack_100) {
        if (uStack_100._4_4_ == 0) {
          uVar17 = 0x10;
        }
        else {
          uVar17 = (uStack_100._4_4_ + 1 >> 1) + uStack_100._4_4_;
          if (uVar17 <= uStack_100._4_4_) goto code_r0x0001806638a2;
        }
        uVar12 = FUN_180697080(puVar2,uStack_f8 & 0xffffffffffff,(ulonglong)uStack_100._4_4_ << 5,
                               (ulonglong)uVar17 << 5);
        uStack_f8 = uStack_f8 & 0xffff000000000000 | uVar12;
        uStack_100 = CONCAT44(uVar17,(uint)uStack_100);
        uVar22 = (uint)uStack_100;
      }
code_r0x0001806638a2:
      puVar3 = (undefined8 *)((ulonglong)uVar22 * 0x20 + (uStack_f8 & 0xffffffffffff));
      *puVar3 = uStack_238;
      puVar3[1] = uStack_230;
      puVar13 = (undefined4 *)
                ((uStack_100 & 0xffffffff) * 0x20 + 0x10 + (uStack_f8 & 0xffffffffffff));
      *puVar13 = (uint)uStack_110;
      puVar13[1] = uStack_110._4_4_;
      puVar13[2] = (undefined4)uStack_108;
      puVar13[3] = uStack_108._4_4_;
      lVar21 = 0;
      uStack_108 = uStack_108 & 0xffffffffffff;
      uStack_100 = CONCAT44(uStack_100._4_4_,(uint)uStack_100 + 1);
      uStack_250 = 0x4050001807dd648;
      uStack_258 = 4;
      uVar22 = (uint)uStack_c8;
      if (uStack_c8._4_4_ <= (uint)uStack_c8) {
        if (uStack_c8._4_4_ == 0) {
          uVar17 = 0x10;
        }
        else {
          uVar17 = (uStack_c8._4_4_ + 1 >> 1) + uStack_c8._4_4_;
          if (uVar17 <= uStack_c8._4_4_) goto code_r0x00018066397a;
        }
        uVar12 = FUN_180697080(puVar2,uStack_c0 & 0xffffffffffff,(ulonglong)uStack_c8._4_4_ << 5,
                               (ulonglong)uVar17 << 5);
        uStack_c0 = uStack_c0 & 0xffff000000000000 | uVar12;
        uStack_c8 = CONCAT44(uVar17,(uint)uStack_c8);
        uVar22 = (uint)uStack_c8;
      }
code_r0x00018066397a:
      puVar2 = (undefined8 *)((ulonglong)uVar22 * 0x20 + (uStack_c0 & 0xffffffffffff));
      *puVar2 = uStack_258;
      puVar2[1] = uStack_250;
      puVar4 = (ulonglong *)((uStack_c8 & 0xffffffff) * 0x20 + 0x10 + (uStack_c0 & 0xffffffffffff));
      *puVar4 = uStack_100;
      puVar4[1] = uStack_f8;
      uStack_f8 = uStack_f8 & 0xffffffffffff;
      uStack_c8 = CONCAT44(uStack_c8._4_4_,(uint)uStack_c8 + 1);
      uStack_218 = 0;
      uStack_210 = 0;
      pcStack_208 = (char *)0x0;
      puStack_200 = (undefined1 *)0x0;
      lStack_1f8 = 0;
      uStack_1f0 = 0x100;
      puStack_178 = &uStack_218;
      uStack_170 = 0;
      uStack_168 = 0;
      uStack_160 = 0;
      uStack_158 = 0;
      uStack_150 = 0;
      uStack_148 = 0x200;
      uStack_140 = 0x144;
      uStack_13c = 0;
      cVar11 = FUN_18063b3c0(&uStack_c8,&puStack_178);
      if (cVar11 == '\0') {
        free();
        __3_YAXPEAX_Z(uStack_168);
        cVar11 = FUN_18057a5b0(4);
        if (cVar11 != '\0') {
          uVar15 = FUN_18057a310();
          uStack_288 = 0xfb;
          FUN_18057a4b0(uVar15,4,&UNK_1807e7348,&UNK_1807e7208);
        }
        free(pcStack_208);
        __3_YAXPEAX_Z(uStack_210);
        if (puStack_b0 != (undefined8 *)0x0) {
          FUN_1805fb6a0();
        }
        free(uStack_98);
        __3_YAXPEAX_Z(uStack_a0);
      }
      else {
        free(uStack_160);
        __3_YAXPEAX_Z(uStack_168);
        if (lStack_1f8 - (longlong)puStack_200 < 1) {
          FUN_1805fbdb0(&uStack_218,1);
        }
        *puStack_200 = 0;
        uStack_50 = 0xf;
        uStack_58 = 0;
        auStack_68[0]._0_1_ = 0;
        cVar11 = *pcStack_208;
        lVar6 = -1;
        while (cVar11 != '\0') {
          lVar21 = lVar6 + 1;
          lVar6 = lVar21;
          cVar11 = pcStack_208[lVar21];
        }
        FUN_180577de0(auStack_68,pcStack_208,lVar21);
        puVar2 = puStack_1d8;
        if (puStack_1d8 != auStack_68) {
          if (0xf < (ulonglong)puStack_1d8[3]) {
            __3_YAXPEAX_Z(*puStack_1d8);
          }
          puVar2[3] = 0xf;
          puVar2[2] = 0;
          *(undefined1 *)puVar2 = 0;
          FUN_180581c90(puVar2,auStack_68);
        }
        if (0xf < uStack_50) {
          __3_YAXPEAX_Z(CONCAT71(auStack_68[0]._1_7_,(undefined1)auStack_68[0]));
        }
        free(pcStack_208);
        __3_YAXPEAX_Z(uStack_210);
        FUN_1805fb620(&uStack_c8);
        free(uStack_98);
        __3_YAXPEAX_Z(uStack_a0);
      }
      goto code_r0x000180663d56;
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
    FUN_180745c88(&UNK_18075e4e0);
  }
  plVar18 = plRam0000000180879370;
  lVar21 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar21 == 0) {
    if (plVar18 != (longlong *)0x0) {
      LOCK();
      plVar20 = plVar18 + 1;
      lVar21 = *plVar20;
      *(int *)plVar20 = (int)*plVar20 + -1;
      UNLOCK();
      if ((int)lVar21 == 1) {
        (**(code **)*plVar18)(plVar18);
        LOCK();
        piVar1 = (int *)((longlong)plVar18 + 0xc);
        iVar16 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar16 == 1) {
          (**(code **)(*plVar18 + 8))(plVar18);
        }
      }
    }
  }
  else {
    iVar16 = *(int *)(lVar21 + 0x40);
    if (plVar18 != (longlong *)0x0) {
      LOCK();
      plVar20 = plVar18 + 1;
      lVar21 = *plVar20;
      *(int *)plVar20 = (int)*plVar20 + -1;
      UNLOCK();
      if ((int)lVar21 == 1) {
        (**(code **)*plVar18)(plVar18);
        LOCK();
        piVar1 = (int *)((longlong)plVar18 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plVar18 + 8))(plVar18);
        }
      }
    }
    if (iVar16 < 4) {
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
      uStack_288 = 0xf0;
      FUN_18057a4b0(0x180879360,3,&UNK_1807e7310,&UNK_1807e7208);
    }
  }
  if (puStack_b0 != (undefined8 *)0x0) {
    FUN_1805fb6a0();
  }
  free(uStack_98);
  __3_YAXPEAX_Z(uStack_a0);
code_r0x000180663d56:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_2a8);
  return;
}

