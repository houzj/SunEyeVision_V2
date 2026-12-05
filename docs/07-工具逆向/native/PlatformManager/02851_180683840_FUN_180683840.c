
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180683840(undefined8 param_1,longlong *param_2,undefined4 param_3,undefined8 **param_4)

{
  undefined4 *puVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  uint uVar7;
  uint uVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  longlong lVar12;
  ulonglong uVar13;
  uint uVar14;
  undefined1 auStack_208 [32];
  undefined4 uStack_1e8;
  undefined *puStack_1e0;
  undefined *puStack_1d8;
  ulonglong uStack_1d0;
  undefined8 *puStack_1c8;
  ulonglong uStack_1c0;
  undefined8 uStack_1b8;
  undefined8 uStack_1b0;
  char *pcStack_1a8;
  undefined1 *puStack_1a0;
  longlong lStack_198;
  undefined8 uStack_190;
  undefined8 **ppuStack_188;
  longlong *plStack_180;
  undefined *puStack_178;
  undefined4 uStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
  undefined8 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined8 uStack_140;
  ulonglong uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_e8;
  ulonglong uStack_e0;
  undefined8 *puStack_d8;
  undefined8 *puStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined4 uStack_98;
  undefined8 uStack_90;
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
  
  uStack_168 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_208;
  uStack_e8 = 0;
  lVar12 = 0;
  uStack_e0 = 0;
  puStack_d8 = (undefined8 *)0x0;
  puStack_d0 = (undefined8 *)0x0;
  uStack_c8 = 0;
  uStack_c0 = 0;
  uStack_b8 = 0;
  uStack_b0 = 0;
  uStack_a8 = 0;
  uStack_a0 = 0x400;
  uStack_98 = 0;
  uStack_90 = 0;
  ppuStack_188 = param_4;
  plStack_180 = param_2;
  puStack_1c8 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  if (puStack_1c8 == (undefined8 *)0x0) {
    puStack_1c8 = (undefined8 *)0x0;
  }
  else {
    *puStack_1c8 = 0;
    puStack_1c8[1] = 0x10000;
    puStack_1c8[2] = 0;
    puStack_1c8[3] = 0;
    puStack_1c8[4] = 0;
  }
  puVar10 = puStack_1c8;
  uStack_e8 = 0;
  uStack_e0 = 0x3000000000000;
  uStack_160 = 0;
  uStack_158 = 0x3000000000000;
  puStack_1d8 = &UNK_1807d7650;
  uStack_1d0 = CONCAT44(uStack_1d0._4_4_,7);
  puStack_d8 = puStack_1c8;
  puStack_d0 = puStack_1c8;
  FUN_180697150(&uStack_160,&puStack_1d8,0xbfd,puStack_1c8);
  uStack_f8 = 0xc05000000000000;
  uStack_100 = 0xf;
  uVar14 = 0x10;
  puVar4 = (undefined8 *)FUN_1805fdc00(puVar10,0x10);
  uStack_f8 = uStack_f8 & 0xffff000000000000 | (ulonglong)puVar4;
  *puVar4 = _UNK_1807e89b8;
  *(undefined4 *)(puVar4 + 1) = _UNK_1807e89c0;
  *(undefined2 *)((longlong)puVar4 + 0xc) = _UNK_1807e89c4;
  *(undefined1 *)((longlong)puVar4 + 0xe) = UNK_1807e89c6;
  *(undefined1 *)((longlong)puVar4 + 0xf) = 0;
  uStack_1d0 = 0x4050001807e72b0;
  puStack_1d8 = (undefined *)0xb;
  uVar7 = (uint)uStack_160;
  if ((uStack_160._4_4_ <= (uint)uStack_160) &&
     ((uStack_160._4_4_ == 0 ||
      (uVar14 = (uStack_160._4_4_ + 1 >> 1) + uStack_160._4_4_, uStack_160._4_4_ < uVar14)))) {
    uVar5 = FUN_180697080(puVar10,uStack_158 & 0xffffffffffff,(ulonglong)uStack_160._4_4_ << 5,
                          (ulonglong)uVar14 << 5);
    uStack_158 = uStack_158 & 0xffff000000000000 | uVar5;
    uStack_160 = CONCAT44(uVar14,(uint)uStack_160);
    uVar7 = (uint)uStack_160;
  }
  puVar4 = (undefined8 *)((ulonglong)uVar7 * 0x20 + (uStack_158 & 0xffffffffffff));
  *puVar4 = puStack_1d8;
  puVar4[1] = uStack_1d0;
  puVar1 = (undefined4 *)((uStack_160 & 0xffffffff) * 0x20 + 0x10 + (uStack_158 & 0xffffffffffff));
  *puVar1 = (undefined4)uStack_100;
  puVar1[1] = uStack_100._4_4_;
  puVar1[2] = (undefined4)uStack_f8;
  puVar1[3] = uStack_f8._4_4_;
  uStack_f8 = uStack_f8 & 0xffffffffffff;
  uStack_160 = CONCAT44(uStack_160._4_4_,(uint)uStack_160 + 1);
  puStack_1d8 = &UNK_1807e72c0;
  uStack_1d0._0_4_ = 7;
  uStack_130 = &UNK_1807e71c4;
  uStack_128 = CONCAT44(uStack_128._4_4_,4);
  FUN_180696d80(&uStack_160,&uStack_130,&puStack_1d8,puVar10);
  puStack_1d8 = &UNK_1807e7128;
  uStack_1d0 = CONCAT44(uStack_1d0._4_4_,9);
  FUN_180697150(&uStack_160,&puStack_1d8,param_3,puVar10);
  uStack_1d0 = 0x4050001807d7690;
  puStack_1d8 = (undefined *)0x4;
  uVar7 = (uint)uStack_e8;
  if (uStack_e8._4_4_ <= (uint)uStack_e8) {
    if (uStack_e8._4_4_ == 0) {
      uVar14 = 0x10;
    }
    else {
      uVar14 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_;
      if (uVar14 <= uStack_e8._4_4_) goto code_r0x000180683b96;
    }
    uVar5 = FUN_180697080(puVar10,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar14 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar5;
    uStack_e8 = CONCAT44(uVar14,(uint)uStack_e8);
    uVar7 = (uint)uStack_e8;
  }
code_r0x000180683b96:
  puVar4 = (undefined8 *)((ulonglong)uVar7 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar4 = puStack_1d8;
  puVar4[1] = uStack_1d0;
  puVar1 = (undefined4 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar1 = (uint)uStack_160;
  puVar1[1] = uStack_160._4_4_;
  puVar1[2] = (undefined4)uStack_158;
  puVar1[3] = uStack_158._4_4_;
  uStack_158 = uStack_158 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_140 = 0;
  uStack_138 = 0x3000000000000;
  uStack_110 = 0;
  uStack_108 = 0x4000000000000;
  plVar9 = *(longlong **)*param_2;
  if (plVar9 != (longlong *)*param_2) {
    uStack_1c0 = 0x4000000000000;
    uVar5 = uStack_108;
    do {
      uStack_150 = 0;
      uStack_148 = 0x3000000000000;
      puStack_178 = &UNK_1807e70f8;
      uStack_170 = 8;
      FUN_180697150(&uStack_150,&puStack_178,(int)plVar9[4],puVar10);
      uStack_120 = 0;
      uStack_118 = 0x4000000000000;
      uStack_130 = (undefined *)0x0;
      uStack_128 = 0x3000000000000;
      plVar11 = *(longlong **)plVar9[5];
      if (plVar11 != (longlong *)plVar9[5]) {
        uStack_120._4_4_ = 0;
        uStack_120._0_4_ = 0;
        uVar13 = uStack_118;
        uVar7 = uStack_120._4_4_;
        uVar14 = (uint)uStack_120;
        do {
          uStack_130 = (undefined *)0x0;
          uStack_128 = 0x3000000000000;
          puStack_88 = (undefined8 *)&UNK_1807e8ab4;
          uStack_80 = CONCAT44(uStack_80._4_4_,5);
          FUN_180697150(&uStack_130,&puStack_88,(int)plVar11[2],puVar10);
          if (uVar7 <= uVar14) {
            if (uVar7 == 0) {
              uVar8 = 0x10;
            }
            else {
              uVar8 = (uVar7 + 1 >> 1) + uVar7;
              puVar10 = puStack_1c8;
              if (uVar8 <= uVar7) goto code_r0x000180683d22;
            }
            uVar5 = FUN_180697080(puStack_1c8,uVar13 & 0xffffffffffff,(ulonglong)uVar7 << 4,
                                  (ulonglong)uVar8 << 4);
            uVar13 = uVar13 & 0xffff000000000000 | uVar5;
            uStack_120 = (ulonglong)uVar8 << 0x20;
            puVar10 = puStack_1c8;
            uVar7 = uVar8;
            uStack_118 = uVar13;
          }
code_r0x000180683d22:
          uVar5 = (ulonglong)uVar14;
          uVar14 = uVar14 + 1;
          uStack_120 = CONCAT44(uStack_120._4_4_,uVar14);
          puVar1 = (undefined4 *)((uVar13 & 0xffffffffffff) + uVar5 * 0x10);
          *puVar1 = (undefined4)uStack_130;
          puVar1[1] = uStack_130._4_4_;
          puVar1[2] = (undefined4)uStack_128;
          puVar1[3] = uStack_128._4_4_;
          uStack_128 = uStack_128 & 0xffffffffffff;
          plVar11 = (longlong *)*plVar11;
          uVar5 = uStack_1c0;
        } while (plVar11 != (longlong *)plVar9[5]);
      }
      uVar14 = 0x10;
      uStack_1d0 = 0x4050001807e8ac0;
      puStack_1d8 = (undefined *)0x7;
      uVar7 = (uint)uStack_150;
      if ((uStack_150._4_4_ <= (uint)uStack_150) &&
         ((uVar8 = uVar14, uStack_150._4_4_ == 0 ||
          (uVar8 = (uStack_150._4_4_ + 1 >> 1) + uStack_150._4_4_, uStack_150._4_4_ < uVar8)))) {
        uVar13 = FUN_180697080(puVar10,uStack_148 & 0xffffffffffff,(ulonglong)uStack_150._4_4_ << 5,
                               (ulonglong)uVar8 << 5);
        uStack_148 = uStack_148 & 0xffff000000000000 | uVar13;
        uStack_150 = CONCAT44(uVar8,(uint)uStack_150);
        uVar7 = (uint)uStack_150;
      }
      puVar4 = (undefined8 *)((ulonglong)uVar7 * 0x20 + (uStack_148 & 0xffffffffffff));
      *puVar4 = puStack_1d8;
      puVar4[1] = uStack_1d0;
      uStack_1d0 = uStack_1d0 & 0xffffffffffff;
      puVar1 = (undefined4 *)
               ((uStack_150 & 0xffffffff) * 0x20 + 0x10 + (uStack_148 & 0xffffffffffff));
      *puVar1 = (uint)uStack_120;
      puVar1[1] = uStack_120._4_4_;
      puVar1[2] = (undefined4)uStack_118;
      puVar1[3] = uStack_118._4_4_;
      uStack_118 = uStack_118 & 0xffffffffffff;
      uStack_150 = CONCAT44(uStack_150._4_4_,(uint)uStack_150 + 1);
      uVar7 = (uint)uStack_110;
      uVar13 = uStack_110 & 0xffffffff;
      if ((uStack_110._4_4_ <= (uint)uStack_110) &&
         ((uStack_110._4_4_ == 0 ||
          (uVar14 = (uStack_110._4_4_ + 1 >> 1) + uStack_110._4_4_, uStack_110._4_4_ < uVar14)))) {
        uVar6 = FUN_180697080(puVar10,uVar5 & 0xffffffffffff,(ulonglong)uStack_110._4_4_ << 4,
                              (ulonglong)uVar14 << 4);
        uVar5 = uVar5 & 0xffff000000000000 | uVar6;
        uStack_110 = (ulonglong)uVar14 << 0x20;
        uStack_1c0 = uVar5;
        uStack_108 = uVar5;
      }
      uStack_110 = CONCAT44(uStack_110._4_4_,uVar7 + 1);
      puVar1 = (undefined4 *)((uVar5 & 0xffffffffffff) + uVar13 * 0x10);
      *puVar1 = (uint)uStack_150;
      puVar1[1] = uStack_150._4_4_;
      puVar1[2] = (undefined4)uStack_148;
      puVar1[3] = uStack_148._4_4_;
      uStack_148 = uStack_148 & 0xffffffffffff;
      if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
        plVar11 = (longlong *)plVar9[2];
        if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
          cVar3 = *(char *)(*plVar11 + 0x19);
          plVar9 = plVar11;
          plVar11 = (longlong *)*plVar11;
          while (cVar3 == '\0') {
            cVar3 = *(char *)(*plVar11 + 0x19);
            plVar9 = plVar11;
            plVar11 = (longlong *)*plVar11;
          }
        }
        else {
          cVar3 = *(char *)(plVar9[1] + 0x19);
          plVar2 = (longlong *)plVar9[1];
          plVar11 = plVar9;
          while ((plVar9 = plVar2, cVar3 == '\0' && (plVar11 == (longlong *)plVar9[2]))) {
            cVar3 = *(char *)(plVar9[1] + 0x19);
            plVar2 = (longlong *)plVar9[1];
            plVar11 = plVar9;
          }
        }
      }
      param_4 = ppuStack_188;
    } while (plVar9 != (longlong *)*plStack_180);
  }
  uVar14 = 0x10;
  uStack_1d0 = 0x4050001807e76e0;
  puStack_1d8 = (undefined *)0xa;
  uVar7 = (uint)uStack_140;
  if ((uStack_140._4_4_ <= (uint)uStack_140) &&
     ((uVar8 = uVar14, uStack_140._4_4_ == 0 ||
      (uVar8 = (uStack_140._4_4_ + 1 >> 1) + uStack_140._4_4_, uStack_140._4_4_ < uVar8)))) {
    uVar5 = FUN_180697080(puVar10,uStack_138 & 0xffffffffffff,(ulonglong)uStack_140._4_4_ << 5,
                          (ulonglong)uVar8 << 5);
    uStack_138 = uStack_138 & 0xffff000000000000 | uVar5;
    uStack_140 = CONCAT44(uVar8,(uint)uStack_140);
    uVar7 = (uint)uStack_140;
  }
  puVar4 = (undefined8 *)((ulonglong)uVar7 * 0x20 + (uStack_138 & 0xffffffffffff));
  *puVar4 = puStack_1d8;
  puVar4[1] = uStack_1d0;
  puVar1 = (undefined4 *)((uStack_140 & 0xffffffff) * 0x20 + 0x10 + (uStack_138 & 0xffffffffffff));
  *puVar1 = (uint)uStack_110;
  puVar1[1] = uStack_110._4_4_;
  puVar1[2] = (undefined4)uStack_108;
  puVar1[3] = uStack_108._4_4_;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_140 = CONCAT44(uStack_140._4_4_,(uint)uStack_140 + 1);
  uStack_1d0 = 0x4050001807dd648;
  puStack_1d8 = (undefined *)0x4;
  uVar7 = (uint)uStack_e8;
  if ((uStack_e8._4_4_ <= (uint)uStack_e8) &&
     ((uStack_e8._4_4_ == 0 ||
      (uVar14 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_, uStack_e8._4_4_ < uVar14)))) {
    uVar5 = FUN_180697080(puVar10,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar14 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar5;
    uStack_e8 = CONCAT44(uVar14,(uint)uStack_e8);
    uVar7 = (uint)uStack_e8;
  }
  puVar10 = (undefined8 *)((ulonglong)uVar7 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar10 = puStack_1d8;
  puVar10[1] = uStack_1d0;
  puVar10 = (undefined8 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar10 = uStack_140;
  puVar10[1] = uStack_138;
  uStack_138 = uStack_138 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_1b8 = 0;
  uStack_1b0 = 0;
  pcStack_1a8 = (char *)0x0;
  puStack_1a0 = (undefined1 *)0x0;
  lStack_198 = 0;
  uStack_190 = 0x100;
  puStack_88 = &uStack_1b8;
  uStack_80 = 0;
  uStack_78 = 0;
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0x200;
  uStack_50 = 0x144;
  uStack_4c = 0;
  cVar3 = FUN_18063b3c0(&uStack_e8,&puStack_88);
  if (cVar3 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_78);
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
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
      puStack_1e0 = &UNK_1807e7378;
      uStack_1e8 = 0xad5;
      FUN_18057a4b0(0x180879360,4,&UNK_1807cc748,&UNK_1807e8ac8);
    }
  }
  else {
    free(uStack_70);
    __3_YAXPEAX_Z(uStack_78);
    if (lStack_198 - (longlong)puStack_1a0 < 1) {
      FUN_1805fbdb0(&uStack_1b8,1);
    }
    *puStack_1a0 = 0;
    uStack_70 = 0xf;
    uStack_78 = 0;
    puStack_88 = (undefined8 *)((ulonglong)puStack_88 & 0xffffffffffffff00);
    if (*pcStack_1a8 != '\0') {
      lVar12 = -1;
      do {
        lVar12 = lVar12 + 1;
      } while (pcStack_1a8[lVar12] != '\0');
    }
    FUN_180577de0(&puStack_88,pcStack_1a8,lVar12);
    if (param_4 != &puStack_88) {
      if ((undefined8 *)0xf < param_4[3]) {
        __3_YAXPEAX_Z(*param_4);
      }
      param_4[3] = (undefined8 *)0xf;
      param_4[2] = (undefined8 *)0x0;
      *(undefined1 *)param_4 = 0;
      FUN_180581c90(param_4,&puStack_88);
    }
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(puStack_88);
    }
  }
  free(pcStack_1a8);
  __3_YAXPEAX_Z(uStack_1b0);
  FUN_1805fb620(&uStack_e8);
  free(uStack_b8);
  __3_YAXPEAX_Z(uStack_c0);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_208);
  return;
}

