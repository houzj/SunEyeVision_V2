
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18067d400(undefined8 param_1,longlong *param_2,undefined4 param_3,undefined8 param_4)

{
  ulonglong *puVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 *puVar6;
  undefined4 *puVar7;
  ulonglong uVar8;
  longlong lVar9;
  longlong *plVar10;
  undefined1 *puVar11;
  undefined8 uVar12;
  undefined *puVar13;
  uint uVar14;
  uint uVar15;
  longlong *plVar16;
  longlong *plVar17;
  longlong lVar18;
  undefined8 *puVar19;
  uint uVar20;
  undefined1 auStack_258 [32];
  undefined4 uStack_238;
  undefined *puStack_230;
  undefined *puStack_228;
  ulonglong uStack_220;
  undefined8 uStack_218;
  undefined8 uStack_210;
  char *pcStack_208;
  undefined1 *puStack_200;
  longlong lStack_1f8;
  undefined8 uStack_1f0;
  undefined8 uStack_1e8;
  longlong *plStack_1e0;
  undefined *puStack_1d8;
  undefined4 uStack_1d0;
  undefined *puStack_1c8;
  undefined4 uStack_1c0;
  undefined8 uStack_1b8;
  undefined8 uStack_1b0;
  ulonglong uStack_1a8;
  undefined8 uStack_1a0;
  undefined8 uStack_198;
  undefined8 uStack_190;
  ulonglong uStack_188;
  undefined8 uStack_180;
  undefined8 uStack_178;
  undefined1 uStack_170;
  undefined7 uStack_16f;
  undefined8 uStack_160;
  ulonglong uStack_158;
  undefined1 uStack_150;
  undefined7 uStack_14f;
  undefined8 uStack_140;
  ulonglong uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_108;
  ulonglong uStack_100;
  undefined8 *puStack_f8;
  undefined8 *puStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined4 uStack_b8;
  undefined8 uStack_b0;
  undefined *puStack_a8;
  undefined4 uStack_a0;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined8 *puStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined4 uStack_50;
  undefined1 uStack_4c;
  ulonglong uStack_48;
  
  uStack_1b8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_258;
  uStack_108 = 0;
  puVar19 = (undefined8 *)0x0;
  uStack_100 = 0;
  puStack_f8 = (undefined8 *)0x0;
  puStack_f0 = (undefined8 *)0x0;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 0;
  uStack_c0 = 0x400;
  uStack_b8 = 0;
  uStack_b0 = 0;
  uStack_1e8 = param_4;
  plStack_1e0 = param_2;
  puVar6 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  if (puVar6 != (undefined8 *)0x0) {
    *puVar6 = 0;
    puVar6[1] = 0x10000;
    puVar6[2] = 0;
    puVar6[3] = 0;
    puVar6[4] = 0;
    puVar19 = puVar6;
  }
  uStack_108 = 0;
  uStack_100 = 0x3000000000000;
  uStack_1a0 = 0;
  uStack_198 = 0x3000000000000;
  uStack_180 = &UNK_1807d7650;
  uStack_178 = CONCAT44(uStack_178._4_4_,7);
  puStack_f8 = puVar19;
  puStack_f0 = puVar19;
  FUN_180697150(&uStack_1a0,&uStack_180,0xbc6,puVar19);
  uStack_118 = 0xc05000000000000;
  uStack_120 = 0x17;
  puVar7 = (undefined4 *)FUN_1805fdc00(puVar19,0x18);
  uVar3 = _UNK_1807e8504;
  uVar2 = _UNK_1807e8500;
  uVar5 = _UNK_1807e84fc;
  uStack_118 = uStack_118 & 0xffff000000000000 | (ulonglong)puVar7;
  *puVar7 = _UNK_1807e84f8;
  puVar7[1] = uVar5;
  puVar7[2] = uVar2;
  puVar7[3] = uVar3;
  puVar7[4] = _UNK_1807e8508;
  *(undefined2 *)(puVar7 + 5) = _UNK_1807e850c;
  *(undefined1 *)((longlong)puVar7 + 0x16) = UNK_1807e850e;
  *(undefined1 *)((longlong)puVar7 + 0x17) = 0;
  uStack_220 = 0x4050001807e72b0;
  puStack_228 = (undefined *)0xb;
  uVar20 = 0x10;
  uVar14 = (uint)uStack_1a0;
  if (uStack_1a0._4_4_ <= (uint)uStack_1a0) {
    if (uStack_1a0._4_4_ == 0) {
      uVar15 = 0x10;
    }
    else {
      uVar15 = (uStack_1a0._4_4_ + 1 >> 1) + uStack_1a0._4_4_;
      if (uVar15 <= uStack_1a0._4_4_) goto code_r0x00018067d628;
    }
    uVar8 = FUN_180697080(puVar19,uStack_198 & 0xffffffffffff,(ulonglong)uStack_1a0._4_4_ << 5,
                          (ulonglong)uVar15 << 5);
    uStack_198 = uStack_198 & 0xffff000000000000 | uVar8;
    uStack_1a0 = CONCAT44(uVar15,(uint)uStack_1a0);
    uVar14 = (uint)uStack_1a0;
  }
code_r0x00018067d628:
  puVar6 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_198 & 0xffffffffffff));
  *puVar6 = puStack_228;
  puVar6[1] = uStack_220;
  puVar7 = (undefined4 *)((uStack_1a0 & 0xffffffff) * 0x20 + 0x10 + (uStack_198 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_120;
  puVar7[1] = uStack_120._4_4_;
  puVar7[2] = (undefined4)uStack_118;
  puVar7[3] = uStack_118._4_4_;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_1a0 = CONCAT44(uStack_1a0._4_4_,(uint)uStack_1a0 + 1);
  uStack_180 = &UNK_1807e72c0;
  uStack_178._0_4_ = 7;
  puStack_228 = &UNK_1807e71c4;
  uStack_220 = CONCAT44(uStack_220._4_4_,4);
  FUN_180696d80(&uStack_1a0,&puStack_228,&uStack_180,puVar19);
  uStack_180 = &UNK_1807e7128;
  uStack_178 = CONCAT44(uStack_178._4_4_,9);
  FUN_180697150(&uStack_1a0,&uStack_180,param_3,puVar19);
  uStack_220 = 0x4050001807d7690;
  puStack_228 = (undefined *)0x4;
  uVar14 = (uint)uStack_108;
  if (uStack_108._4_4_ <= (uint)uStack_108) {
    if (uStack_108._4_4_ == 0) {
      uVar15 = 0x10;
    }
    else {
      uVar15 = (uStack_108._4_4_ + 1 >> 1) + uStack_108._4_4_;
      if (uVar15 <= uStack_108._4_4_) goto code_r0x00018067d76b;
    }
    uVar8 = FUN_180697080(puVar19,uStack_100 & 0xffffffffffff,(ulonglong)uStack_108._4_4_ << 5,
                          (ulonglong)uVar15 << 5);
    uStack_100 = uStack_100 & 0xffff000000000000 | uVar8;
    uStack_108 = CONCAT44(uVar15,(uint)uStack_108);
    uVar14 = (uint)uStack_108;
  }
code_r0x00018067d76b:
  puVar6 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_100 & 0xffffffffffff));
  *puVar6 = puStack_228;
  puVar6[1] = uStack_220;
  puVar7 = (undefined4 *)((uStack_108 & 0xffffffff) * 0x20 + 0x10 + (uStack_100 & 0xffffffffffff));
  *puVar7 = (uint)uStack_1a0;
  puVar7[1] = uStack_1a0._4_4_;
  puVar7[2] = (undefined4)uStack_198;
  puVar7[3] = uStack_198._4_4_;
  uStack_198 = uStack_198 & 0xffffffffffff;
  uStack_108 = CONCAT44(uStack_108._4_4_,(uint)uStack_108 + 1);
  uStack_180 = (undefined *)0x0;
  uStack_178 = 0x4000000000000;
  uStack_130 = 0;
  uStack_128 = 0x3000000000000;
  uStack_190 = 0;
  uStack_188 = 0x3000000000000;
  uStack_1b0 = 0;
  uStack_1a8 = 0x3000000000000;
  puStack_228 = &UNK_1807e7914;
  uStack_220 = CONCAT44(uStack_220._4_4_,6);
  FUN_180697290(&uStack_190,&puStack_228,param_2[1],puVar19);
  uStack_138 = 0xf;
  uStack_140 = 0;
  uStack_150 = 0;
  uStack_158 = 0xf;
  uStack_160 = 0;
  uStack_170 = 0;
  plVar16 = *(longlong **)*param_2;
  if (plVar16 != (longlong *)*param_2) {
    do {
      uStack_1b0 = 0;
      uStack_1a8 = 0x3000000000000;
      lVar18 = plVar16[4];
      if (lVar18 == 0) {
code_r0x00018067db78:
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            uRam0000000180879368 = 0;
            uRam0000000180879370 = 0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          uStack_238 = 0x8f9;
          FUN_18057a4b0(0x180879360,4,&UNK_1807e8538,&UNK_1807e8510);
        }
        goto code_r0x00018067df27;
      }
      if ((ulonglong)plVar16[5] < 0x10) {
        plVar10 = plVar16 + 2;
      }
      else {
        plVar10 = (longlong *)plVar16[2];
      }
      if ((ulonglong)plVar16[5] < 0x10) {
        plVar17 = plVar16 + 2;
      }
      else {
        plVar17 = (longlong *)plVar16[2];
      }
      while( true ) {
        if ((longlong *)(lVar18 + (longlong)plVar10) <= plVar17) goto code_r0x00018067db78;
        lVar9 = memchr(&UNK_1807cd240,(int)(char)*plVar17,3);
        if (lVar9 != 0) break;
        plVar17 = (longlong *)((longlong)plVar17 + 1);
      }
      if ((ulonglong)plVar16[5] < 0x10) {
        plVar10 = plVar16 + 2;
      }
      else {
        plVar10 = (longlong *)plVar16[2];
      }
      lVar18 = (longlong)plVar17 - (longlong)plVar10;
      if (lVar18 == -1) goto code_r0x00018067db78;
      puVar11 = (undefined1 *)FUN_1805815f0(plVar16 + 2,&puStack_88,0,lVar18);
      if (&uStack_150 != puVar11) {
        if (0xf < uStack_138) {
          __3_YAXPEAX_Z(CONCAT71(uStack_14f,uStack_150));
        }
        uStack_138 = 0xf;
        uStack_140 = 0;
        uStack_150 = 0;
        FUN_180581c90(&uStack_150,puVar11);
      }
      if (0xf < uStack_70) {
        __3_YAXPEAX_Z(puStack_88);
      }
      puVar11 = &uStack_150;
      if (0xf < uStack_138) {
        puVar11 = (undefined1 *)CONCAT71(uStack_14f,uStack_150);
      }
      uVar5 = atoi(puVar11);
      lVar9 = FUN_1805fb530(plVar16 + 2,&UNK_1807cd240,lVar18 + 1,3);
      puVar11 = (undefined1 *)
                FUN_1805815f0(plVar16 + 2,&puStack_88,lVar18 + 1,(lVar9 - lVar18) + -1);
      if (&uStack_170 != puVar11) {
        if (0xf < uStack_158) {
          __3_YAXPEAX_Z(CONCAT71(uStack_16f,uStack_170));
        }
        uStack_158 = 0xf;
        uStack_160 = 0;
        uStack_170 = 0;
        FUN_180581c90(&uStack_170,puVar11);
      }
      if (0xf < uStack_70) {
        __3_YAXPEAX_Z(puStack_88);
      }
      puStack_1c8 = &UNK_1807e7734;
      uStack_1c0 = 5;
      FUN_180697150(&uStack_1b0,&puStack_1c8,0,puVar19);
      puStack_1d8 = &UNK_1807e7278;
      uStack_1d0 = 0xb;
      FUN_180697150(&uStack_1b0,&puStack_1d8,uVar5,puVar19);
      uStack_130 = 0;
      uStack_128 = 0x3000000000000;
      puVar13 = &uStack_170;
      if (0xf < uStack_158) {
        puVar13 = (undefined *)CONCAT71(uStack_16f,uStack_170);
      }
      puStack_a8 = &UNK_1807d45be;
      if (puVar13 != (undefined *)0x0) {
        puStack_a8 = puVar13;
      }
      uStack_a0 = (undefined4)uStack_160;
      FUN_1805fdb70(&uStack_130,&puStack_a8,puVar19);
      uStack_220 = 0x4050001807e7a10;
      puStack_228 = (undefined *)0xa;
      uVar14 = (uint)uStack_1b0;
      if (uStack_1b0._4_4_ <= (uint)uStack_1b0) {
        if (uStack_1b0._4_4_ == 0) {
          uVar15 = 0x10;
        }
        else {
          uVar15 = (uStack_1b0._4_4_ + 1 >> 1) + uStack_1b0._4_4_;
          if (uVar15 <= uStack_1b0._4_4_) goto code_r0x00018067db15;
        }
        uVar8 = FUN_180697080(puVar19,uStack_1a8 & 0xffffffffffff,(ulonglong)uStack_1b0._4_4_ << 5,
                              (ulonglong)uVar15 << 5);
        uStack_1a8 = uStack_1a8 & 0xffff000000000000 | uVar8;
        uStack_1b0 = CONCAT44(uVar15,(uint)uStack_1b0);
        uVar14 = (uint)uStack_1b0;
      }
code_r0x00018067db15:
      puVar6 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_1a8 & 0xffffffffffff));
      *puVar6 = puStack_228;
      puVar6[1] = uStack_220;
      uStack_220 = uStack_220 & 0xffffffffffff;
      puVar7 = (undefined4 *)
               ((uStack_1b0 & 0xffffffff) * 0x20 + 0x10 + (uStack_1a8 & 0xffffffffffff));
      *puVar7 = (undefined4)uStack_130;
      puVar7[1] = uStack_130._4_4_;
      puVar7[2] = (undefined4)uStack_128;
      puVar7[3] = uStack_128._4_4_;
      uStack_128 = uStack_128 & 0xffffffffffff;
      uStack_1b0 = CONCAT44(uStack_1b0._4_4_,(uint)uStack_1b0 + 1);
      FUN_180696e90(&uStack_180,&uStack_1b0);
      plVar16 = (longlong *)*plVar16;
      param_4 = uStack_1e8;
    } while (plVar16 != (longlong *)*plStack_1e0);
  }
  lVar18 = 0;
  uStack_220 = 0x4050001807e7a20;
  puStack_228 = (undefined *)0x7;
  uVar14 = (uint)uStack_190;
  if (uStack_190._4_4_ <= (uint)uStack_190) {
    if (uStack_190._4_4_ == 0) {
      uVar15 = 0x10;
    }
    else {
      uVar15 = (uStack_190._4_4_ + 1 >> 1) + uStack_190._4_4_;
      if (uVar15 <= uStack_190._4_4_) goto code_r0x00018067dca5;
    }
    uVar8 = FUN_180697080(puVar19,uStack_188 & 0xffffffffffff,(ulonglong)uStack_190._4_4_ << 5,
                          (ulonglong)uVar15 << 5);
    uStack_188 = uStack_188 & 0xffff000000000000 | uVar8;
    uStack_190 = CONCAT44(uVar15,(uint)uStack_190);
    uVar14 = (uint)uStack_190;
  }
