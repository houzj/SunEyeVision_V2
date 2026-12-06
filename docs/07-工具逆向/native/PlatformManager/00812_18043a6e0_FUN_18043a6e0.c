
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x00018043a828) overlaps instruction at (ram,0x00018043a825)
    */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

char * FUN_18043a6e0(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  char cVar1;
  short sVar2;
  int iVar3;
  uint uVar4;
  undefined4 *puVar5;
  undefined8 uVar6;
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 *puVar9;
  char cVar10;
  undefined4 uVar11;
  undefined8 uVar12;
  char *pcVar13;
  longlong lVar14;
  longlong lVar15;
  longlong lVar16;
  longlong lVar17;
  longlong unaff_RBX;
  undefined1 *puVar18;
  undefined1 *puVar19;
  ulonglong unaff_RBP;
  ulonglong uVar20;
  longlong unaff_RSI;
  undefined8 *puVar21;
  longlong *plVar22;
  ulonglong unaff_R12;
  ulonglong unaff_R13;
  ulonglong unaff_R14;
  ulonglong uVar23;
  longlong unaff_R15;
  
  func_0x0001804addbd();
  uVar12 = func_0x00018043a532();
  uVar23 = unaff_R14 ^ *(ulonglong *)(unaff_R15 + 0x1f);
  if (uVar23 == 0) {
    LOCK();
    *(ulonglong *)((unaff_R13 | 0x5c7a) + 0x19) = ~param_3;
    UNLOCK();
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  auVar7._8_8_ = 0;
  auVar7._0_8_ = *(ulonglong *)(unaff_RBX + 0x13);
  auVar8._8_8_ = *(ulonglong *)(unaff_RBX + 0x13);
  auVar8._0_8_ = uVar12;
  if ((*(ulonglong *)(unaff_R13 + 0x1d) & unaff_R12) != 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  uVar20 = unaff_RBP & 0x16f6;
  *(BADSPACEBASE **)(uVar20 + 0x15) = register0x00000020;
  pcVar13 = (char *)(SUB168(auVar8 / auVar7,0) * unaff_RSI);
  puVar19 = &stack0xfffffffffffffff8;
  cVar10 = (char)pcVar13;
  if (unaff_R13 == 0xffffffffffff8e82) {
    if (uVar23 == *(ulonglong *)(unaff_R15 + 0x1f)) {
      pcVar13[-0x7f] = pcVar13[-0x7f] + -0xe;
      return pcVar13;
    }
    *pcVar13 = *pcVar13 + cVar10;
    goto code_r0x00018043a82e;
  }
  cVar1 = *pcVar13;
  *pcVar13 = *pcVar13 + cVar10;
  if (*pcVar13 == '\0' || SCARRY1(cVar1,cVar10) != *pcVar13 < '\0') {
    *(short *)(uVar20 + 0x544) = *(short *)(uVar20 + 0x544) + 0x7485;
    *(ulonglong *)(uVar20 + 0x420) = uVar20 + 0x7e0;
    *(longlong *)(uVar20 + 0x418) = *(longlong *)(uVar20 + 0x768) + -0x40b8;
    if (0x6985 < *(short *)(uVar20 + 0x544)) {
code_r0x00018043a8fc:
      *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + 0x10;
      *(ulonglong *)(uVar20 + 0x4e0) = uVar20 + 0x650;
      if (0x2af3 < *(short *)(uVar20 + 0x532)) {
        do {
          *(ulonglong *)(uVar20 + 0x2e0) = uVar20 + 0x7f8;
          if (*(short *)(uVar20 + 0x532) < 0x6da6) {
            lVar16 = **(longlong **)(uVar20 + 0x2e0);
            *(int *)(uVar20 + 0x550) = -(-0x24 - *(int *)(uVar20 + 0x50c));
            *(ulonglong *)(uVar20 + 0x38) = uVar20 + 0x868;
            *(longlong *)(uVar20 + 0x30) = *(longlong *)(uVar20 + 0x740) + -0x57c0;
            *(longlong *)(uVar20 + 0x28) = lVar16 + -0xef8;
            if (*(short *)(uVar20 + 0x532) < 0x10ed) {
              uVar12 = *(undefined8 *)(uVar20 + 0x28);
              uVar6 = **(undefined8 **)(uVar20 + 0x30);
              *(int *)(uVar20 + 0xc) = **(int **)(uVar20 + 0x38) + -0x4557;
              uVar11 = *(undefined4 *)(uVar20 + 0xc);
              *(undefined **)(puVar19 + -0x28) = &UNK_18043d988;
              uVar11 = FUN_180085310(uVar6,0x300,uVar12,uVar11);
              *(undefined4 *)(uVar20 + 8) = uVar11;
            }
            else {
              *(short *)(uVar20 + 0x540) = *(short *)(uVar20 + 0x540) + 0x13a5;
              *(ulonglong *)(uVar20 + 0x368) = uVar20 + 0x560;
              if (*(short *)(uVar20 + 0x540) < 0x6ce8) {
                if (*(longlong *)(*(longlong *)(uVar20 + 0x368) + 0x50) == 0x1d6b) {
                  *(undefined2 *)(uVar20 + 0x54a) = 0x4b6f;
                  *(undefined4 *)(uVar20 + 0x550) = 0x3d;
                }
                else {
                  *(undefined4 *)(uVar20 + 0x550) = 0x4f;
                  *(undefined2 *)(uVar20 + 0x52a) = 0x721c;
                }
              }
              else {
code_r0x00018043cf42:
                *(short *)(uVar20 + 0x53c) = *(short *)(uVar20 + 0x53c) + 0x30fe;
                *(ulonglong *)(uVar20 + 0xe0) = uVar20 + 0x560;
                if (*(short *)(uVar20 + 0x53c) < 0x9a) {
                  *(int *)(uVar20 + 0x550) = -(-0x2e - *(int *)(uVar20 + 0x50c));
                  *(int *)(uVar20 + 0x638) =
                       **(int **)(*(longlong *)(*(longlong *)(uVar20 + 0xe0) + 0x20) + -0x7f54) +
                       0x7e5e;
                }
                else {
code_r0x00018043adb7:
                  *(undefined2 *)(uVar20 + 0x54e) = 0x52b1;
                  *(undefined4 *)(uVar20 + 0x550) = 0x1b;
                }
              }
            }
            goto code_r0x00018043a828;
          }
          *(ulonglong *)(uVar20 + 0x2d0) = uVar20 + 0x560;
          if (0x4662 < *(short *)(uVar20 + 0x536)) goto code_r0x00018043b8f9;
          *(int *)(uVar20 + 0x4ac) = *(int *)(uVar20 + 0x50c) + 0x27;
          *(ulonglong *)(uVar20 + 0x4a0) = uVar20 + 0x6e0;
          puVar9 = puVar19;
          if (*(short *)(uVar20 + 0x51e) < 0x67c7) {
            *(undefined4 *)(uVar20 + 0x550) = *(undefined4 *)(uVar20 + 0x4ac);
            lVar16 = **(longlong **)(uVar20 + 0x4a0);
            iVar3 = *(int *)(uVar20 + 0x818);
            uVar12 = *(undefined8 *)(*(longlong *)(uVar20 + 0x740) + -0x57c0);
            *(undefined **)(puVar19 + -0x28) = &UNK_18043ab3c;
            uVar11 = FUN_180085310(uVar12,iVar3 + -0x7c81,lVar16 + -0x3f46,0x58);
            *(undefined4 *)(uVar20 + 0x49c) = uVar11;
            goto code_r0x00018043a828;
          }
          do {
            puVar18 = puVar9;
            *(undefined8 *)(uVar20 + 1000) = *(undefined8 *)(uVar20 + 0x7e0);
            if (0x1760 < *(short *)(uVar20 + 0x532)) {
              lVar16 = *(longlong *)(*(longlong *)(uVar20 + 1000) + -0x5a38);
              *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -0x1a;
              *(longlong *)(uVar20 + 0x650) = -(-0x1ab0 - (lVar16 + 0x28));
              goto code_r0x00018043a828;
            }
            *(undefined8 *)(uVar20 + 0x440) = *(undefined8 *)(uVar20 + 0x580);
            if (0x1844 < *(short *)(uVar20 + 0x54a)) {
              *(int *)(uVar20 + 0x550) = -(-0x16 - *(int *)(uVar20 + 0x50c));
              *(int *)(uVar20 + 0x5c0) =
                   **(int **)(*(longlong *)(uVar20 + 0x440) + -0x7f54) + 0x204d;
              goto code_r0x00018043a828;
            }
            do {
            } while (*(short *)(uVar20 + 0x54e) < 0xf72);
            *(ulonglong *)(uVar20 + 0x438) = uVar20 + 0x560;
            if (*(short *)(uVar20 + 0x54e) < 0x70c8) {
              puVar21 = (undefined8 *)
                        (*(longlong *)(*(longlong *)(uVar20 + 0x438) + 0x1e0) + -0x57c0);
              uVar12 = *puVar21;
              *(longlong *)(uVar20 + 0x430) = *(longlong *)(uVar20 + 0x828) + -0x5d2d;
              *(undefined8 **)(uVar20 + 0x428) = puVar21;
              *(undefined **)(puVar18 + -0x28) = &UNK_18043ae2f;
              func_0x00018074608e(uVar12);
              *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -0xe;
              **(undefined8 **)(uVar20 + 0x428) = *(undefined8 *)(uVar20 + 0x430);
              goto code_r0x00018043a828;
            }
            *(undefined2 *)(uVar20 + 0x8e) = 0x43aa;
            *(ulonglong *)(uVar20 + 0x80) = uVar20 + 0x560;
            *(undefined **)(puVar18 + -8) = &UNK_18043d3c6;
            lVar16 = FUN_180746640();
            lVar16 = -lVar16;
            puVar19 = puVar18 + lVar16;
            *(longlong *)(uVar20 + 0x338) = (longlong)puVar18 + lVar16;
            *(longlong *)(uVar20 + 0x330) = *(longlong *)(uVar20 + 0x80) + 0x90;
            if (*(short *)(uVar20 + 0x8e) <= *(short *)(uVar20 + 0x544)) {
              *(undefined8 *)(uVar20 + 0x328) = *(undefined8 *)(uVar20 + 0x5e0);
              if (*(short *)(uVar20 + 0x528) < 0x960) {
                if (0x22c1 < *(short *)(uVar20 + 0x532)) goto code_r0x00018043c0cd;
                *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -6;
                *(longlong *)(uVar20 + 0x7f8) =
                     *(longlong *)(*(longlong *)(uVar20 + 0x7e0) + -0x5a38) + 0xf20;
              }
              else {
                *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + 5;
                plVar22 = (longlong *)(*(longlong *)(uVar20 + 0x7c0) + -0x3888);
                *plVar22 = *(longlong *)(uVar20 + 0x328) + -0x22f8;
                *(longlong *)(uVar20 + 0x658) = *plVar22 + 0x1229;
              }
              goto code_r0x00018043a828;
            }
            **(longlong **)(uVar20 + 0x330) = *(longlong *)(uVar20 + 0x338) + 0x88d;
            *(int *)(uVar20 + 0x4fc) = *(int *)(uVar20 + 0x50c) + 8;
            if (*(short *)(uVar20 + 0x544) < 0x3a79) {
              *(undefined4 *)(uVar20 + 0x550) = *(undefined4 *)(uVar20 + 0x4fc);
              *(undefined8 *)(uVar20 + 0x4f0) = 0;
              *(undefined8 *)(uVar20 + 0x4e8) = 0x10;
              *(undefined **)(puVar18 + lVar16 + -8) = &UNK_18043a8a2;
              lVar15 = FUN_180746640();
              lVar15 = -lVar15;
              *(undefined1 **)(uVar20 + 0x710) = puVar18 + lVar15 + lVar16 + 0x5822;
              *(undefined **)(puVar18 + lVar15 + lVar16 + -8) = &UNK_18043a8c1;
              lVar14 = FUN_180746640();
              *(undefined1 **)(uVar20 + 0x7c8) =
                   puVar18 + (((lVar15 + lVar16) - lVar14) -
                             (*(longlong *)(uVar20 + 0x4f0) + -0x2db));
              goto code_r0x00018043a828;
            }
            *(ulonglong *)(uVar20 + 0x470) = uVar20 + 0x560;
            if (*(short *)(uVar20 + 0x52c) < 0x33a6) goto code_r0x00018043adb7;
            *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + 2;
            *(longlong *)(uVar20 + 0x468) = *(longlong *)(uVar20 + 0x470) + 0x1e0;
            puVar9 = puVar18 + lVar16;
          } while (*(short *)(uVar20 + 0x52c) < 0x6eb3);
          *(longlong *)(uVar20 + 0x3e0) = **(longlong **)(uVar20 + 0x468) + -0x57c0;
          if (0x6e0c < *(short *)(uVar20 + 0x52c)) {
            uVar12 = **(undefined8 **)(uVar20 + 0x3e0);
            *(undefined **)(puVar18 + lVar16 + -0x28) = &UNK_18043afb4;
            uVar11 = func_0x0001800852fc(uVar12);
            *(undefined4 *)(uVar20 + 0x3dc) = uVar11;
            goto code_r0x00018043a828;
          }
          *(short *)(uVar20 + 0x548) = *(short *)(uVar20 + 0x548) + 0x281f;
          *(undefined8 *)(uVar20 + 0x260) = *(undefined8 *)(uVar20 + 0x600);
          if (0x2e5b < *(short *)(uVar20 + 0x548)) {
            if (*(short *)(uVar20 + 0x548) < 0x4241) {
              *(short *)(uVar20 + 0x538) = *(short *)(uVar20 + 0x538) + 0x289d;
              if (*(short *)(uVar20 + 0x538) < 0x2765) {
                *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -0x19;
                iVar3 = *(int *)(*(longlong *)(uVar20 + 0x600) + -0x3e2a);
                *(undefined1 *)(uVar20 + 0x894) = 0;
                *(bool *)(uVar20 + 0x894) = iVar3 == 0;
              }
              else {
                *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -0x31;
                *(ulonglong *)(uVar20 + 0x2a0) = uVar20 + 0x560;
                if (*(short *)(uVar20 + 0x51e) < 0x750) {
                  *(ulonglong *)(uVar20 + 0x208) = uVar20 + 0x6a0;
                  if (*(short *)(uVar20 + 0x524) < 0x5f82) {
                    lVar15 = **(longlong **)(uVar20 + 0x208);
                    *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -0x3d;
                    iVar3 = *(int *)(lVar15 + -0x584c);
                    *(longlong *)(uVar20 + 0x940) = *(longlong *)(uVar20 + 0x888) + 0x3364;
                    *(int *)(uVar20 + 0x948) = *(int *)(uVar20 + 0x640) + -0x1ad4;
                    *(longlong *)(uVar20 + 0x938) = *(longlong *)(uVar20 + 0x728) + 0x7344;
                    *(int *)(uVar20 + 0x8f0) = *(int *)(uVar20 + 0x63c) + -0x338e;
                    *(longlong *)(uVar20 + 0x8f8) = *(longlong *)(uVar20 + 0x5d0) + 0x1ba0;
                    *(int *)(uVar20 + 0x928) = iVar3 + 0x21ff;
                    *(undefined2 *)(uVar20 + 0x8ae) = 0x16bf;
                    *(undefined4 *)(uVar20 + 0x8b0) = 2;
                    *(longlong *)(uVar20 + 0x200) = (longlong)puVar18 + lVar16;
                    do {
                      uVar23 = (ulonglong)*(uint *)(uVar20 + 0x8b0);
                      *(ulonglong *)(uVar20 + 0x1f8) = uVar23;
                      *(uint *)(uVar20 + 500) = *(uint *)(uVar20 + 0x8b0);
                      *(ulonglong *)(uVar20 + 0x1e8) = uVar23 - 0xf;
                    } while (0xe < uVar23 && uVar23 - 0xf != 0);
                    /* WARNING: Could not recover jumptable at 0x00018043c3e9. Too many branches */
                    /* WARNING: Treating indirect jump as call */
                    pcVar13 = (char *)(*(code *)(&UNK_18043ea34 +
                                                *(int *)(&UNK_18043ea34 +
                                                        *(longlong *)(uVar20 + 0x1f8) * 4)))
                                                (*(longlong *)(uVar20 + 0x1f8),
                                                 &UNK_18043ea34 +
                                                 *(int *)(&UNK_18043ea34 +
                                                         *(longlong *)(uVar20 + 0x1f8) * 4));
                    return pcVar13;
                  }
                  goto code_r0x00018043cf42;
                }
                *(longlong *)(uVar20 + 0x770) =
                     -(-0x1ef4 - (*(longlong *)(*(longlong *)(uVar20 + 0x2a0) + 0x38) + -0x395c));
              }
            }
            else {
              *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + 0x1e;
              **(undefined4 **)(*(longlong *)(uVar20 + 0x5f0) + -0x88d) =
                   *(undefined4 *)(*(longlong *)(uVar20 + 0x260) + -0x3e2a);
            }
            goto code_r0x00018043a828;
          }
          if (*(short *)(uVar20 + 0x546) < 0x3932) {
            *(ulonglong *)(uVar20 + 0x398) = uVar20 + 0x740;
            if (*(short *)(uVar20 + 0x546) < 0x7a9c) {
              lVar15 = **(longlong **)(uVar20 + 0x398);
              lVar14 = *(longlong *)(uVar20 + 0x888);
              *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -0x46;
              uVar12 = *(undefined8 *)(lVar15 + -0x57c0);
              *(int *)(uVar20 - 100) = *(int *)(uVar20 + 0x670) + -0x19ad;
              uVar11 = *(undefined4 *)(uVar20 - 100);
              *(longlong *)(uVar20 - 0x70) = lVar14 + -0x25d3;
              uVar6 = *(undefined8 *)(uVar20 - 0x70);
              *(undefined **)(puVar18 + lVar16 + -0x28) = &UNK_18043e311;
              lVar16 = FUN_180085374(uVar12,uVar11,uVar6);
              *(longlong *)(uVar20 + 0x578) = lVar16 + 0x370d;
            }
            else {
              *(short *)(uVar20 + 0x520) = *(short *)(uVar20 + 0x520) + 0x76aa;
              *(ulonglong *)(uVar20 + 0x340) = uVar20 + 0x560;
              if (*(short *)(uVar20 + 0x520) < 0x6216) {
                *(undefined8 *)(uVar20 + 0xa0) =
                     *(undefined8 *)(*(longlong *)(uVar20 + 0x340) + 0x268);
                if (*(short *)(uVar20 + 0x520) < 0x1ec4) {
                  *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -8;
                  lVar16 = *(longlong *)(*(longlong *)(uVar20 + 0xa0) + -0x2db);
                  *(undefined1 *)(uVar20 + 0x6b0) = 0;
                  *(bool *)(uVar20 + 0x6b0) = lVar16 != *(longlong *)(uVar20 + 0x828) + -0x5d2d;
                }
                else {
                  *(undefined4 *)(uVar20 + 0x550) = 0x37;
                  *(undefined2 *)(uVar20 + 0x53e) = 0x75d8;
                }
              }
              else if (*(short *)(uVar20 + 0x54c) < 0x5cd3) {
                uVar4 = *(uint *)(*(longlong *)(uVar20 + 0x600) + -0x3e2a);
                *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -0x34;
                *(ulonglong *)(uVar20 + 0x678) = (ulonglong)uVar4 + 0x7a3a;
              }
              else {
code_r0x00018043c10c:
                *(ulonglong *)(uVar20 + 0x230) = uVar20 + 0x730;
                if (*(short *)(uVar20 + 0x54e) < 0x7eab) {
                  return (char *)(ulonglong)*(uint *)(**(longlong **)(uVar20 + 0x230) + -0x21bb);
                }
                if (*(short *)(uVar20 + 0x544) < 0x5158) {
                  *(undefined4 *)(uVar20 - 4) = 0;
                  *(undefined8 *)(uVar20 - 0x10) = 0;
                  *(undefined **)(puVar19 + -8) = &UNK_18043db05;
                  lVar16 = FUN_180746640(0,0x10,0x10);
                  *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + *(int *)(uVar20 - 4) + -9;
                  *(undefined1 **)(uVar20 + 0x6a0) =
                       puVar19 + (-(*(longlong *)(uVar20 - 0x10) + -0x584c) - lVar16);
                }
                else {
                  *(ulonglong *)(uVar20 + 0x370) = uVar20 + 0x648;
                  if (*(short *)(uVar20 + 0x532) < 0x1839) goto code_r0x00018043adb7;
                  sVar2 = **(short **)(uVar20 + 0x370);
                  *(undefined1 *)(uVar20 + 0x884) = 0;
                  *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + 0x16;
                  *(bool *)(uVar20 + 0x884) = sVar2 == 0x6401;
                }
              }
            }
            goto code_r0x00018043a828;
          }
code_r0x00018043d100:
          *(undefined2 *)(uVar20 + 0xc6) = 0x5551;
          *(ulonglong *)(uVar20 + 0xb8) = uVar20 + 0x560;
          *(undefined **)(puVar18 + lVar16 + -8) = &UNK_18043d129;
          lVar15 = FUN_180746640(uVar20 + 0x560,0x10,0x10);
          lVar15 = -lVar15;
          puVar19 = puVar18 + lVar15 + lVar16;
          *(undefined1 **)(uVar20 + 0xb0) = puVar18 + lVar15 + lVar16;
          *(undefined8 *)(uVar20 + 0xa8) = *(undefined8 *)(uVar20 + 0xb8);
          if (*(short *)(uVar20 + 0x544) < *(short *)(uVar20 + 0xc6)) {
            *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + 0x17;
            *(longlong *)(*(longlong *)(uVar20 + 0xa8) + 0x260) =
                 *(longlong *)(uVar20 + 0xb0) + 0x3888;
            *(undefined2 *)(uVar20 - 0x2a) = 0x3cc3;
            *(ulonglong *)(uVar20 - 0x38) = uVar20 + 0x560;
            *(undefined **)(puVar18 + lVar15 + lVar16 + -8) = &UNK_18043de0a;
            lVar17 = FUN_180746640(uVar20 + 0x560,0x10,0x10);
            lVar17 = -lVar17;
            puVar19 = puVar18 + lVar17 + lVar15 + lVar16;
            lVar14 = *(longlong *)(uVar20 - 0x38);
            sVar2 = *(short *)(uVar20 - 0x2a);
            *(undefined1 **)(uVar20 + 0x298) = puVar18 + lVar17 + lVar15 + lVar16;
            *(longlong *)(uVar20 + 0x290) = lVar14 + 0xa0;
            if (*(short *)(uVar20 + 0x544) < sVar2) {
              **(longlong **)(uVar20 + 0x290) = *(longlong *)(uVar20 + 0x298) + 0x3e2a;
              *(undefined2 *)(uVar20 + 0x28e) = 0x4711;
              *(undefined8 *)(uVar20 + 0x280) = 0x4d1d69b1ecff3ace;
              *(undefined **)(puVar18 + lVar17 + lVar15 + lVar16 + -8) = &UNK_18043bb13;
              lVar14 = FUN_180746640(0x4d1d69b1ecff3ace,0x60);
              *(undefined1 **)(uVar20 + 0x6e0) =
                   puVar18 + ((lVar17 + lVar15 + lVar16) - lVar14) + 0x3f46;
              if (*(short *)(uVar20 + 0x28e) <= *(short *)(uVar20 + 0x544)) {
                *(short *)(uVar20 + 0x530) = -(-0x674f - *(short *)(uVar20 + 0x530));
                if (*(short *)(uVar20 + 0x530) < 0xf25) goto code_r0x00018043adb7;
                *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -0x48;
                *(undefined4 *)(*(longlong *)(uVar20 + 0x6a0) + -0x584c) = 0xe;
              }
              goto code_r0x00018043a828;
            }
            *(longlong *)(uVar20 + 0x250) = *(longlong *)(uVar20 + 0x580) + -0x7f54;
            *(longlong *)(uVar20 + 0x248) = *(longlong *)(uVar20 + 0x780) + -0x138f;
            if (0x22d6 < *(short *)(uVar20 + 0x546)) {
              lVar16 = **(longlong **)(uVar20 + 0x250);
              *(undefined1 *)(uVar20 + 0x6ec) = 0;
              *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + 0x45;
              *(bool *)(uVar20 + 0x6ec) = lVar16 == *(longlong *)(uVar20 + 0x248);
              goto code_r0x00018043a828;
            }
          }
          *(ulonglong *)(uVar20 + 0x2f8) = uVar20 + 0x560;
          if (0x4aca < *(short *)(uVar20 + 0x51e)) {
            *(undefined8 *)(uVar20 + 0x360) = *(undefined8 *)(uVar20 + 0x730);
            if (0x2806 < *(short *)(uVar20 + 0x544)) goto code_r0x00018043c10c;
            lVar16 = *(longlong *)(uVar20 + 0x888);
            *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -10;
            *(undefined4 *)(*(longlong *)(uVar20 + 0x360) + -0x21bb) = 0;
            *(undefined4 *)(lVar16 + -0x25d3) = 0;
            goto code_r0x00018043a828;
          }
          *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + 0xf;
          *(longlong *)(uVar20 + 0x300) = *(longlong *)(uVar20 + 0x2f8) + 0x210;
          if (*(short *)(uVar20 + 0x51e) < 0x5c7d) {
            *(undefined2 *)(*(longlong *)(uVar20 + 0x6e0) + -0x3ef2) =
                 *(undefined2 *)(**(longlong **)(uVar20 + 0x300) + -0x1ef4);
            goto code_r0x00018043a828;
          }
        } while( true );
      }
      *(short *)(uVar20 + 0x648) =
           -(-0x63fd - *(short *)(**(longlong **)(uVar20 + 0x4e0) + -0x1ab0));
      goto code_r0x00018043a828;
    }
    *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -0x14;
    *(undefined8 *)(**(longlong **)(uVar20 + 0x420) + -0x5a38) = *(undefined8 *)(uVar20 + 0x418);
  }
  else {
    iVar3 = *(int *)(*(longlong *)(uVar20 + 0x4d8) + 0x330);
    *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -0x38;
    *(int *)(*(longlong *)(uVar20 + 0x710) + -0x5822) = iVar3 + -0x7eba;
  }
code_r0x00018043a828:
  do {
    pcVar13 = (char *)(ulonglong)*(uint *)(uVar20 + 0x550);
code_r0x00018043a82e:
    uVar23 = (ulonglong)pcVar13 & 0xffffffff;
    *(ulonglong *)(uVar20 + 0x510) = uVar23;
    *(int *)(uVar20 + 0x50c) = (int)pcVar13;
    *(ulonglong *)(uVar20 + 0x500) = uVar23 - 0x5b;
  } while (0x5a < uVar23 && uVar23 - 0x5b != 0);
                    /* WARNING: Could not recover jumptable at 0x00018043a868. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  pcVar13 = (char *)(*(code *)(&UNK_18043e8c4 +
                              *(int *)(&UNK_18043e8c4 + *(longlong *)(uVar20 + 0x510) * 4)))
                              (*(longlong *)(uVar20 + 0x510),
                               &UNK_18043e8c4 +
                               *(int *)(&UNK_18043e8c4 + *(longlong *)(uVar20 + 0x510) * 4));
  return pcVar13;
code_r0x00018043b8f9:
  *(short *)(uVar20 + 0x536) = *(short *)(uVar20 + 0x536) + 0x7df5;
  *(longlong *)(uVar20 + 0x2c8) = *(longlong *)(uVar20 + 0x2d0) + 0x140;
  if (*(short *)(uVar20 + 0x536) < 0x46af) goto code_r0x00018043e20b;
  goto code_r0x00018043a8fc;
code_r0x00018043e20b:
  *(undefined4 *)(**(longlong **)(uVar20 + 0x2c8) + -0x584c) = _UNK_1807c4eb0;
  *(int *)(uVar20 + 0x550) = *(int *)(uVar20 + 0x50c) + -0x1c;
  goto code_r0x00018043a828;
code_r0x00018043c0cd:
  *(short *)(uVar20 + 0x524) = *(short *)(uVar20 + 0x524) + 0x6b76;
  *(undefined4 *)(uVar20 + 0x4d4) = *(undefined4 *)(uVar20 + 0x64c);
  if (0x595f < *(short *)(uVar20 + 0x524)) goto code_r0x00018043d100;
  *(short *)(uVar20 + 0x524) = *(short *)(uVar20 + 0x524) + 0x3244;
  *(int *)(uVar20 + 0x550) = -(-0x53 - *(int *)(uVar20 + 0x50c));
  *(int *)(uVar20 + 0x4d0) = *(int *)(uVar20 + 0x4d4) + -0xe5c;
  *(longlong *)(uVar20 + 0x4c8) = *(longlong *)(uVar20 + 0x730) + -0x21bb;
  if (0x8e9 < *(short *)(uVar20 + 0x524)) {
    *(undefined4 *)(uVar20 + 0x550) = 0x3e;
    *(undefined2 *)(uVar20 + 0x524) = 0x3d95;
    goto code_r0x00018043a828;
  }
  puVar5 = *(undefined4 **)(uVar20 + 0x4c8);
  *puVar5 = *(undefined4 *)(uVar20 + 0x4d0);
  uVar11 = *puVar5;
  *(short *)(uVar20 + 0x524) = *(short *)(uVar20 + 0x524) + 0xece;
  *(ulonglong *)(uVar20 + 0x20) = uVar20 + 0x560;
  *(undefined4 *)(uVar20 + 0x1c) = uVar11;
  if (*(short *)(uVar20 + 0x524) < 0x979) {
    *(int *)(*(longlong *)(uVar20 + 0x20) + 0x138) = *(int *)(uVar20 + 0x1c) + 0x6fcc;
    goto code_r0x00018043a828;
  }
  goto code_r0x00018043c0cd;
}

