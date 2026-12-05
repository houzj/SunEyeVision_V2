
/* WARNING: Control flow encountered bad instruction data */

void FUN_180503150(longlong param_1,ulonglong param_2,undefined8 param_3,longlong param_4)

{
  uint uVar1;
  char cVar2;
  short sVar3;
  short sVar4;
  uint uVar5;
  undefined4 uVar6;
  byte *pbVar7;
  longlong *plVar8;
  undefined8 uVar9;
  undefined8 uVar10;
  undefined1 auVar11 [16];
  undefined1 auVar12 [16];
  int iVar13;
  longlong lVar14;
  undefined8 uVar15;
  char *pcVar16;
  longlong lVar17;
  longlong lVar18;
  ulonglong uVar19;
  undefined1 *puVar20;
  undefined1 *puVar21;
  undefined1 *puVar22;
  ulonglong unaff_RBP;
  ulonglong uVar23;
  longlong unaff_RSI;
  int *piVar24;
  longlong unaff_R13;
  longlong unaff_R14;
  bool bVar25;
  bool bVar26;
  bool bVar27;
  
  lVar14 = func_0x00018055bc6c();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar14;
  uVar15 = func_0x00018050311a();
  auVar11._8_8_ = 0;
  auVar11._0_8_ = param_2;
  auVar12._8_8_ = param_2;
  auVar12._0_8_ = uVar15;
  lVar14 = SUB168(auVar12 / auVar11,0);
  lRam00000000000049e3 = lRam00000000000049e3 + lVar14 * 2;
  LOCK();
  uVar15 = *(undefined8 *)(param_4 + 0x19);
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  if (unaff_R13 != -0xaffc) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  lVar18 = 0x49d0;
  bVar25 = unaff_R14 == lRamffffffffffff501f;
  LOCK();
  *(undefined8 *)(param_4 + 0x19) = uVar15;
  UNLOCK();
  if (bVar25) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  pcVar16 = (char *)(lVar14 * unaff_RSI);
  uVar23 = unaff_RBP & 0x3096;
  *(undefined1 **)(uVar23 + 0x15) = &stack0xfffffffffffffff0;
  puVar21 = &stack0xffffffffffffffe8;
  bVar27 = SCARRY1(*pcVar16,(char)pcVar16);
  *pcVar16 = *pcVar16 + (char)pcVar16;
  bVar26 = *pcVar16 < '\0';
  bVar25 = *pcVar16 == '\0';
code_r0x000180503410:
  *(longlong *)(uVar23 + 0x2a0) = lVar18;
  puVar20 = puVar21;
  if (!bVar25 && bVar27 == bVar26) {
    iVar13 = **(int **)(uVar23 + 0x2a0);
    *(ulonglong *)(uVar23 + 0x268) = uVar23 + 800;
    *(int *)(uVar23 + 0x264) = iVar13 + -0x418e;
    if (*(short *)(uVar23 + 0x30a) < 0x139) {
      *(undefined4 *)(*(longlong *)(*(longlong *)(uVar23 + 0x268) + 0x188) + -0x6c70) =
           *(undefined4 *)(uVar23 + 0x264);
      *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -7;
code_r0x00018050324c:
      do {
        uVar19 = (ulonglong)*(uint *)(uVar23 + 0x310);
        *(ulonglong *)(uVar23 + 0x2e8) = uVar19;
        *(uint *)(uVar23 + 0x2e4) = *(uint *)(uVar23 + 0x310);
        *(ulonglong *)(uVar23 + 0x2d8) = uVar19 - 0x3d;
      } while (0x3c < uVar19 && uVar19 - 0x3d != 0);
                    /* WARNING: Could not recover jumptable at 0x00018050328c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (*(code *)(&UNK_180505bc0 + *(int *)(&UNK_180505bc0 + *(longlong *)(uVar23 + 0x2e8) * 4)))
                (*(longlong *)(uVar23 + 0x2e8),
                 &UNK_180505bc0 + *(int *)(&UNK_180505bc0 + *(longlong *)(uVar23 + 0x2e8) * 4));
      return;
    }
  }
code_r0x000180505453:
  *(short *)(uVar23 + 0x306) = *(short *)(uVar23 + 0x306) + 0x61f;
  *(longlong *)(uVar23 + 0xc0) = *(longlong *)(uVar23 + 0x4b8) + -0x3e99;
  if (*(short *)(uVar23 + 0x306) < 0x51b6) {
    *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + 0xc;
    *(short *)(uVar23 + 0x306) = *(short *)(uVar23 + 0x306) + 0x5ecb;
    *(ulonglong *)(uVar23 + 200) = uVar23 + 800;
    puVar22 = puVar20;
    if (0x160a < *(short *)(uVar23 + 0x306)) {
      do {
        *(short *)(uVar23 + 0x30a) = -(-0x5031 - *(short *)(uVar23 + 0x30a));
        *(ulonglong *)(uVar23 + 0x1e8) = uVar23 + 800;
        if (0x3ded < *(short *)(uVar23 + 0x30a)) goto code_r0x000180503ade;
        *(longlong *)(uVar23 + 0x1e0) =
             *(longlong *)(*(longlong *)(uVar23 + 0x1e8) + 0x188) + -0x6c70;
        if (*(short *)(uVar23 + 0x30a) < 0x7dc4) {
          *(int *)(uVar23 + 0x310) = -(-4 - *(int *)(uVar23 + 0x2e4));
          *(ulonglong *)(uVar23 + 0x160) = uVar23 + 0x4f0;
          *(longlong *)(uVar23 + 0x158) = *(longlong *)(uVar23 + 0x410) + -0x593f;
          if (*(short *)(uVar23 + 0x30a) < 0x1165) {
            uVar6 = **(undefined4 **)(uVar23 + 0x1e0);
            uVar15 = **(undefined8 **)(uVar23 + 0x158);
            *(longlong *)(uVar23 + 0x38) = **(longlong **)(uVar23 + 0x160) + -0x5ee8;
            uVar9 = *(undefined8 *)(uVar23 + 0x38);
            *(undefined4 *)(puVar22 + -0x10) = 1;
            *(undefined **)(puVar22 + -0x38) = &UNK_180504afb;
            iVar13 = FUN_180085400(uVar15,uVar6,1,uVar9);
            *(int *)(uVar23 + 0x558) = iVar13 + 0x418e;
            goto code_r0x00018050324c;
          }
          *(undefined2 *)(uVar23 - 2) = 0x1bc5;
          *(ulonglong *)(uVar23 - 0x10) = uVar23 + 800;
          *(undefined **)(puVar22 + -8) = &UNK_18050510f;
          lVar18 = FUN_180746640(uVar23 + 800,0x10,0x10);
          lVar18 = -lVar18;
          puVar20 = puVar22 + lVar18;
          puVar21 = puVar22 + lVar18;
          lVar14 = *(longlong *)(uVar23 - 0x10);
          *(short *)(uVar23 + 0x306) = *(short *)(uVar23 + 0x306) + 0x4aea;
          sVar4 = *(short *)(uVar23 - 2);
          sVar3 = *(short *)(uVar23 + 0x306);
          *(longlong *)(uVar23 - 0x18) = (longlong)puVar22 + lVar18;
          *(longlong *)(uVar23 - 0x20) = lVar14 + 0xa0;
          if (sVar4 <= sVar3) {
            *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -0x26;
            **(longlong **)(uVar23 - 0x20) = *(longlong *)(uVar23 - 0x18) + 0x79a2;
            *(undefined2 *)(uVar23 - 0x5e) = 0x29e3;
            *(ulonglong *)(uVar23 - 0x68) = uVar23 + 800;
            *(undefined **)(puVar22 + lVar18 + -8) = &UNK_180505909;
            lVar17 = FUN_180746640(uVar23 + 800,0x10,0x10);
            lVar17 = -lVar17;
            lVar14 = *(longlong *)(uVar23 - 0x68);
            sVar4 = *(short *)(uVar23 - 0x5e);
            *(undefined1 **)(uVar23 + 0xa0) = puVar22 + lVar17 + lVar18;
            *(longlong *)(uVar23 + 0x98) = lVar14 + 0x1d0;
            if (*(short *)(uVar23 + 0x306) < sVar4) {
              *(undefined2 *)(uVar23 + 0x2fe) = 0x1030;
              *(undefined4 *)(uVar23 + 0x310) = 0x22;
            }
            else {
              plVar8 = *(longlong **)(uVar23 + 0x98);
              *plVar8 = *(longlong *)(uVar23 + 0xa0) + 0x5ee8;
              *(undefined8 *)(uVar23 + 0x90) = 0xa92ccf8c3604b8cf;
              *(undefined **)(puVar22 + lVar17 + lVar18 + -8) = &UNK_18050473d;
              lVar14 = FUN_180746640(plVar8,0x10,0x10);
              *(undefined1 **)(uVar23 + 0x410) = puVar22 + ((lVar17 + lVar18) - lVar14) + 0x593f;
            }
            goto code_r0x00018050324c;
          }
          *(undefined8 *)(uVar23 + 0x270) = *(undefined8 *)(uVar23 + 0x540);
          if (0x2728 < *(short *)(uVar23 + 0x30c)) {
            *(ulonglong *)(uVar23 + 0x30) = uVar23 + 0x530;
            puVar20 = puVar22 + lVar18;
            if (0xd26 < *(short *)(uVar23 + 0x2f4)) goto code_r0x00018050456f;
            lVar14 = **(longlong **)(uVar23 + 0x30);
            *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -0x18;
            lVar14 = *(longlong *)(lVar14 + -0x5b5c);
            *(undefined1 *)(uVar23 + 0x430) = 0;
            *(bool *)(uVar23 + 0x430) = lVar14 != *(longlong *)(uVar23 + 0x428) + -0x64ad;
            goto code_r0x00018050324c;
          }
          *(ulonglong *)(uVar23 + 600) = uVar23 + 0x4a8;
          *(longlong *)(uVar23 + 0x250) = *(longlong *)(uVar23 + 0x270) + -0x11c;
          if (0x2558 < *(short *)(uVar23 + 0x30c)) goto code_r0x000180505032;
          uVar5 = **(uint **)(uVar23 + 0x250);
          uVar1 = *(uint *)(**(longlong **)(uVar23 + 600) + -0x6c70);
          *(int *)(uVar23 + 0x24c) = *(int *)(uVar23 + 0x2e4) + 0x23;
          *(bool *)(uVar23 + 0x24b) = uVar1 <= uVar5;
          *(ulonglong *)(uVar23 + 0x240) = uVar23 + 0x4c0;
          if (*(short *)(uVar23 + 0x30c) < 0x31ad) {
            *(undefined4 *)(uVar23 + 0x310) = *(undefined4 *)(uVar23 + 0x24c);
            pbVar7 = *(byte **)(uVar23 + 0x240);
            *pbVar7 = 0;
            *pbVar7 = *(byte *)(uVar23 + 0x24b) & 1;
            goto code_r0x00018050324c;
          }
        }
        else {
          do {
            *(short *)(uVar23 + 0x302) = *(short *)(uVar23 + 0x302) + 0x1374;
            *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -7;
          } while (0x5c86 < *(short *)(uVar23 + 0x302));
          *(ulonglong *)(uVar23 + 0x1b8) = uVar23 + 0x4d8;
          if (*(short *)(uVar23 + 0x302) < 0x76f7) {
            *(undefined4 *)(**(longlong **)(uVar23 + 0x1b8) + -0x6a29) = 2;
            goto code_r0x00018050324c;
          }
          *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -0x1e;
          *(ulonglong *)(uVar23 + 0xf8) = uVar23 + 800;
          *(int *)(uVar23 + 0xf4) = *(int *)(uVar23 + 0x390) + -0x5bf;
          if (*(short *)(uVar23 + 0x30a) < 0x591c) {
            piVar24 = (int *)(*(longlong *)(*(longlong *)(uVar23 + 0xf8) + 0x1b8) + -0x6a29);
            *piVar24 = *(int *)(uVar23 + 0xf4);
            *(int *)(uVar23 + 0x3dc) = *piVar24 + 0x51b6;
            goto code_r0x00018050324c;
          }
          if (0x4632 < *(short *)(uVar23 + 0x304)) {
            *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + 0x23;
            *(longlong *)(uVar23 + 0x4c8) =
                 -(-0x5463 - *(longlong *)(*(longlong *)(uVar23 + 0x530) + -0x5b5c));
            goto code_r0x00018050324c;
          }
          *(undefined8 *)(uVar23 + 0x1f0) = *(undefined8 *)(uVar23 + 0x450);
          if (*(short *)(uVar23 + 0x306) < 0x4ee8) {
            *(longlong *)(*(longlong *)(uVar23 + 0x568) + -0x2934) =
                 *(longlong *)(uVar23 + 0x1f0) + -0x2871;
            *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -0x1b;
            goto code_r0x00018050324c;
          }
          *(ulonglong *)(uVar23 + 0x2d0) = uVar23 + 800;
          if (0x63f0 < *(short *)(uVar23 + 0x30a)) {
            while (*(undefined8 *)(uVar23 + 0x150) = *(undefined8 *)(uVar23 + 0x4a8),
                  *(short *)(uVar23 + 0x304) < 0x3a50) {
              while( true ) {
                *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -5;
                *(ulonglong *)(uVar23 + 0xe8) = uVar23 + 0x3a0;
                if (*(short *)(uVar23 + 0x306) < 0x3680) break;
                cVar2 = **(char **)(uVar23 + 0xe8);
                *(short *)(uVar23 + 0x306) = -(-0x3057 - *(short *)(uVar23 + 0x306));
                *(ulonglong *)(uVar23 + 0x88) = uVar23 + 800;
                *(char *)(uVar23 + 0x87) = cVar2 + 'Y';
                if (*(short *)(uVar23 + 0x306) < 0x741) {
                  *(undefined1 *)(*(longlong *)(*(longlong *)(uVar23 + 0x88) + 0x1d0) + -0x5ee8) =
                       *(undefined1 *)(uVar23 + 0x87);
                  goto code_r0x00018050324c;
                }
                *(ulonglong *)(uVar23 + 0x1a8) = uVar23 + 0x4a8;
                if (0x56f4 < *(short *)(uVar23 + 0x30c)) {
                  *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + 0x23;
                  *(short *)(uVar23 + 0x30a) = *(short *)(uVar23 + 0x30a) + 0x43e;
                  *(longlong *)(uVar23 + 0x1d8) = *(longlong *)(uVar23 + 0x3d0) + -0x2f6d;
                  if (0x207 < *(short *)(uVar23 + 0x30a)) {
                    *(longlong *)(uVar23 + 0x388) = *(longlong *)(uVar23 + 0x1d8) + 0x5467;
                    goto code_r0x00018050324c;
                  }
                  sVar4 = *(short *)(uVar23 + 0x30a);
                  *(ulonglong *)(uVar23 - 0x30) = uVar23 + 0x510;
                  puVar21 = puVar22;
                  if (0x486f < sVar4) goto code_r0x000180504d8f;
                  uVar15 = **(undefined8 **)(uVar23 - 0x30);
                  *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -0xd;
                  *(int *)(uVar23 + 0x3f8) = (int)uVar15 + -0xdbb;
                  goto code_r0x00018050324c;
                }
                uVar15 = **(undefined8 **)(uVar23 + 0x1a8);
                *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -0x26;
                *(undefined8 *)(uVar23 + 0x1a0) = uVar15;
                if (*(short *)(uVar23 + 0x30c) < 0x5bc2) {
                  **(undefined4 **)(*(longlong *)(uVar23 + 0x568) + -0x2934) =
                       *(undefined4 *)(*(longlong *)(uVar23 + 0x1a0) + -0x6c70);
                  goto code_r0x00018050324c;
                }
code_r0x000180503ade:
                *(short *)(uVar23 + 0x30a) = *(short *)(uVar23 + 0x30a) + 0x693d;
                *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -0xe;
                if (0x2188 < *(short *)(uVar23 + 0x30a)) {
                  *(int *)(*(longlong *)(uVar23 + 0x4a8) + -0x6c70) =
                       *(int *)(uVar23 + 0x508) + -0x1d33;
                  goto code_r0x00018050324c;
                }
              }
            }
            iVar13 = *(int *)(*(longlong *)(uVar23 + 0x150) + -0x6c70);
            *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -0x18;
            *(longlong *)(uVar23 + 0x468) = (longlong)iVar13 + 0x104e;
            goto code_r0x00018050324c;
          }
          uVar15 = *(undefined8 *)(*(longlong *)(uVar23 + 0x2d0) + 0x150);
          *(int *)(uVar23 + 0x310) = -(-0x18 - *(int *)(uVar23 + 0x2e4));
          *(undefined8 *)(uVar23 + 0x2c8) = uVar15;
          if (0xe52 < *(short *)(uVar23 + 0x30a)) {
            *(longlong *)(uVar23 + 0x548) = *(longlong *)(uVar23 + 0x2c8) + -0x44d4;
            goto code_r0x00018050324c;
          }
code_r0x000180505b48:
          *(ulonglong *)(uVar23 + 0xe0) = uVar23 + 0x4f8;
          puVar20 = puVar22;
          if (*(short *)(uVar23 + 0x2fc) < 0x5fe6) {
            lVar14 = **(longlong **)(uVar23 + 0xe0);
            lVar18 = *(longlong *)(uVar23 + 0x380);
            *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -0x20;
            *(longlong *)(uVar23 + 0xd8) = *(longlong *)(uVar23 + 0x410) + -0x593f;
            *(undefined **)(puVar22 + -0x28) = &UNK_18050450e;
            uVar15 = func_0x0001807466ac(lVar14 + -100,lVar18 + -0x64bd);
            **(undefined8 **)(uVar23 + 0xd8) = uVar15;
            goto code_r0x00018050324c;
          }
code_r0x00018050456f:
          *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + 0x20;
          *(longlong *)(uVar23 + 0x278) = *(longlong *)(uVar23 + 0x4e0) + -0xa8;
          if (*(short *)(uVar23 + 0x30a) < 0x5594) {
            *(longlong *)(uVar23 + 0x338) = *(longlong *)(uVar23 + 0x278) + 0x16f;
            goto code_r0x00018050324c;
          }
        }
code_r0x000180503368:
        *(ulonglong *)(uVar23 + 0x2b0) = uVar23 + 800;
        puVar22 = puVar20;
        if (*(short *)(uVar23 + 0x30a) < 0x5ba8) {
          iVar13 = *(int *)(*(longlong *)(uVar23 + 0x2b0) + 600);
          piVar24 = (int *)(*(longlong *)(uVar23 + 0x4a8) + -0x6c70);
          lVar14 = *(longlong *)(uVar23 + 0x410);
          *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -4;
          *piVar24 = iVar13 + -0x797a;
          *(longlong *)(uVar23 + 0x4e8) = *(longlong *)(lVar14 + -0x593f) + 0x7a52;
          *(int *)(uVar23 + 800) = *piVar24 + 0x6697;
          goto code_r0x00018050324c;
        }
      } while( true );
    }
    *(undefined8 *)(*(longlong *)(*(longlong *)(uVar23 + 200) + 0x210) + -0x5b5c) =
         *(undefined8 *)(uVar23 + 0xc0);
  }
  else {
    *(short *)(uVar23 + 0x2f6) = *(short *)(uVar23 + 0x2f6) + 0x7ad2;
    if (*(short *)(uVar23 + 0x2f6) < 0x13bc) {
      *(int *)(uVar23 + 0x310) = -(-0xb - *(int *)(uVar23 + 0x2e4));
      *(ulonglong *)(uVar23 + 0x238) = uVar23 + 0x540;
      if (0x579c < *(short *)(uVar23 + 0x2f6)) goto code_r0x000180503368;
      iVar13 = *(int *)(**(longlong **)(uVar23 + 0x238) + -0x11c);
      *(undefined1 *)(uVar23 + 0x3d8) = 0;
      *(bool *)(uVar23 + 0x3d8) = iVar13 == 0;
    }
    else {
code_r0x0001805048af:
      *(undefined4 *)(uVar23 + 0x310) = 0xd;
      *(undefined2 *)(uVar23 + 0x308) = 0x7f1;
    }
  }
  goto code_r0x00018050324c;
  while( true ) {
    while( true ) {
      *(short *)(uVar23 + 0x306) = *(short *)(uVar23 + 0x306) + 0x7a82;
      *(undefined8 *)(uVar23 + 0x168) = *(undefined8 *)(uVar23 + 0x538);
      if (0x47e8 < *(short *)(uVar23 + 0x306)) {
        *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -0x2b;
        *(longlong *)(*(longlong *)(uVar23 + 0x3c0) + -0x79a2) =
             *(longlong *)(uVar23 + 0x168) + -0x6cbe;
        goto code_r0x00018050324c;
      }
      if (*(short *)(uVar23 + 0x30a) < 0x8ef) {
        *(ulonglong *)(uVar23 + 0x1f8) = uVar23 + 0x3dc;
        puVar22 = puVar21;
        if (0x5258 < *(short *)(uVar23 + 0x30a)) goto code_r0x000180505b48;
        if (**(int **)(uVar23 + 0x1f8) != 0x51b6) goto code_r0x0001805048af;
        *(undefined2 *)(uVar23 + 0x30c) = 0x8da;
        *(undefined4 *)(uVar23 + 0x310) = 0x34;
        goto code_r0x00018050324c;
      }
code_r0x000180505032:
      *(short *)(uVar23 + 0x30a) = -(-0x6765 - *(short *)(uVar23 + 0x30a));
      *(longlong *)(uVar23 + 0xb8) = *(longlong *)(uVar23 + 0x3c0) + -0x79a2;
      if (0x600c < *(short *)(uVar23 + 0x30a)) break;
      *(short *)(uVar23 + 0x30a) = -(-0x66db - *(short *)(uVar23 + 0x30a));
      *(undefined8 *)(uVar23 + 0xb0) = **(undefined8 **)(uVar23 + 0xb8);
      if (0x340a < *(short *)(uVar23 + 0x30a)) {
        *(longlong *)(uVar23 + 0x4d0) = -(-0x4978 - (*(longlong *)(uVar23 + 0xb0) + 0x28));
        *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + 0x2d;
        goto code_r0x00018050324c;
      }
      if (*(short *)(uVar23 + 0x30e) < 0x5cdb) {
        *(int *)(uVar23 + 0x310) = -(-0xf - *(int *)(uVar23 + 0x2e4));
        *(undefined4 *)(*(longlong *)(uVar23 + 0x4d8) + -0x6a29) = 3;
        goto code_r0x00018050324c;
      }
      *(ulonglong *)(uVar23 + 0x220) = uVar23 + 800;
      if (*(short *)(uVar23 + 0x306) < 0x6ea7) {
        lVar14 = *(longlong *)(*(longlong *)(*(longlong *)(uVar23 + 0x220) + 0x210) + -0x5b5c);
        *(undefined1 *)(uVar23 + 0x528) = 0;
        *(bool *)(uVar23 + 0x528) = lVar14 == *(longlong *)(uVar23 + 0x428) + -0x64ad;
        *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -7;
        goto code_r0x00018050324c;
      }
      *(short *)(uVar23 + 0x30a) = *(short *)(uVar23 + 0x30a) + 0x2658;
      if (*(short *)(uVar23 + 0x30a) < 0x1bc6) {
        lVar18 = uVar23 + 0x558;
        sVar4 = *(short *)(uVar23 + 0x30a);
        bVar27 = SBORROW2(0x1ebc,sVar4);
        bVar26 = (short)(0x1ebc - sVar4) < 0;
        bVar25 = sVar4 == 0x1ebc;
        goto code_r0x000180503410;
      }
      *(short *)(uVar23 + 0x30c) = *(short *)(uVar23 + 0x30c) + 0x6cd9;
      if (0x5112 < *(short *)(uVar23 + 0x30c)) {
        *(short *)(uVar23 + 0x30c) = *(short *)(uVar23 + 0x30c) + 0x4d9f;
        *(ulonglong *)(uVar23 + 0x148) = uVar23 + 0x4c0;
        puVar20 = puVar21;
        if (0x7606 < *(short *)(uVar23 + 0x30c)) goto code_r0x000180505453;
        if ((**(byte **)(uVar23 + 0x148) & 1) == 0) goto code_r0x000180504d25;
        *(undefined4 *)(uVar23 + 0x310) = 0x2e;
        *(undefined2 *)(uVar23 + 0x2f4) = 0x86e;
        goto code_r0x00018050324c;
      }
      *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -0x17;
      *(short *)(uVar23 + 0x30a) = *(short *)(uVar23 + 0x30a) + 0x7976;
      *(ulonglong *)(uVar23 + 0x100) = uVar23 + 800;
      *(longlong *)(uVar23 + 0x180) = *(longlong *)(uVar23 + 0x4a8) + -0x6c70;
      *(longlong *)(uVar23 + 0x178) = *(longlong *)(uVar23 + 0x410) + -0x593f;
      if (*(short *)(uVar23 + 0x30a) < 0x68a4) {
        *(longlong *)(uVar23 + 0x188) = *(longlong *)(uVar23 + 0x100) + 0x228;
        puVar22 = puVar21;
        if (0x7fc6 < *(short *)(uVar23 + 0x30a)) goto code_r0x000180505b48;
        lVar14 = **(longlong **)(uVar23 + 0x188);
        uVar6 = **(undefined4 **)(uVar23 + 0x180);
        uVar15 = **(undefined8 **)(uVar23 + 0x178);
        *(undefined4 *)(puVar21 + -0x10) = 8;
        *(undefined4 *)(uVar23 + 0x174) = 8;
        *(undefined **)(puVar21 + -0x38) = &UNK_180503e7a;
        iVar13 = FUN_180085400(uVar15,uVar6,7,lVar14 + -0x27d7);
        *(int *)(uVar23 + 0x508) = -(-0x1d33 - iVar13);
        goto code_r0x00018050324c;
      }
      *(short *)(uVar23 + 0x30a) = *(short *)(uVar23 + 0x30a) + 0x1c2e;
      *(ulonglong *)(uVar23 + 0x228) = uVar23 + 0x3c0;
      if (0xebc < *(short *)(uVar23 + 0x30a)) {
        lVar14 = *(longlong *)(**(longlong **)(uVar23 + 0x228) + -0x79a2);
        *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + 1;
        *(longlong *)(uVar23 + 0x3d0) = -(-0x2f6d - (lVar14 + 0x28));
        goto code_r0x00018050324c;
      }
    }
    *(short *)(uVar23 + 0x2f4) = *(short *)(uVar23 + 0x2f4) + 0x1a3c;
    if (*(short *)(uVar23 + 0x2f4) < 0x2c5b) break;
code_r0x000180504d8f:
    *(short *)(uVar23 + 0x30a) = -(-0x6736 - *(short *)(uVar23 + 0x30a));
    *(ulonglong *)(uVar23 + 0x78) = uVar23 + 0x410;
    if (*(short *)(uVar23 + 0x30a) < 0x4791) {
      lVar14 = **(longlong **)(uVar23 + 0x78);
      *(short *)(uVar23 + 0x30a) = -(-0x602d - *(short *)(uVar23 + 0x30a));
      *(undefined8 *)(uVar23 + 0x70) = *(undefined8 *)(uVar23 + 0x4e8);
      *(int *)(uVar23 + 0x6c) = *(int *)(uVar23 + 800) + -0x6697;
      *(longlong *)(uVar23 + 0x60) = *(longlong *)(uVar23 + 0x3c0) + -0x79a2;
      *(longlong *)(uVar23 + 0x58) = lVar14 + -0x593f;
      if (*(short *)(uVar23 + 0x30a) < 0x2912) {
        lVar14 = *(longlong *)(uVar23 + 0x70);
        iVar13 = *(int *)(uVar23 + 0x344);
        *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -6;
        uVar15 = **(undefined8 **)(uVar23 + 0x58);
        uVar9 = **(undefined8 **)(uVar23 + 0x60);
        *(longlong *)(uVar23 - 0x70) = *(longlong *)(uVar23 + 0x4a8) + -0x6c70;
        uVar6 = *(undefined4 *)(uVar23 + 0x6c);
        *(longlong *)(uVar23 - 0x78) = lVar14 + -0x7a52;
        uVar10 = *(undefined8 *)(uVar23 - 0x78);
        *(int *)(uVar23 - 0x7c) = iVar13 + -0x13e2;
        *(undefined4 *)(puVar21 + -0x10) = *(undefined4 *)(uVar23 - 0x7c);
        *(undefined8 *)(puVar21 + -8) = *(undefined8 *)(uVar23 - 0x70);
        *(undefined **)(puVar21 + -0x38) = &UNK_180505a6d;
        iVar13 = FUN_1804cdb40(uVar9,uVar15,uVar6,uVar10);
        *(int *)(uVar23 + 0x390) = iVar13 + 0x5bf;
      }
      else {
        *(ulonglong *)(uVar23 + 0x298) = uVar23 + 0x350;
        if (*(short *)(uVar23 + 0x30a) < 0x1b7c) goto code_r0x000180505032;
        lVar14 = **(longlong **)(uVar23 + 0x298);
        *(int *)(uVar23 + 0x310) = *(int *)(uVar23 + 0x2e4) + -0x22;
        *(longlong *)(uVar23 + 0x370) = lVar14 + -0x39b4;
      }
      goto code_r0x00018050324c;
    }
  }
  if ((*(byte *)(uVar23 + 0x430) & 1) == 0) {
code_r0x000180504d25:
    *(undefined4 *)(uVar23 + 0x310) = 0x27;
    *(undefined2 *)(uVar23 + 0x2fa) = 0x2cec;
  }
  else {
    *(undefined4 *)(uVar23 + 0x310) = 0x1a;
    *(undefined2 *)(uVar23 + 0x304) = 0x6cd9;
  }
  goto code_r0x00018050324c;
}

