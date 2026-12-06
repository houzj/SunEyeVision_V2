
/* WARNING: Control flow encountered bad instruction data */

ulonglong FUN_1802227f0(undefined8 param_1,ulonglong param_2,ulonglong param_3)

{
  ulonglong *puVar1;
  ulonglong uVar2;
  short sVar3;
  short sVar4;
  int iVar5;
  int iVar6;
  int iVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined1 auVar10 [16];
  undefined1 auVar11 [16];
  undefined1 auVar12 [16];
  undefined1 auVar13 [16];
  undefined1 auVar14 [16];
  int iVar15;
  undefined4 uVar16;
  undefined8 uVar17;
  char *pcVar18;
  ulonglong uVar19;
  longlong lVar20;
  longlong lVar21;
  longlong lVar22;
  longlong unaff_RBX;
  undefined1 *puVar23;
  undefined1 *puVar24;
  undefined1 *puVar25;
  ulonglong unaff_RBP;
  ulonglong uVar26;
  ulonglong unaff_RSI;
  undefined8 *puVar27;
  longlong in_R10;
  longlong in_R11;
  longlong unaff_R13;
  bool bVar28;
  ulonglong unaff_retaddr;
  longlong lStackX_8;
  
  uVar17 = func_0x0001802f2bf0();
  auVar10._8_8_ = 0;
  auVar10._0_8_ = param_2;
  auVar12._8_8_ = param_2;
  auVar12._0_8_ = uVar17;
  if (in_R10 == *(longlong *)(in_R11 + 0x1b)) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0x00000010;
  LOCK();
  puVar1 = (ulonglong *)((unaff_retaddr | 0x381a) + 0x19);
  uVar19 = *puVar1;
  *puVar1 = ~param_3;
  UNLOCK();
  auVar13._8_8_ = 0;
  auVar13._0_8_ = SUB168(auVar12 / auVar10,0);
  auVar14._8_8_ = 0;
  auVar14._0_8_ = unaff_RSI;
  auVar11._8_8_ = 0;
  auVar11._0_8_ = SUB168(auVar13 * auVar14,8);
  auVar11 = (auVar13 * auVar14) / auVar11;
  pcVar18 = auVar11._0_8_;
  *(longlong **)((unaff_RBP & 0x2cb6) + 0x15) = &lStackX_8;
  lStackX_8 = unaff_R13 + 0x18778;
  uVar26 = unaff_RBP & 0x2096;
  pcRam0000000000001842 = pcVar18 + (longlong)pcRam0000000000001842;
  LOCK();
  uVar2 = *(ulonglong *)(unaff_R13 + 0x119d3);
  *(ulonglong *)(unaff_R13 + 0x119d3) = ~uVar19;
  UNLOCK();
  LOCK();
  uRam0000000000001ca2 = *(ulonglong *)(unaff_R13 + 0x119d3);
  *(ulonglong *)(unaff_R13 + 0x119d3) = uVar2;
  UNLOCK();
  puVar24 = &stack0xfffffffffffffff8;
  **(byte **)(unaff_RBX + 0x13) = **(byte **)(unaff_RBX + 0x13) | auVar11[0];
  *pcVar18 = *pcVar18 + auVar11[0];
  if (auVar11._0_2_ <= *(short *)(uVar26 + 0x26a)) {
code_r0x000180224127:
    *(ulonglong *)(uVar26 + 0x88) = uVar26 + 0x358;
    if (*(short *)(uVar26 + 0x25e) < 0x31d0) {
      *(longlong *)(uVar26 + 0x128) = **(longlong **)(uVar26 + 0x88) + -0x7e07;
      if (*(short *)(uVar26 + 0x25e) < 0x76a4) {
        uVar16 = **(undefined4 **)(uVar26 + 0x128);
        *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + -9;
        *(ulonglong *)(uVar26 + 0x120) = uVar26 + 0x344;
        *(undefined4 *)(uVar26 + 0x11c) = uVar16;
        if (*(short *)(uVar26 + 0x25e) < 0x34d7) {
          **(int **)(uVar26 + 0x120) = *(int *)(uVar26 + 0x11c) + 0x6154;
        }
        else {
          if (0x5031 < *(short *)(uVar26 + 0x262)) {
            do {
              *(short *)(uVar26 + 0x26a) = *(short *)(uVar26 + 0x26a) + 0x39d;
              if (0xc98 < *(short *)(uVar26 + 0x26a)) goto code_r0x000180222e82;
              *(ulonglong *)(uVar26 + 0x100) = uVar26 + 0x280;
              puVar25 = puVar24;
              if (0x4b3b < *(short *)(uVar26 + 0x26a)) {
code_r0x000180222e87:
                puVar27 = (undefined8 *)(*(longlong *)(uVar26 + 0x370) + -0x11f5);
                *(undefined8 *)(uVar26 + 0x158) = *puVar27;
                *(undefined8 **)(uVar26 + 0x150) = puVar27;
                if (0x1d47 < *(short *)(uVar26 + 0x25e)) {
code_r0x000180224152:
                  *(undefined4 *)(uVar26 + 0x270) = 0x17;
                  *(undefined2 *)(uVar26 + 0x266) = 0x4b48;
                  goto code_r0x000180222916;
                }
                uVar17 = *(undefined8 *)(uVar26 + 0x158);
                *(undefined **)(puVar25 + -0x28) = &UNK_180223bae;
                iVar15 = FUN_180085144(uVar17);
                *(int *)(uVar26 + 0x3b0) = -(-0x592f - iVar15);
                *(undefined8 *)(uVar26 + 0x18) = **(undefined8 **)(uVar26 + 0x150);
                *(int *)(uVar26 + 0x24) = *(int *)(uVar26 + 0x24c) + -8;
                *(ulonglong *)(uVar26 + 0x10) = uVar26 + 0x280;
                if (0x6480 < *(short *)(uVar26 + 0x25e)) goto code_r0x00018022317f;
                *(undefined4 *)(uVar26 + 0x270) = *(undefined4 *)(uVar26 + 0x24);
                *(longlong *)(*(longlong *)(uVar26 + 0x10) + 0xe8) =
                     -(-0x3626 - *(longlong *)(uVar26 + 0x18));
                goto code_r0x000180222916;
              }
              *(short *)(uVar26 + 0x26a) = *(short *)(uVar26 + 0x26a) + 0x1181;
              *(longlong *)(uVar26 + 0x108) = *(longlong *)(uVar26 + 0x100) + 0x48;
              if (*(short *)(uVar26 + 0x26a) < 0x1225) {
                iVar15 = **(int **)(uVar26 + 0x108);
                *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + 1;
                *(int *)(*(longlong *)(uVar26 + 0x358) + -0x7e07) = iVar15 + -0xd23;
                goto code_r0x000180222916;
              }
              while( true ) {
                *(short *)(uVar26 + 0x26a) = *(short *)(uVar26 + 0x26a) + 0x496a;
                *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + 0xb;
                *(undefined8 *)(uVar26 + 0x1a8) = *(undefined8 *)(uVar26 + 0x2d0);
                if (*(short *)(uVar26 + 0x26a) < 0x5d27) {
                  *(longlong *)(*(longlong *)(uVar26 + 0x3e0) + -0x3c92) =
                       *(longlong *)(uVar26 + 0x1a8) + -0x5f8b;
                  goto code_r0x000180222916;
                }
                *(undefined8 *)(uVar26 + 0x48) = *(undefined8 *)(uVar26 + 0x318);
                if (0x5d0c < *(short *)(uVar26 + 0x260)) goto code_r0x000180222c54;
                *(longlong *)(uVar26 + 0x1a0) = lRam000000018085df78;
                *(longlong *)(uVar26 + 0x198) = *(longlong *)(uVar26 + 0x48) + -0x2ac;
                if (*(short *)(uVar26 + 0x260) < 0x4c27) {
                  *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + -0x12;
                  uVar17 = *(undefined8 *)(uVar26 + 0x1a0);
                  *(undefined **)(puVar24 + -0x28) = &UNK_180222db8;
                  uVar16 = FUN_180163150(uVar17);
                  lRam000000018085df78 = *(longlong *)(uVar26 + 0x198);
                  *(undefined4 *)(uVar26 + 0x194) = uVar16;
                  goto code_r0x000180222916;
                }
                sVar3 = *(short *)(uVar26 + 0x25e);
                *(undefined8 *)(uVar26 - 8) = *(undefined8 *)(uVar26 + 800);
                if (sVar3 < 0x8a6) break;
                *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + 0xb;
                *(undefined2 *)(uVar26 + 0x14e) = 0x6ef;
                *(ulonglong *)(uVar26 + 0x140) = uVar26 + 0x280;
                *(undefined **)(puVar24 + -8) = &UNK_180222f11;
                lVar22 = FUN_180746640(uVar26 + 0x280,0x10,0x10);
                lVar22 = -lVar22;
                puVar23 = puVar24 + lVar22;
                *(longlong *)(uVar26 + 0x200) = (longlong)puVar24 + lVar22;
                *(undefined8 *)(uVar26 + 0x1f8) = *(undefined8 *)(uVar26 + 0x140);
                if (*(short *)(uVar26 + 0x14e) <= *(short *)(uVar26 + 0x26a)) {
                  *(longlong *)(*(longlong *)(uVar26 + 0x1f8) + 8) =
                       *(longlong *)(uVar26 + 0x200) + 0x263b;
                  *(undefined8 *)(uVar26 + 0x1f0) = 0xd542c4b57cc221d2;
                  *(undefined8 *)(uVar26 + 0x1e8) = 0x10;
                  *(undefined **)(puVar24 + lVar22 + -8) = &UNK_180222ad0;
                  lVar20 = FUN_180746640();
                  lVar20 = -lVar20;
                  *(undefined1 **)(uVar26 + 0x2b0) = puVar24 + lVar20 + lVar22 + 0x6013;
                  *(undefined **)(puVar24 + lVar20 + lVar22 + -8) = &UNK_180222aef;
                  lVar21 = FUN_180746640();
                  *(undefined1 **)(uVar26 + 0x2f8) = puVar24 + ((lVar20 + lVar22) - lVar21) + 0x5a04
                  ;
                  goto code_r0x000180222916;
                }
                while( true ) {
                  *(short *)(uVar26 + 0x262) = *(short *)(uVar26 + 0x262) + 0x533f;
                  if (*(short *)(uVar26 + 0x262) < 0x38d4) {
                    *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + -0x16;
                    *(undefined **)(puVar24 + lVar22 + -0x28) = &UNK_180224365;
                    uVar16 = FUN_180002b94(0x18085df80);
                    *(undefined4 *)(uVar26 - 0x74) = uVar16;
                    goto code_r0x000180222916;
                  }
                  *(short *)(uVar26 + 0x27e) = *(short *)(uVar26 + 0x27e) + 0x69f2;
                  *(int *)(uVar26 + 0x224) = *(int *)(uVar26 + 0x24c) + -0x27;
                  *(undefined8 *)(uVar26 + 0x218) = *(undefined8 *)(uVar26 + 800);
                  if (*(short *)(uVar26 + 0x27e) < 0x27d4) {
                    *(undefined4 *)(uVar26 + 0x270) = *(undefined4 *)(uVar26 + 0x224);
                    iVar15 = *(int *)(*(longlong *)(uVar26 + 0x218) + -0x7c99);
                    *(undefined1 *)(uVar26 + 0x2cc) = 0;
                    *(bool *)(uVar26 + 0x2cc) = iVar15 == 0;
                    goto code_r0x000180222916;
                  }
                  *(ulonglong *)(uVar26 + 0x90) = uVar26 + 0x280;
                  if (*(short *)(uVar26 + 0x25e) < 0x45ce) break;
                  *(short *)(uVar26 + 0x26a) = *(short *)(uVar26 + 0x26a) + 0x740c;
                  *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + -1;
                  *(ulonglong *)(uVar26 + 0x68) = uVar26 + 0x370;
                  *(longlong *)(uVar26 + 0x98) = *(longlong *)(uVar26 + 0x2b8) + -0x4d28;
                  puVar25 = puVar24 + lVar22;
                  if (*(short *)(uVar26 + 0x26a) < 0x1b78) goto code_r0x000180222e87;
                  *(short *)(uVar26 + 0x26a) = *(short *)(uVar26 + 0x26a) + 0x1178;
                  sVar3 = *(short *)(uVar26 + 0x26a);
                  *(undefined8 *)(uVar26 - 0x70) = **(undefined8 **)(uVar26 + 0x68);
                  if (sVar3 < 0x7d7a) {
                    *(longlong *)(uVar26 + 0xa0) = *(longlong *)(uVar26 - 0x70) + -0x11f5;
                    if (*(short *)(uVar26 + 0x26a) < 0x2b44) {
                      **(undefined8 **)(uVar26 + 0xa0) = *(undefined8 *)(uVar26 + 0x98);
                      goto code_r0x000180222916;
                    }
                    *(short *)(uVar26 + 0x25e) = *(short *)(uVar26 + 0x25e) + 0x5a9d;
                    *(int *)(uVar26 + 0x270) = -(-0x15 - *(int *)(uVar26 + 0x24c));
                    *(longlong *)(uVar26 + 0x228) = *(longlong *)(uVar26 + 0x328) + -0x976;
                    if (*(short *)(uVar26 + 0x25e) < 0x7f92) {
                      puVar27 = (undefined8 *)(*(longlong *)(uVar26 + 0x390) + -0x4cc1);
                      *puVar27 = *(undefined8 *)(uVar26 + 0x228);
                      *(longlong *)(uVar26 + 0x2a0) = -(-0x63a1 - (longlong)puVar27);
                    }
                    else {
                      *(undefined **)(puVar24 + lVar22 + -0x28) = &UNK_18022408d;
                      uVar16 = FUN_180002bb4();
                      sVar3 = *(short *)(uVar26 + 0x266);
                      *(undefined4 *)(uVar26 - 0x34) = uVar16;
                      puVar25 = puVar24 + lVar22;
                      if (0x7154 < sVar3) goto code_r0x000180222e87;
                      *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + 3;
                    }
                    goto code_r0x000180222916;
                  }
                }
                lVar20 = *(longlong *)(*(longlong *)(uVar26 + 0x90) + 0x160);
                *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + -0x10;
                *(undefined8 *)(uVar26 + 0x70) = *(undefined8 *)(lVar20 + -0x3c92);
                if (*(short *)(uVar26 + 0x25e) < 0x5df4) {
                  *(longlong *)(uVar26 + 0x338) = *(longlong *)(uVar26 + 0x70) + 0x342c;
                  goto code_r0x000180222916;
                }
                if (*(short *)(uVar26 + 0x27e) < 0x3bb5) {
                  if ((*(byte *)(uVar26 + 0x2cc) & 1) == 0) goto code_r0x000180224152;
                  *(undefined2 *)(uVar26 + 0x25e) = 0xdbc;
                  *(undefined4 *)(uVar26 + 0x270) = 8;
                  goto code_r0x000180222916;
                }
                *(longlong *)(uVar26 + 0x138) = *(longlong *)(uVar26 + 0x2e0) + -0x2af9;
                if (0x17dc < *(short *)(uVar26 + 0x25e)) {
                  *(short *)(uVar26 + 0x25e) = -(-0x1692 - *(short *)(uVar26 + 0x25e));
                  *(ulonglong *)(uVar26 + 0x130) = uVar26 + 0x280;
                  if (*(short *)(uVar26 + 0x25e) < 0x1e6f) {
                    iVar15 = *(int *)(*(longlong *)(uVar26 + 0x130) + 0xc0);
                    lVar20 = *(longlong *)(uVar26 + 0x368);
                    iVar5 = *(int *)(uVar26 + 0x3b0);
                    lVar21 = *(longlong *)(uVar26 + 0x3b8);
                    iVar6 = *(int *)(uVar26 + 0x398);
                    lVar9 = *(longlong *)(uVar26 + 0x338);
                    *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + 0x24;
                    iVar7 = *(int *)(uVar26 + 0x344);
                    uVar17 = *(undefined8 *)(uVar26 + 0x138);
                    *(longlong *)(uVar26 - 0x18) = *(longlong *)(uVar26 + 800) + -0x7c99;
                    *(longlong *)(uVar26 - 0x20) = lVar9 + -0x342c;
                    *(int *)(uVar26 - 0x24) = iVar6 + -0x6825;
                    *(longlong *)(uVar26 - 0x30) = lVar21 + -0x7869;
                    *(undefined8 *)(puVar24 + lVar22 + -0x20) = *(undefined8 *)(uVar26 - 0x30);
                    *(undefined4 *)(puVar24 + lVar22 + -0x18) = *(undefined4 *)(uVar26 - 0x24);
                    *(undefined8 *)(puVar24 + lVar22 + -0x10) = *(undefined8 *)(uVar26 - 0x20);
                    *(int *)(puVar24 + lVar22 + -8) = iVar7 + -0x6154;
                    *(undefined **)(puVar24 + lVar22 + -0x48) = &UNK_180223e52;
                    uVar16 = FUN_18056e358(uVar17,iVar15 + -0x7c8d,lVar20 + -0x3626,iVar5 + -0x592f)
                    ;
                    **(undefined4 **)(uVar26 - 0x18) = uVar16;
                  }
                  else {
                    *(short *)(uVar26 + 0x25e) = *(short *)(uVar26 + 0x25e) + 0x6cde;
                    *(int *)(uVar26 + 0x118) = *(int *)(uVar26 + 0x24c) + 0x10;
                    *(longlong *)(uVar26 + 0x110) = *(longlong *)(uVar26 + 0x378) + -0x6446;
                    if (0x5b10 < *(short *)(uVar26 + 0x25e)) goto code_r0x000180222b55;
                    *(undefined4 *)(uVar26 + 0x270) = *(undefined4 *)(uVar26 + 0x118);
                    *(int *)(uVar26 + 0x340) = **(int **)(uVar26 + 0x110) + 0x7c8d;
                  }
                  goto code_r0x000180222916;
                }
                *(short *)(uVar26 + 0x264) = *(short *)(uVar26 + 0x264) + 0x3db4;
                puVar23 = puVar24 + lVar22;
                if (0x188c < *(short *)(uVar26 + 0x264)) goto code_r0x000180223525;
                *(undefined4 *)(uVar26 + 0x44) = *(undefined4 *)(uVar26 + 0x360);
                puVar25 = puVar24 + lVar22;
                if (0x75d8 < *(short *)(uVar26 + 0x264)) goto code_r0x000180222e87;
                *(int *)(uVar26 + 0xec) = *(int *)(uVar26 + 0x44) + -0x147;
                if (*(short *)(uVar26 + 0x264) < 0x5490) {
                  *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + -0xb;
                  *(undefined4 *)(*(longlong *)(uVar26 + 0x308) + -0x644e) =
                       *(undefined4 *)(uVar26 + 0xec);
                  goto code_r0x000180222916;
                }
                *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + -0x1a;
                sVar3 = *(short *)(uVar26 + 0x266);
                *(undefined8 *)(uVar26 - 0x10) = *(undefined8 *)(uVar26 + 800);
                puVar24 = puVar24 + lVar22;
                if (sVar3 < 0x6838) {
                  *(undefined4 *)(*(longlong *)(uVar26 + 0x308) + -0x644e) =
                       *(undefined4 *)(*(longlong *)(uVar26 - 0x10) + -0x7c99);
                  goto code_r0x000180222916;
                }
              }
              lVar22 = *(longlong *)(uVar26 - 8);
              *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + 3;
              *(bool *)(uVar26 + 0x5f) =
                   *(int *)(lVar22 + -0x7c99) == *(int *)(uVar26 + 0x2a8) + -0x6bcd;
              if (0x4c10 < *(short *)(uVar26 + 0x25e)) goto code_r0x000180224127;
              *(undefined1 *)(uVar26 + 0x330) = 0;
              *(byte *)(uVar26 + 0x330) = *(byte *)(uVar26 + 0x5f) & 1;
              if (*(short *)(uVar26 + 0x25e) < 0x2fe8) goto code_r0x000180222916;
              *(short *)(uVar26 + 0x25e) = *(short *)(uVar26 + 0x25e) + 0x2885;
              if (*(short *)(uVar26 + 0x25e) < 0x1fc9) {
                *(ulonglong *)(uVar26 + 0x160) = uVar26 + 0x280;
                puVar23 = puVar24;
                if (*(short *)(uVar26 + 0x25e) < 0x91c) {
                  *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + 0x12;
                  *(int *)(uVar26 + 0x398) =
                       *(int *)(*(longlong *)(*(longlong *)(uVar26 + 0x160) + 8) + -0x263b) + 0x6825
                  ;
                  goto code_r0x000180222916;
                }
code_r0x000180223525:
                *(short *)(uVar26 + 0x262) = -(-0x639c - *(short *)(uVar26 + 0x262));
                *(ulonglong *)(uVar26 + 0x238) = uVar26 + 0x280;
                if (0x4827 < *(short *)(uVar26 + 0x262)) goto code_r0x000180222b55;
                *(longlong *)(uVar26 + 0x230) = *(longlong *)(uVar26 + 0x238) + 0x98;
                if (0x1b65 < *(short *)(uVar26 + 0x262)) goto code_r0x000180223710;
                lVar22 = **(longlong **)(uVar26 + 0x230);
                *(int *)(uVar26 + 0x270) = -(-1 - *(int *)(uVar26 + 0x24c));
                bVar28 = lRam000000018085df78 == lVar22 + -0x2ac;
                *(undefined1 *)(uVar26 + 0x2d8) = 0;
                *(bool *)(uVar26 + 0x2d8) = bVar28;
                goto code_r0x000180222916;
              }
            } while( true );
          }
          if ((*(byte *)(uVar26 + 0x2d8) & 1) == 0) goto code_r0x000180223642;
          *(undefined4 *)(uVar26 + 0x270) = 0x18;
          *(undefined2 *)(uVar26 + 0x268) = 0x7e5;
        }
      }
      else {
code_r0x000180222c54:
        *(short *)(uVar26 + 0x26a) = -(-0x7840 - *(short *)(uVar26 + 0x26a));
        *(int *)(uVar26 + 0x1b4) = *(int *)(uVar26 + 0x3d0) + -0x4819;
        if (*(short *)(uVar26 + 0x26a) < 0xda7) {
          *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + 0xb;
          *(undefined4 *)(*(longlong *)(uVar26 + 0x378) + -0x6446) = *(undefined4 *)(uVar26 + 0x1b4)
          ;
        }
        else {
          *(undefined2 *)(uVar26 + 0x26e) = 0x773;
          *(undefined4 *)(uVar26 + 0x270) = 0x22;
        }
      }
      goto code_r0x000180222916;
    }
    *(undefined2 *)(uVar26 - 0x36) = 0x59d3;
    *(ulonglong *)(uVar26 - 0x40) = uVar26 + 0x280;
    *(undefined **)(puVar24 + -8) = &UNK_1802240e5;
    lVar22 = FUN_180746640(uVar26 + 0x280,0x10,0x10);
    lVar22 = -lVar22;
    puVar23 = puVar24 + lVar22;
    uVar17 = *(undefined8 *)(uVar26 - 0x40);
    iVar15 = *(int *)(uVar26 + 0x24c);
    sVar3 = *(short *)(uVar26 - 0x36);
    sVar4 = *(short *)(uVar26 + 0x26a);
    *(longlong *)(uVar26 - 0x48) = (longlong)puVar24 + lVar22;
    *(undefined8 *)(uVar26 - 0x50) = uVar17;
    *(int *)(uVar26 - 0x54) = iVar15 + -0x15;
    if (sVar4 < sVar3) {
      *(undefined4 *)(uVar26 + 0x270) = *(undefined4 *)(uVar26 - 0x54);
      *(longlong *)(*(longlong *)(uVar26 - 0x50) + 0xf0) = *(longlong *)(uVar26 - 0x48) + 0x11f5;
      *(undefined8 *)(uVar26 - 0x60) = 0;
      *(undefined8 *)(uVar26 - 0x68) = 0x10;
      *(undefined **)(puVar24 + lVar22 + -8) = &UNK_180224206;
      lVar20 = FUN_180746640();
      lVar20 = -lVar20;
      *(undefined1 **)(uVar26 + 0x378) = puVar24 + lVar20 + lVar22 + 0x6446;
      *(undefined **)(puVar24 + lVar20 + lVar22 + -8) = &UNK_180224222;
      lVar21 = FUN_180746640();
      *(undefined1 **)(uVar26 + 800) =
           puVar24 + (((lVar20 + lVar22) - lVar21) - (*(longlong *)(uVar26 - 0x60) + -0x7c99));
    }
    else {
code_r0x000180222b55:
      *(ulonglong *)(uVar26 + 0x1d8) = uVar26 + 800;
      if (*(short *)(uVar26 + 0x26a) < 0x31b7) {
        lVar22 = *(longlong *)(uVar26 + 0x390);
        *(undefined4 *)(**(longlong **)(uVar26 + 0x1d8) + -0x7c99) = 0;
        *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + -0x1c;
        *(undefined8 *)(lVar22 + -0x4cc1) = 0;
        *(undefined **)(puVar23 + -0x28) = &UNK_180223cfa;
        iVar15 = func_0x000180002d0c(0x18085df74,0,0);
        *(int *)(uVar26 + 0x38c) = iVar15 + 0x783a;
      }
      else {
        *(undefined2 *)(uVar26 + 0x192) = 0x3962;
        *(ulonglong *)(uVar26 + 0x188) = uVar26 + 0x280;
        *(undefined4 *)(uVar26 + 0x184) = 0;
        *(undefined **)(puVar23 + -8) = &UNK_180222e07;
        lVar22 = FUN_180746640();
        lVar22 = -lVar22;
        *(longlong *)(uVar26 + 0x178) = (longlong)puVar23 + lVar22;
        *(longlong *)(uVar26 + 0x170) = *(longlong *)(uVar26 + 0x188) + 0x88;
        *(int *)(uVar26 + 0x16c) = *(int *)(uVar26 + 0x24c) + *(int *)(uVar26 + 0x184) + -0xd;
        if (*(short *)(uVar26 + 0x26a) < *(short *)(uVar26 + 0x192)) {
code_r0x000180223710:
          *(ulonglong *)(uVar26 + 0x60) = uVar26 + 0x280;
          if (*(short *)(uVar26 + 0x26e) < 0xda2) {
            return (ulonglong)
                   *(uint *)(*(longlong *)(*(longlong *)(uVar26 + 0x60) + 0x88) + -0x644e);
          }
code_r0x000180223642:
          *(undefined2 *)(uVar26 + 0x27e) = 0x274b;
          *(undefined4 *)(uVar26 + 0x270) = 0x29;
        }
        else {
          *(undefined4 *)(uVar26 + 0x270) = *(undefined4 *)(uVar26 + 0x16c);
          **(longlong **)(uVar26 + 0x170) = *(longlong *)(uVar26 + 0x178) + 0x644e;
          *(undefined8 *)(uVar26 + 0xb0) = 0x2107fdb272e7248a;
          *(undefined8 *)(uVar26 + 0xa8) = 0x10;
          *(undefined **)(puVar23 + lVar22 + -8) = &UNK_1802234ae;
          lVar20 = FUN_180746640();
          lVar20 = -lVar20;
          *(undefined1 **)(uVar26 + 0x358) = puVar23 + lVar20 + lVar22 + 0x7e07;
          *(undefined **)(puVar23 + lVar20 + lVar22 + -8) = &UNK_1802234cd;
          lVar21 = FUN_180746640();
          *(undefined1 **)(uVar26 + 0x3e0) = puVar23 + ((lVar20 + lVar22) - lVar21) + 0x3c92;
        }
      }
    }
  }
  goto code_r0x000180222916;
code_r0x000180222e82:
  *(undefined4 *)(uVar26 + 0x270) = 0x26;
  *(undefined2 *)(uVar26 + 0x26c) = 0x37f7;
  goto code_r0x000180222916;
  while( true ) {
    *(short *)(uVar26 + 0x25e) = *(short *)(uVar26 + 0x25e) + 0x48b9;
    *(int *)(uVar26 + 0x34) = -(-1 - *(int *)(uVar26 + 0x24c));
    *(longlong *)(uVar26 + 0x1c8) = *(longlong *)(uVar26 + 0x3c8) + -0x684d;
    if (0x462b < *(short *)(uVar26 + 0x25e)) goto code_r0x000180222e82;
    *(undefined4 *)(uVar26 + 0x270) = *(undefined4 *)(uVar26 + 0x34);
    *(int *)(uVar26 + 0x1bc) = *(int *)(uVar26 + 0x388) + -0x30a6;
    if (*(short *)(uVar26 + 0x25e) < 0x39ca) break;
code_r0x00018022317f:
    *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + -3;
    *(undefined4 *)(uVar26 + 0x1d4) = *(undefined4 *)(uVar26 + 0x2f4);
    if (*(short *)(uVar26 + 0x26a) < 0x56c9) {
      *(int *)(uVar26 + 0x1d0) = *(int *)(uVar26 + 0x1d4) + -0x7a25;
      puVar23 = puVar25;
      if (0x3305 < *(short *)(uVar26 + 0x26a)) goto code_r0x000180222b55;
      *(ulonglong *)(uVar26 + 8) = uVar26 + 0x280;
      if (*(short *)(uVar26 + 0x26a) < 0x6cec) {
        *(undefined4 *)(*(longlong *)(*(longlong *)(uVar26 + 8) + 8) + -0x263b) =
             *(undefined4 *)(uVar26 + 0x1d0);
        goto code_r0x000180222916;
      }
      *(ulonglong *)(uVar26 + 0xf8) = uVar26 + 0x2b0;
      if (*(short *)(uVar26 + 0x25e) < 0x423) {
        lVar22 = *(longlong *)(**(longlong **)(uVar26 + 0xf8) + -0x6013);
        *(int *)(uVar26 + 0x270) = *(int *)(uVar26 + 0x24c) + -0xd;
        *(longlong *)(uVar26 + 0x3b8) = lVar22 + 0x7869;
        goto code_r0x000180222916;
      }
    }
  }
  uVar17 = *(undefined8 *)(uVar26 + 0x1c8);
  *(longlong *)(uVar26 + 0x1c0) = *(longlong *)(uVar26 + 0x2e8) + -0x6e65;
  uVar16 = *(undefined4 *)(uVar26 + 0x1bc);
  uVar8 = *(undefined8 *)(uVar26 + 0x1c0);
  *(undefined **)(puVar25 + -0x28) = &UNK_180222c2f;
  uVar16 = FUN_180085310(uVar17,uVar16,uVar8,0);
  *(undefined4 *)(uVar26 + 0x1b8) = uVar16;
code_r0x000180222916:
  do {
    uVar19 = (ulonglong)*(uint *)(uVar26 + 0x270);
    *(ulonglong *)(uVar26 + 0x250) = uVar19;
    *(uint *)(uVar26 + 0x24c) = *(uint *)(uVar26 + 0x270);
    *(ulonglong *)(uVar26 + 0x240) = uVar19 - 0x2a;
  } while (0x29 < uVar19 && uVar19 - 0x2a != 0);
                    /* WARNING: Could not recover jumptable at 0x000180222956. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar19 = (*(code *)(&UNK_1802244d8 + *(int *)(&UNK_1802244d8 + *(longlong *)(uVar26 + 0x250) * 4))
           )(*(longlong *)(uVar26 + 0x250),
             &UNK_1802244d8 + *(int *)(&UNK_1802244d8 + *(longlong *)(uVar26 + 0x250) * 4));
  return uVar19;
}

