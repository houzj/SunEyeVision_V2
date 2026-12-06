
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18000ac4c(longlong param_1,longlong param_2)

{
  int *piVar1;
  int iVar2;
  longlong lVar3;
  uint uVar4;
  uint uVar5;
  uint uVar6;
  undefined1 *puVar7;
  uint uVar8;
  uint *puVar9;
  uint uVar10;
  uint uVar11;
  uint uVar12;
  uint uVar13;
  uint uVar14;
  uint uVar15;
  uint uVar16;
  uint uStack_178;
  uint uStack_174;
  longlong lStack_170;
  int *piStack_168;
  undefined8 uStack_160;
  undefined8 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined1 auStack_13a [2];
  uint auStack_138 [5];
  int iStack_124;
  int iStack_120;
  int iStack_11c;
  int iStack_118;
  uint auStack_114 [4];
  int iStack_104;
  uint auStack_100 [6];
  int iStack_e8;
  int iStack_e4;
  int iStack_e0;
  int iStack_dc;
  int iStack_d8;
  int iStack_d4;
  int iStack_d0;
  int iStack_cc;
  int iStack_c8;
  int iStack_c4;
  int iStack_c0;
  int iStack_bc;
  int iStack_b8;
  int iStack_b4;
  int iStack_b0;
  int iStack_ac;
  int iStack_a8;
  int iStack_a4;
  int iStack_a0;
  int iStack_9c;
  int iStack_98;
  int iStack_94;
  int iStack_90;
  int iStack_8c;
  int iStack_88;
  int iStack_84;
  int iStack_80;
  int iStack_7c;
  int iStack_78;
  int iStack_74;
  int iStack_70;
  int iStack_6c;
  int iStack_68;
  int iStack_64;
  int iStack_60;
  int iStack_5c;
  int iStack_58;
  int iStack_54;
  int iStack_50;
  int iStack_4c;
  int iStack_48;
  int iStack_44;
  int iStack_40;
  int iStack_3c;
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)&uStack_178;
  uStack_178 = *(uint *)(param_1 + 0x6c);
  uStack_160 = *(undefined8 *)(param_1 + 8);
  uStack_158 = *(undefined8 *)(param_1 + 0x10);
  uStack_150 = *(undefined8 *)(param_1 + 0x18);
  uStack_148 = *(undefined8 *)(param_1 + 0x20);
  piStack_168 = (int *)(param_1 + 8);
  lVar3 = 0x10;
  puVar7 = (undefined1 *)(param_2 + 2);
  do {
    lVar3 = lVar3 + -1;
    *(uint *)(puVar7 + 4 + (longlong)(&stack0xfffffffffffffec2 + -param_2)) =
         CONCAT31(CONCAT21(CONCAT11(puVar7[-2],puVar7[-1]),*puVar7),puVar7[1]);
    puVar7 = puVar7 + 4;
  } while (lVar3 != 0);
  lVar3 = 0x30;
  puVar9 = auStack_100;
  do {
    uVar11 = puVar9[-0xd];
    uVar4 = *puVar9;
    lVar3 = lVar3 + -1;
    puVar9[2] = ((uVar11 >> 0x12 | uVar11 << 0xe) ^ (uVar11 >> 7 | uVar11 << 0x19) ^ uVar11 >> 3) +
                ((uVar4 >> 0x13 | uVar4 << 0xd) ^ (uVar4 >> 0x11 | uVar4 << 0xf) ^ uVar4 >> 10) +
                puVar9[-0xe] + puVar9[-5];
    puVar9 = puVar9 + 1;
  } while (lVar3 != 0);
  uStack_150._4_4_ = (uint)((ulonglong)uStack_150 >> 0x20);
  uStack_160._4_4_ = (uint)((ulonglong)uStack_160 >> 0x20);
  uStack_158._4_4_ = (int)((ulonglong)uStack_158 >> 0x20);
  uStack_148._4_4_ = (int)((ulonglong)uStack_148 >> 0x20);
  uStack_148._4_4_ =
       (uStack_178 ^ 0x7cd33d33) +
       ((uStack_150._4_4_ ^ (uint)uStack_148) & (uint)uStack_150 ^ (uint)uStack_148) +
       auStack_138[0] +
       (((uint)uStack_150 >> 0x19 | (uint)uStack_150 << 7) ^
        ((uint)uStack_150 >> 0xb | (uint)uStack_150 << 0x15) ^
       ((uint)uStack_150 >> 6 | (uint)uStack_150 << 0x1a)) + uStack_148._4_4_;
  uVar11 = uStack_158._4_4_ + uStack_148._4_4_;
  uVar13 = ((uStack_160._4_4_ | (uint)uStack_160) & (uint)uStack_158 |
           uStack_160._4_4_ & (uint)uStack_160) +
           uStack_148._4_4_ +
           (((uint)uStack_160 >> 0x16 | (uint)uStack_160 << 10) ^
            ((uint)uStack_160 >> 0xd | (uint)uStack_160 << 0x13) ^
           ((uint)uStack_160 >> 2 | (uint)uStack_160 << 0x1e));
  iVar2 = (uStack_178 ^ 0x4f6e563a) +
          ((uStack_150._4_4_ ^ (uint)uStack_150) & uVar11 ^ uStack_150._4_4_) + auStack_138[1] +
          ((uVar11 >> 0x19 | uVar11 * 0x80) ^ (uVar11 >> 0xb | uVar11 * 0x200000) ^
          (uVar11 >> 6 | uVar11 * 0x4000000)) + (uint)uStack_148;
  uStack_158._0_4_ = (uint)uStack_158 + iVar2;
  uVar6 = (((uint)uStack_160 | uVar13) & uStack_160._4_4_ | (uint)uStack_160 & uVar13) +
          iVar2 + ((uVar13 >> 0x16 | uVar13 * 0x400) ^ (uVar13 >> 0xd | uVar13 * 0x80000) ^
                  (uVar13 >> 2 | uVar13 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x8b99e964) +
          ((uVar11 ^ (uint)uStack_150) & (uint)uStack_158 ^ (uint)uStack_150) + auStack_138[2] +
          (((uint)uStack_158 >> 0x19 | (uint)uStack_158 * 0x80) ^
           ((uint)uStack_158 >> 0xb | (uint)uStack_158 * 0x200000) ^
          ((uint)uStack_158 >> 6 | (uint)uStack_158 * 0x4000000)) + uStack_150._4_4_;
  uStack_160._4_4_ = uStack_160._4_4_ + iVar2;
  uVar8 = ((uVar6 | uVar13) & (uint)uStack_160 | uVar6 & uVar13) +
          iVar2 + ((uVar6 >> 0x16 | uVar6 * 0x400) ^ (uVar6 >> 0xd | uVar6 * 0x80000) ^
                  (uVar6 >> 2 | uVar6 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xd7ecc90e) +
          ((uVar11 ^ (uint)uStack_158) & uStack_160._4_4_ ^ uVar11) + auStack_138[3] +
          ((uStack_160._4_4_ >> 0x19 | uStack_160._4_4_ * 0x80) ^
           (uStack_160._4_4_ >> 0xb | uStack_160._4_4_ * 0x200000) ^
          (uStack_160._4_4_ >> 6 | uStack_160._4_4_ * 0x4000000)) + (uint)uStack_150;
  uStack_160._0_4_ = (uint)uStack_160 + iVar2;
  uVar10 = ((uVar8 | uVar6) & uVar13 | uVar8 & uVar6) +
           iVar2 + ((uVar8 >> 0x16 | uVar8 * 0x400) ^ (uVar8 >> 0xd | uVar8 * 0x80000) ^
                   (uVar8 >> 2 | uVar8 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x70fd0f0) +
          (((uint)uStack_158 ^ uStack_160._4_4_) & (uint)uStack_160 ^ (uint)uStack_158) +
          auStack_138[4] +
          (((uint)uStack_160 >> 0x19 | (uint)uStack_160 * 0x80) ^
           ((uint)uStack_160 >> 0xb | (uint)uStack_160 * 0x200000) ^
          ((uint)uStack_160 >> 6 | (uint)uStack_160 * 0x4000000)) + uVar11;
  uVar13 = uVar13 + iVar2;
  uVar12 = ((uVar8 | uVar10) & uVar6 | uVar8 & uVar10) +
           iVar2 + ((uVar10 >> 0x16 | uVar10 * 0x400) ^ (uVar10 >> 0xd | uVar10 * 0x80000) ^
                   (uVar10 >> 2 | uVar10 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x67a8035a) +
          ((uStack_160._4_4_ ^ (uint)uStack_160) & uVar13 ^ uStack_160._4_4_) + iStack_124 +
          ((uVar13 >> 0x19 | uVar13 * 0x80) ^ (uVar13 >> 0xb | uVar13 * 0x200000) ^
          (uVar13 >> 6 | uVar13 * 0x4000000)) + (uint)uStack_158;
  uVar6 = uVar6 + iVar2;
  uVar11 = ((uVar12 | uVar10) & uVar8 | uVar12 & uVar10) +
           iVar2 + ((uVar12 >> 0x16 | uVar12 * 0x400) ^ (uVar12 >> 0xd | uVar12 * 0x80000) ^
                   (uVar12 >> 2 | uVar12 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xac66900f) +
          (((uint)uStack_160 ^ uVar13) & uVar6 ^ (uint)uStack_160) + iStack_120 +
          ((uVar6 >> 0x19 | uVar6 * 0x80) ^ (uVar6 >> 0xb | uVar6 * 0x200000) ^
          (uVar6 >> 6 | uVar6 * 0x4000000)) + uStack_160._4_4_;
  uVar8 = uVar8 + iVar2;
  uVar5 = ((uVar12 | uVar11) & uVar10 | uVar12 & uVar11) +
          iVar2 + ((uVar11 >> 0x16 | uVar11 * 0x400) ^ (uVar11 >> 0xd | uVar11 * 0x80000) ^
                  (uVar11 >> 2 | uVar11 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x95454c7e) +
          ((uVar6 ^ uVar13) & uVar8 ^ uVar13) + iStack_11c +
          ((uVar8 >> 0x19 | uVar8 * 0x80) ^ (uVar8 >> 0xb | uVar8 * 0x200000) ^
          (uVar8 >> 6 | uVar8 * 0x4000000)) + (uint)uStack_160;
  uVar10 = uVar10 + iVar2;
  uVar4 = ((uVar11 | uVar5) & uVar12 | uVar11 & uVar5) +
          iVar2 + ((uVar5 >> 0x16 | uVar5 * 0x400) ^ (uVar5 >> 0xd | uVar5 * 0x80000) ^
                  (uVar5 >> 2 | uVar5 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xe65eb833) +
          ((uVar8 ^ uVar6) & uVar10 ^ uVar6) + iStack_118 +
          ((uVar10 >> 0x19 | uVar10 * 0x80) ^ (uVar10 >> 0xb | uVar10 * 0x200000) ^
          (uVar10 >> 6 | uVar10 * 0x4000000)) + uVar13;
  uVar12 = uVar12 + iVar2;
  uVar13 = ((uVar5 | uVar4) & uVar11 | uVar5 & uVar4) +
           iVar2 + ((uVar4 >> 0x16 | uVar4 * 0x400) ^ (uVar4 >> 0xd | uVar4 * 0x80000) ^
                   (uVar4 >> 2 | uVar4 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x2cda49aa) +
          ((uVar8 ^ uVar10) & uVar12 ^ uVar8) + auStack_114[0] +
          ((uVar12 >> 0x19 | uVar12 * 0x80) ^ (uVar12 >> 0xb | uVar12 * 0x200000) ^
          (uVar12 >> 6 | uVar12 * 0x4000000)) + uVar6;
  uVar11 = uVar11 + iVar2;
  uVar6 = ((uVar4 | uVar13) & uVar5 | uVar4 & uVar13) +
          iVar2 + ((uVar13 >> 0x16 | uVar13 * 0x400) ^ (uVar13 >> 0xd | uVar13 * 0x80000) ^
                  (uVar13 >> 2 | uVar13 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x1a689715) +
          ((uVar12 ^ uVar10) & uVar11 ^ uVar10) + auStack_114[1] +
          ((uVar11 >> 0x19 | uVar11 * 0x80) ^ (uVar11 >> 0xb | uVar11 * 0x200000) ^
          (uVar11 >> 6 | uVar11 * 0x4000000)) + uVar8;
  uVar5 = uVar5 + iVar2;
  uVar8 = ((uVar6 | uVar13) & uVar4 | uVar6 & uVar13) +
          iVar2 + ((uVar6 >> 0x16 | uVar6 * 0x400) ^ (uVar6 >> 0xd | uVar6 * 0x80000) ^
                  (uVar6 >> 2 | uVar6 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x6b556f68) +
          ((uVar12 ^ uVar11) & uVar5 ^ uVar12) + auStack_114[2] +
          ((uVar5 >> 0x19 | uVar5 * 0x80) ^ (uVar5 >> 0xb | uVar5 * 0x200000) ^
          (uVar5 >> 6 | uVar5 * 0x4000000)) + uVar10;
  uVar4 = uVar4 + iVar2;
  uVar10 = ((uVar8 | uVar6) & uVar13 | uVar8 & uVar6) +
           iVar2 + ((uVar8 >> 0x16 | uVar8 * 0x400) ^ (uVar8 >> 0xd | uVar8 * 0x80000) ^
                   (uVar8 >> 2 | uVar8 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x4ce74fdf) +
          ((uVar11 ^ uVar5) & uVar4 ^ uVar11) + auStack_114[3] +
          ((uVar4 >> 0x19 | uVar4 * 0x80) ^ (uVar4 >> 0xb | uVar4 * 0x200000) ^
          (uVar4 >> 6 | uVar4 * 0x4000000)) + uVar12;
  uVar13 = uVar13 + iVar2;
  uVar12 = ((uVar8 | uVar10) & uVar6 | uVar8 & uVar10) +
           iVar2 + ((uVar10 >> 0x16 | uVar10 * 0x400) ^ (uVar10 >> 0xd | uVar10 * 0x80000) ^
                   (uVar10 >> 2 | uVar10 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xbe87a355) +
          ((uVar5 ^ uVar4) & uVar13 ^ uVar5) + iStack_104 +
          ((uVar13 >> 0x19 | uVar13 * 0x80) ^ (uVar13 >> 0xb | uVar13 * 0x200000) ^
          (uVar13 >> 6 | uVar13 * 0x4000000)) + uVar11;
  uVar6 = uVar6 + iVar2;
  uVar11 = ((uVar12 | uVar10) & uVar8 | uVar12 & uVar10) +
           iVar2 + ((uVar12 >> 0x16 | uVar12 * 0x400) ^ (uVar12 >> 0xd | uVar12 * 0x80000) ^
                   (uVar12 >> 2 | uVar12 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xa585140c) +
          ((uVar4 ^ uVar13) & uVar6 ^ uVar4) + auStack_100[0] +
          ((uVar6 >> 0x19 | uVar6 * 0x80) ^ (uVar6 >> 0xb | uVar6 * 0x200000) ^
          (uVar6 >> 6 | uVar6 * 0x4000000)) + uVar5;
  uVar8 = uVar8 + iVar2;
  uVar5 = ((uVar12 | uVar11) & uVar10 | uVar12 & uVar11) +
          iVar2 + ((uVar11 >> 0x16 | uVar11 * 0x400) ^ (uVar11 >> 0xd | uVar11 * 0x80000) ^
                  (uVar11 >> 2 | uVar11 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xffc2e3df) +
          ((uVar6 ^ uVar13) & uVar8 ^ uVar13) + auStack_100[1] +
          ((uVar8 >> 0x19 | uVar8 * 0x80) ^ (uVar8 >> 0xb | uVar8 * 0x200000) ^
          (uVar8 >> 6 | uVar8 * 0x4000000)) + uVar4;
  uVar10 = uVar10 + iVar2;
  uVar4 = ((uVar11 | uVar5) & uVar12 | uVar11 & uVar5) +
          iVar2 + ((uVar5 >> 0x16 | uVar5 * 0x400) ^ (uVar5 >> 0xd | uVar5 * 0x80000) ^
                  (uVar5 >> 2 | uVar5 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xdac27b6a) +
          ((uVar8 ^ uVar6) & uVar10 ^ uVar6) + auStack_100[2] +
          ((uVar10 >> 0x19 | uVar10 * 0x80) ^ (uVar10 >> 0xb | uVar10 * 0x200000) ^
          (uVar10 >> 6 | uVar10 * 0x4000000)) + uVar13;
  uVar12 = uVar12 + iVar2;
  uVar13 = ((uVar5 | uVar4) & uVar11 | uVar5 & uVar4) +
           iVar2 + ((uVar4 >> 0x16 | uVar4 * 0x400) ^ (uVar4 >> 0xd | uVar4 * 0x80000) ^
                   (uVar4 >> 2 | uVar4 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xd1e7552d) +
          ((uVar8 ^ uVar10) & uVar12 ^ uVar8) + auStack_100[3] +
          ((uVar12 >> 0x19 | uVar12 * 0x80) ^ (uVar12 >> 0xb | uVar12 * 0x200000) ^
          (uVar12 >> 6 | uVar12 * 0x4000000)) + uVar6;
  uVar11 = uVar11 + iVar2;
  uVar6 = ((uVar4 | uVar13) & uVar5 | uVar4 & uVar13) +
          iVar2 + ((uVar13 >> 0x16 | uVar13 * 0x400) ^ (uVar13 >> 0xd | uVar13 * 0x80000) ^
                  (uVar13 >> 2 | uVar13 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x31988f6d) +
          ((uVar12 ^ uVar10) & uVar11 ^ uVar10) + auStack_100[4] +
          ((uVar11 >> 0x19 | uVar11 * 0x80) ^ (uVar11 >> 0xb | uVar11 * 0x200000) ^
          (uVar11 >> 6 | uVar11 * 0x4000000)) + uVar8;
  uVar5 = uVar5 + iVar2;
  uVar8 = ((uVar6 | uVar13) & uVar4 | uVar6 & uVar13) +
          iVar2 + ((uVar6 >> 0x16 | uVar6 * 0x400) ^ (uVar6 >> 0xd | uVar6 * 0x80000) ^
                  (uVar6 >> 2 | uVar6 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x1a55b367) +
          ((uVar12 ^ uVar11) & uVar5 ^ uVar12) + auStack_100[5] +
          ((uVar5 >> 0x19 | uVar5 * 0x80) ^ (uVar5 >> 0xb | uVar5 * 0x200000) ^
          (uVar5 >> 6 | uVar5 * 0x4000000)) + uVar10;
  uVar4 = uVar4 + iVar2;
  uVar10 = ((uVar8 | uVar6) & uVar13 | uVar8 & uVar6) +
           iVar2 + ((uVar8 >> 0x16 | uVar8 * 0x400) ^ (uVar8 >> 0xd | uVar8 * 0x80000) ^
                   (uVar8 >> 2 | uVar8 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x13b03ec4) +
          ((uVar11 ^ uVar5) & uVar4 ^ uVar11) + iStack_e8 +
          ((uVar4 >> 0x19 | uVar4 * 0x80) ^ (uVar4 >> 0xb | uVar4 * 0x200000) ^
          (uVar4 >> 6 | uVar4 * 0x4000000)) + uVar12;
  uVar13 = uVar13 + iVar2;
  uVar12 = ((uVar8 | uVar10) & uVar6 | uVar8 & uVar10) +
           iVar2 + ((uVar10 >> 0x16 | uVar10 * 0x400) ^ (uVar10 >> 0xd | uVar10 * 0x80000) ^
                   (uVar10 >> 2 | uVar10 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x742d9601) +
          ((uVar5 ^ uVar4) & uVar13 ^ uVar5) + iStack_e4 +
          ((uVar13 >> 0x19 | uVar13 * 0x80) ^ (uVar13 >> 0xb | uVar13 * 0x200000) ^
          (uVar13 >> 6 | uVar13 * 0x4000000)) + uVar11;
  uVar6 = uVar6 + iVar2;
  uVar11 = ((uVar12 | uVar10) & uVar8 | uVar12 & uVar10) +
           iVar2 + ((uVar12 >> 0x16 | uVar12 * 0x400) ^ (uVar12 >> 0xd | uVar12 * 0x80000) ^
                   (uVar12 >> 2 | uVar12 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x62e9bb77) +
          ((uVar4 ^ uVar13) & uVar6 ^ uVar4) + iStack_e0 +
          ((uVar6 >> 0x19 | uVar6 * 0x80) ^ (uVar6 >> 0xb | uVar6 * 0x200000) ^
          (uVar6 >> 6 | uVar6 * 0x4000000)) + uVar5;
  uVar8 = uVar8 + iVar2;
  uVar5 = ((uVar12 | uVar11) & uVar10 | uVar12 & uVar11) +
          iVar2 + ((uVar11 >> 0x16 | uVar11 * 0x400) ^ (uVar11 >> 0xd | uVar11 * 0x80000) ^
                  (uVar11 >> 2 | uVar11 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x48a09a71) +
          ((uVar6 ^ uVar13) & uVar8 ^ uVar13) + iStack_dc +
          ((uVar8 >> 0x19 | uVar8 * 0x80) ^ (uVar8 >> 0xb | uVar8 * 0x200000) ^
          (uVar8 >> 6 | uVar8 * 0x4000000)) + uVar4;
  uVar10 = uVar10 + iVar2;
  uVar4 = ((uVar11 | uVar5) & uVar12 | uVar11 & uVar5) +
          iVar2 + ((uVar5 >> 0x16 | uVar5 * 0x400) ^ (uVar5 >> 0xd | uVar5 * 0x80000) ^
                  (uVar5 >> 2 | uVar5 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xa66743f9) +
          ((uVar8 ^ uVar6) & uVar10 ^ uVar6) + iStack_d8 +
          ((uVar10 >> 0x19 | uVar10 * 0x80) ^ (uVar10 >> 0xb | uVar10 * 0x200000) ^
          (uVar10 >> 6 | uVar10 * 0x4000000)) + uVar13;
  uVar12 = uVar12 + iVar2;
  uVar13 = ((uVar5 | uVar4) & uVar11 | uVar5 & uVar4) +
           iVar2 + ((uVar4 >> 0x16 | uVar4 * 0x400) ^ (uVar4 >> 0xd | uVar4 * 0x80000) ^
                   (uVar4 >> 2 | uVar4 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x9668d4c6) +
          ((uVar8 ^ uVar10) & uVar12 ^ uVar8) + iStack_d4 +
          ((uVar12 >> 0x19 | uVar12 * 0x80) ^ (uVar12 >> 0xb | uVar12 * 0x200000) ^
          (uVar12 >> 6 | uVar12 * 0x4000000)) + uVar6;
  uVar11 = uVar11 + iVar2;
  uVar6 = ((uVar4 | uVar13) & uVar5 | uVar4 & uVar13) +
          iVar2 + ((uVar13 >> 0x16 | uVar13 * 0x400) ^ (uVar13 >> 0xd | uVar13 * 0x80000) ^
                  (uVar13 >> 2 | uVar13 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x8e5a3563) +
          ((uVar12 ^ uVar10) & uVar11 ^ uVar10) + iStack_d0 +
          ((uVar11 >> 0x19 | uVar11 * 0x80) ^ (uVar11 >> 0xb | uVar11 * 0x200000) ^
          (uVar11 >> 6 | uVar11 * 0x4000000)) + uVar8;
  uVar5 = uVar5 + iVar2;
  uVar8 = ((uVar6 | uVar13) & uVar4 | uVar6 & uVar13) +
          iVar2 + ((uVar6 >> 0x16 | uVar6 * 0x400) ^ (uVar6 >> 0xd | uVar6 * 0x80000) ^
                  (uVar6 >> 2 | uVar6 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x81006d6c) +
          ((uVar12 ^ uVar11) & uVar5 ^ uVar12) + iStack_cc +
          ((uVar5 >> 0x19 | uVar5 * 0x80) ^ (uVar5 >> 0xb | uVar5 * 0x200000) ^
          (uVar5 >> 6 | uVar5 * 0x4000000)) + uVar10;
  uVar4 = uVar4 + iVar2;
  uVar10 = ((uVar8 | uVar6) & uVar13 | uVar8 & uVar6) +
           iVar2 + ((uVar8 >> 0x16 | uVar8 * 0x400) ^ (uVar8 >> 0xd | uVar8 * 0x80000) ^
                   (uVar8 >> 2 | uVar8 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xf8b91958) +
          ((uVar11 ^ uVar5) & uVar4 ^ uVar11) + iStack_c8 +
          ((uVar4 >> 0x19 | uVar4 * 0x80) ^ (uVar4 >> 0xb | uVar4 * 0x200000) ^
          (uVar4 >> 6 | uVar4 * 0x4000000)) + uVar12;
  uVar13 = uVar13 + iVar2;
  uVar12 = ((uVar8 | uVar10) & uVar6 | uVar8 & uVar10) +
           iVar2 + ((uVar10 >> 0x16 | uVar10 * 0x400) ^ (uVar10 >> 0xd | uVar10 * 0x80000) ^
                   (uVar10 >> 2 | uVar10 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xebfe83ec) +
          ((uVar5 ^ uVar4) & uVar13 ^ uVar5) + iStack_c4 +
          ((uVar13 >> 0x19 | uVar13 * 0x80) ^ (uVar13 >> 0xb | uVar13 * 0x200000) ^
          (uVar13 >> 6 | uVar13 * 0x4000000)) + uVar11;
  uVar6 = uVar6 + iVar2;
  uVar11 = ((uVar12 | uVar10) & uVar8 | uVar12 & uVar10) +
           iVar2 + ((uVar12 >> 0x16 | uVar12 * 0x400) ^ (uVar12 >> 0xd | uVar12 * 0x80000) ^
                   (uVar12 >> 2 | uVar12 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x389371fa) +
          ((uVar4 ^ uVar13) & uVar6 ^ uVar4) + iStack_c0 +
          ((uVar6 >> 0x19 | uVar6 * 0x80) ^ (uVar6 >> 0xb | uVar6 * 0x200000) ^
          (uVar6 >> 6 | uVar6 * 0x4000000)) + uVar5;
  uVar8 = uVar8 + iVar2;
  uVar5 = ((uVar12 | uVar11) & uVar10 | uVar12 & uVar11) +
          iVar2 + ((uVar11 >> 0x16 | uVar11 * 0x400) ^ (uVar11 >> 0xd | uVar11 * 0x80000) ^
                  (uVar11 >> 2 | uVar11 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x2a703bcc) +
          ((uVar6 ^ uVar13) & uVar8 ^ uVar13) + iStack_bc +
          ((uVar8 >> 0x19 | uVar8 * 0x80) ^ (uVar8 >> 0xb | uVar8 * 0x200000) ^
          (uVar8 >> 6 | uVar8 * 0x4000000)) + uVar4;
  uVar10 = uVar10 + iVar2;
  uVar4 = ((uVar11 | uVar5) & uVar12 | uVar11 & uVar5) +
          iVar2 + ((uVar5 >> 0x16 | uVar5 * 0x400) ^ (uVar5 >> 0xd | uVar5 * 0x80000) ^
                  (uVar5 >> 2 | uVar5 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x19ee182e) +
          ((uVar8 ^ uVar6) & uVar10 ^ uVar6) + iStack_b8 +
          ((uVar10 >> 0x19 | uVar10 * 0x80) ^ (uVar10 >> 0xb | uVar10 * 0x200000) ^
          (uVar10 >> 6 | uVar10 * 0x4000000)) + uVar13;
  uVar12 = uVar12 + iVar2;
  uVar13 = ((uVar5 | uVar4) & uVar11 | uVar5 & uVar4) +
           iVar2 + ((uVar4 >> 0x16 | uVar4 * 0x400) ^ (uVar4 >> 0xd | uVar4 * 0x80000) ^
                   (uVar4 >> 2 | uVar4 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x10423393) +
          ((uVar8 ^ uVar10) & uVar12 ^ uVar8) + iStack_b4 +
          ((uVar12 >> 0x19 | uVar12 * 0x80) ^ (uVar12 >> 0xb | uVar12 * 0x200000) ^
          (uVar12 >> 6 | uVar12 * 0x4000000)) + uVar6;
  uVar11 = uVar11 + iVar2;
  uVar6 = ((uVar4 | uVar13) & uVar5 | uVar4 & uVar13) +
          iVar2 + ((uVar13 >> 0x16 | uVar13 * 0x400) ^ (uVar13 >> 0xd | uVar13 * 0x80000) ^
                  (uVar13 >> 2 | uVar13 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x73757f57) +
          ((uVar12 ^ uVar10) & uVar11 ^ uVar10) + iStack_b0 +
          ((uVar11 >> 0x19 | uVar11 * 0x80) ^ (uVar11 >> 0xb | uVar11 * 0x200000) ^
          (uVar11 >> 6 | uVar11 * 0x4000000)) + uVar8;
  uVar5 = uVar5 + iVar2;
  uVar8 = ((uVar6 | uVar13) & uVar4 | uVar6 & uVar13) +
          iVar2 + ((uVar6 >> 0x16 | uVar6 * 0x400) ^ (uVar6 >> 0xd | uVar6 * 0x80000) ^
                  (uVar6 >> 2 | uVar6 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x6d611fb8) +
          ((uVar12 ^ uVar11) & uVar5 ^ uVar12) + iStack_ac +
          ((uVar5 >> 0x19 | uVar5 * 0x80) ^ (uVar5 >> 0xb | uVar5 * 0x200000) ^
          (uVar5 >> 6 | uVar5 * 0x4000000)) + uVar10;
  uVar4 = uVar4 + iVar2;
  uVar10 = ((uVar8 | uVar6) & uVar13 | uVar8 & uVar6) +
           iVar2 + ((uVar8 >> 0x16 | uVar8 * 0x400) ^ (uVar8 >> 0xd | uVar8 * 0x80000) ^
                   (uVar8 >> 2 | uVar8 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x5b5361ff) +
          ((uVar11 ^ uVar5) & uVar4 ^ uVar11) + iStack_a8 +
          ((uVar4 >> 0x19 | uVar4 * 0x80) ^ (uVar4 >> 0xb | uVar4 * 0x200000) ^
          (uVar4 >> 6 | uVar4 * 0x4000000)) + uVar12;
  uVar13 = uVar13 + iVar2;
  uVar12 = ((uVar8 | uVar10) & uVar6 | uVar8 & uVar10) +
           iVar2 + ((uVar10 >> 0x16 | uVar10 * 0x400) ^ (uVar10 >> 0xd | uVar10 * 0x80000) ^
                   (uVar10 >> 2 | uVar10 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x48331810) +
          ((uVar5 ^ uVar4) & uVar13 ^ uVar5) + iStack_a4 +
          ((uVar13 >> 0x19 | uVar13 * 0x80) ^ (uVar13 >> 0xb | uVar13 * 0x200000) ^
          (uVar13 >> 6 | uVar13 * 0x4000000)) + uVar11;
  uVar6 = uVar6 + iVar2;
  uVar11 = ((uVar12 | uVar10) & uVar8 | uVar12 & uVar10) +
           iVar2 + ((uVar12 >> 0x16 | uVar12 * 0x400) ^ (uVar12 >> 0xd | uVar12 * 0x80000) ^
                   (uVar12 >> 2 | uVar12 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xbf9bdb85) +
          ((uVar4 ^ uVar13) & uVar6 ^ uVar4) + iStack_a0 +
          ((uVar6 >> 0x19 | uVar6 * 0x80) ^ (uVar6 >> 0xb | uVar6 * 0x200000) ^
          (uVar6 >> 6 | uVar6 * 0x4000000)) + uVar5;
  uVar8 = uVar8 + iVar2;
  uVar5 = ((uVar12 | uVar11) & uVar10 | uVar12 & uVar11) +
          iVar2 + ((uVar11 >> 0x16 | uVar11 * 0x400) ^ (uVar11 >> 0xd | uVar11 * 0x80000) ^
                  (uVar11 >> 2 | uVar11 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xac2b3e2e) +
          ((uVar6 ^ uVar13) & uVar8 ^ uVar13) + iStack_9c +
          ((uVar8 >> 0x19 | uVar8 * 0x80) ^ (uVar8 >> 0xb | uVar8 * 0x200000) ^
          (uVar8 >> 6 | uVar8 * 0x4000000)) + uVar4;
  uVar10 = uVar10 + iVar2;
  uVar4 = ((uVar11 | uVar5) & uVar12 | uVar11 & uVar5) +
          iVar2 + ((uVar5 >> 0x16 | uVar5 * 0x400) ^ (uVar5 >> 0xd | uVar5 * 0x80000) ^
                  (uVar5 >> 2 | uVar5 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x9ce6fa0a) +
          ((uVar8 ^ uVar6) & uVar10 ^ uVar6) + iStack_98 +
          ((uVar10 >> 0x19 | uVar10 * 0x80) ^ (uVar10 >> 0xb | uVar10 * 0x200000) ^
          (uVar10 >> 6 | uVar10 * 0x4000000)) + uVar13;
  uVar12 = uVar12 + iVar2;
  uVar13 = ((uVar5 | uVar4) & uVar11 | uVar5 & uVar4) +
           iVar2 + ((uVar4 >> 0x16 | uVar4 * 0x400) ^ (uVar4 >> 0xd | uVar4 * 0x80000) ^
                   (uVar4 >> 2 | uVar4 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x964374e0) +
          ((uVar8 ^ uVar10) & uVar12 ^ uVar8) + iStack_94 +
          ((uVar12 >> 0x19 | uVar12 * 0x80) ^ (uVar12 >> 0xb | uVar12 * 0x200000) ^
          (uVar12 >> 6 | uVar12 * 0x4000000)) + uVar6;
  uVar11 = uVar11 + iVar2;
  uVar6 = ((uVar4 | uVar13) & uVar5 | uVar4 & uVar13) +
          iVar2 + ((uVar13 >> 0x16 | uVar13 * 0x400) ^ (uVar13 >> 0xd | uVar13 * 0x80000) ^
                  (uVar13 >> 2 | uVar13 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xfc1299db) +
          ((uVar12 ^ uVar10) & uVar11 ^ uVar10) + iStack_90 +
          ((uVar11 >> 0x19 | uVar11 * 0x80) ^ (uVar11 >> 0xb | uVar11 * 0x200000) ^
          (uVar11 >> 6 | uVar11 * 0x4000000)) + uVar8;
  uVar5 = uVar5 + iVar2;
  uVar8 = ((uVar6 | uVar13) & uVar4 | uVar6 & uVar13) +
          iVar2 + ((uVar6 >> 0x16 | uVar6 * 0x400) ^ (uVar6 >> 0xd | uVar6 * 0x80000) ^
                  (uVar6 >> 2 | uVar6 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xf9354308) +
          ((uVar12 ^ uVar11) & uVar5 ^ uVar12) + iStack_8c +
          ((uVar5 >> 0x19 | uVar5 * 0x80) ^ (uVar5 >> 0xb | uVar5 * 0x200000) ^
          (uVar5 >> 6 | uVar5 * 0x4000000)) + uVar10;
  uVar4 = uVar4 + iVar2;
  uVar10 = ((uVar8 | uVar6) & uVar13 | uVar8 & uVar6) +
           iVar2 + ((uVar8 >> 0x16 | uVar8 * 0x400) ^ (uVar8 >> 0xd | uVar8 * 0x80000) ^
                   (uVar8 >> 2 | uVar8 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xefcbfab2) +
          ((uVar11 ^ uVar5) & uVar4 ^ uVar11) + iStack_88 +
          ((uVar4 >> 0x19 | uVar4 * 0x80) ^ (uVar4 >> 0xb | uVar4 * 0x200000) ^
          (uVar4 >> 6 | uVar4 * 0x4000000)) + uVar12;
  uVar13 = uVar13 + iVar2;
  uVar12 = ((uVar8 | uVar10) & uVar6 | uVar8 & uVar10) +
           iVar2 + ((uVar10 >> 0x16 | uVar10 * 0x400) ^ (uVar10 >> 0xd | uVar10 * 0x80000) ^
                   (uVar10 >> 2 | uVar10 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xe8c0148f) +
          ((uVar5 ^ uVar4) & uVar13 ^ uVar5) + iStack_84 +
          ((uVar13 >> 0x19 | uVar13 * 0x80) ^ (uVar13 >> 0xb | uVar13 * 0x200000) ^
          (uVar13 >> 6 | uVar13 * 0x4000000)) + uVar11;
  uVar6 = uVar6 + iVar2;
  uVar11 = ((uVar12 | uVar10) & uVar8 | uVar12 & uVar10) +
           iVar2 + ((uVar12 >> 0x16 | uVar12 * 0x400) ^ (uVar12 >> 0xd | uVar12 * 0x80000) ^
                   (uVar12 >> 2 | uVar12 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xca57272e) +
          ((uVar4 ^ uVar13) & uVar6 ^ uVar4) + iStack_80 +
          ((uVar6 >> 0x19 | uVar6 * 0x80) ^ (uVar6 >> 0xb | uVar6 * 0x200000) ^
          (uVar6 >> 6 | uVar6 * 0x4000000)) + uVar5;
  uVar8 = uVar8 + iVar2;
  uVar5 = ((uVar12 | uVar11) & uVar10 | uVar12 & uVar11) +
          iVar2 + ((uVar11 >> 0x16 | uVar11 * 0x400) ^ (uVar11 >> 0xd | uVar11 * 0x80000) ^
                  (uVar11 >> 2 | uVar11 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x2e33b2db) +
          ((uVar6 ^ uVar13) & uVar8 ^ uVar13) + iStack_7c +
          ((uVar8 >> 0x19 | uVar8 * 0x80) ^ (uVar8 >> 0xb | uVar8 * 0x200000) ^
          (uVar8 >> 6 | uVar8 * 0x4000000)) + uVar4;
  uVar10 = uVar10 + iVar2;
  uVar4 = ((uVar11 | uVar5) & uVar12 | uVar11 & uVar5) +
          iVar2 + ((uVar5 >> 0x16 | uVar5 * 0x400) ^ (uVar5 >> 0xd | uVar5 * 0x80000) ^
                  (uVar5 >> 2 | uVar5 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x27fdd3bd) +
          ((uVar8 ^ uVar6) & uVar10 ^ uVar6) + iStack_78 +
          ((uVar10 >> 0x19 | uVar10 * 0x80) ^ (uVar10 >> 0xb | uVar10 * 0x200000) ^
          (uVar10 >> 6 | uVar10 * 0x4000000)) + uVar13;
  uVar12 = uVar12 + iVar2;
  uVar13 = ((uVar5 | uVar4) & uVar11 | uVar5 & uVar4) +
           iVar2 + ((uVar4 >> 0x16 | uVar4 * 0x400) ^ (uVar4 >> 0xd | uVar4 * 0x80000) ^
                   (uVar4 >> 2 | uVar4 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x206e7ea3) +
          ((uVar8 ^ uVar10) & uVar12 ^ uVar8) + iStack_74 +
          ((uVar12 >> 0x19 | uVar12 * 0x80) ^ (uVar12 >> 0xb | uVar12 * 0x200000) ^
          (uVar12 >> 6 | uVar12 * 0x4000000)) + uVar6;
  uVar11 = uVar11 + iVar2;
  uVar6 = ((uVar4 | uVar13) & uVar5 | uVar4 & uVar13) +
          iVar2 + ((uVar13 >> 0x16 | uVar13 * 0x400) ^ (uVar13 >> 0xd | uVar13 * 0x80000) ^
                  (uVar13 >> 2 | uVar13 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x191165e7) +
          ((uVar12 ^ uVar10) & uVar11 ^ uVar10) + iStack_70 +
          ((uVar11 >> 0x19 | uVar11 * 0x80) ^ (uVar11 >> 0xb | uVar11 * 0x200000) ^
          (uVar11 >> 6 | uVar11 * 0x4000000)) + uVar8;
  uVar5 = uVar5 + iVar2;
  uVar8 = ((uVar6 | uVar13) & uVar4 | uVar6 & uVar13) +
          iVar2 + ((uVar6 >> 0x16 | uVar6 * 0x400) ^ (uVar6 >> 0xd | uVar6 * 0x80000) ^
                  (uVar6 >> 2 | uVar6 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xae9ae1e) +
          ((uVar12 ^ uVar11) & uVar5 ^ uVar12) + iStack_6c +
          ((uVar5 >> 0x19 | uVar5 * 0x80) ^ (uVar5 >> 0xb | uVar5 * 0x200000) ^
          (uVar5 >> 6 | uVar5 * 0x4000000)) + uVar10;
  uVar4 = uVar4 + iVar2;
  uVar10 = ((uVar8 | uVar6) & uVar13 | uVar8 & uVar6) +
           iVar2 + ((uVar8 >> 0x16 | uVar8 * 0x400) ^ (uVar8 >> 0xd | uVar8 * 0x80000) ^
                   (uVar8 >> 2 | uVar8 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x7451e18) +
          ((uVar11 ^ uVar5) & uVar4 ^ uVar11) + iStack_68 +
          ((uVar4 >> 0x19 | uVar4 * 0x80) ^ (uVar4 >> 0xb | uVar4 * 0x200000) ^
          (uVar4 >> 6 | uVar4 * 0x4000000)) + uVar12;
  uVar13 = uVar13 + iVar2;
  uVar14 = ((uVar8 | uVar10) & uVar6 | uVar8 & uVar10) +
           iVar2 + ((uVar10 >> 0x16 | uVar10 * 0x400) ^ (uVar10 >> 0xd | uVar10 * 0x80000) ^
                   (uVar10 >> 2 | uVar10 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x7081b8e1) +
          ((uVar5 ^ uVar4) & uVar13 ^ uVar5) + iStack_64 +
          ((uVar13 >> 0x19 | uVar13 * 0x80) ^ (uVar13 >> 0xb | uVar13 * 0x200000) ^
          (uVar13 >> 6 | uVar13 * 0x4000000)) + uVar11;
  uVar6 = uVar6 + iVar2;
  uVar15 = ((uVar14 | uVar10) & uVar8 | uVar14 & uVar10) +
           iVar2 + ((uVar14 >> 0x16 | uVar14 * 0x400) ^ (uVar14 >> 0xd | uVar14 * 0x80000) ^
                   (uVar14 >> 2 | uVar14 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x65c5d8e4) +
          ((uVar4 ^ uVar13) & uVar6 ^ uVar4) + iStack_60 +
          ((uVar6 >> 0x19 | uVar6 * 0x80) ^ (uVar6 >> 0xb | uVar6 * 0x200000) ^
          (uVar6 >> 6 | uVar6 * 0x4000000)) + uVar5;
  uVar8 = uVar8 + iVar2;
  uVar16 = ((uVar14 | uVar15) & uVar10 | uVar14 & uVar15) +
           iVar2 + ((uVar15 >> 0x16 | uVar15 * 0x400) ^ (uVar15 >> 0xd | uVar15 * 0x80000) ^
                   (uVar15 >> 2 | uVar15 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x56777d58) +
          ((uVar6 ^ uVar13) & uVar8 ^ uVar13) + iStack_5c +
          ((uVar8 >> 0x19 | uVar8 * 0x80) ^ (uVar8 >> 0xb | uVar8 * 0x200000) ^
          (uVar8 >> 6 | uVar8 * 0x4000000)) + uVar4;
  uVar10 = uVar10 + iVar2;
  uStack_174 = ((uVar15 | uVar16) & uVar14 | uVar15 & uVar16) +
               iVar2 + ((uVar16 >> 0x16 | uVar16 * 0x400) ^ (uVar16 >> 0xd | uVar16 * 0x80000) ^
                       (uVar16 >> 2 | uVar16 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x4ad69045) +
          ((uVar8 ^ uVar6) & uVar10 ^ uVar6) + iStack_58 +
          ((uVar10 >> 0x19 | uVar10 * 0x80) ^ (uVar10 >> 0xb | uVar10 * 0x200000) ^
          (uVar10 >> 6 | uVar10 * 0x4000000)) + uVar13;
  uVar14 = uVar14 + iVar2;
  uVar4 = ((uVar16 | uStack_174) & uVar15 | uVar16 & uStack_174) +
          iVar2 + ((uStack_174 >> 0x16 | uStack_174 * 0x400) ^
                   (uStack_174 >> 0xd | uStack_174 * 0x80000) ^
                  (uStack_174 >> 2 | uStack_174 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x46fc71c4) +
          ((uVar8 ^ uVar10) & uVar14 ^ uVar8) + iStack_54 +
          ((uVar14 >> 0x19 | uVar14 * 0x80) ^ (uVar14 >> 0xb | uVar14 * 0x200000) ^
          (uVar14 >> 6 | uVar14 * 0x4000000)) + uVar6;
  uVar15 = uVar15 + iVar2;
  uVar5 = ((uStack_174 | uVar4) & uVar16 | uStack_174 & uVar4) +
          iVar2 + ((uVar4 >> 0x16 | uVar4 * 0x400) ^ (uVar4 >> 0xd | uVar4 * 0x80000) ^
                  (uVar4 >> 2 | uVar4 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xba916abf) +
          ((uVar14 ^ uVar10) & uVar15 ^ uVar10) + iStack_50 +
          ((uVar15 >> 0x19 | uVar15 * 0x80) ^ (uVar15 >> 0xb | uVar15 * 0x200000) ^
          (uVar15 >> 6 | uVar15 * 0x4000000)) + uVar8;
  uVar16 = uVar16 + iVar2;
  uVar11 = ((uVar5 | uVar4) & uStack_174 | uVar5 & uVar4) +
           iVar2 + ((uVar5 >> 0x16 | uVar5 * 0x400) ^ (uVar5 >> 0xd | uVar5 * 0x80000) ^
                   (uVar5 >> 2 | uVar5 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xb29e10a3) +
          ((uVar14 ^ uVar15) & uVar16 ^ uVar14) + iStack_4c +
          ((uVar16 >> 0x19 | uVar16 * 0x80) ^ (uVar16 >> 0xb | uVar16 * 0x200000) ^
          (uVar16 >> 6 | uVar16 * 0x4000000)) + uVar10;
  uStack_174 = uStack_174 + iVar2;
  uVar12 = ((uVar11 | uVar5) & uVar4 | uVar11 & uVar5) +
           iVar2 + ((uVar11 >> 0x16 | uVar11 * 0x400) ^ (uVar11 >> 0xd | uVar11 * 0x80000) ^
                   (uVar11 >> 2 | uVar11 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xaee7ed51) +
          ((uVar15 ^ uVar16) & uStack_174 ^ uVar15) + iStack_48 +
          ((uStack_174 >> 0x19 | uStack_174 * 0x80) ^ (uStack_174 >> 0xb | uStack_174 * 0x200000) ^
          (uStack_174 >> 6 | uStack_174 * 0x4000000)) + uVar14;
  uVar4 = uVar4 + iVar2;
  uVar10 = ((uVar11 | uVar12) & uVar5 | uVar11 & uVar12) +
           iVar2 + ((uVar12 >> 0x16 | uVar12 * 0x400) ^ (uVar12 >> 0xd | uVar12 * 0x80000) ^
                   (uVar12 >> 2 | uVar12 * 0x40000000));
  iVar2 = (uStack_178 ^ 0x9a097e40) +
          ((uVar16 ^ uStack_174) & uVar4 ^ uVar16) + iStack_44 +
          ((uVar4 >> 0x19 | uVar4 * 0x80) ^ (uVar4 >> 0xb | uVar4 * 0x200000) ^
          (uVar4 >> 6 | uVar4 * 0x4000000)) + uVar15;
  uVar5 = uVar5 + iVar2;
  uStack_148 = CONCAT44(uVar4,uVar5);
  uVar8 = ((uVar10 | uVar12) & uVar11 | uVar10 & uVar12) +
          iVar2 + ((uVar10 >> 0x16 | uVar10 * 0x400) ^ (uVar10 >> 0xd | uVar10 * 0x80000) ^
                  (uVar10 >> 2 | uVar10 * 0x40000000));
  uStack_158 = CONCAT44(uVar10,uVar8);
  iVar2 = (uStack_178 ^ 0x80a0b15c) +
          ((uStack_174 ^ uVar4) & uVar5 ^ uStack_174) + iStack_40 +
          ((uVar5 >> 0x19 | uVar5 * 0x80) ^ (uVar5 >> 0xb | uVar5 * 0x200000) ^
          (uVar5 >> 6 | uVar5 * 0x4000000)) + uVar16;
  uVar11 = uVar11 + iVar2;
  uVar6 = ((uVar10 | uVar8) & uVar12 | uVar10 & uVar8) +
          iVar2 + ((uVar8 >> 0x16 | uVar8 * 0x400) ^ (uVar8 >> 0xd | uVar8 * 0x80000) ^
                  (uVar8 >> 2 | uVar8 * 0x40000000));
  iVar2 = (uStack_178 ^ 0xf8286a59) +
          ((uVar5 ^ uVar4) & uVar11 ^ uVar4) + iStack_3c +
          ((uVar11 >> 0x19 | uVar11 * 0x80) ^ (uVar11 >> 0xb | uVar11 * 0x200000) ^
          (uVar11 >> 6 | uVar11 * 0x4000000)) + uStack_174;
  uStack_150 = CONCAT44(uVar11,uVar12 + iVar2);
  lVar3 = 8;
  uStack_160 = CONCAT44(uVar6,((uVar8 | uVar6) & uVar10 | uVar8 & uVar6) +
                              iVar2 + ((uVar6 >> 0x16 | uVar6 * 0x400) ^
                                       (uVar6 >> 0xd | uVar6 * 0x80000) ^
                                      (uVar6 >> 2 | uVar6 * 0x40000000)));
  piVar1 = piStack_168;
  do {
    *piVar1 = *piVar1 + *(int *)(((longlong)&piStack_168 - param_1) + (longlong)piVar1);
    piVar1 = piVar1 + 1;
    lVar3 = lVar3 + -1;
  } while (lVar3 != 0);
  lStack_170 = param_1;
  FUN_180745b60(uStack_38 ^ (ulonglong)&uStack_178);
  return;
}

