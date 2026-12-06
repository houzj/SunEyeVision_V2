
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180690b90(undefined8 param_1,undefined8 *param_2,longlong *param_3,undefined4 param_4,
                  undefined8 **param_5)

{
  uint *puVar1;
  longlong *plVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  longlong *plVar6;
  char cVar7;
  ushort uVar8;
  undefined8 *puVar9;
  undefined4 *puVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  uint uVar13;
  uint uVar14;
  longlong *plVar15;
  longlong *plVar16;
  undefined8 *puVar17;
  uint uVar18;
  undefined8 *puVar19;
  undefined1 auStack_1b8 [32];
  undefined4 uStack_198;
  undefined *puStack_190;
  undefined8 uStack_188;
  undefined8 uStack_180;
  longlong *plStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  char *pcStack_160;
  undefined1 *puStack_158;
  longlong lStack_150;
  undefined8 uStack_148;
  undefined8 **ppuStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  ulonglong uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  uint uStack_110;
  uint uStack_10c;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_d8;
  ulonglong uStack_d0;
  undefined8 *puStack_c8;
  undefined8 *puStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined4 uStack_88;
  undefined8 uStack_80;
  undefined8 *puStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined4 uStack_40;
  undefined1 uStack_3c;
  ulonglong uStack_38;
  
  uStack_138 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_1b8;
  ppuStack_140 = param_5;
  uStack_d8 = 0;
  puVar17 = (undefined8 *)0x0;
  uStack_d0 = 0;
  puStack_c8 = (undefined8 *)0x0;
  puStack_c0 = (undefined8 *)0x0;
  uStack_b8 = 0;
  uStack_b0 = 0;
  uStack_a8 = 0;
  uStack_a0 = 0;
  uStack_98 = 0;
  uStack_90 = 0x400;
  uStack_88 = 0;
  uStack_80 = 0;
  plStack_178 = param_3;
  puVar9 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar19 = puVar17;
  if (puVar9 != (undefined8 *)0x0) {
    *puVar9 = 0;
    puVar9[1] = 0x10000;
    puVar9[2] = 0;
    puVar9[3] = 0;
    puVar9[4] = 0;
    puVar19 = puVar9;
  }
  uStack_d8 = 0;
  uStack_d0 = 0x3000000000000;
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  uStack_188 = &UNK_1807d7650;
  uStack_180 = CONCAT44(uStack_180._4_4_,7);
  puStack_c8 = puVar19;
  puStack_c0 = puVar19;
  FUN_180697150(&uStack_120,&uStack_188,0xc22,puVar19);
  uStack_e8 = 0xc05000000000000;
  uStack_f0 = 0x18;
  puVar10 = (undefined4 *)FUN_1805fdc00(puVar19,0x19);
  uVar5 = _UNK_1807e933c;
  uVar4 = _UNK_1807e9338;
  uVar3 = _UNK_1807e9334;
  uStack_e8 = uStack_e8 & 0xffff000000000000 | (ulonglong)puVar10;
  *puVar10 = _UNK_1807e9330;
  puVar10[1] = uVar3;
  puVar10[2] = uVar4;
  puVar10[3] = uVar5;
  *(undefined8 *)(puVar10 + 4) = _UNK_1807e9340;
  *(undefined1 *)(puVar10 + 6) = 0;
  uStack_180 = 0x4050001807e72b0;
  uStack_188 = (undefined *)0xb;
  uVar18 = 0x10;
  uVar13 = (uint)uStack_120;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar14 = 0x10;
    }
    else {
      uVar14 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar14 <= uStack_120._4_4_) goto code_r0x000180690d9f;
    }
    uVar11 = FUN_180697080(puVar19,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                           (ulonglong)uVar14 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar11;
    uStack_120 = CONCAT44(uVar14,(uint)uStack_120);
    uVar13 = (uint)uStack_120;
  }
