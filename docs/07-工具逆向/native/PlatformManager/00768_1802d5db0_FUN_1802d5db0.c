
/* WARNING: Control flow encountered bad instruction data */

ulonglong FUN_1802d5db0(longlong param_1,undefined8 param_2,ulonglong param_3)

{
  int *piVar1;
  uint uVar2;
  short sVar3;
  uint uVar4;
  undefined8 uVar5;
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  undefined1 auVar11 [16];
  undefined1 auVar12 [16];
  ulonglong *puVar13;
  int iVar14;
  undefined4 uVar15;
  longlong lVar16;
  ulonglong uVar17;
  longlong lVar18;
  longlong lVar19;
  undefined8 uVar20;
  longlong lVar21;
  undefined8 *puVar22;
  ulonglong *puVar23;
  undefined1 *puVar24;
  undefined1 *puVar25;
  undefined1 *puVar26;
  undefined1 *puVar27;
  undefined1 *puVar28;
  undefined1 *puVar29;
  ulonglong unaff_RBP;
  ulonglong uVar30;
  ulonglong uVar31;
  ulonglong unaff_RSI;
  longlong unaff_RDI;
  ulonglong in_R11;
  undefined8 unaff_R12;
  undefined8 unaff_R13;
  ulonglong unaff_R14;
  longlong unaff_R15;
  
  puVar13 = (ulonglong *)register0x00000020;
  do {
    uVar31 = unaff_RBP;
    puVar23 = puVar13;
    *puVar23 = ~*puVar23;
    puVar23[-1] = (ulonglong)&UNK_1802d5dbd;
    lVar16 = func_0x000180312561();
    puVar23[-1] = unaff_R15;
    puVar23[-1] = unaff_R15;
    puVar23[-2] = unaff_R15;
    lVar21 = puVar23[-2];
    puVar23[-2] = unaff_R14;
    puVar23[-3] = unaff_R13;
    uVar30 = uVar31 & 0x3616;
    lVar18 = *(longlong *)(in_R11 + 0x1b);
    puVar23[-4] = unaff_R14;
    if (lVar21 == lVar18) {
      *(int *)(param_1 + 0x60) = (int)lVar16;
      *(longlong *)(uVar30 - 0x70) = lVar16;
      *(undefined8 *)(uVar30 - 0x78) = 0x10;
      puVar23[-5] = (ulonglong)&UNK_1802d5cc5;
      lVar18 = FUN_180746640();
      lVar18 = -lVar18;
      *(int *)(uVar30 + 0x90) = *(int *)(uVar30 + 0x7c) + -3;
      *(longlong *)(uVar30 + 0x118) = (longlong)puVar23 + lVar18 + 0x78d0;
      *(undefined **)((longlong)puVar23 + lVar18 + -0x28) = &UNK_1802d5cf4;
      lVar21 = FUN_180746640();
      *(longlong *)(uVar30 + 0xa0) = (longlong)puVar23 + (lVar18 - lVar21) + 0x24a6;
      do {
        uVar31 = (ulonglong)*(uint *)(uVar30 + 0x90);
        *(ulonglong *)(uVar30 + 0x80) = uVar31;
        *(uint *)(uVar30 + 0x7c) = *(uint *)(uVar30 + 0x90);
        *(ulonglong *)(uVar30 + 0x70) = uVar31 - 0xb;
      } while (10 < uVar31 && uVar31 - 0xb != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802d5665. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      uVar30 = (*(code *)(&UNK_1802d5d78 +
                         *(int *)(&UNK_1802d5d78 + *(longlong *)(uVar30 + 0x80) * 4)))
                         (*(longlong *)(uVar30 + 0x80),
                          &UNK_1802d5d78 +
                          *(int *)(&UNK_1802d5d78 + *(longlong *)(uVar30 + 0x80) * 4));
      return uVar30;
    }
    uVar17 = lVar16 * unaff_RSI;
    puVar23[-4] = unaff_R13;
    *(ulonglong **)(uVar30 + 0x15) = puVar23 + -4;
    *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + uVar17;
    unaff_R14 = unaff_R14 ^ *(ulonglong *)(unaff_R15 + 0x1f);
    uVar30 = puVar23[-4];
    puVar23[-4] = unaff_R15;
    *(longlong *)(param_1 + 0x10) = *(longlong *)(param_1 + 0x10) + uVar17;
    param_3 = ~param_3;
    auVar11._8_8_ = 0;
    auVar11._0_8_ = uVar17;
    auVar12._8_8_ = 0;
    auVar12._0_8_ = unaff_RSI;
    auVar11 = auVar11 * auVar12;
    *(ulonglong **)((uVar31 & 0x1016) + 0x15) = puVar23 + -3;
    if ((uVar30 | 0x1fba) != 0) {
      piVar1 = (int *)(unaff_RSI + unaff_RDI * 8);
      *piVar1 = *piVar1 + 1;
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    puVar23[-4] = auVar11._0_8_;
    puVar23[-5] = unaff_R15;
    auVar6._8_8_ = 0;
    auVar6._0_8_ = auVar11._8_8_;
    lVar18 = SUB168(auVar11 / auVar6,0);
    uVar30 = SUB168(auVar11 % auVar6,0);
    *(longlong *)(param_1 + 0x10) = *(longlong *)(param_1 + 0x10) + lVar18;
    in_R11 = in_R11 & 0xffffffffffffff00;
    unaff_RDI = -unaff_RDI;
    *(longlong *)(param_1 + 0x10) = *(longlong *)(param_1 + 0x10) + lVar18;
    auVar7._8_8_ = 0;
    auVar7._0_8_ = uVar30;
    auVar9._8_8_ = uVar30;
    auVar9._0_8_ = lVar18;
    uVar30 = SUB168(auVar9 % auVar7,0);
    param_1 = 0x14f2;
    puVar13 = puVar23 + -5;
    unaff_RBP = uVar31 & 0x1016;
  } while (unaff_RSI == *(ulonglong *)(unaff_RDI + 0x17));
  puVar23[-6] = unaff_R13;
  auVar8._8_8_ = 0;
  auVar8._0_8_ = uVar30;
  auVar10._8_8_ = uVar30;
  auVar10._0_8_ = SUB168(auVar9 / auVar7,0);
  uVar31 = uVar31 & 0x16;
  puVar23[-7] = unaff_R12;
  LOCK();
  uVar30 = *(ulonglong *)(puVar23[-7] + 0x19);
  *(ulonglong *)(puVar23[-7] + 0x19) = param_3;
  UNLOCK();
  puVar23[-6] = (ulonglong)&UNK_1802d60af;
  lVar18 = FUN_180746640(0x14f2,SUB168(auVar10 % auVar8,0),uVar30);
  lVar18 = -lVar18;
  puVar28 = (undefined1 *)((longlong)puVar23 + lVar18 + -0x28);
  puVar27 = (undefined1 *)((longlong)puVar23 + lVar18 + -0x28);
  puVar29 = (undefined1 *)((longlong)puVar23 + lVar18 + -0x28);
  puVar24 = (undefined1 *)((longlong)puVar23 + lVar18 + -0x28);
  puVar25 = (undefined1 *)((longlong)puVar23 + lVar18 + -0x28);
  puVar26 = (undefined1 *)((longlong)puVar23 + lVar18 + -0x28);
  *(longlong *)(uVar31 + 0x7e0) = (longlong)puVar23 + lVar18 + -0x28;
  if (*(short *)(uVar31 + 0x83e) < *(short *)(uVar31 + 0x7f6)) {
    *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x58;
    *(longlong *)(uVar31 + 0xa98) = *(longlong *)(uVar31 + 0x7e0) + 0x587c;
    *(undefined8 *)(uVar31 - 0x78) = 0;
    *(undefined **)((longlong)puVar23 + lVar18 + -0x30) = &UNK_1802dc9b7;
    lVar21 = FUN_180746640();
    *(longlong *)(uVar31 + 0x8e0) =
         (longlong)puVar23 +
         (((lVar18 + -0x28) - lVar21) - (*(longlong *)(uVar31 - 0x78) + -0x3ff0));
  }
  else {
    *(ulonglong *)(uVar31 + 0x200) = uVar31 + 0x890;
    *(longlong *)(uVar31 + 0x1f8) = *(longlong *)(uVar31 + 0xc10) + -0x6332;
    if (*(short *)(uVar31 + 0x83e) < 0x295b) {
      *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x1c;
      uVar20 = *(undefined8 *)(uVar31 + 0x1f8);
      *(longlong *)(uVar31 + 0x1f0) = *(longlong *)(*(longlong *)(uVar31 + 0x200) + 0x20) + -0x41ce;
      *(undefined **)((longlong)puVar23 + lVar18 + -0x50) = &UNK_1802d99e7;
      uVar20 = func_0x0001807466ac(1,uVar20);
      **(undefined8 **)(uVar31 + 0x1f0) = uVar20;
    }
    else {
      *(ulonglong *)(uVar31 + 0x5d0) = uVar31 + 0xc30;
      if (0x33ff < *(short *)(uVar31 + 0x856)) {
        return (ulonglong)*(uint *)(**(longlong **)(uVar31 + 0x5d0) + -0x7490);
      }
      do {
        if (0x3457 < *(short *)(uVar31 + 0x874)) {
          iVar14 = **(int **)(*(longlong *)(uVar31 + 0x8f0) + -0x6471);
          *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 5;
          *(int *)(uVar31 + 3000) = iVar14 + 0x429c;
          goto code_r0x0001802d5f64;
        }
        *(ulonglong *)(uVar31 + 0x7a0) = uVar31 + 0x890;
        if (0x44f9 < *(short *)(uVar31 + 0x85a)) {
          lVar18 = *(longlong *)(*(longlong *)(uVar31 + 0x7a0) + 0x1c8);
          *(int *)(uVar31 + 0x880) = -(-0xe - *(int *)(uVar31 + 0x824));
          *(longlong *)(uVar31 + 0xb60) = lVar18 + 0x62e;
          goto code_r0x0001802d5f64;
        }
        *(int *)(uVar31 + 0x880) = -(-0x17 - *(int *)(uVar31 + 0x824));
        *(short *)(uVar31 + 0xdac) = *(short *)(uVar31 + 0xdac) + 0x1672;
        if (0x1402 < *(short *)(uVar31 + 0xdac)) {
          *(undefined4 *)(*(longlong *)(uVar31 + 0xc30) + -0x7490) = 3;
          goto code_r0x0001802d5f64;
        }
        while( true ) {
          while( true ) {
            *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x35;
            *(undefined8 *)(uVar31 + 0x5a0) = *(undefined8 *)(uVar31 + 0xd48);
            if (*(short *)(uVar31 + 0x85e) < 0x523f) {
              *(longlong *)(uVar31 + 0x980) =
                   *(longlong *)(*(longlong *)(uVar31 + 0x5a0) + -0x5784) + 0x475;
              goto code_r0x0001802d5f64;
            }
            if (0x5047 < *(short *)(uVar31 + 0x848)) {
              *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x21;
              *(longlong *)(*(longlong *)(uVar31 + 0x9e0) + -0x617) =
                   *(longlong *)(uVar31 + 0x928) + -0x162e;
              goto code_r0x0001802d5f64;
            }
            *(short *)(uVar31 + 0x876) = *(short *)(uVar31 + 0x876) + 0x4dd5;
            *(ulonglong *)(uVar31 + 0x678) = uVar31 + 0x890;
            if (0x4a3d < *(short *)(uVar31 + 0x876)) {
              lVar18 = *(longlong *)(*(longlong *)(uVar31 + 0x678) + 0x150);
              *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x41;
              *(int *)(uVar31 + 0xbe4) = **(int **)(lVar18 + -0x617) + 0xe75;
              goto code_r0x0001802d5f64;
            }
            *(undefined8 *)(uVar31 + 0x218) = *(undefined8 *)(uVar31 + 0x980);
            if (*(short *)(uVar31 + 0x85e) < 0x1e77) break;
            uVar2 = *(uint *)(*(longlong *)(uVar31 + 0x218) + -0x471);
            *(ulonglong *)(uVar31 + 0x210) = uVar31 + 0x890;
            *(uint *)(uVar31 + 0x20c) = (uVar2 ^ 0xffffffff | 0xffffffef) ^ 0xffffffff;
            if (*(short *)(uVar31 + 0x85e) < 0x2ae0) goto code_r0x0001802db04d;
            *(short *)(uVar31 + 0x85e) = *(short *)(uVar31 + 0x85e) + 0x669c;
            sVar3 = *(short *)(uVar31 + 0x85e);
            *(int *)(uVar31 - 0xc) = -(-0x40 - *(int *)(uVar31 + 0x824));
            if (sVar3 < 0x12e4) {
              *(undefined4 *)(uVar31 + 0x880) = *(undefined4 *)(uVar31 - 0xc);
              *(int *)(*(longlong *)(uVar31 + 0x210) + 0x1f0) = *(int *)(uVar31 + 0x20c) + 0xca;
              goto code_r0x0001802d5f64;
            }
            *(short *)(uVar31 + 0x858) = *(short *)(uVar31 + 0x858) + 0x6395;
            *(ulonglong *)(uVar31 + 0x5c0) = uVar31 + 0xc70;
            if (*(short *)(uVar31 + 0x858) < 0x5c79) {
              if (**(int **)(uVar31 + 0x5c0) == 0x4b4c) {
                *(undefined2 *)(uVar31 + 0x842) = 0x5ba;
                *(undefined4 *)(uVar31 + 0x880) = 5;
              }
              else {
                *(undefined2 *)(uVar31 + 0x85a) = 0x240;
                *(undefined4 *)(uVar31 + 0x880) = 0x3c;
              }
              goto code_r0x0001802d5f64;
            }
            *(undefined4 *)(uVar31 + 0x3bc) = *(undefined4 *)(uVar31 + 0xa00);
            *(longlong *)(uVar31 + 0x3b0) = *(longlong *)(uVar31 + 0x920) + -0x6cbe;
            if (*(short *)(uVar31 + 0x86e) < 0x7ca3) {
              *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x30;
              *(longlong *)(uVar31 + 0xe00) = *(longlong *)(uVar31 + 0xb70) + -0x2b38;
              *(int *)(uVar31 + 0xdd0) = *(int *)(uVar31 + 0x988) + 0xf9a;
              *(longlong *)(uVar31 + 0xdc0) = *(longlong *)(uVar31 + 0x8c0) + -0xdc6;
              *(int *)(uVar31 + 0xde8) = *(int *)(uVar31 + 0x3bc) + 0x2eac;
              *(longlong *)(uVar31 + 0xe18) = *(longlong *)(uVar31 + 0x3b0) + 0x7bc8;
              *(undefined2 *)(uVar31 + 0xe4e) = 0x6e83;
              *(undefined4 *)(uVar31 + 0xe50) = 4;
              *(longlong *)(uVar31 + 0x3a8) = *(longlong *)(uVar31 + 0xc30) + -0x7490;
              *(longlong *)(uVar31 + 0x3a0) = (longlong)puVar23 + lVar18 + -0x28;
              do {
                uVar30 = (ulonglong)*(uint *)(uVar31 + 0xe50);
                *(ulonglong *)(uVar31 + 0x398) = uVar30;
                *(uint *)(uVar31 + 0x394) = *(uint *)(uVar31 + 0xe50);
                *(ulonglong *)(uVar31 + 0x388) = uVar30 - 0xe;
              } while (0xd < uVar30 && uVar30 - 0xe != 0);
                    /* WARNING: Could not emulate address calculation at 0x0001802d899f */
                    /* WARNING: Treating indirect jump as call */
              uVar30 = (*(code *)(&UNK_1802dcc58 +
                                 *(int *)(&UNK_1802dcc58 + *(longlong *)(uVar31 + 0x398) * 4)))
                                 (*(longlong *)(uVar31 + 0x398),
                                  &UNK_1802dcc58 +
                                  *(int *)(&UNK_1802dcc58 + *(longlong *)(uVar31 + 0x398) * 4));
              return uVar30;
            }
            *(short *)(uVar31 + 0x85a) = *(short *)(uVar31 + 0x85a) + 0x25c4;
            *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x25;
            if (*(short *)(uVar31 + 0x85a) < 0x11b) {
              *(undefined2 *)(uVar31 + 0xbe) = 0x7dd4;
              *(ulonglong *)(uVar31 + 0xb0) = uVar31 + 0x890;
              *(undefined **)((longlong)puVar23 + lVar18 + -0x30) = &UNK_1802dae56;
              lVar21 = FUN_180746640(uVar31 + 0x890,0x10,0x10);
              lVar21 = -lVar21;
              *(longlong *)(uVar31 + 0x638) = (longlong)puVar23 + lVar21 + lVar18 + -0x28;
              *(longlong *)(uVar31 + 0x630) = *(longlong *)(uVar31 + 0xb0) + 0x2e0;
              if (*(short *)(uVar31 + 0xbe) <= *(short *)(uVar31 + 0x83e))
              goto code_r0x0001802d7264;
              **(longlong **)(uVar31 + 0x630) = *(longlong *)(uVar31 + 0x638) + 0x2cb7;
              *(undefined8 *)(uVar31 + 0x628) = 0;
              *(undefined8 *)(uVar31 + 0x620) = 0x10;
              *(undefined **)((longlong)puVar23 + lVar21 + lVar18 + -0x30) = &UNK_1802d6fe3;
              lVar16 = FUN_180746640();
              lVar16 = -lVar16;
              *(longlong *)(uVar31 + 0xc60) = (longlong)puVar23 + lVar16 + lVar21 + lVar18 + 0x24c7;
              *(undefined **)((longlong)puVar23 + lVar16 + lVar21 + lVar18 + -0x30) = &UNK_1802d7002
              ;
              lVar19 = FUN_180746640();
              *(longlong *)(uVar31 + 0x8f0) =
                   *(longlong *)(uVar31 + 0x628) -
                   ((*(longlong *)(uVar31 + 0x628) -
                    ((longlong)puVar23 + ((lVar16 + lVar21 + lVar18 + -0x28) - lVar19))) +
                   *(longlong *)(uVar31 + 0x628) + -0x6471);
              *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x69;
              goto code_r0x0001802d5f64;
            }
            *(short *)(uVar31 + 0x85a) = *(short *)(uVar31 + 0x85a) + 0x5145;
            *(ulonglong *)(uVar31 + 0x608) = uVar31 + 0x98c;
            *(int *)(uVar31 + 0x604) = *(int *)(uVar31 + 0xac0) + -0x43ec;
            if (0x1548 < *(short *)(uVar31 + 0x85a)) {
              *(int *)(*(longlong *)(uVar31 + 0xaa8) + -0x74c) =
                   *(int *)(uVar31 + 0x604) + **(int **)(uVar31 + 0x608) + -0x61b2;
              goto code_r0x0001802d5f64;
            }
            *(short *)(uVar31 + 0x85a) = *(short *)(uVar31 + 0x85a) + 0x5f3c;
            *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x19;
            *(longlong *)(uVar31 + 0x1a0) = *(longlong *)(uVar31 + 0xd68) + -0x6970;
            if (0xbca < *(short *)(uVar31 + 0x85a)) {
              *(longlong *)(uVar31 + 0x8e8) = **(longlong **)(uVar31 + 0x1a0) + 0xfca;
              goto code_r0x0001802d5f64;
            }
          }
          if (0x2aea < *(short *)(uVar31 + 0x83c)) {
            if ((*(byte *)(uVar31 + 0x8a0) & 1) == 0) {
              *(undefined4 *)(uVar31 + 0x880) = 0x54;
              *(undefined2 *)(uVar31 + 0x846) = 0x325b;
            }
            else {
              *(undefined2 *)(uVar31 + 0x84a) = 0x36;
              *(undefined4 *)(uVar31 + 0x880) = 0x34;
            }
            goto code_r0x0001802d5f64;
          }
          *(ulonglong *)(uVar31 + 0xc0) = uVar31 + 0x890;
          if (0x27a < *(short *)(uVar31 + 0x868)) {
            lVar18 = *(longlong *)(*(longlong *)(uVar31 + 0xc0) + 0xa8);
            *(longlong *)(uVar31 + 0x590) = *(longlong *)(uVar31 + 0x898) + -0x1db;
            *(longlong *)(uVar31 + 0x598) = lVar18 + -0x6329;
            if (0x7ae6 < *(short *)(uVar31 + 0x868)) goto code_r0x0001802da810;
            uVar4 = **(uint **)(uVar31 + 0x598);
            uVar2 = **(uint **)(uVar31 + 0x590);
            *(undefined1 *)(uVar31 + 0x9f1) = 0;
            *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0xc;
            *(bool *)(uVar31 + 0x9f1) = uVar2 < uVar4;
            goto code_r0x0001802d5f64;
          }
          *(short *)(uVar31 + 0x878) = -(-0x6edf - *(short *)(uVar31 + 0x878));
          *(undefined4 *)(uVar31 + 0x5ac) = *(undefined4 *)(uVar31 + 0x8b8);
          if (*(short *)(uVar31 + 0x878) < 0x5d78) {
            *(short *)(uVar31 + 0x852) = *(short *)(uVar31 + 0x852) + 0x6b6d;
            *(longlong *)(uVar31 + 0x6d0) = *(longlong *)(uVar31 + 0xc88) + -0x3329;
            if (0x12eb < *(short *)(uVar31 + 0x852)) goto code_r0x0001802d8726;
            *(short *)(uVar31 + 0x852) = *(short *)(uVar31 + 0x852) + 0x695e;
            uVar2 = **(uint **)(uVar31 + 0x6d0);
            *(ulonglong *)(uVar31 + 0x6c8) = uVar31 + 0x890;
            *(uint *)(uVar31 + 0x6c4) = (uVar2 ^ 0xffffffff | 0xfffffffd) ^ 0xffffffff;
            if (0x57c6 < *(short *)(uVar31 + 0x852)) goto code_r0x0001802d952a;
            *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x3e;
            *(int *)(*(longlong *)(uVar31 + 0x6c8) + 0x2a0) = *(int *)(uVar31 + 0x6c4) + 0x316d;
            goto code_r0x0001802d5f64;
          }
          *(int *)(uVar31 + 0x6c0) = *(int *)(uVar31 + 0x5ac) + -0x184a;
          if (0x7f43 < *(short *)(uVar31 + 0x878)) {
            *(short *)(uVar31 + 0x870) = *(short *)(uVar31 + 0x870) + 0x1622;
            if (0x447e < *(short *)(uVar31 + 0x870)) goto code_r0x0001802daa22;
            if ((*(byte *)(uVar31 + 0xc40) & 1) != 0) goto code_r0x0001802d6d31;
            *(undefined4 *)(uVar31 + 0x880) = 0x87;
            *(undefined2 *)(uVar31 + 0x84c) = 0x3fce;
            goto code_r0x0001802d5f64;
          }
          *(short *)(uVar31 + 0x878) = *(short *)(uVar31 + 0x878) + 0x18a5;
          *(bool *)(uVar31 + 0x6bf) = *(int *)(uVar31 + 0x6c0) != 0;
          if (*(short *)(uVar31 + 0x878) < 0x4ac5) {
            if ((*(byte *)(uVar31 + 0x6bf) & 1) == 0) {
              *(undefined2 *)(uVar31 + 0x870) = 0x2546;
              *(undefined4 *)(uVar31 + 0x880) = 0xf;
            }
            else {
              *(undefined4 *)(uVar31 + 0x880) = 0x18;
              *(undefined2 *)(uVar31 + 0x876) = 0x1f3e;
            }
            goto code_r0x0001802d5f64;
          }
          *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 5;
          *(ulonglong *)(uVar31 + 0x6f0) = uVar31 + 0xcf8;
          *(longlong *)(uVar31 + 0x6e8) = *(longlong *)(uVar31 + 0xd68) + -0x6970;
          if (0x66e2 < *(short *)(uVar31 + 0x864)) {
            lVar18 = **(longlong **)(uVar31 + 0x6f0);
            lVar21 = **(longlong **)(uVar31 + 0x6e8);
            *(undefined1 *)(uVar31 + 0xd1c) = 0;
            *(bool *)(uVar31 + 0xd1c) = lVar21 == lVar18 + -0x2bac;
            goto code_r0x0001802d5f64;
          }
          *(undefined4 *)(uVar31 + 0x788) = *(undefined4 *)(uVar31 + 0xba0);
          if (*(short *)(uVar31 + 0x85a) < 0x1dc7) {
            *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x16;
            *(ulonglong *)(uVar31 + 0xd98) = (ulonglong)(*(int *)(uVar31 + 0x788) - 0x7ab2) + 0x6fba
            ;
            goto code_r0x0001802d5f64;
          }
          *(short *)(uVar31 + 0x838) = *(short *)(uVar31 + 0x838) + 0x1bfc;
          *(ulonglong *)(uVar31 + 0x198) = uVar31 + 0xc38;
          if (*(short *)(uVar31 + 0x838) < 0x5bc2) {
            iVar14 = **(int **)(**(longlong **)(uVar31 + 0x198) + -0x6fef);
            *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -8;
            *(int *)(uVar31 + 0xad0) = -(-0x71e6 - iVar14);
            goto code_r0x0001802d5f64;
          }
          *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x33;
          *(undefined8 *)(uVar31 + 0x28) = *(undefined8 *)(uVar31 + 0xcd8);
          if (*(short *)(uVar31 + 0x83e) < 0xf24) {
            *(longlong *)(*(longlong *)(uVar31 + 0xcc8) + -0x5a87) =
                 *(longlong *)(uVar31 + 0x28) + -0x2f6d;
            goto code_r0x0001802d5f64;
          }
          *(short *)(uVar31 + 0x86a) = *(short *)(uVar31 + 0x86a) + 0x7700;
          if (*(short *)(uVar31 + 0x86a) < 0x27ad) {
            *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x59;
            iVar14 = *(int *)(*(longlong *)(uVar31 + 0xb70) + -0x2cb7);
            *(undefined1 *)(uVar31 + 0xa40) = 0;
            *(bool *)(uVar31 + 0xa40) = iVar14 == 0;
            goto code_r0x0001802d5f64;
          }
          *(undefined8 *)(uVar31 + 0x588) = *(undefined8 *)(uVar31 + 0xc38);
          if (*(short *)(uVar31 + 0x83e) < 0x69ac) {
            *(int *)(uVar31 + 0xca8) = **(int **)(*(longlong *)(uVar31 + 0x588) + -0x6fef) + 0x6ac1;
            *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x1e;
            goto code_r0x0001802d5f64;
          }
          *(short *)(uVar31 + 0x848) = *(short *)(uVar31 + 0x848) + 0x50c;
          *(undefined8 *)(uVar31 + 0x148) = *(undefined8 *)(uVar31 + 0xb10);
          *(longlong *)(uVar31 + 0x140) = *(longlong *)(uVar31 + 0x9e0) + -0x617;
          if (*(short *)(uVar31 + 0x848) < 0x4a8c) break;
          *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0xc;
          if (0x5b26 < *(short *)(uVar31 + 0x848)) {
            lVar18 = **(longlong **)(uVar31 + 0x140);
            *(undefined1 *)(uVar31 + 0x978) = 0;
            *(bool *)(uVar31 + 0x978) = lVar18 == *(longlong *)(uVar31 + 0x148) + -0x7da7;
            goto code_r0x0001802d5f64;
          }
          *(undefined8 *)(uVar31 + 0x530) = *(undefined8 *)(uVar31 + 0x9b8);
          if (*(short *)(uVar31 + 0x85a) < 0x50d5) {
            *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x75;
            *(longlong *)(uVar31 + 0x9f8) =
                 *(longlong *)(uVar31 + 0x530) + (*(longlong *)(uVar31 + 0x950) + -0x735) * 0xc2 +
                 0x2682;
            goto code_r0x0001802d5f64;
          }
          if (0x13dd < *(short *)(uVar31 + 0x86e)) {
            if ((*(byte *)(uVar31 + 0xbf0) & 1) == 0) {
              *(undefined4 *)(uVar31 + 0x880) = 0x5a;
              *(undefined2 *)(uVar31 + 0x848) = 0x5793;
            }
            else {
              *(undefined2 *)(uVar31 + 0x83c) = 0x1cef;
              *(undefined4 *)(uVar31 + 0x880) = 0x6b;
            }
            goto code_r0x0001802d5f64;
          }
        }
        *(short *)(uVar31 + 0x83e) = *(short *)(uVar31 + 0x83e) + 0x2039;
        if (*(short *)(uVar31 + 0x83e) < 0x5b23) {
          *(int *)(uVar31 + 0x38) = *(int *)(uVar31 + 0x824) + 0x1b;
          if (0x22aa < *(short *)(uVar31 + 0x838)) goto code_r0x0001802dc6f0;
          *(undefined4 *)(uVar31 + 0x880) = *(undefined4 *)(uVar31 + 0x38);
          *(longlong *)(uVar31 + 0x9e8) =
               (longlong)*(int *)(*(longlong *)(uVar31 + 0xb70) + -0x2cb7) + 0x7ab9;
          goto code_r0x0001802d5f64;
        }
        *(short *)(uVar31 + 0x83e) = -(-0x5594 - *(short *)(uVar31 + 0x83e));
        *(ulonglong *)(uVar31 + 0x1b0) = uVar31 + 0xb70;
        if (*(short *)(uVar31 + 0x83e) < 0x5ea7) {
          *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x7e;
          *(undefined4 *)(**(longlong **)(uVar31 + 0x1b0) + -0x2cb7) = 0;
          goto code_r0x0001802d5f64;
        }
        if (1099 < *(short *)(uVar31 + 0x868)) {
          iVar14 = *(int *)(*(longlong *)(uVar31 + 0xb70) + -0x2cb7);
          *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0xc;
          *(longlong *)(uVar31 + 0xd10) = -(-0xafc - (longlong)iVar14);
          goto code_r0x0001802d5f64;
        }
        *(short *)(uVar31 + 0x86e) = *(short *)(uVar31 + 0x86e) + 0x495e;
        *(undefined8 *)(uVar31 + 0x268) = *(undefined8 *)(uVar31 + 0xc30);
      } while (*(short *)(uVar31 + 0x86e) < 0x4a4e);
      *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x40;
      iVar14 = *(int *)(*(longlong *)(uVar31 + 0x268) + -0x7490);
      *(undefined1 *)(uVar31 + 0xbf0) = 0;
      *(bool *)(uVar31 + 0xbf0) = iVar14 != 0;
    }
  }
  goto code_r0x0001802d5f64;
  while( true ) {
    *(longlong *)(uVar31 + 0x798) = *(longlong *)(uVar31 + 0x8b0) + -0x41ce;
    if (*(short *)(uVar31 + 0x87a) < 0x7130) {
      *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x22;
      uVar20 = **(undefined8 **)(uVar31 + 0x798);
      *(longlong *)(uVar31 + 0x40) = *(longlong *)(uVar31 + 0xb70) + -0x2cb7;
      uVar5 = *(undefined8 *)(uVar31 + 0x40);
      *(undefined **)(puVar26 + lVar18 + -0x28) = &UNK_1802db69e;
      lVar18 = FUN_180085374(uVar20,0x105,uVar5);
      *(longlong *)(uVar31 + 0xc68) = lVar18 + 0x5b31;
      goto code_r0x0001802d5f64;
    }
    *(short *)(uVar31 + 0x83e) = *(short *)(uVar31 + 0x83e) + 0x43a9;
    *(ulonglong *)(uVar31 + 0x280) = uVar31 + 0xb10;
    if (*(short *)(uVar31 + 0x83e) < 0x4b83) break;
code_r0x0001802db04d:
    *(int *)(uVar31 + 0x70c) = *(int *)(uVar31 + 0x824) + -0x72;
    *(longlong *)(uVar31 + 0x700) = *(longlong *)(uVar31 + 0xb70) + -0x2cb7;
    if (0x219c < *(short *)(uVar31 + 0x84c)) {
      *(undefined4 *)(uVar31 + 0x880) = *(undefined4 *)(uVar31 + 0x70c);
      *(longlong *)(uVar31 + 0x9a0) = (longlong)**(int **)(uVar31 + 0x700) + 0x19ec;
      goto code_r0x0001802d5f64;
    }
    *(undefined8 *)(uVar31 + 0xa8) = *(undefined8 *)(uVar31 + 0xbd8);
    *(longlong *)(uVar31 + 0xa0) = *(longlong *)(uVar31 + 0xac8) + -0x2b7b;
    if (0x3bbe < *(short *)(uVar31 + 0x87c)) {
      lVar18 = *(longlong *)(uVar31 + 0xa8);
      uVar20 = *(undefined8 *)(uVar31 + 0xa0);
      *(undefined **)(puVar28 + -0x28) = &UNK_1802daf2c;
      lVar18 = func_0x00018074670c(uVar20,lVar18 + -0x7a32);
      *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x3d;
      *(longlong *)(uVar31 + 0xd38) = lVar18 + 0x785a;
      goto code_r0x0001802d5f64;
    }
    *(short *)(uVar31 + 0x838) = *(short *)(uVar31 + 0x838) + 0x53ff;
    *(ulonglong *)(uVar31 + 0x570) = uVar31 + 0xad0;
    puVar27 = puVar28;
    if (*(short *)(uVar31 + 0x838) < 0x5838) {
      if (**(int **)(uVar31 + 0x570) == 0x71e6) {
        *(undefined4 *)(uVar31 + 0x880) = 0x2b;
        *(undefined2 *)(uVar31 + 0x87a) = 0x25ff;
      }
      else {
        *(undefined4 *)(uVar31 + 0x880) = 0x6d;
        *(undefined2 *)(uVar31 + 0x86c) = 0x2a61;
      }
      goto code_r0x0001802d5f64;
    }
code_r0x0001802daa22:
    *(undefined2 *)(uVar31 + 0x106) = 0x6cab;
    *(ulonglong *)(uVar31 + 0xf8) = uVar31 + 0x890;
    *(undefined **)(puVar27 + -8) = &UNK_1802daa4b;
    lVar18 = FUN_180746640(uVar31 + 0x890,0x10,0x10);
    lVar18 = -lVar18;
    *(longlong *)(uVar31 + 0x248) = (longlong)puVar27 + lVar18;
    *(longlong *)(uVar31 + 0x240) = *(longlong *)(uVar31 + 0xf8) + 0x3a8;
    if (*(short *)(uVar31 + 0x106) <= *(short *)(uVar31 + 0x83e)) {
      *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x18;
      *(undefined4 *)(uVar31 + 0x66c) = *(undefined4 *)(uVar31 + 0xbbc);
      if (*(short *)(uVar31 + 0x84a) < 0x2c83) {
        *(int *)(*(longlong *)(uVar31 + 0xc30) + -0x7490) = *(int *)(uVar31 + 0x66c) + -0x5d49;
      }
      else {
        *(ulonglong *)(uVar31 + 0x5b8) = uVar31 + 0x9d8;
        if (0x49c5 < *(short *)(uVar31 + 0x838)) goto code_r0x0001802d7264;
        lVar21 = **(longlong **)(uVar31 + 0x5b8);
        lVar16 = *(longlong *)(uVar31 + 0xa38);
        *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x2f;
        *(longlong *)(uVar31 + 0x5b0) = *(longlong *)(uVar31 + 0x9e8) + -0x7ab9;
        uVar20 = *(undefined8 *)(uVar31 + 0x5b0);
        *(undefined **)(puVar27 + lVar18 + -0x28) = &UNK_1802d7562;
        func_0x000180746604(lVar21 + -0x7899,lVar16 + -0x20e6,uVar20);
      }
      goto code_r0x0001802d5f64;
    }
    **(longlong **)(uVar31 + 0x240) = *(longlong *)(uVar31 + 0x248) + 0x6fef;
    *(undefined2 *)(uVar31 + 0x23e) = 0x3a2b;
    *(undefined2 *)(uVar31 + 0x23c) = 0;
    *(ulonglong *)(uVar31 + 0x230) = uVar31 + 0x890;
    *(undefined **)(puVar27 + lVar18 + -8) = &UNK_1802d9763;
    lVar21 = FUN_180746640();
    lVar21 = -lVar21;
    puVar26 = puVar27 + lVar21 + lVar18;
    *(short *)(uVar31 + 0x83e) = *(short *)(uVar31 + 0x83e) - (*(short *)(uVar31 + 0x23c) + -0x670c)
    ;
    *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x2b;
    *(undefined1 **)(uVar31 + 0x228) = puVar27 + lVar21 + lVar18;
    *(longlong *)(uVar31 + 0x220) = *(longlong *)(uVar31 + 0x230) + 0x220;
    if (*(short *)(uVar31 + 0x23e) <= *(short *)(uVar31 + 0x83e)) {
      **(longlong **)(uVar31 + 0x220) = *(longlong *)(uVar31 + 0x228) + 0x34cf;
      *(undefined8 *)(uVar31 + 0x1d0) = 0;
      *(undefined **)(puVar27 + lVar21 + lVar18 + -8) = &UNK_1802d9cb1;
      lVar16 = FUN_180746640();
      *(longlong *)(uVar31 + 0xcc8) =
           *(longlong *)(uVar31 + 0x1d0) -
           ((*(longlong *)(uVar31 + 0x1d0) - (longlong)(puVar27 + ((lVar21 + lVar18) - lVar16))) +
           *(longlong *)(uVar31 + 0x1d0) + -0x5a87);
      goto code_r0x0001802d5f64;
    }
code_r0x0001802da810:
    *(undefined2 *)(uVar31 + 0x126) = 0x71f2;
    *(ulonglong *)(uVar31 + 0x118) = uVar31 + 0x890;
    *(undefined **)(puVar26 + -8) = &UNK_1802da839;
    lVar18 = FUN_180746640(uVar31 + 0x890,0x10,0x10);
    lVar18 = -lVar18;
    puVar28 = puVar26 + lVar18;
    *(longlong *)(uVar31 + 0x110) = (longlong)puVar26 + lVar18;
    *(longlong *)(uVar31 + 0x108) = *(longlong *)(uVar31 + 0x118) + 0x4d8;
    if (*(short *)(uVar31 + 0x83e) < *(short *)(uVar31 + 0x126)) {
      **(longlong **)(uVar31 + 0x108) = *(longlong *)(uVar31 + 0x110) + 0x6970;
      *(undefined2 *)(uVar31 - 0x42) = 0x492e;
      *(ulonglong *)(uVar31 - 0x50) = uVar31 + 0x890;
      *(undefined **)(puVar26 + lVar18 + -8) = &UNK_1802dc62b;
      lVar16 = FUN_180746640(uVar31 + 0x890,0x10);
      lVar16 = -lVar16;
      puVar24 = puVar26 + lVar16 + lVar18;
      lVar21 = *(longlong *)(uVar31 - 0x50);
      sVar3 = *(short *)(uVar31 - 0x42);
      *(undefined1 **)(uVar31 + 0x90) = puVar26 + lVar16 + lVar18;
      *(longlong *)(uVar31 + 0x698) = lVar21 + 0x20;
      if (*(short *)(uVar31 + 0x83e) < sVar3) goto code_r0x0001802d7264;
      *(undefined8 *)(uVar31 + 0x690) = *(undefined8 *)(uVar31 + 0x698);
      if (*(short *)(uVar31 + 0x83e) < 0x1334) goto code_r0x0001802d8726;
      **(longlong **)(uVar31 + 0x690) = *(longlong *)(uVar31 + 0x90) + 0x41ce;
      *(undefined8 *)(uVar31 + 0x88) = 0;
      *(undefined **)(puVar26 + lVar16 + lVar18 + -8) = &UNK_1802db0ef;
      lVar21 = FUN_180746640();
      *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x21;
      *(longlong *)(uVar31 + 0xd00) =
           *(longlong *)(uVar31 + 0x88) -
           ((*(longlong *)(uVar31 + 0x88) - (longlong)(puVar26 + ((lVar16 + lVar18) - lVar21))) +
           *(longlong *)(uVar31 + 0x88) + -0x12e5);
      goto code_r0x0001802d5f64;
    }
  }
  lVar18 = **(longlong **)(uVar31 + 0x280);
  *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x24;
  *(longlong *)(*(longlong *)(uVar31 + 0x9e0) + -0x617) = lVar18 + -0x7da7;
  goto code_r0x0001802d5f64;
code_r0x0001802dc6f0:
  puVar25 = puVar29;
  if (*(short *)(uVar31 + 0x83e) < 0x526) {
code_r0x0001802d952a:
    *(undefined8 *)(uVar31 + 0x278) = *(undefined8 *)(uVar31 + 0x8b0);
    if (*(short *)(uVar31 + 0x86e) < 0x29a0) {
      *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x29;
      puVar22 = (undefined8 *)(*(longlong *)(uVar31 + 0x278) + -0x41ce);
      uVar20 = *puVar22;
      *(undefined8 **)(uVar31 + 600) = puVar22;
      *(undefined **)(puVar25 + -0x28) = &UNK_1802d9644;
      iVar14 = FUN_180085144(uVar20);
      *(int *)(uVar31 + 0xa00) = -(-0x28c5 - iVar14);
      *(longlong *)(uVar31 + 0x920) = -(-0x6cbe - **(longlong **)(uVar31 + 600));
    }
    else {
code_r0x0001802d7264:
      *(undefined4 *)(uVar31 + 0x880) = 0xc;
      *(undefined2 *)(uVar31 + 0x856) = 0x76c1;
    }
  }
  else {
    *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x1e;
    *(longlong *)(*(longlong *)(uVar31 + 0xc38) + -0x6fef) = *(longlong *)(uVar31 + 0xab8) + -0x7553
    ;
  }
  goto code_r0x0001802d5f64;
code_r0x0001802d8726:
  *(ulonglong *)(uVar31 + 0x3d0) = uVar31 + 0x890;
  if (*(short *)(uVar31 + 0x83a) < 0x5cf2) {
    if (*(int *)(*(longlong *)(uVar31 + 0x3d0) + 0xec) + -0x1bf6 ==
        *(int *)(uVar31 + 0xa90) + -0x46b6) {
      *(undefined2 *)(uVar31 + 0x85c) = 0x3024;
      *(undefined4 *)(uVar31 + 0x880) = 0x88;
    }
    else {
      *(undefined2 *)(uVar31 + 0x87c) = 0x14fa;
      *(undefined4 *)(uVar31 + 0x880) = 0xe;
    }
  }
  else {
    do {
      *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x7a;
      if (0x10b2 < *(short *)(uVar31 + 0x86e)) {
        uVar20 = *(undefined8 *)(*(longlong *)(uVar31 + 0x8b0) + -0x41ce);
        *(undefined **)(puVar24 + -0x28) = &UNK_1802db936;
        uVar15 = func_0x0001800852fc(uVar20);
        *(undefined4 *)(uVar31 + 0x3c) = uVar15;
        goto code_r0x0001802d5f64;
      }
      *(ulonglong *)(uVar31 + 0x780) = uVar31 + 0x890;
      if (*(short *)(uVar31 + 0x84c) < 0x6a91) {
        if (*(longlong *)(*(longlong *)(uVar31 + 0x780) + 0x110) + -0x19ec ==
            *(longlong *)(uVar31 + 0xb38) + -0x4fb0) {
          *(undefined2 *)(uVar31 + 0x864) = 0x6ccb;
          *(undefined4 *)(uVar31 + 0x880) = 0x86;
        }
        else {
code_r0x0001802d6d31:
          *(undefined2 *)(uVar31 + 0x854) = 0x29dc;
          *(undefined4 *)(uVar31 + 0x880) = 0x70;
        }
        goto code_r0x0001802d5f64;
      }
      while( true ) {
        *(longlong *)(uVar31 + 0x260) = *(longlong *)(uVar31 + 0xb70) + -0x2cb7;
        if (*(short *)(uVar31 + 0x850) < 0x4daa) {
          iVar14 = **(int **)(uVar31 + 0x260);
          *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x7b;
          *(longlong *)(uVar31 + 0xbd0) = (longlong)iVar14 + 0x4ccd;
          goto code_r0x0001802d5f64;
        }
        *(short *)(uVar31 + 0x864) = *(short *)(uVar31 + 0x864) + 0x5b0d;
        *(ulonglong *)(uVar31 + 0xf0) = uVar31 + 0xb68;
        *(longlong *)(uVar31 + 200) = *(longlong *)(uVar31 + 0xcc8) + -0x5a87;
        if (0x796d < *(short *)(uVar31 + 0x864)) goto code_r0x0001802d7264;
        *(short *)(uVar31 + 0x864) = *(short *)(uVar31 + 0x864) + 0x4420;
        *(undefined8 *)(uVar31 + 0xe8) = *(undefined8 *)(uVar31 + 0xf0);
        if (*(short *)(uVar31 + 0x864) < 0x522a) {
          uVar15 = **(undefined4 **)(uVar31 + 0xe8);
          *(short *)(uVar31 + 0x864) = *(short *)(uVar31 + 0x864) + 0x3e77;
          *(undefined4 *)(uVar31 + 0xe4) = uVar15;
          if (*(short *)(uVar31 + 0x864) < 0x6f6b) {
            *(int *)**(undefined8 **)(uVar31 + 200) = *(int *)(uVar31 + 0xe4) + -0x7e48;
            *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x1c;
          }
          else {
            *(ulonglong *)(uVar31 + 0x728) = uVar31 + 0x890;
            puVar29 = puVar24;
            if (*(short *)(uVar31 + 0x864) < 0x4f03) goto code_r0x0001802dc6f0;
            if ((*(byte *)(*(longlong *)(uVar31 + 0x728) + 0x48c) & 1) == 0) {
              *(undefined4 *)(uVar31 + 0x880) = 8;
              *(undefined2 *)(uVar31 + 0x850) = 0x2034;
            }
            else {
              *(undefined4 *)(uVar31 + 0x880) = 0x8d;
              *(undefined2 *)(uVar31 + 0x872) = 0x3cfe;
            }
          }
          goto code_r0x0001802d5f64;
        }
        if (*(short *)(uVar31 + 0x83e) < 0x68a) {
          *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x5e;
          *(undefined4 *)(*(longlong *)(uVar31 + 0xc30) + -0x7490) = 0;
          goto code_r0x0001802d5f64;
        }
        do {
          if (*(short *)(uVar31 + 0x83e) < 0x3f0c) {
            if ((*(byte *)(uVar31 + 0x998) & 1) == 0) {
              *(undefined4 *)(uVar31 + 0x880) = 0x7b;
              *(undefined2 *)(uVar31 + 0x86e) = 0x7391;
            }
            else {
              *(undefined4 *)(uVar31 + 0x880) = 0x27;
              *(undefined2 *)(uVar31 + 0xdac) = 0xbb1;
            }
            goto code_r0x0001802d5f64;
          }
          *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x3a;
          *(undefined8 *)(uVar31 + 0x688) = *(undefined8 *)(uVar31 + 0xd68);
        } while (*(short *)(uVar31 + 0x85a) < 0x29);
        *(undefined8 *)(uVar31 + 0x680) = *(undefined8 *)(*(longlong *)(uVar31 + 0x688) + -0x6970);
        if (*(short *)(uVar31 + 0x85a) < 0x687d) break;
        *(ulonglong *)(uVar31 + 0x5e0) = uVar31 + 0x890;
        if (*(short *)(uVar31 + 0x838) < 0x7a30) {
          lVar18 = *(longlong *)(*(longlong *)(*(longlong *)(uVar31 + 0x5e0) + 0x220) + -0x34cf);
          *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x15;
          *(longlong *)(uVar31 + 0x9d8) = lVar18 + 0x7899;
          goto code_r0x0001802d5f64;
        }
      }
      *(ulonglong *)(uVar31 + 0x658) = uVar31 + 0x9b8;
      if (*(short *)(uVar31 + 0x85a) < 0x368f) {
        **(longlong **)(uVar31 + 0x658) = -(-0x50a2 - *(longlong *)(uVar31 + 0x680));
        goto code_r0x0001802d5f64;
      }
      if (*(short *)(uVar31 + 0x83e) < 0x4592) {
        lVar18 = *(longlong *)(uVar31 + 0xc38);
        *(undefined4 *)(*(longlong *)(uVar31 + 0xa98) + -0x587c) = 0;
        *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + -0x4b;
        **(undefined4 **)(lVar18 + -0x6fef) = 0;
        goto code_r0x0001802d5f64;
      }
      *(ulonglong *)(uVar31 + 0x250) = uVar31 + 0x8b0;
    } while (*(short *)(uVar31 + 0x870) < 0x205e);
    lVar18 = *(longlong *)(uVar31 + 0xb70);
    uVar20 = *(undefined8 *)(**(longlong **)(uVar31 + 0x250) + -0x41ce);
    *(undefined **)(puVar24 + -0x28) = &UNK_1802d96e0;
    lVar18 = FUN_180085374(uVar20,0x308,lVar18 + -0x2cb7);
    *(longlong *)(uVar31 + 0xc18) = lVar18 + 0x510d;
    *(int *)(uVar31 + 0x880) = *(int *)(uVar31 + 0x824) + 0x67;
  }
code_r0x0001802d5f64:
  do {
    uVar30 = (ulonglong)*(uint *)(uVar31 + 0x880);
    *(ulonglong *)(uVar31 + 0x828) = uVar30;
    *(uint *)(uVar31 + 0x824) = *(uint *)(uVar31 + 0x880);
    *(ulonglong *)(uVar31 + 0x818) = uVar30 - 0x8f;
  } while (0x8e < uVar30 && uVar30 - 0x8f != 0);
                    /* WARNING: Could not emulate address calculation at 0x0001802d5f99 */
                    /* WARNING: Treating indirect jump as call */
  uVar30 = (*(code *)(&UNK_1802dc9dc + *(int *)(&UNK_1802dc9dc + *(longlong *)(uVar31 + 0x828) * 4))
           )(*(longlong *)(uVar31 + 0x828),
             &UNK_1802dc9dc + *(int *)(&UNK_1802dc9dc + *(longlong *)(uVar31 + 0x828) * 4));
  return uVar30;
}

