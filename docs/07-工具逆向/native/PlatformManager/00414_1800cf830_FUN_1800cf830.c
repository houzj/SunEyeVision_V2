
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x0001800cf984) */

ulonglong FUN_1800cf830(int *param_1,ulonglong param_2,ulonglong param_3,longlong param_4)

{
  short sVar1;
  longlong *plVar2;
  undefined8 uVar3;
  code *pcVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  undefined1 auVar11 [16];
  undefined1 auVar12 [16];
  undefined1 auVar13 [16];
  undefined4 uVar14;
  longlong lVar15;
  longlong lVar16;
  longlong lVar17;
  undefined8 uVar18;
  ulonglong uVar19;
  char *pcVar20;
  ulonglong uVar21;
  longlong unaff_RBX;
  undefined1 *puVar22;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  ulonglong unaff_R12;
  longlong unaff_R13;
  ulonglong unaff_R14;
  longlong unaff_R15;
  bool bVar23;
  undefined1 in_ZF;
  char in_SF;
  char in_OF;
  
  uVar18 = func_0x0001800ddb0a();
  if (!(bool)in_ZF) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  bVar23 = false;
  if ((bool)in_ZF) {
    auVar7._8_8_ = 0;
    auVar7._0_8_ = param_2;
    auVar10._8_8_ = param_2;
    auVar10._0_8_ = uVar18;
    uVar5 = *(ulonglong *)(unaff_R15 + 0x1f);
    auVar12._8_8_ = 0;
    auVar12._0_8_ = SUB168(auVar10 / auVar7,0);
    auVar13._8_8_ = 0;
    auVar13._0_8_ = unaff_RSI;
    auVar8._8_8_ = 0;
    auVar8._0_8_ = SUB168(auVar12 * auVar13,8);
    LOCK();
    uVar21 = *(ulonglong *)(param_4 + 0x19);
    *(ulonglong *)(param_4 + 0x19) = ~param_3;
    UNLOCK();
    *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
    uVar19 = SUB168((auVar12 * auVar13) / auVar8,0) * unaff_RSI;
    uVar6 = *(ulonglong *)(unaff_RBX + 0x13);
    if (unaff_R13 == -0x199e) {
      *param_1 = *param_1 + 1;
      return uVar19;
    }
    *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
    *(longlong *)((longlong)param_1 + 0x11) = *(longlong *)((longlong)param_1 + 0x11) + uVar19;
    *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff8;
    auVar9._8_8_ = 0;
    auVar9._0_8_ = uVar6;
    auVar11._8_8_ = uVar6;
    auVar11._0_8_ = uVar19;
    pcVar20 = (char *)(SUB168(auVar11 / auVar9,0) * unaff_RSI);
    if (uVar21 != 0xffffffffffffffe8) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    if ((*(ulonglong *)(unaff_R13 + 0x6639) & unaff_R12) == 0) {
      **(char **)(unaff_RBX + 0x13) = **(char **)(unaff_RBX + 0x13) + (char)pcVar20;
      *pcVar20 = *pcVar20 + (char)pcVar20;
      *(ulonglong *)(unaff_RBP + 0x340) = (unaff_R14 ^ uVar5) + (longlong)(int)param_4 + 0x74f0;
    }
    do {
      uVar21 = (ulonglong)*(uint *)(unaff_RBP + 0x200);
      *(ulonglong *)(unaff_RBP + 0x1d8) = uVar21;
      *(uint *)(unaff_RBP + 0x1d4) = *(uint *)(unaff_RBP + 0x200);
      *(ulonglong *)(unaff_RBP + 0x1c8) = uVar21 - 0x30;
    } while (0x2f < uVar21 && uVar21 - 0x30 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001800cf955. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    uVar21 = (*(code *)(&UNK_1800d14f4 +
                       *(int *)(&UNK_1800d14f4 + *(longlong *)(unaff_RBP + 0x1d8) * 4)))
                       (*(longlong *)(unaff_RBP + 0x1d8),
                        &UNK_1800d14f4 +
                        *(int *)(&UNK_1800d14f4 + *(longlong *)(unaff_RBP + 0x1d8) * 4));
    return uVar21;
  }
code_r0x0001800cf708:
  if (bVar23 || in_OF != in_SF) {
    *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -4;
    *(longlong *)(unaff_RBP + 0x760) = **(longlong **)(unaff_RBP + 0x148) + 0x779b;
  }
  else {
code_r0x0001800ce0fd:
    *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x15;
    *(longlong *)(unaff_RBP + 0x140) = unaff_RBP + 0x580;
    if (*(short *)(unaff_RBP + 0x4dc) < 0x72) {
      *(short *)(unaff_RBP + 0x4dc) = -(-0x2ecd - *(short *)(unaff_RBP + 0x4dc));
      *(longlong *)(unaff_RBP + 0x1e8) = unaff_RBP + 0x790;
      if (*(short *)(unaff_RBP + 0x4dc) < 0x29b) {
        lVar15 = **(longlong **)(unaff_RBP + 0x1e8);
        *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x27;
        pcVar4 = *(code **)(lVar15 + -0x419e);
        uVar18 = *(undefined8 *)(*(longlong *)(unaff_RBP + 0x688) + -0x6934);
        *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1800cd7a0;
        (*pcVar4)(uVar18);
      }
      else {
code_r0x0001800cc6d4:
        *(short *)(unaff_RBP + 0x4dc) = -(-0x6285 - *(short *)(unaff_RBP + 0x4dc));
        puVar22 = (undefined1 *)register0x00000020;
        if (*(short *)(unaff_RBP + 0x4dc) < 0x6183) {
          *(int *)(unaff_RBP + 0x4e0) = -(-0x10 - *(int *)(unaff_RBP + 0x4c4));
          *(int *)(unaff_RBP + 0x5c8) =
               *(int *)(*(longlong *)(unaff_RBP + 0x6a0) + -0x7701) + 0x3e26;
        }
        else {
code_r0x0001800cde65:
          *(short *)(unaff_RBP + 0x4d6) = *(short *)(unaff_RBP + 0x4d6) + 0x3849;
          *(longlong *)(unaff_RBP + 0xf0) = unaff_RBP + 0x708;
          register0x00000020 = (BADSPACEBASE *)puVar22;
          if (0x56be < *(short *)(unaff_RBP + 0x4d6)) goto code_r0x0001800cc3f0;
          uVar18 = **(undefined8 **)(unaff_RBP + 0xf0);
          *(short *)(unaff_RBP + 0x4d6) = *(short *)(unaff_RBP + 0x4d6) + 0x38e1;
          *(undefined8 *)(unaff_RBP + 0x90) = uVar18;
          if (*(short *)(unaff_RBP + 0x4d6) < 0x2c8a) {
            *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 0x26;
            *(longlong *)(unaff_RBP + 0x88) = unaff_RBP + 0x4f0;
            *(longlong *)(unaff_RBP + 0x80) = *(longlong *)(unaff_RBP + 0x90) + -0x3185;
            if (*(short *)(unaff_RBP + 0x4d6) < 0x1cc6) {
              *(undefined8 *)(*(longlong *)(*(longlong *)(unaff_RBP + 0x88) + 0x100) + -0x4b8d) =
                   *(undefined8 *)(unaff_RBP + 0x80);
            }
            else {
              *(undefined2 *)(unaff_RBP + 0x42e) = 0x3348;
              *(longlong *)(unaff_RBP + 0x420) = unaff_RBP + 0x4f0;
              *(undefined8 *)(unaff_RBP + 0x418) = 0;
              *(undefined **)(puVar22 + -8) = &UNK_1800cc53a;
              lVar15 = FUN_180746640();
              lVar15 = -lVar15;
              register0x00000020 = (BADSPACEBASE *)(puVar22 + lVar15);
              *(undefined1 **)(unaff_RBP + 0x410) =
                   puVar22 + (lVar15 - (*(longlong *)(unaff_RBP + 0x418) + -0x6604));
              *(longlong *)(unaff_RBP + 0x408) = *(longlong *)(unaff_RBP + 0x420) + 0x2b0;
              if (*(short *)(unaff_RBP + 0x4d6) < *(short *)(unaff_RBP + 0x42e)) {
code_r0x0001800cdf7c:
                do {
                  *(short *)(unaff_RBP + 0x4d6) = *(short *)(unaff_RBP + 0x4d6) + 0x3080;
                  *(int *)(unaff_RBP + 0xe4) = *(int *)(unaff_RBP + 0x4c4) + 0x17;
                  if (*(short *)(unaff_RBP + 0x4d6) < 0x77dc) {
                    *(undefined4 *)(unaff_RBP + 0x4e0) = *(undefined4 *)(unaff_RBP + 0xe4);
                    lVar15 = *(longlong *)(unaff_RBP + 0x840);
                    *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1800cf6a3;
                    func_0x000180746610(lVar15 + -0x4ca,0,0x100);
                    goto code_r0x0001800cc1c9;
                  }
                  *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 6;
                  *(longlong *)(unaff_RBP + 0x4a0) = unaff_RBP + 0x538;
                  if (*(short *)(unaff_RBP + 0x4dc) < 0x3754) {
                    *(short *)(unaff_RBP + 0x4d8) = *(short *)(unaff_RBP + 0x4d8) + 0x7563;
                    *(longlong *)(unaff_RBP + 0x218) = *(longlong *)(unaff_RBP + 0x6e8) + -0x71fe;
                    *(longlong *)(unaff_RBP + 0x220) = unaff_RBP + 0x4f0;
                    if (*(short *)(unaff_RBP + 0x4d8) < 0x62e5) {
                      lVar15 = *(longlong *)(*(longlong *)(unaff_RBP + 0x220) + 0x2d0);
                      lVar16 = **(longlong **)(unaff_RBP + 0x218);
                      *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 0x1a;
                      *(undefined1 *)(unaff_RBP + 0x5a8) = 0;
                      *(bool *)(unaff_RBP + 0x5a8) = lVar16 == lVar15 + -0x1208;
                      goto code_r0x0001800cc1c9;
                    }
code_r0x0001800cf1eb:
                    *(short *)(unaff_RBP + 0x4dc) = *(short *)(unaff_RBP + 0x4dc) + 0x4138;
                    *(int *)(unaff_RBP + 0x4e0) = -(-0x32 - *(int *)(unaff_RBP + 0x4c4));
                    *(longlong *)(unaff_RBP + 0x230) = unaff_RBP + 0x698;
                    if (0x1f < *(short *)(unaff_RBP + 0x4dc)) {
                      *(short *)(unaff_RBP + 0x4dc) = -(-0x6df8 - *(short *)(unaff_RBP + 0x4dc));
                      *(undefined8 *)(unaff_RBP + 0x228) = **(undefined8 **)(unaff_RBP + 0x230);
                      if (*(short *)(unaff_RBP + 0x4dc) < 0x64fb) {
                        *(short *)(unaff_RBP + 0x4dc) = *(short *)(unaff_RBP + 0x4dc) + 0x4150;
                        *(longlong *)(unaff_RBP + 0x2e0) =
                             *(longlong *)(unaff_RBP + 0x228) + -0x33dc;
                        if (0xed0 < *(short *)(unaff_RBP + 0x4dc)) goto code_r0x0001800cd9d2;
                        *(longlong *)(unaff_RBP + 0x880) =
                             -(-0x66d3 - **(longlong **)(unaff_RBP + 0x2e0));
                        goto code_r0x0001800cc1c9;
                      }
                      *(longlong *)(unaff_RBP + 0x3c0) = unaff_RBP + 0x8a0;
                      if (0x16dd < *(short *)(unaff_RBP + 0x4dc)) {
                        lVar15 = **(longlong **)(unaff_RBP + 0x3c0);
                        *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x1f;
                        *(longlong *)(unaff_RBP + 0x810) = *(longlong *)(lVar15 + -0x19a0) + 0x3af8;
                        goto code_r0x0001800cc1c9;
                      }
                      *(longlong *)(unaff_RBP + 0x430) = *(longlong *)(unaff_RBP + 0x6e0) + -0xd28;
                      if (*(short *)(unaff_RBP + 0x4dc) < 0x6e8e) {
                        lVar15 = **(longlong **)(unaff_RBP + 0x430);
                        *(longlong *)(unaff_RBP + 0x98) = unaff_RBP + 0x770;
                        *(longlong *)(unaff_RBP + 0xa0) = lVar15 + 0x1c;
                        puVar22 = (undefined1 *)register0x00000020;
                        if (0x278e < *(short *)(unaff_RBP + 0x4dc)) goto code_r0x0001800ce6a3;
                        **(longlong **)(unaff_RBP + 0x98) = *(longlong *)(unaff_RBP + 0xa0) + 0x511b
                        ;
                        *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x12;
                      }
                      else {
code_r0x0001800cd3c5:
                        *(longlong *)(unaff_RBP + 0x248) = unaff_RBP + 0x820;
                        *(longlong *)(unaff_RBP + 0x240) =
                             *(longlong *)(unaff_RBP + 0x568) + -0x1121;
                        if (*(short *)(unaff_RBP + 0x4dc) < 0x117a) goto code_r0x0001800cc6d4;
                        lVar15 = **(longlong **)(unaff_RBP + 0x248);
                        pcVar4 = (code *)**(undefined8 **)(unaff_RBP + 0x240);
                        *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1800ce9f8;
                        uVar14 = (*pcVar4)(lVar15 + -0x40f1);
                        *(longlong *)(unaff_RBP + 0x560) =
                             -(-0x4f49 - **(longlong **)(unaff_RBP + 0x240));
                        *(int *)(unaff_RBP + 0x4e0) = -(-1 - *(int *)(unaff_RBP + 0x4c4));
                        *(undefined4 *)(unaff_RBP + 0x34) = uVar14;
                      }
                      goto code_r0x0001800cc1c9;
                    }
code_r0x0001800ccfe9:
                    if (0x31d7 < *(short *)(unaff_RBP + 0x4d8)) {
code_r0x0001800cc491:
                      *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 6;
                      *(longlong *)(unaff_RBP + 0x438) = unaff_RBP + 0x4f0;
                      if (0x29f1 < *(short *)(unaff_RBP + 0x4dc)) goto code_r0x0001800cd275;
                      *(longlong *)(unaff_RBP + 0x600) =
                           *(longlong *)
                            (*(longlong *)(*(longlong *)(unaff_RBP + 0x438) + 0x1a8) + -0x33dc) +
                           0x15aa;
                      goto code_r0x0001800cc1c9;
                    }
                    *(short *)(unaff_RBP + 0x4d8) = -(-0x1550 - *(short *)(unaff_RBP + 0x4d8));
                    *(longlong *)(unaff_RBP + -0x28) = unaff_RBP + 0x4f0;
                    if (0x6b9 < *(short *)(unaff_RBP + 0x4d8)) {
code_r0x0001800cc3da:
                      if (0x6eca < *(short *)(unaff_RBP + 0x4d6)) goto code_r0x0001800cd275;
                      *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 0x33;
                      *(int *)(*(longlong *)(unaff_RBP + 0x6a0) + -0x7701) =
                           *(int *)(unaff_RBP + 0x754) + -0x5c18;
                      goto code_r0x0001800cc1c9;
                    }
                    *(longlong *)(unaff_RBP + 0x120) = *(longlong *)(unaff_RBP + -0x28) + 0xb8;
                    if (*(short *)(unaff_RBP + 0x4d8) < 0x7de5) {
                      if ((**(byte **)(unaff_RBP + 0x120) & 1) == 0) {
                        *(undefined2 *)(unaff_RBP + 0x4dc) = 0x3fad;
                        *(undefined4 *)(unaff_RBP + 0x4e0) = 0xd;
                      }
                      else {
                        *(undefined4 *)(unaff_RBP + 0x4e0) = 0x42;
                        *(undefined2 *)(unaff_RBP + 0x4da) = 0x749a;
                      }
                      goto code_r0x0001800cc1c9;
                    }
code_r0x0001800cc215:
                    *(longlong *)(unaff_RBP + 0x4b0) = unaff_RBP + 0x6f8;
                    *(longlong *)(unaff_RBP + 0x4a8) = *(longlong *)(unaff_RBP + 0x580) + -0x6026;
                    if (0x5d61 < *(short *)(unaff_RBP + 0x4dc)) {
                      *(longlong *)(unaff_RBP + 0x158) = unaff_RBP + 0x4f0;
                      if (0x712c < *(short *)(unaff_RBP + 0x4dc)) goto code_r0x0001800cd3c5;
                      lVar15 = *(longlong *)
                                (*(longlong *)(*(longlong *)(unaff_RBP + 0x158) + 0x1a8) + -0x33dc);
                      *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x25;
                      *(longlong *)(unaff_RBP + 0x858) = -(-0x729e - lVar15);
                      goto code_r0x0001800cc1c9;
                    }
                    lVar15 = **(longlong **)(unaff_RBP + 0x4b0);
                    *(longlong *)(unaff_RBP + 0x1c8) = unaff_RBP + 0x4f0;
                    *(longlong *)(unaff_RBP + 0x198) = lVar15 + -0xeec;
                    if (0x2806 < *(short *)(unaff_RBP + 0x4dc)) {
                      *(short *)(unaff_RBP + 0x4dc) = *(short *)(unaff_RBP + 0x4dc) + 0x6f3c;
                      *(undefined8 *)(unaff_RBP + 0x200) = *(undefined8 *)(unaff_RBP + 0x688);
                      if (0x3cf5 < *(short *)(unaff_RBP + 0x4dc)) goto code_r0x0001800cc491;
                      *(short *)(unaff_RBP + 0x4dc) = *(short *)(unaff_RBP + 0x4dc) + 0x175d;
                      sVar1 = *(short *)(unaff_RBP + 0x4dc);
                      in_OF = SBORROW2(0xe9e,sVar1);
                      in_SF = (short)(0xe9e - sVar1) < 0;
                      bVar23 = sVar1 == 0xe9e;
                      *(longlong *)(unaff_RBP + 0x148) = *(longlong *)(unaff_RBP + 0x200) + -0x6934;
                      goto code_r0x0001800cf708;
                    }
                    *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 3;
                    *(longlong *)(unaff_RBP + 0x1c0) = *(longlong *)(unaff_RBP + 0x1c8) + 0x2c8;
                    if (*(short *)(unaff_RBP + 0x4dc) < 0x1489) {
                      uVar18 = **(undefined8 **)(unaff_RBP + 0x4a8);
                      uVar3 = *(undefined8 *)(unaff_RBP + 0x198);
                      *(longlong *)(unaff_RBP + 0x188) =
                           **(longlong **)(unaff_RBP + 0x1c0) + -0x390a;
                      pcVar4 = *(code **)(unaff_RBP + 0x188);
                      *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1800cda90;
                      uVar14 = (*pcVar4)(uVar18,uVar3,0x100);
                      *(undefined4 *)(unaff_RBP + 0x184) = uVar14;
                      goto code_r0x0001800cc1c9;
                    }
code_r0x0001800cc67d:
                    puVar22 = (undefined1 *)register0x00000020;
                    if (*(short *)(unaff_RBP + 0x4dc) < 0x11f2) {
                      *(int *)(unaff_RBP + 0x4e0) = -(-0xf - *(int *)(unaff_RBP + 0x4c4));
                      *(longlong *)(unaff_RBP + 0x5c0) = *(longlong *)(unaff_RBP + 0x748) + 0x4a62;
                      goto code_r0x0001800cc1c9;
                    }
code_r0x0001800cead9:
                    *(undefined2 *)(unaff_RBP + 0x32) = 0x401b;
                    *(undefined2 *)(unaff_RBP + 0x30) = 0;
                    *(longlong *)(unaff_RBP + 0x28) = unaff_RBP + 0x4f0;
                    *(undefined **)(puVar22 + -8) = &UNK_1800ceb07;
                    lVar15 = FUN_180746640();
                    lVar15 = -lVar15;
                    register0x00000020 = (BADSPACEBASE *)(puVar22 + lVar15);
                    *(short *)(unaff_RBP + 0x4d6) =
                         *(short *)(unaff_RBP + 0x4d6) - (*(short *)(unaff_RBP + 0x30) + -0x24c4);
                    *(longlong *)(unaff_RBP + 0x20) = (longlong)puVar22 + lVar15;
                    *(longlong *)(unaff_RBP + 0x18) = *(longlong *)(unaff_RBP + 0x28) + 0x350;
                    *(int *)(unaff_RBP + 0x14) = *(int *)(unaff_RBP + 0x4c4) + 9;
                    if (*(short *)(unaff_RBP + 0x4d6) < *(short *)(unaff_RBP + 0x32)) {
                      *(undefined4 *)(unaff_RBP + 0x4e0) = *(undefined4 *)(unaff_RBP + 0x14);
                      **(longlong **)(unaff_RBP + 0x18) = *(longlong *)(unaff_RBP + 0x20) + 0x4ca;
                      *(undefined8 *)(unaff_RBP + -0x78) = 0;
                      *(undefined8 *)(unaff_RBP + -0x80) = 0x10;
                      *(undefined **)(puVar22 + lVar15 + -8) = &UNK_1800cf4ab;
                      lVar16 = FUN_180746640();
                      lVar16 = -lVar16;
                      *(undefined1 **)(unaff_RBP + 0x820) = puVar22 + lVar16 + lVar15 + 0x40f1;
                      *(undefined **)(puVar22 + lVar16 + lVar15 + -8) = &UNK_1800cf4c7;
                      lVar17 = FUN_180746640();
                      *(undefined1 **)(unaff_RBP + 0x678) =
                           puVar22 + (((lVar16 + lVar15) - lVar17) -
                                     (*(longlong *)(unaff_RBP + -0x78) + -0x5a29));
                      goto code_r0x0001800cc1c9;
                    }
                    goto code_r0x0001800cdf7c;
                  }
                  *(undefined8 *)(unaff_RBP + 8) = *(undefined8 *)(unaff_RBP + 0x4a0);
                  if (0x6329 < *(short *)(unaff_RBP + 0x4dc)) {
code_r0x0001800cd275:
                    *(longlong *)(unaff_RBP + 0x358) = unaff_RBP + 0x4f0;
                    if (*(short *)(unaff_RBP + 0x4dc) < 0xb5f) {
                      *(longlong *)(unaff_RBP + 0xe8) = unaff_RBP + 0x4f0;
                      if (*(short *)(unaff_RBP + 0x4dc) < 0x31c2) goto code_r0x0001800cc67d;
                      lVar15 = *(longlong *)
                                (*(longlong *)(*(longlong *)(unaff_RBP + 0xe8) + 0x1a8) + -0x33dc);
                      *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x31;
                      *(longlong *)(unaff_RBP + 0x7b8) = lVar15 + 0x390a;
                    }
                    else {
                      lVar15 = *(longlong *)
                                (*(longlong *)(*(longlong *)(unaff_RBP + 0x358) + 0x1f0) + -0xd28);
                      *(int *)(unaff_RBP + 0x4e0) = -(-0x10 - *(int *)(unaff_RBP + 0x4c4));
                      *(longlong *)(unaff_RBP + 0x538) = lVar15 + 0x2c55;
                    }
                    goto code_r0x0001800cc1c9;
                  }
                  lVar15 = **(longlong **)(unaff_RBP + 8);
                  *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1800cecac;
                  uVar14 = FUN_18009099c(lVar15 + -0x2905,0x10);
                  *(undefined4 *)(unaff_RBP + 4) = uVar14;
                  if (*(short *)(unaff_RBP + 0x4dc) < 0x6494) goto code_r0x0001800cc1c9;
                  *(longlong *)(unaff_RBP + 0x458) = *(longlong *)(unaff_RBP + 0x548) + -0x78e4;
                  if (0x3ef5 < *(short *)(unaff_RBP + 0x4dc)) {
                    *(int *)(unaff_RBP + 0x4e0) = -(-0x19 - *(int *)(unaff_RBP + 0x4c4));
                    uVar18 = **(undefined8 **)(unaff_RBP + 0x458);
                    uVar3 = *(undefined8 *)(*(longlong *)(unaff_RBP + 0x688) + -0x6934);
                    *(longlong *)(unaff_RBP + 0x1f8) = *(longlong *)(unaff_RBP + 0x618) + -0x6e03;
                    pcVar4 = *(code **)(unaff_RBP + 0x1f8);
                    *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1800cd734;
                    uVar14 = (*pcVar4)(uVar3,uVar18);
                    *(undefined4 *)(unaff_RBP + 500) = uVar14;
                    goto code_r0x0001800cc1c9;
                  }
                  *(undefined8 *)(unaff_RBP + 0x398) = *(undefined8 *)(unaff_RBP + 0x770);
                  if (0x6e6e < *(short *)(unaff_RBP + 0x4dc)) {
                    *(short *)(unaff_RBP + 0x4d6) = -(-0x7a41 - *(short *)(unaff_RBP + 0x4d6));
                    *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x34;
                    *(longlong *)(unaff_RBP + 0x2f8) = *(longlong *)(unaff_RBP + 0x668) + -0x53ca;
                    if (*(short *)(unaff_RBP + 0x4d6) < 0x2406) {
                      *(undefined8 *)(*(longlong *)(unaff_RBP + 0x548) + -0x78e4) =
                           *(undefined8 *)(unaff_RBP + 0x2f8);
                    }
                    else {
                      *(short *)(unaff_RBP + 0x4dc) = *(short *)(unaff_RBP + 0x4dc) + 0x1aa2;
                      *(undefined8 *)(unaff_RBP + 0x250) = *(undefined8 *)(unaff_RBP + 0x688);
                      if (*(short *)(unaff_RBP + 0x4dc) < 0x22ff) {
                        *(longlong *)(unaff_RBP + 0x738) =
                             -(-0x6e1f - *(longlong *)(*(longlong *)(unaff_RBP + 0x250) + -0x6934));
                        *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x17;
                      }
                      else {
                        *(longlong *)(unaff_RBP + 0x360) = unaff_RBP + 0x6e0;
                        if (0x5947 < *(short *)(unaff_RBP + 0x4dc)) goto code_r0x0001800cf1eb;
                        *(undefined8 *)(unaff_RBP + 0x488) = *(undefined8 *)(unaff_RBP + 0x360);
                        if (0x4e24 < *(short *)(unaff_RBP + 0x4dc)) goto code_r0x0001800cd9d2;
                        *(short *)(unaff_RBP + 0x4dc) = *(short *)(unaff_RBP + 0x4dc) + 0x6429;
                        *(undefined8 *)(unaff_RBP + 0x480) = **(undefined8 **)(unaff_RBP + 0x488);
                        if (*(short *)(unaff_RBP + 0x4dc) < 0x31) {
                          *(undefined8 *)(unaff_RBP + 0x390) = *(undefined8 *)(unaff_RBP + 0x580);
                          if (0x6242 < *(short *)(unaff_RBP + 0x4dc)) goto code_r0x0001800cc215;
                          lVar15 = *(longlong *)(*(longlong *)(unaff_RBP + 0x390) + -0x6026);
                          *(int *)(unaff_RBP + 0x4e0) = -(-3 - *(int *)(unaff_RBP + 0x4c4));
                          *(longlong *)(unaff_RBP + 0x878) = lVar15 + 0x4fdd;
                        }
                        else {
                          *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 0x10;
                          *(longlong *)(unaff_RBP + 0x558) =
                               *(longlong *)(*(longlong *)(unaff_RBP + 0x480) + -0xd28) + 0x148c;
                        }
                      }
                    }
                    goto code_r0x0001800cc1c9;
                  }
                  *(int *)(unaff_RBP + 0x180) = *(int *)(unaff_RBP + 0x4c4) + 0xb;
                  *(longlong *)(unaff_RBP + 0x178) = *(longlong *)(unaff_RBP + 0x398) + -0x50e7;
                  *(longlong *)(unaff_RBP + 0x170) = unaff_RBP + 0x4f0;
                  if (*(short *)(unaff_RBP + 0x4dc) < 0x5b) goto code_r0x0001800cc350;
                  *(undefined4 *)(unaff_RBP + 0x4e0) = *(undefined4 *)(unaff_RBP + 0x180);
                  *(longlong *)(unaff_RBP + 0x40) = *(longlong *)(unaff_RBP + 0x170) + 8;
                  if (*(short *)(unaff_RBP + 0x4dc) < 0x65ce) {
                    **(longlong **)(unaff_RBP + 0x40) =
                         -(-0x4db3 - *(longlong *)(unaff_RBP + 0x178));
                    goto code_r0x0001800cc1c9;
                  }
                  *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 7;
                  *(short *)(unaff_RBP + 0x4dc) = *(short *)(unaff_RBP + 0x4dc) + 0x77fc;
                  *(undefined8 *)(unaff_RBP + 0x2c8) = *(undefined8 *)(unaff_RBP + 0x888);
                  if (*(short *)(unaff_RBP + 0x4dc) < 0x27e2) {
                    *(short *)(unaff_RBP + 0x4dc) = *(short *)(unaff_RBP + 0x4dc) + 0x6c78;
                    uVar18 = *(undefined8 *)(*(longlong *)(unaff_RBP + 0x2c8) + -0x2cfe);
                    *(longlong *)(unaff_RBP + 0x2c0) = unaff_RBP + 0x4f0;
                    *(undefined8 *)(unaff_RBP + 0x2b8) = uVar18;
                    if (*(short *)(unaff_RBP + 0x4dc) < 0x4154) goto code_r0x0001800cd275;
                    *(short *)(unaff_RBP + 0x4dc) = *(short *)(unaff_RBP + 0x4dc) + 0x1ee2;
                    *(longlong *)(*(longlong *)(unaff_RBP + 0x2c0) + 0x130) =
                         -(-0x15d7 - *(longlong *)(unaff_RBP + 0x2b8));
                    if (0x46ac < *(short *)(unaff_RBP + 0x4dc)) goto code_r0x0001800ccfe9;
                    goto code_r0x0001800cc1c9;
                  }
                  *(undefined2 *)(unaff_RBP + 2) = 0x1486;
                  *(longlong *)(unaff_RBP + -8) = unaff_RBP + 0x4f0;
                  *(undefined8 *)(unaff_RBP + -0x10) = 0;
                  *(undefined **)((longlong)register0x00000020 + -8) = &UNK_1800ced6b;
                  lVar15 = FUN_180746640();
                  lVar15 = -lVar15;
                  puVar22 = (undefined1 *)((longlong)register0x00000020 + lVar15);
                  *(longlong *)(unaff_RBP + -0x18) =
                       *(longlong *)(unaff_RBP + -0x10) -
                       ((*(longlong *)(unaff_RBP + -0x10) - ((longlong)register0x00000020 + lVar15))
                       + *(longlong *)(unaff_RBP + -0x10) + -0x6026);
                  *(longlong *)(unaff_RBP + -0x20) = *(longlong *)(unaff_RBP + -8) + 0x90;
                  if (*(short *)(unaff_RBP + 0x4d6) < *(short *)(unaff_RBP + 2)) {
                    *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x1d;
                    **(undefined8 **)(unaff_RBP + -0x20) = *(undefined8 *)(unaff_RBP + -0x18);
                    *(undefined8 *)(unaff_RBP + -0x38) = 0xa18f79ae45b3e075;
                    *(undefined8 *)(unaff_RBP + -0x40) = 0x10;
                    *(undefined **)((longlong)register0x00000020 + lVar15 + -8) = &UNK_1800cefbd;
                    lVar16 = FUN_180746640();
                    lVar16 = -lVar16;
                    *(undefined1 **)(unaff_RBP + 0x688) =
                         (undefined1 *)((longlong)register0x00000020 + lVar16 + lVar15 + 0x6934);
                    *(undefined **)((longlong)register0x00000020 + lVar16 + lVar15 + -8) =
                         &UNK_1800cefd9;
                    lVar17 = FUN_180746640();
                    *(undefined1 **)(unaff_RBP + 0x6e0) =
                         (undefined1 *)
                         ((longlong)register0x00000020 + ((lVar16 + lVar15) - lVar17) + 0xd28);
                    goto code_r0x0001800cc1c9;
                  }
                  while( true ) {
                    *(longlong *)(unaff_RBP + 0xa8) = unaff_RBP + 0x8b0;
                    register0x00000020 = (BADSPACEBASE *)puVar22;
                    if (*(short *)(unaff_RBP + 0x4dc) < 0xc35) {
                      lVar15 = **(longlong **)(unaff_RBP + 0xa8);
                      *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x1d;
                      *(undefined4 *)(*(longlong *)(unaff_RBP + 0x7a0) + -0x6604) =
                           *(undefined4 *)(lVar15 + -0x556c);
                      goto code_r0x0001800cc1c9;
                    }
                    while( true ) {
                      *(longlong *)(unaff_RBP + 0x328) = *(longlong *)(unaff_RBP + 0x570) + -0x4993;
                      if (*(short *)(unaff_RBP + 0x4dc) < 0x6fd8) {
                        *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x34;
                        uVar18 = *(undefined8 *)(*(longlong *)(unaff_RBP + 0x678) + -0x5a29);
                        *(longlong *)(unaff_RBP + 0x330) = *(longlong *)(unaff_RBP + 0x850) + -0x6df
                        ;
                        uVar3 = *(undefined8 *)(unaff_RBP + 0x328);
                        pcVar4 = *(code **)(unaff_RBP + 0x330);
                        *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1800ccd2c;
                        uVar14 = (*pcVar4)(uVar18,uVar3,0x10);
                        *(undefined4 *)(unaff_RBP + 0x324) = uVar14;
                        goto code_r0x0001800cc1c9;
                      }
code_r0x0001800cd9d2:
                      *(undefined8 *)(unaff_RBP + 0x288) = *(undefined8 *)(unaff_RBP + 0x858);
                      *(longlong *)(unaff_RBP + 0x280) = *(longlong *)(unaff_RBP + 0x678) + -0x5a29;
                      *(longlong *)(unaff_RBP + 0x270) = *(longlong *)(unaff_RBP + 0x718) + -0x4b04;
                      if (*(short *)(unaff_RBP + 0x4dc) < 0x776e) {
                        *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 0x2a;
                        uVar18 = **(undefined8 **)(unaff_RBP + 0x280);
                        *(longlong *)(unaff_RBP + 0x278) =
                             *(longlong *)(unaff_RBP + 0x288) + -0x729e;
                        uVar3 = *(undefined8 *)(unaff_RBP + 0x270);
                        pcVar4 = *(code **)(unaff_RBP + 0x278);
                        *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1800cd1f5;
                        uVar14 = (*pcVar4)(uVar18,uVar3,0x10);
                        *(undefined4 *)(unaff_RBP + 0x26c) = uVar14;
                        goto code_r0x0001800cc1c9;
                      }
                      *(longlong *)(unaff_RBP + 400) = unaff_RBP + 0x7a0;
                      puVar22 = (undefined1 *)register0x00000020;
                      if (*(short *)(unaff_RBP + 0x4de) < 0x411d) goto code_r0x0001800cead9;
                      *(undefined8 *)(unaff_RBP + 0x1d0) = **(undefined8 **)(unaff_RBP + 400);
                      if (0x17bc < *(short *)(unaff_RBP + 0x4de)) {
                        *(short *)(unaff_RBP + 0x4de) = *(short *)(unaff_RBP + 0x4de) + 0x73;
                        if (*(short *)(unaff_RBP + 0x4de) < 0x77c9) {
                          return (ulonglong)*(uint *)(*(longlong *)(unaff_RBP + 0x1d0) + -0x6604);
                        }
                        goto code_r0x0001800cde65;
                      }
                      *(short *)(unaff_RBP + 0x4dc) = *(short *)(unaff_RBP + 0x4dc) + 0x7e17;
                      *(longlong *)(unaff_RBP + 200) = unaff_RBP + 0x568;
                      if (0x7b31 < *(short *)(unaff_RBP + 0x4dc)) break;
                      lVar15 = **(longlong **)(unaff_RBP + 200);
                      *(longlong *)(unaff_RBP + 0x318) = *(longlong *)(unaff_RBP + 0x580) + -0x6026;
                      *(longlong *)(unaff_RBP + 0x310) = lVar15 + -0x1121;
                      if (*(short *)(unaff_RBP + 0x4dc) < 0x7f26) {
                        *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x22;
                        uVar18 = *(undefined8 *)(unaff_RBP + 0x318);
                        pcVar4 = (code *)**(undefined8 **)(unaff_RBP + 0x310);
                        *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1800ccddc;
                        uVar14 = (*pcVar4)(uVar18);
                        *(longlong *)(unaff_RBP + 0x6b0) =
                             **(longlong **)(unaff_RBP + 0x310) + 0x4868;
                        *(undefined4 *)(unaff_RBP + 0x30c) = uVar14;
                        goto code_r0x0001800cc1c9;
                      }
code_r0x0001800cc3f0:
                      *(longlong *)(unaff_RBP + 0x450) = unaff_RBP + 0x4f0;
                      *(longlong *)(unaff_RBP + 0x448) = *(longlong *)(unaff_RBP + 0x7f0) + -0x3117;
                      if (*(short *)(unaff_RBP + 0x4d6) < 0x82e) goto code_r0x0001800ce0fd;
                      uVar18 = *(undefined8 *)(*(longlong *)(unaff_RBP + 0x450) + 0x140);
                      *(short *)(unaff_RBP + 0x4d6) = *(short *)(unaff_RBP + 0x4d6) + 0x7d1f;
                      *(int *)(unaff_RBP + 0xb8) = *(int *)(unaff_RBP + 0x4c4) + 0x14;
                      *(undefined8 *)(unaff_RBP + 0xb0) = uVar18;
                      if (*(short *)(unaff_RBP + 0x4d6) < 0x659d) {
                        *(undefined4 *)(unaff_RBP + 0x4e0) = *(undefined4 *)(unaff_RBP + 0xb8);
                        *(undefined8 *)(*(longlong *)(unaff_RBP + 0xb0) + -0x56d9) =
                             *(undefined8 *)(unaff_RBP + 0x448);
                        goto code_r0x0001800cc1c9;
                      }
                    }
code_r0x0001800cc350:
                    *(undefined8 *)(unaff_RBP + 0x468) = *(undefined8 *)(unaff_RBP + 0x788);
                    if (*(short *)(unaff_RBP + 0x4d6) < 0xab3) {
                      lVar15 = *(longlong *)(*(longlong *)(unaff_RBP + 0x468) + -0x2f2b);
                      *(int *)(unaff_RBP + 0x4e0) = -(-0x16 - *(int *)(unaff_RBP + 0x4c4));
                      *(longlong *)(unaff_RBP + 0x5e0) = lVar15 + 0x4d92;
                      goto code_r0x0001800cc1c9;
                    }
                    *(longlong *)(unaff_RBP + -0x30) = unaff_RBP + 0x4f0;
                    if (0x2e6 < *(short *)(unaff_RBP + 0x4dc)) {
                      lVar15 = *(longlong *)
                                (*(longlong *)(*(longlong *)(unaff_RBP + -0x30) + 0x1f0) + -0xd28);
                      *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 7;
                      *(longlong *)(unaff_RBP + 0x570) = lVar15 + 0x4ce3;
                      goto code_r0x0001800cc1c9;
                    }
                    *(longlong *)(unaff_RBP + 0x338) = unaff_RBP + 0x4f0;
                    *(longlong *)(unaff_RBP + 0x490) = *(longlong *)(unaff_RBP + 0x5d0) + -0x7979;
                    if (0x5b8f < *(short *)(unaff_RBP + 0x4d6)) break;
                    lVar15 = *(longlong *)(*(longlong *)(unaff_RBP + 0x338) + 0x1f0);
                    *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 0x23;
                    *(longlong *)(unaff_RBP + 0x498) = lVar15 + -0xd28;
                    if (*(short *)(unaff_RBP + 0x4d6) < 0x4147) {
                      plVar2 = *(longlong **)(unaff_RBP + 0x498);
                      *plVar2 = *(longlong *)(unaff_RBP + 0x490);
                      *(longlong *)(unaff_RBP + 0x788) = *plVar2 + 0x2f3b;
                      goto code_r0x0001800cc1c9;
                    }
                    *(short *)(unaff_RBP + 0x4dc) = -(-0x272 - *(short *)(unaff_RBP + 0x4dc));
                    *(longlong *)(unaff_RBP + 0xf8) = unaff_RBP + 0x8a0;
                    if (0x1765 < *(short *)(unaff_RBP + 0x4dc)) {
                      lVar15 = **(longlong **)(unaff_RBP + 0xf8);
                      *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x1a;
                      *(longlong *)(unaff_RBP + 0x618) = *(longlong *)(lVar15 + -0x19a0) + 0x6e03;
                      goto code_r0x0001800cc1c9;
                    }
                    while( true ) {
                      *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -0x21;
                      *(short *)(unaff_RBP + 0x4d6) = -(-0x187c - *(short *)(unaff_RBP + 0x4d6));
                      *(longlong *)(unaff_RBP + 0x168) = unaff_RBP + 0x5f0;
                      puVar22 = (undefined1 *)register0x00000020;
                      if (0x501 < *(short *)(unaff_RBP + 0x4d6)) break;
                      *(undefined8 *)(unaff_RBP + 0x160) =
                           *(undefined8 *)(**(longlong **)(unaff_RBP + 0x168) + -0x4b8d);
                      if (0x43bd < *(short *)(unaff_RBP + 0x4d6)) goto code_r0x0001800cc3da;
                      *(longlong *)(unaff_RBP + 0x478) = unaff_RBP + 0x5d0;
                      *(longlong *)(unaff_RBP + 0x470) = *(longlong *)(unaff_RBP + 0x160) + 0x7979;
                      if (*(short *)(unaff_RBP + 0x4d6) < 0x7f04) {
                        **(undefined8 **)(unaff_RBP + 0x478) = *(undefined8 *)(unaff_RBP + 0x470);
                        goto code_r0x0001800cc1c9;
                      }
                      *(short *)(unaff_RBP + 0x4dc) = -(-0x7ba7 - *(short *)(unaff_RBP + 0x4dc));
                      *(longlong *)(unaff_RBP + 0x210) = unaff_RBP + 0x698;
                      if (*(short *)(unaff_RBP + 0x4dc) < 0x4ef0) {
                        *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 0x32;
                        *(longlong *)(unaff_RBP + 0x5f8) =
                             *(longlong *)(**(longlong **)(unaff_RBP + 0x210) + -0x33dc) + 0x61a5;
                        goto code_r0x0001800cc1c9;
                      }
                    }
code_r0x0001800ce6a3:
                    *(longlong *)(unaff_RBP + 0x60) = unaff_RBP + 0x790;
                    if (0x634b < *(short *)(unaff_RBP + 0x4dc)) {
                      lVar15 = **(longlong **)(unaff_RBP + 0x60);
                      *(int *)(unaff_RBP + 0x4e0) = -(-6 - *(int *)(unaff_RBP + 0x4c4));
                      pcVar4 = *(code **)(lVar15 + -0x419e);
                      uVar18 = *(undefined8 *)(*(longlong *)(unaff_RBP + 0x580) + -0x6026);
                      *(undefined **)(puVar22 + -0x28) = &UNK_1800ce7d1;
                      (*pcVar4)(uVar18);
                      goto code_r0x0001800cc1c9;
                    }
                    *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 0x24;
                    *(short *)(unaff_RBP + 0x4dc) = -(-0x7456 - *(short *)(unaff_RBP + 0x4dc));
                    *(undefined8 *)(unaff_RBP + 0x388) = *(undefined8 *)(unaff_RBP + 0x698);
                    register0x00000020 = (BADSPACEBASE *)puVar22;
                    if (0x40e6 < *(short *)(unaff_RBP + 0x4dc)) {
                      if (*(short *)(unaff_RBP + 0x4dc) < 0x59fd) goto code_r0x0001800ccfe9;
                      lVar15 = *(longlong *)(*(longlong *)(unaff_RBP + 0x6e0) + -0xd28);
                      *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + 0x37;
                      *(longlong *)(unaff_RBP + 0x6d0) = -(-0x4642 - (lVar15 + 0x1c));
                      goto code_r0x0001800cc1c9;
                    }
                    *(short *)(unaff_RBP + 0x4dc) = *(short *)(unaff_RBP + 0x4dc) + 0x19f5;
                    *(longlong *)(unaff_RBP + 0x128) = *(longlong *)(unaff_RBP + 0x388) + -0x33dc;
                    if (*(short *)(unaff_RBP + 0x4dc) < 0x1af) break;
                    lVar15 = **(longlong **)(unaff_RBP + 0x128);
                    *(longlong *)(unaff_RBP + 0x58) = unaff_RBP + 0x850;
                    *(longlong *)(unaff_RBP + 0x50) = -(-0x6df - lVar15);
                    if (*(short *)(unaff_RBP + 0x4dc) < 0x3c7b) {
                      **(undefined8 **)(unaff_RBP + 0x58) = *(undefined8 *)(unaff_RBP + 0x50);
                      goto code_r0x0001800cc1c9;
                    }
                  }
                } while( true );
              }
              **(undefined8 **)(unaff_RBP + 0x408) = *(undefined8 *)(unaff_RBP + 0x410);
              *(undefined8 *)(unaff_RBP + 0x2f0) = 0;
              *(undefined8 *)(unaff_RBP + 0x2e8) = 0x10;
              *(undefined **)(puVar22 + lVar15 + -8) = &UNK_1800ccf2e;
              lVar16 = FUN_180746640();
              lVar16 = -lVar16;
              *(int *)(unaff_RBP + 0x4e0) = *(int *)(unaff_RBP + 0x4c4) + -8;
              *(undefined1 **)(unaff_RBP + 0x6a0) = puVar22 + lVar16 + lVar15 + 0x7701;
              *(undefined **)(puVar22 + lVar16 + lVar15 + -8) = &UNK_1800ccf68;
              lVar17 = FUN_180746640();
              *(undefined1 **)(unaff_RBP + 0x548) =
                   puVar22 + (((lVar16 + lVar15) - lVar17) -
                             (*(longlong *)(unaff_RBP + 0x2f0) + -0x78e4));
            }
          }
          else {
            *(undefined2 *)(unaff_RBP + 0x4de) = 0x6abf;
            *(undefined4 *)(unaff_RBP + 0x4e0) = 1;
          }
        }
      }
    }
    else {
      lVar15 = *(longlong *)(unaff_RBP + 0x4f8);
      uVar18 = *(undefined8 *)(**(longlong **)(unaff_RBP + 0x140) + -0x6026);
      *(longlong *)(unaff_RBP + 0x138) = *(longlong *)(unaff_RBP + 0x880) + -0x66d3;
      pcVar4 = *(code **)(unaff_RBP + 0x138);
      *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1800cdcf7;
      uVar14 = (*pcVar4)(uVar18,lVar15 + -0x4db3,0x100);
      *(undefined4 *)(unaff_RBP + 0x134) = uVar14;
    }
  }
code_r0x0001800cc1c9:
  do {
    uVar21 = (ulonglong)*(uint *)(unaff_RBP + 0x4e0);
    *(ulonglong *)(unaff_RBP + 0x4c8) = uVar21;
    *(uint *)(unaff_RBP + 0x4c4) = *(uint *)(unaff_RBP + 0x4e0);
    *(ulonglong *)(unaff_RBP + 0x4b8) = uVar21 - 0x45;
  } while (0x44 < uVar21 && uVar21 - 0x45 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001800cc209. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar21 = (*(code *)(&UNK_1800cf714 +
                     *(int *)(&UNK_1800cf714 + *(longlong *)(unaff_RBP + 0x4c8) * 4)))
                     (*(longlong *)(unaff_RBP + 0x4c8),
                      &UNK_1800cf714 +
                      *(int *)(&UNK_1800cf714 + *(longlong *)(unaff_RBP + 0x4c8) * 4));
  return uVar21;
}