code_r0x00018067dca5:
  puVar6 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_188 & 0xffffffffffff));
  *puVar6 = puStack_228;
  puVar6[1] = uStack_220;
  puVar7 = (undefined4 *)((uStack_190 & 0xffffffff) * 0x20 + 0x10 + (uStack_188 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_180;
  puVar7[1] = uStack_180._4_4_;
  puVar7[2] = (undefined4)uStack_178;
  puVar7[3] = uStack_178._4_4_;
  uStack_178 = uStack_178 & 0xffffffffffff;
  uStack_190 = CONCAT44(uStack_190._4_4_,(uint)uStack_190 + 1);
  uStack_220 = 0x4050001807dd648;
  puStack_228 = (undefined *)0x4;
  uVar14 = (uint)uStack_108;
  if ((uStack_108._4_4_ <= (uint)uStack_108) &&
     ((uStack_108._4_4_ == 0 ||
      (uVar20 = (uStack_108._4_4_ + 1 >> 1) + uStack_108._4_4_, uStack_108._4_4_ < uVar20)))) {
    uVar8 = FUN_180697080(puVar19,uStack_100 & 0xffffffffffff,(ulonglong)uStack_108._4_4_ << 5,
                          (ulonglong)uVar20 << 5);
    uStack_100 = uStack_100 & 0xffff000000000000 | uVar8;
    uStack_108 = CONCAT44(uVar20,(uint)uStack_108);
    uVar14 = (uint)uStack_108;
  }
  puVar19 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_100 & 0xffffffffffff));
  *puVar19 = puStack_228;
  puVar19[1] = uStack_220;
  puVar1 = (ulonglong *)((uStack_108 & 0xffffffff) * 0x20 + 0x10 + (uStack_100 & 0xffffffffffff));
  *puVar1 = uStack_190;
  puVar1[1] = uStack_188;
  uStack_188 = uStack_188 & 0xffffffffffff;
  uStack_108 = CONCAT44(uStack_108._4_4_,(uint)uStack_108 + 1);
  uStack_218 = 0;
  uStack_210 = 0;
  pcStack_208 = (char *)0x0;
  puStack_200 = (undefined1 *)0x0;
  lStack_1f8 = 0;
  uStack_1f0 = 0x100;
  puStack_88 = &uStack_218;
  uStack_80 = 0;
  uStack_78 = 0;
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0x200;
  uStack_50 = 0x144;
  uStack_4c = 0;
  cVar4 = FUN_18063b3c0(&uStack_108,&puStack_88);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_78);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar12 = FUN_18057a310();
      puStack_230 = &UNK_1807e7378;
      uStack_238 = 0x90f;
      FUN_18057a4b0(uVar12,4,&UNK_1807cc748,&UNK_1807e8510);
    }
  }
  else {
    free(uStack_70);
    __3_YAXPEAX_Z(uStack_78);
    if (lStack_1f8 - (longlong)puStack_200 < 1) {
      FUN_1805fbdb0(&uStack_218,1);
    }
    *puStack_200 = 0;
    uStack_90 = 0xf;
    uStack_98 = 0;
    puStack_a8 = (undefined *)((ulonglong)puStack_a8 & 0xffffffffffffff00);
    if (*pcStack_208 != '\0') {
      lVar18 = -1;
      do {
        lVar18 = lVar18 + 1;
      } while (pcStack_208[lVar18] != '\0');
    }
    FUN_180577de0(&puStack_a8,pcStack_208,lVar18);
    FUN_1805814e0(param_4,&puStack_a8);
    if (0xf < uStack_90) {
      __3_YAXPEAX_Z(puStack_a8);
    }
  }
  free(pcStack_208);
  __3_YAXPEAX_Z(uStack_210);
code_r0x00018067df27:
  if (0xf < uStack_158) {
    __3_YAXPEAX_Z(CONCAT71(uStack_16f,uStack_170));
  }
  uStack_158 = 0xf;
  uStack_160 = 0;
  uStack_170 = 0;
  if (0xf < uStack_138) {
    __3_YAXPEAX_Z(CONCAT71(uStack_14f,uStack_150));
  }
  uStack_138 = 0xf;
  uStack_140 = 0;
  uStack_150 = 0;
  FUN_1805fb620(&uStack_108);
  free(uStack_d8);
  __3_YAXPEAX_Z(uStack_e0);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_258);
  return;
}

