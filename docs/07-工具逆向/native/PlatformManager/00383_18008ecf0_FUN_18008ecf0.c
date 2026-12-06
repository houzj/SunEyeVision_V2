
longlong FUN_18008ecf0(int param_1,int param_2,longlong param_3,uint *param_4)

{
  undefined1 uVar1;
  ushort uVar2;
  uint uVar3;
  undefined *puVar4;
  longlong lVar5;
  longlong lVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined1 *puVar9;
  undefined8 uVar10;
  longlong lVar11;
  longlong lVar12;
  undefined1 *puVar13;
  undefined1 *puVar14;
  undefined1 *puVar15;
  undefined1 *puVar16;
  bool bVar17;
  undefined *apuStack_280 [4];
  undefined *puStack_260;
  undefined8 uStack_258;
  undefined *puStack_250;
  undefined8 uStack_248;
  undefined *puStack_240;
  undefined8 uStack_238;
  undefined *puStack_230;
  undefined8 uStack_228;
  undefined *puStack_220;
  undefined8 uStack_218;
  undefined8 uStack_210;
  undefined8 uStack_208;
  undefined *puStack_200;
  undefined8 uStack_1f8;
  undefined *puStack_1f0;
  undefined4 uStack_1e4;
  undefined8 uStack_1e0;
  undefined *puStack_1d8;
  undefined8 uStack_1d0;
  undefined8 uStack_1c8;
  undefined8 uStack_1c0;
  undefined *puStack_1b8;
  undefined8 uStack_1b0;
  undefined8 uStack_1a8;
  undefined8 uStack_1a0;
  undefined *puStack_198;
  undefined8 uStack_190;
  undefined8 uStack_188;
  undefined8 uStack_180;
  undefined *puStack_178;
  undefined8 uStack_170;
  undefined *puStack_168;
  undefined8 uStack_160;
  undefined *puStack_158;
  undefined8 uStack_150;
  undefined *puStack_148;
  undefined8 uStack_140;
  undefined *puStack_138;
  undefined8 uStack_130;
  undefined *puStack_128;
  undefined8 uStack_120;
  undefined *puStack_118;
  undefined4 uStack_10c;
  undefined8 uStack_108;
  undefined *puStack_100;
  undefined8 uStack_f8;
  undefined *puStack_f0;
  uint uStack_e4;
  undefined8 uStack_e0;
  undefined *puStack_d8;
  bool bStack_c9;
  ulonglong uStack_c8;
  byte bStack_ba;
  byte bStack_b9;
  undefined1 auStack_b8 [20];
  uint uStack_a4;
  uint uStack_a0;
  uint uStack_9c;
  undefined1 auStack_98 [40];
  longlong lStack_70;
  int iStack_68;
  int iStack_64;
  longlong lStack_60;
  uint *puStack_58;
  longlong lStack_50;
  ulonglong uStack_48;
  longlong lStack_40;
  undefined1 *puStack_38;
  ulonglong uStack_30;
  ulonglong uStack_28;
  longlong lStack_20;
  undefined1 *puStack_18;
  ulonglong uStack_10;
  
  apuStack_280[0] = &UNK_18008ed23;
  iStack_68 = param_1;
  iStack_64 = param_2;
  lStack_60 = param_3;
  puStack_58 = param_4;
  lStack_70 = FUN_180001d3c();
  bStack_b9 = 0;
  apuStack_280[0] = &UNK_18008ed57;
  func_0x000180746610(auStack_98,0,0x25);
  uStack_9c = *(byte *)(lStack_60 + 7) & 1;
  bStack_ba = bStack_b9;
  if ((*(byte *)(lStack_60 + 6) & 1) != 0) {
    uStack_c8 = (ulonglong)*(uint *)(lStack_60 + 0x22);
    apuStack_280[0] = &UNK_18008edb4;
    lVar6 = FUN_180090050(0);
    bStack_ba = (longlong)uStack_c8 < lVar6 - iStack_64;
  }
  uStack_a0 = (uint)(bStack_ba & 1);
  bStack_c9 = uStack_9c != 0 || uStack_a0 != 0;
  uStack_a4 = (uint)bStack_c9;
  if (lStack_70 == 0) {
    lStack_50 = 0;
  }
  else {
    puStack_d8 = &UNK_1807c41ce;
    apuStack_280[0] = &UNK_18008ee64;
    uStack_e0 = FUN_180001cb0((double)*(uint *)((longlong)puStack_58 + 0x1a));
    puStack_260 = &UNK_18008ee7e;
    lVar6 = FUN_180746640(0x10);
    puVar4 = puStack_d8;
    lVar6 = -lVar6;
    *(undefined **)((longlong)apuStack_280 + lVar6) = &UNK_18008ee97;
    uVar7 = func_0x000180090170(puVar4,(longlong)&uStack_258 + lVar6);
    lVar8 = lStack_70;
    uVar10 = uStack_e0;
    *(undefined **)((longlong)apuStack_280 + lVar6) = &UNK_18008eeb5;
    FUN_180001c38(lVar8,uVar7,uVar10);
    if (*(int *)((longlong)puStack_58 + 0x1a) == 0) {
      bVar17 = uStack_a4 == 0;
      puStack_100 = &UNK_1807c4237;
      *(undefined **)((longlong)apuStack_280 + lVar6) = &UNK_18008ef98;
      uStack_108 = FUN_180001c8c(bVar17);
      *(undefined **)((longlong)&puStack_260 + lVar6) = &UNK_18008efb3;
      lVar8 = FUN_180746640();
      puVar4 = puStack_100;
      lVar8 = -lVar8;
      puVar13 = (undefined1 *)((longlong)&uStack_258 + lVar8 + lVar6);
      *(undefined **)((longlong)apuStack_280 + lVar8 + lVar6) = &UNK_18008efcc;
      uVar7 = func_0x000180090170(puVar4,(longlong)&uStack_258 + lVar8 + lVar6);
      lVar11 = lStack_70;
      uVar10 = uStack_108;
      *(undefined **)((longlong)apuStack_280 + lVar8 + lVar6) = &UNK_18008efea;
      FUN_180001c38(lVar11,uVar7,uVar10);
    }
    else {
      if (uStack_a4 == 0) {
        uStack_e4 = *(byte *)((longlong)puStack_58 + 7) & 2;
      }
      else {
        uStack_e4 = 0;
      }
      uVar3 = uStack_e4;
      puStack_f0 = &UNK_1807c4237;
      *(undefined **)((longlong)apuStack_280 + lVar6) = &UNK_18008ef17;
      uStack_f8 = FUN_180001c8c(uVar3);
      *(undefined **)((longlong)&puStack_260 + lVar6) = &UNK_18008ef31;
      lVar8 = FUN_180746640(0x10,0x10);
      puVar4 = puStack_f0;
      lVar8 = -lVar8;
      puVar13 = (undefined1 *)((longlong)&uStack_258 + lVar8 + lVar6);
      *(undefined **)((longlong)apuStack_280 + lVar8 + lVar6) = &UNK_18008ef4a;
      uVar7 = func_0x000180090170(puVar4,(longlong)&uStack_258 + lVar8 + lVar6);
      lVar11 = lStack_70;
      uVar10 = uStack_f8;
      *(undefined **)((longlong)apuStack_280 + lVar8 + lVar6) = &UNK_18008ef68;
      FUN_180001c38(lVar11,uVar7,uVar10);
    }
    puStack_38 = auStack_98;
    lStack_40 = (longlong)puStack_58 + 10;
    uStack_30 = 0x10;
    for (uStack_48 = 0; uStack_48 < uStack_30; uStack_48 = uStack_48 + 1) {
      uVar1 = *(undefined1 *)(lStack_40 + uStack_48);
      puVar9 = puStack_38 + uStack_48 * 2;
      *(undefined **)(puVar13 + -0x28) = &UNK_18008f073;
      uStack_10c = func_0x000180746616(puVar9,&UNK_1807c4227,uVar1);
    }
    puStack_118 = &UNK_1807c420b;
    *(undefined **)(puVar13 + -0x28) = &UNK_18008f0b5;
    uStack_120 = FUN_180001ce4(auStack_98);
    *(undefined **)(puVar13 + -8) = &UNK_18008f0cf;
    lVar6 = FUN_180746640(0x10);
    puVar4 = puStack_118;
    lVar6 = -lVar6;
    puVar14 = puVar13 + lVar6;
    *(undefined **)(puVar13 + lVar6 + -0x28) = &UNK_18008f0e8;
    uVar7 = func_0x000180090170(puVar4,(longlong)puVar13 + lVar6);
    lVar8 = lStack_70;
    uVar10 = uStack_120;
    *(undefined **)(puVar13 + lVar6 + -0x28) = &UNK_18008f106;
    FUN_180001c38(lVar8,uVar7,uVar10);
    if ((*(byte *)((longlong)puStack_58 + 6) & 2) != 0) {
      uVar3 = *(uint *)((longlong)puStack_58 + 0x1e);
      puStack_128 = &UNK_1807c423e;
      *(undefined **)(puVar13 + lVar6 + -0x28) = &UNK_18008f14c;
      uStack_130 = FUN_180001cb0((double)uVar3);
      *(undefined **)(puVar13 + lVar6 + -8) = &UNK_18008f166;
      lVar8 = FUN_180746640(0x10);
      puVar4 = puStack_128;
      lVar8 = -lVar8;
      puVar14 = puVar13 + lVar8 + lVar6;
      *(undefined **)(puVar13 + lVar8 + lVar6 + -0x28) = &UNK_18008f17f;
      uVar7 = func_0x000180090170(puVar4,puVar13 + lVar8 + lVar6);
      lVar11 = lStack_70;
      uVar10 = uStack_130;
      *(undefined **)(puVar13 + lVar8 + lVar6 + -0x28) = &UNK_18008f19d;
      FUN_180001c38(lVar11,uVar7,uVar10);
    }
    puVar9 = puVar14;
    if ((*(byte *)((longlong)puStack_58 + 6) & 1) != 0) {
      uVar3 = *(uint *)((longlong)puStack_58 + 0x22);
      puStack_138 = &UNK_1807c4249;
      *(undefined **)(puVar14 + -0x28) = &UNK_18008f1e0;
      uStack_140 = FUN_180001cb0((double)uVar3);
      *(undefined **)(puVar14 + -8) = &UNK_18008f1fa;
      lVar6 = FUN_180746640(0x10);
      puVar4 = puStack_138;
      lVar6 = -lVar6;
      puVar9 = puVar14 + lVar6;
      *(undefined **)(puVar14 + lVar6 + -0x28) = &UNK_18008f213;
      uVar7 = func_0x000180090170(puVar4,(longlong)puVar14 + lVar6);
      lVar8 = lStack_70;
      uVar10 = uStack_140;
      *(undefined **)(puVar14 + lVar6 + -0x28) = &UNK_18008f231;
      FUN_180001c38(lVar8,uVar7,uVar10);
    }
    puVar16 = puVar9;
    if (*(int *)((longlong)puStack_58 + 0x42) != 0) {
      uVar3 = *(uint *)((longlong)puStack_58 + 0x42);
      puStack_148 = &UNK_1807c4252;
      *(undefined **)(puVar9 + -0x28) = &UNK_18008f26e;
      uStack_150 = FUN_180001cb0((double)uVar3);
      *(undefined **)(puVar9 + -8) = &UNK_18008f288;
      lVar6 = FUN_180746640(0x10);
      puVar4 = puStack_148;
      lVar6 = -lVar6;
      puVar16 = puVar9 + lVar6;
      *(undefined **)(puVar9 + lVar6 + -0x28) = &UNK_18008f2a1;
      uVar7 = func_0x000180090170(puVar4,(longlong)puVar9 + lVar6);
      lVar8 = lStack_70;
      uVar10 = uStack_150;
      *(undefined **)(puVar9 + lVar6 + -0x28) = &UNK_18008f2bf;
      FUN_180001c38(lVar8,uVar7,uVar10);
    }
    puVar9 = puVar16;
    if ((*(byte *)((longlong)puStack_58 + 6) & 4) != 0) {
      uVar3 = *(uint *)((longlong)puStack_58 + 0x26);
      puStack_158 = &UNK_1807c4261;
      *(undefined **)(puVar16 + -0x28) = &UNK_18008f302;
      uStack_160 = FUN_180001cb0((double)uVar3);
      *(undefined **)(puVar16 + -8) = &UNK_18008f319;
      lVar6 = FUN_180746640(0x10);
      puVar4 = puStack_158;
      lVar6 = -lVar6;
      puVar9 = puVar16 + lVar6;
      *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008f332;
      uVar7 = func_0x000180090170(puVar4,(longlong)puVar16 + lVar6);
      lVar8 = lStack_70;
      uVar10 = uStack_160;
      *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008f34d;
      FUN_180001c38(lVar8,uVar7,uVar10);
    }
    puVar16 = puVar9;
    if ((*(byte *)((longlong)puStack_58 + 6) & 8) != 0) {
      uVar3 = *(uint *)((longlong)puStack_58 + 0x46);
      puStack_168 = &UNK_1807c426b;
      *(undefined **)(puVar9 + -0x28) = &UNK_18008f38d;
      uStack_170 = FUN_180001cb0((double)uVar3);
      *(undefined **)(puVar9 + -8) = &UNK_18008f3a4;
      lVar6 = FUN_180746640(0x10);
      puVar4 = puStack_168;
      lVar6 = -lVar6;
      puVar16 = puVar9 + lVar6;
      *(undefined **)(puVar9 + lVar6 + -0x28) = &UNK_18008f3ba;
      uVar7 = func_0x000180090170(puVar4,(longlong)puVar9 + lVar6);
      lVar8 = lStack_70;
      uVar10 = uStack_170;
      *(undefined **)(puVar9 + lVar6 + -0x28) = &UNK_18008f3d5;
      FUN_180001c38(lVar8,uVar7,uVar10);
    }
    if ((*(byte *)((longlong)puStack_58 + 6) & 0x70) == 0x20) {
      puStack_178 = &UNK_1807c428b;
      uStack_180 = 0x10;
      *(undefined **)(puVar16 + -8) = &UNK_18008f40e;
      lVar6 = FUN_180746640();
      lVar6 = -lVar6;
      *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008f427;
      uVar10 = func_0x000180090170(&UNK_1807c4273,(longlong)puVar16 + lVar6);
      *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008f42f;
      uStack_188 = FUN_180001ce4(uVar10);
      uVar10 = uStack_180;
      *(undefined **)(puVar16 + lVar6 + -8) = &UNK_18008f443;
      lVar8 = FUN_180746640(uVar10);
      lVar8 = -lVar8;
      *(undefined **)(puVar16 + lVar8 + lVar6 + -0x28) = &UNK_18008f45c;
      uVar7 = func_0x000180090170(&UNK_1807c427b,puVar16 + lVar8 + lVar6);
      lVar11 = lStack_70;
      uVar10 = uStack_188;
      *(undefined **)(puVar16 + lVar8 + lVar6 + -0x28) = &UNK_18008f477;
      FUN_180001c38(lVar11,uVar7,uVar10);
      uVar3 = puStack_58[0xc];
      *(undefined **)(puVar16 + lVar8 + lVar6 + -0x28) = &UNK_18008f495;
      uStack_190 = FUN_180001cb0((double)(ushort)uVar3);
      uVar10 = uStack_180;
      *(undefined **)(puVar16 + lVar8 + lVar6 + -8) = &UNK_18008f4a9;
      lVar11 = FUN_180746640(uVar10);
      puVar4 = puStack_178;
      lVar11 = -lVar11;
      *(undefined **)(puVar16 + lVar11 + lVar8 + lVar6 + -0x28) = &UNK_18008f4bf;
      uVar7 = func_0x000180090170(puVar4,puVar16 + lVar11 + lVar8 + lVar6);
      lVar12 = lStack_70;
      uVar10 = uStack_190;
      *(undefined **)(puVar16 + lVar11 + lVar8 + lVar6 + -0x28) = &UNK_18008f4da;
      FUN_180001c38(lVar12,uVar7,uVar10);
      puVar16 = puVar16 + lVar11 + lVar8 + lVar6;
    }
    else if ((*(byte *)((longlong)puStack_58 + 6) & 0x70) == 0x10) {
      puStack_198 = &UNK_1807c428b;
      *(undefined **)(puVar16 + -8) = &UNK_18008f50f;
      lVar6 = FUN_180746640();
      lVar6 = -lVar6;
      *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008f528;
      uVar10 = func_0x000180090170(&UNK_1807c4296,(longlong)puVar16 + lVar6);
      *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008f530;
      uStack_1a0 = FUN_180001ce4(uVar10);
      uStack_1a8 = 0x10;
      *(undefined **)(puVar16 + lVar6 + -8) = &UNK_18008f54d;
      lVar8 = FUN_180746640();
      lVar8 = -lVar8;
      *(undefined **)(puVar16 + lVar8 + lVar6 + -0x28) = &UNK_18008f566;
      uVar7 = func_0x000180090170(&UNK_1807c427b,puVar16 + lVar8 + lVar6);
      lVar11 = lStack_70;
      uVar10 = uStack_1a0;
      *(undefined **)(puVar16 + lVar8 + lVar6 + -0x28) = &UNK_18008f581;
      FUN_180001c38(lVar11,uVar7,uVar10);
      uVar3 = puStack_58[0xc];
      *(undefined **)(puVar16 + lVar8 + lVar6 + -0x28) = &UNK_18008f59f;
      uStack_1b0 = FUN_180001cb0((double)(ushort)uVar3);
      uVar10 = uStack_1a8;
      *(undefined **)(puVar16 + lVar8 + lVar6 + -8) = &UNK_18008f5b3;
      lVar11 = FUN_180746640(uVar10);
      puVar4 = puStack_198;
      lVar11 = -lVar11;
      *(undefined **)(puVar16 + lVar11 + lVar8 + lVar6 + -0x28) = &UNK_18008f5c9;
      uVar7 = func_0x000180090170(puVar4,puVar16 + lVar11 + lVar8 + lVar6);
      lVar12 = lStack_70;
      uVar10 = uStack_1b0;
      *(undefined **)(puVar16 + lVar11 + lVar8 + lVar6 + -0x28) = &UNK_18008f5e4;
      FUN_180001c38(lVar12,uVar7,uVar10);
      puVar16 = puVar16 + lVar11 + lVar8 + lVar6;
    }
    else if ((*(byte *)((longlong)puStack_58 + 6) & 0x70) == 0x40) {
      puStack_1b8 = &UNK_1807c428b;
      uStack_1c0 = 0x10;
      *(undefined **)(puVar16 + -8) = &UNK_18008f622;
      lVar6 = FUN_180746640();
      lVar6 = -lVar6;
      *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008f63b;
      uVar10 = func_0x000180090170(&UNK_1807c42a7,(longlong)puVar16 + lVar6);
      *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008f643;
      uStack_1c8 = FUN_180001ce4(uVar10);
      uVar10 = uStack_1c0;
      *(undefined **)(puVar16 + lVar6 + -8) = &UNK_18008f657;
      lVar8 = FUN_180746640(uVar10);
      lVar8 = -lVar8;
      *(undefined **)(puVar16 + lVar8 + lVar6 + -0x28) = &UNK_18008f670;
      uVar7 = func_0x000180090170(&UNK_1807c427b,puVar16 + lVar8 + lVar6);
      lVar11 = lStack_70;
      uVar10 = uStack_1c8;
      *(undefined **)(puVar16 + lVar8 + lVar6 + -0x28) = &UNK_18008f68b;
      FUN_180001c38(lVar11,uVar7,uVar10);
      uVar3 = puStack_58[0xc];
      *(undefined **)(puVar16 + lVar8 + lVar6 + -0x28) = &UNK_18008f6a9;
      uStack_1d0 = FUN_180001cb0((double)(ushort)uVar3);
      uVar10 = uStack_1c0;
      *(undefined **)(puVar16 + lVar8 + lVar6 + -8) = &UNK_18008f6bd;
      lVar11 = FUN_180746640(uVar10);
      puVar4 = puStack_1b8;
      lVar11 = -lVar11;
      *(undefined **)(puVar16 + lVar11 + lVar8 + lVar6 + -0x28) = &UNK_18008f6d3;
      uVar7 = func_0x000180090170(puVar4,puVar16 + lVar11 + lVar8 + lVar6);
      lVar12 = lStack_70;
      uVar10 = uStack_1d0;
      *(undefined **)(puVar16 + lVar11 + lVar8 + lVar6 + -0x28) = &UNK_18008f6ee;
      FUN_180001c38(lVar12,uVar7,uVar10);
      puVar16 = puVar16 + lVar11 + lVar8 + lVar6;
    }
    uVar3 = *puStack_58;
    puStack_1d8 = &UNK_1807c4203;
    *(undefined **)(puVar16 + -0x28) = &UNK_18008f72a;
    uStack_1e0 = FUN_180001cb0((double)uVar3);
    *(undefined **)(puVar16 + -8) = &UNK_18008f741;
    lVar6 = FUN_180746640(0x10);
    puVar4 = puStack_1d8;
    lVar6 = -lVar6;
    *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008f757;
    uVar7 = func_0x000180090170(puVar4,(longlong)puVar16 + lVar6);
    lVar8 = lStack_70;
    uVar10 = uStack_1e0;
    *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008f772;
    FUN_180001c38(lVar8,uVar7,uVar10);
    puStack_18 = auStack_b8;
    lStack_20 = (longlong)puStack_58 + 0x36;
    uStack_10 = 8;
    for (uStack_28 = 0; uStack_28 < uStack_10; uStack_28 = uStack_28 + 1) {
      uVar1 = *(undefined1 *)(lStack_20 + uStack_28);
      puVar9 = puStack_18 + uStack_28 * 2;
      *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008f7fb;
      uStack_1e4 = func_0x000180746616(puVar9,&UNK_1807c4227,uVar1);
    }
    puStack_1f0 = &UNK_1807c42ae;
    *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008f837;
    uStack_1f8 = FUN_180001ce4(auStack_b8);
    *(undefined **)(puVar16 + lVar6 + -8) = &UNK_18008f84e;
    lVar8 = FUN_180746640(0x10);
    puVar4 = puStack_1f0;
    lVar8 = -lVar8;
    puVar15 = puVar16 + lVar8 + lVar6;
    *(undefined **)(puVar16 + lVar8 + lVar6 + -0x28) = &UNK_18008f864;
    uVar7 = func_0x000180090170(puVar4,puVar16 + lVar8 + lVar6);
    lVar11 = lStack_70;
    uVar10 = uStack_1f8;
    *(undefined **)(puVar16 + lVar8 + lVar6 + -0x28) = &UNK_18008f87f;
    FUN_180001c38(lVar11,uVar7,uVar10);
    if (*(int *)((longlong)puStack_58 + 0x2a) != 0) {
      uVar3 = *(uint *)((longlong)puStack_58 + 0x2a);
      puStack_200 = &UNK_1807c42cb;
      *(undefined **)(puVar16 + lVar8 + lVar6 + -0x28) = &UNK_18008f8b9;
      uStack_208 = FUN_180001cb0((double)uVar3);
      uStack_210 = 0x20;
      *(undefined **)(puVar16 + lVar8 + lVar6 + -8) = &UNK_18008f8d4;
      lVar11 = FUN_180746640();
      lVar11 = -lVar11;
      *(undefined **)(puVar16 + lVar11 + lVar8 + lVar6 + -0x28) = &UNK_18008f8ed;
      uVar7 = func_0x000180090170(&UNK_1807c42b5,puVar16 + lVar11 + lVar8 + lVar6);
      lVar12 = lStack_70;
      uVar10 = uStack_208;
      *(undefined **)(puVar16 + lVar11 + lVar8 + lVar6 + -0x28) = &UNK_18008f908;
      FUN_180001c38(lVar12,uVar7,uVar10);
      uVar2 = *(ushort *)((longlong)puStack_58 + 0x2e);
      *(undefined **)(puVar16 + lVar11 + lVar8 + lVar6 + -0x28) = &UNK_18008f926;
      uStack_218 = FUN_180001cb0((double)uVar2);
      uVar10 = uStack_210;
      *(undefined **)(puVar16 + lVar11 + lVar8 + lVar6 + -8) = &UNK_18008f93a;
      lVar12 = FUN_180746640(uVar10);
      puVar4 = puStack_200;
      lVar12 = -lVar12;
      puVar15 = puVar16 + lVar12 + lVar11 + lVar8 + lVar6;
      *(undefined **)(puVar16 + lVar12 + lVar11 + lVar8 + lVar6 + -0x28) = &UNK_18008f950;
      uVar7 = func_0x000180090170(puVar4,puVar16 + lVar12 + lVar11 + lVar8 + lVar6);
      lVar5 = lStack_70;
      uVar10 = uStack_218;
      *(undefined **)(puVar16 + lVar12 + lVar11 + lVar8 + lVar6 + -0x28) = &UNK_18008f96b;
      FUN_180001c38(lVar5,uVar7,uVar10);
    }
    puVar9 = puVar15;
    if (*(int *)((longlong)puStack_58 + 0x3e) != 0) {
      uVar3 = *(uint *)((longlong)puStack_58 + 0x3e);
      puStack_220 = &UNK_1807c42de;
      *(undefined **)(puVar15 + -0x28) = &UNK_18008f9a5;
      uStack_228 = FUN_180001cb0((double)uVar3);
      *(undefined **)(puVar15 + -8) = &UNK_18008f9bc;
      lVar6 = FUN_180746640(0x10);
      puVar4 = puStack_220;
      lVar6 = -lVar6;
      puVar9 = puVar15 + lVar6;
      *(undefined **)(puVar15 + lVar6 + -0x28) = &UNK_18008f9d2;
      uVar7 = func_0x000180090170(puVar4,(longlong)puVar15 + lVar6);
      lVar8 = lStack_70;
      uVar10 = uStack_228;
      *(undefined **)(puVar15 + lVar6 + -0x28) = &UNK_18008f9ed;
      FUN_180001c38(lVar8,uVar7,uVar10);
    }
    if (iStack_68 != 0) {
      puVar16 = puVar9;
      if (*(int *)((longlong)puStack_58 + 0x4a) != 0) {
        uVar3 = *(uint *)((longlong)puStack_58 + 0x4a);
        puStack_230 = &UNK_1807c42e8;
        *(undefined **)(puVar9 + -0x28) = &UNK_18008fa34;
        uStack_238 = FUN_180001cb0((double)uVar3);
        *(undefined **)(puVar9 + -8) = &UNK_18008fa4b;
        lVar6 = FUN_180746640(0x10);
        puVar4 = puStack_230;
        lVar6 = -lVar6;
        puVar16 = puVar9 + lVar6;
        *(undefined **)(puVar9 + lVar6 + -0x28) = &UNK_18008fa61;
        uVar7 = func_0x000180090170(puVar4,(longlong)puVar9 + lVar6);
        lVar8 = lStack_70;
        uVar10 = uStack_238;
        *(undefined **)(puVar9 + lVar6 + -0x28) = &UNK_18008fa7c;
        FUN_180001c38(lVar8,uVar7,uVar10);
      }
      puVar9 = puVar16;
      if (*(int *)((longlong)puStack_58 + 0x4e) != 0) {
        uVar3 = *(uint *)((longlong)puStack_58 + 0x4e);
        puStack_240 = &UNK_1807c42f7;
        *(undefined **)(puVar16 + -0x28) = &UNK_18008fab6;
        uStack_248 = FUN_180001cb0((double)uVar3);
        *(undefined **)(puVar16 + -8) = &UNK_18008facd;
        lVar6 = FUN_180746640(0x10);
        puVar4 = puStack_240;
        lVar6 = -lVar6;
        puVar9 = puVar16 + lVar6;
        *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008fae3;
        uVar7 = func_0x000180090170(puVar4,(longlong)puVar16 + lVar6);
        lVar8 = lStack_70;
        uVar10 = uStack_248;
        *(undefined **)(puVar16 + lVar6 + -0x28) = &UNK_18008fafe;
        FUN_180001c38(lVar8,uVar7,uVar10);
      }
      if (*(int *)((longlong)puStack_58 + 0x52) != 0) {
        uVar3 = *(uint *)((longlong)puStack_58 + 0x52);
        puStack_250 = &UNK_1807c4301;
        *(undefined **)(puVar9 + -0x28) = &UNK_18008fb38;
        uStack_258 = FUN_180001cb0((double)uVar3);
        *(undefined **)(puVar9 + -8) = &UNK_18008fb4f;
        lVar6 = FUN_180746640(0x10);
        puVar4 = puStack_250;
        lVar6 = -lVar6;
        *(undefined **)(puVar9 + lVar6 + -0x28) = &UNK_18008fb65;
        uVar7 = func_0x000180090170(puVar4,(longlong)puVar9 + lVar6);
        lVar8 = lStack_70;
        uVar10 = uStack_258;
        *(undefined **)(puVar9 + lVar6 + -0x28) = &UNK_18008fb80;
        FUN_180001c38(lVar8,uVar7,uVar10);
      }
    }
    lStack_50 = lStack_70;
  }
  return lStack_50;
}