code_r0x000180690d9f:
  puVar9 = (undefined8 *)((ulonglong)uVar13 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar9 = uStack_188;
  puVar9[1] = uStack_180;
  puVar10 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar10 = (undefined4)uStack_f0;
  puVar10[1] = uStack_f0._4_4_;
  puVar10[2] = (undefined4)uStack_e8;
  puVar10[3] = uStack_e8._4_4_;
  uStack_e8 = uStack_e8 & 0xffffffffffff;
  uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
  uStack_188 = &UNK_1807e72c0;
  uStack_180 = CONCAT44(uStack_180._4_4_,7);
  puStack_78 = (undefined8 *)&UNK_1807e71c4;
  uStack_70._0_4_ = 4;
  FUN_180696d80(&uStack_120,&puStack_78,&uStack_188,puVar19);
  puStack_78 = (undefined8 *)&UNK_1807e7128;
  uStack_70 = CONCAT44(uStack_70._4_4_,9);
  FUN_180697150(&uStack_120,&puStack_78,param_4,puVar19);
  uStack_180 = 0x4050001807d7690;
  uStack_188 = (undefined *)0x4;
  uVar13 = (uint)uStack_d8;
  if (uStack_d8._4_4_ <= (uint)uStack_d8) {
    if (uStack_d8._4_4_ == 0) {
      uVar14 = 0x10;
    }
    else {
      uVar14 = (uStack_d8._4_4_ + 1 >> 1) + uStack_d8._4_4_;
      if (uVar14 <= uStack_d8._4_4_) goto code_r0x000180690ecd;
    }
    uVar11 = FUN_180697080(puVar19,uStack_d0 & 0xffffffffffff,(ulonglong)uStack_d8._4_4_ << 5,
                           (ulonglong)uVar14 << 5);
    uStack_d0 = uStack_d0 & 0xffff000000000000 | uVar11;
    uStack_d8 = CONCAT44(uVar14,(uint)uStack_d8);
    uVar13 = (uint)uStack_d8;
  }
code_r0x000180690ecd:
  puVar9 = (undefined8 *)((ulonglong)uVar13 * 0x20 + (uStack_d0 & 0xffffffffffff));
  *puVar9 = uStack_188;
  puVar9[1] = uStack_180;
  puVar10 = (undefined4 *)((uStack_d8 & 0xffffffff) * 0x20 + 0x10 + (uStack_d0 & 0xffffffffffff));
  *puVar10 = (uint)uStack_120;
  puVar10[1] = uStack_120._4_4_;
  puVar10[2] = (undefined4)uStack_118;
  puVar10[3] = uStack_118._4_4_;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_d8 = CONCAT44(uStack_d8._4_4_,(uint)uStack_d8 + 1);
  uStack_130 = 0;
  uStack_128 = 0x3000000000000;
  uStack_100 = 0;
  uVar11 = param_2[2];
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  puVar9 = (undefined8 *)&UNK_1807d45be;
  if (param_2 != (undefined8 *)0x0) {
    puVar9 = param_2;
  }
  if ((uint)uVar11 < 0xe) {
    uStack_f8 = CONCAT26(0x1c05,(uint6)(byte)(0xd - (char)uVar11) << 0x28);
    puVar12 = &uStack_100;
  }
  else {
    uStack_f8 = 0xc05000000000000;
    uStack_100 = uVar11 & 0xffffffff;
    puVar12 = (undefined8 *)FUN_1805fdc00(puVar19,(uint)uVar11 + 1);
    uStack_f8 = uStack_f8 & 0xffff000000000000 | (ulonglong)puVar12;
  }
  func_0x000180746604(puVar12,puVar9,uVar11 & 0xffffffff);
  *(undefined1 *)((longlong)puVar12 + (uVar11 & 0xffffffff)) = 0;
  uStack_180 = 0x4050001807dd7d0;
  uStack_188 = (undefined *)0x10;
  uVar13 = (uint)uStack_130;
  if (uStack_130._4_4_ <= (uint)uStack_130) {
    if (uStack_130._4_4_ == 0) {
      uVar14 = 0x10;
    }
    else {
      uVar14 = (uStack_130._4_4_ + 1 >> 1) + uStack_130._4_4_;
      if (uVar14 <= uStack_130._4_4_) goto code_r0x000180691042;
    }
    uVar11 = FUN_180697080(puVar19,uStack_128 & 0xffffffffffff,(ulonglong)uStack_130._4_4_ << 5,
                           (ulonglong)uVar14 << 5);
    uStack_128 = uStack_128 & 0xffff000000000000 | uVar11;
    uStack_130 = CONCAT44(uVar14,(uint)uStack_130);
    uVar13 = (uint)uStack_130;
  }
code_r0x000180691042:
  puVar9 = (undefined8 *)((ulonglong)uVar13 * 0x20 + (uStack_128 & 0xffffffffffff));
  *puVar9 = uStack_188;
  puVar9[1] = uStack_180;
  puVar10 = (undefined4 *)((uStack_130 & 0xffffffff) * 0x20 + 0x10 + (uStack_128 & 0xffffffffffff));
  *puVar10 = (undefined4)uStack_100;
  puVar10[1] = uStack_100._4_4_;
  puVar10[2] = (undefined4)uStack_f8;
  puVar10[3] = uStack_f8._4_4_;
  uStack_f8 = uStack_f8 & 0xffffffffffff;
  uVar13 = (uint)uStack_130 + 1;
  uStack_110 = 0;
  uStack_10c = 0;
  uStack_108 = 0x4000000000000;
  plVar15 = *(longlong **)*plStack_178;
  plVar16 = plStack_178;
  uStack_130._0_4_ = uVar13;
  if (plVar15 != (longlong *)*plStack_178) {
    do {
      uStack_188 = (undefined *)(longlong)*(int *)((longlong)plVar15 + 0x1c);
      uVar8 = 0xb6;
      if (-1 < *(int *)((longlong)plVar15 + 0x1c)) {
        uVar8 = 0x1f6;
      }
      uStack_180 = (ulonglong)uVar8 << 0x30;
      if (uStack_10c <= uStack_110) {
        if (uStack_10c == 0) {
          uVar13 = 0x10;
        }
        else {
          uVar13 = (uStack_10c + 1 >> 1) + uStack_10c;
          if (uVar13 <= uStack_10c) goto code_r0x00018069112f;
        }
        uVar11 = FUN_180697080(puVar19,uStack_108 & 0xffffffffffff,(ulonglong)uStack_10c << 4,
                               (ulonglong)uVar13 << 4);
        uStack_108 = uStack_108 & 0xffff000000000000 | uVar11;
        plVar16 = plStack_178;
        uStack_10c = uVar13;
      }
code_r0x00018069112f:
      uVar11 = (ulonglong)uStack_110;
      uStack_110 = uStack_110 + 1;
      puVar10 = (undefined4 *)((uStack_108 & 0xffffffffffff) + uVar11 * 0x10);
      *puVar10 = (undefined4)uStack_188;
      puVar10[1] = uStack_188._4_4_;
      puVar10[2] = (undefined4)uStack_180;
      puVar10[3] = uStack_180._4_4_;
      if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
        plVar2 = (longlong *)plVar15[2];
        if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
          cVar7 = *(char *)(*plVar2 + 0x19);
          plVar15 = plVar2;
          plVar2 = (longlong *)*plVar2;
          while (cVar7 == '\0') {
            cVar7 = *(char *)(*plVar2 + 0x19);
            plVar15 = plVar2;
            plVar2 = (longlong *)*plVar2;
          }
        }
        else {
          cVar7 = *(char *)(plVar15[1] + 0x19);
          plVar6 = (longlong *)plVar15[1];
          plVar2 = plVar15;
          while ((plVar15 = plVar6, cVar7 == '\0' && (plVar2 == (longlong *)plVar15[2]))) {
            cVar7 = *(char *)(plVar15[1] + 0x19);
            plVar6 = (longlong *)plVar15[1];
            plVar2 = plVar15;
          }
        }
      }
      param_5 = ppuStack_140;
    } while (plVar15 != (longlong *)*plVar16);
  }
  uStack_180 = 0x4050001807e9350;
  uStack_188 = (undefined *)0x9;
  if (uStack_130._4_4_ <= (uint)uStack_130) {
    if (uStack_130._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_130._4_4_ + 1 >> 1) + uStack_130._4_4_;
      if (uVar13 <= uStack_130._4_4_) goto code_r0x000180691245;
    }
    uVar11 = FUN_180697080(puVar19,uStack_128 & 0xffffffffffff,(ulonglong)uStack_130._4_4_ << 5,
                           (ulonglong)uVar13 << 5);
    uStack_128 = uStack_128 & 0xffff000000000000 | uVar11;
    uStack_130._4_4_ = uVar13;
  }
