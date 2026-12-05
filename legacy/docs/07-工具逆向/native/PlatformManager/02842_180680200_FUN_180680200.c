
/* WARNING: Removing unreachable block (ram,0x0001806805f0) */
/* WARNING: Removing unreachable block (ram,0x000180680633) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180680200(undefined8 param_1,int param_2,undefined4 param_3,undefined8 **param_4)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  ushort uVar5;
  undefined8 *puVar6;
  undefined4 *puVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined8 uVar10;
  uint uVar11;
  uint uVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  uint uVar15;
  undefined1 auStack_1a8 [32];
  undefined4 uStack_188;
  undefined *puStack_180;
  undefined *puStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
  char *pcStack_158;
  undefined1 *puStack_150;
  longlong lStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  ulonglong uStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_f8;
  ulonglong uStack_f0;
  undefined8 *puStack_e8;
  undefined8 *puStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined4 uStack_a8;
  undefined8 uStack_a0;
  undefined8 *puStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined4 uStack_60;
  undefined1 uStack_5c;
  undefined8 uStack_58;
  undefined8 uStack_50;
  ulonglong uStack_48;
  
  uStack_138 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  uStack_f8 = 0;
  puVar14 = (undefined8 *)0x0;
  uStack_f0 = 0;
  puStack_e8 = (undefined8 *)0x0;
  puStack_e0 = (undefined8 *)0x0;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 0;
  uStack_c0 = 0;
  uStack_b8 = 0;
  uStack_b0 = 0x400;
  uStack_a8 = 0;
  uStack_a0 = 0;
  puVar6 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar13 = puVar14;
  if (puVar6 != (undefined8 *)0x0) {
    *puVar6 = 0;
    puVar6[1] = 0x10000;
    puVar6[2] = 0;
    puVar6[3] = 0;
    puVar6[4] = 0;
    puVar13 = puVar6;
  }
  uStack_f8 = 0;
  uStack_f0 = 0x3000000000000;
  uStack_130 = 0;
  uStack_128 = 0x3000000000000;
  puStack_178 = &UNK_1807d7650;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_e8 = puVar13;
  puStack_e0 = puVar13;
  FUN_180697150(&uStack_130,&puStack_178,0xbf7,puVar13);
  uStack_108 = 0xc05000000000000;
  uVar12 = 0x10;
  uVar15 = 0x10;
  uStack_110 = 0x10;
  puVar7 = (undefined4 *)FUN_1805fdc00(puVar13,0x11);
  uVar3 = _UNK_1807e87f4;
  uVar2 = _UNK_1807e87f0;
  uVar1 = _UNK_1807e87ec;
  uStack_108 = uStack_108 & 0xffff000000000000 | (ulonglong)puVar7;
  *puVar7 = _UNK_1807e87e8;
  puVar7[1] = uVar1;
  puVar7[2] = uVar2;
  puVar7[3] = uVar3;
  *(undefined1 *)(puVar7 + 4) = 0;
  uStack_170 = 0x4050001807e72b0;
  puStack_178 = (undefined *)0xb;
  uVar11 = (uint)uStack_130;
  if ((uStack_130._4_4_ <= (uint)uStack_130) &&
     ((uStack_130._4_4_ == 0 ||
      (uVar15 = (uStack_130._4_4_ + 1 >> 1) + uStack_130._4_4_, uStack_130._4_4_ < uVar15)))) {
    uVar8 = FUN_180697080(puVar13,uStack_128 & 0xffffffffffff,(ulonglong)uStack_130._4_4_ << 5,
                          (ulonglong)uVar15 << 5);
    uStack_128 = uStack_128 & 0xffff000000000000 | uVar8;
    uStack_130 = CONCAT44(uVar15,(uint)uStack_130);
    uVar11 = (uint)uStack_130;
  }
  puVar6 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_128 & 0xffffffffffff));
  *puVar6 = puStack_178;
  puVar6[1] = uStack_170;
  puVar7 = (undefined4 *)((uStack_130 & 0xffffffff) * 0x20 + 0x10 + (uStack_128 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_110;
  puVar7[1] = uStack_110._4_4_;
  puVar7[2] = (undefined4)uStack_108;
  puVar7[3] = uStack_108._4_4_;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_130 = CONCAT44(uStack_130._4_4_,(uint)uStack_130 + 1);
  puStack_178 = &UNK_1807e72c0;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_98 = (undefined8 *)&UNK_1807e71c4;
  uStack_90._0_4_ = 4;
  FUN_180696d80(&uStack_130,&puStack_98,&puStack_178,puVar13);
  puStack_98 = (undefined8 *)&UNK_1807e7128;
  uStack_90 = CONCAT44(uStack_90._4_4_,9);
  FUN_180697150(&uStack_130,&puStack_98,param_3,puVar13);
  uStack_170 = 0x4050001807d7690;
  puStack_178 = (undefined *)0x4;
  uVar11 = (uint)uStack_f8;
  if (uStack_f8._4_4_ <= (uint)uStack_f8) {
    if (uStack_f8._4_4_ == 0) {
      uVar8 = 0x10;
    }
    else {
      uVar15 = (uStack_f8._4_4_ + 1 >> 1) + uStack_f8._4_4_;
      uVar8 = (ulonglong)uVar15;
      if (uVar15 <= uStack_f8._4_4_) goto code_r0x00018068053e;
    }
    uVar9 = FUN_180697080(puVar13,uStack_f0 & 0xffffffffffff,(ulonglong)uStack_f8._4_4_ << 5,
                          uVar8 << 5);
    uStack_f0 = uStack_f0 & 0xffff000000000000 | uVar9;
    uStack_f8 = CONCAT44((int)uVar8,(uint)uStack_f8);
    uVar11 = (uint)uStack_f8;
  }
code_r0x00018068053e:
  puVar6 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_f0 & 0xffffffffffff));
  *puVar6 = puStack_178;
  puVar6[1] = uStack_170;
  puVar7 = (undefined4 *)((uStack_f8 & 0xffffffff) * 0x20 + 0x10 + (uStack_f0 & 0xffffffffffff));
  *puVar7 = (uint)uStack_130;
  puVar7[1] = uStack_130._4_4_;
  puVar7[2] = (undefined4)uStack_128;
  puVar7[3] = uStack_128._4_4_;
  uStack_128 = uStack_128 & 0xffffffffffff;
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  uVar5 = 0xb6;
  if (-1 < param_2) {
    uVar5 = 0x1f6;
  }
  uStack_50 = (ulonglong)uVar5 << 0x30;
  uStack_170 = 0x4050001807e8800;
  puStack_178 = (undefined *)0xb;
  uStack_58 = (longlong)param_2;
  uStack_f8._0_4_ = (uint)uStack_f8 + 1;
  uVar8 = FUN_180697080(puVar13,0,0,0x200);
  uStack_118 = uStack_118 & 0xffff000000000000 | uVar8;
  puVar6 = (undefined8 *)((uStack_120 & 0xffffffff) * 0x20 + (uVar8 & 0xffffffffffff));
  *puVar6 = puStack_178;
  puVar6[1] = uStack_170;
  puVar7 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uVar8 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_58;
  puVar7[1] = uStack_58._4_4_;
  puVar7[2] = (undefined4)uStack_50;
  puVar7[3] = uStack_50._4_4_;
  uStack_50 = uStack_50 & 0xffffffffffff;
  uStack_120 = CONCAT44(0x10,(int)uStack_120 + 1);
  uStack_170 = 0x4050001807dd648;
  puStack_178 = (undefined *)0x4;
  if ((uStack_f8._4_4_ <= (uint)uStack_f8) &&
     ((uStack_f8._4_4_ == 0 ||
      (uVar12 = (uStack_f8._4_4_ + 1 >> 1) + uStack_f8._4_4_, uStack_f8._4_4_ < uVar12)))) {
    uVar8 = FUN_180697080(puVar13,uStack_f0 & 0xffffffffffff,(ulonglong)uStack_f8._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_f0 = uStack_f0 & 0xffff000000000000 | uVar8;
    uStack_f8._4_4_ = uVar12;
  }
  puVar13 = (undefined8 *)((ulonglong)(uint)uStack_f8 * 0x20 + (uStack_f0 & 0xffffffffffff));
  *puVar13 = puStack_178;
  puVar13[1] = uStack_170;
  puVar13 = (undefined8 *)((ulonglong)(uint)uStack_f8 * 0x20 + 0x10 + (uStack_f0 & 0xffffffffffff));
  *puVar13 = uStack_120;
  puVar13[1] = uStack_118;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_f8 = CONCAT44(uStack_f8._4_4_,(uint)uStack_f8 + 1);
  uStack_168 = 0;
  uStack_160 = 0;
  pcStack_158 = (char *)0x0;
  puStack_150 = (undefined1 *)0x0;
  lStack_148 = 0;
  uStack_140 = 0x100;
  puStack_98 = &uStack_168;
  uStack_90 = 0;
  uStack_88 = 0;
  uStack_80 = 0;
  uStack_78 = 0;
  uStack_70 = 0;
  uStack_68 = 0x200;
  uStack_60 = 0x144;
  uStack_5c = 0;
  cVar4 = FUN_18063b3c0(&uStack_f8,&puStack_98);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_88);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar10 = FUN_18057a310();
      puStack_180 = &UNK_1807e7378;
      uStack_188 = 0xa00;
      FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807e8810);
    }
  }
  else {
    free(uStack_80);
    __3_YAXPEAX_Z(uStack_88);
    if (lStack_148 - (longlong)puStack_150 < 1) {
      FUN_1805fbdb0(&uStack_168,1);
    }
    *puStack_150 = 0;
    uStack_80 = 0xf;
    uStack_88 = 0;
    puStack_98 = (undefined8 *)((ulonglong)puStack_98 & 0xffffffffffffff00);
    if (*pcStack_158 != '\0') {
      puVar14 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar14 = (undefined8 *)((longlong)puVar14 + 1);
      } while (pcStack_158[(longlong)puVar14] != '\0');
    }
    FUN_180577de0(&puStack_98,pcStack_158,puVar14);
    if (param_4 != &puStack_98) {
      if ((undefined8 *)0xf < param_4[3]) {
        __3_YAXPEAX_Z(*param_4);
      }
      param_4[3] = (undefined8 *)0xf;
      param_4[2] = (undefined8 *)0x0;
      *(undefined1 *)param_4 = 0;
      FUN_180581c90(param_4,&puStack_98);
    }
    if (0xf < uStack_80) {
      __3_YAXPEAX_Z(puStack_98);
    }
  }
  free(pcStack_158);
  __3_YAXPEAX_Z(uStack_160);
  FUN_1805fb620(&uStack_f8);
  free(uStack_c8);
  __3_YAXPEAX_Z(uStack_d0);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1a8);
  return;
}