code_r0x000180691245:
  puVar9 = (undefined8 *)((ulonglong)(uint)uStack_130 * 0x20 + (uStack_128 & 0xffffffffffff));
  *puVar9 = uStack_188;
  puVar9[1] = uStack_180;
  puVar1 = (uint *)((ulonglong)(uint)uStack_130 * 0x20 + 0x10 + (uStack_128 & 0xffffffffffff));
  *puVar1 = uStack_110;
  puVar1[1] = uStack_10c;
  puVar1[2] = (uint)uStack_108;
  puVar1[3] = uStack_108._4_4_;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_130 = CONCAT44(uStack_130._4_4_,(uint)uStack_130 + 1);
  uStack_180 = 0x4050001807dd648;
  uStack_188 = (undefined *)0x4;
  uVar13 = (uint)uStack_d8;
  if ((uStack_d8._4_4_ <= (uint)uStack_d8) &&
     ((uStack_d8._4_4_ == 0 ||
      (uVar18 = (uStack_d8._4_4_ + 1 >> 1) + uStack_d8._4_4_, uStack_d8._4_4_ < uVar18)))) {
    uVar11 = FUN_180697080(puVar19,uStack_d0 & 0xffffffffffff,(ulonglong)uStack_d8._4_4_ << 5,
                           (ulonglong)uVar18 << 5);
    uStack_d0 = uStack_d0 & 0xffff000000000000 | uVar11;
    uStack_d8 = CONCAT44(uVar18,(uint)uStack_d8);
    uVar13 = (uint)uStack_d8;
  }
  puVar19 = (undefined8 *)((ulonglong)uVar13 * 0x20 + (uStack_d0 & 0xffffffffffff));
  *puVar19 = uStack_188;
  puVar19[1] = uStack_180;
  puVar19 = (undefined8 *)((uStack_d8 & 0xffffffff) * 0x20 + 0x10 + (uStack_d0 & 0xffffffffffff));
  *puVar19 = uStack_130;
  puVar19[1] = uStack_128;
  uStack_128 = uStack_128 & 0xffffffffffff;
  uStack_d8 = CONCAT44(uStack_d8._4_4_,(uint)uStack_d8 + 1);
  uStack_170 = 0;
  uStack_168 = 0;
  pcStack_160 = (char *)0x0;
  puStack_158 = (undefined1 *)0x0;
  lStack_150 = 0;
  uStack_148 = 0x100;
  puStack_78 = &uStack_170;
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  uStack_50 = 0;
  uStack_48 = 0x200;
  uStack_40 = 0x144;
  uStack_3c = 0;
  cVar7 = FUN_18063b3c0(&uStack_d8,&puStack_78);
  if (cVar7 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_68);
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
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
      puStack_190 = &UNK_1807e7378;
      uStack_198 = 0xec8;
      FUN_18057a4b0(0x180879360,4,&UNK_1807cc748,&UNK_1807e9360);
    }
  }
  else {
    free(uStack_60);
    __3_YAXPEAX_Z(uStack_68);
    if (lStack_150 - (longlong)puStack_158 < 1) {
      FUN_1805fbdb0(&uStack_170,1);
    }
    *puStack_158 = 0;
    uStack_60 = 0xf;
    uStack_68 = 0;
    puStack_78 = (undefined8 *)((ulonglong)puStack_78 & 0xffffffffffffff00);
    if (*pcStack_160 != '\0') {
      puVar17 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar17 = (undefined8 *)((longlong)puVar17 + 1);
      } while (pcStack_160[(longlong)puVar17] != '\0');
    }
    FUN_180577de0(&puStack_78,pcStack_160,puVar17);
    if (param_5 != &puStack_78) {
      if ((undefined8 *)0xf < param_5[3]) {
        __3_YAXPEAX_Z(*param_5);
      }
      param_5[3] = (undefined8 *)0xf;
      param_5[2] = (undefined8 *)0x0;
      *(undefined1 *)param_5 = 0;
      FUN_180581c90(param_5,&puStack_78);
    }
    if (0xf < uStack_60) {
      __3_YAXPEAX_Z(puStack_78);
    }
  }
  free(pcStack_160);
  __3_YAXPEAX_Z(uStack_168);
  FUN_1805fb620(&uStack_d8);
  free(uStack_a8);
  __3_YAXPEAX_Z(uStack_b0);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_1b8);
  return;
}

