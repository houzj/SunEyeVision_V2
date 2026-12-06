
ulonglong FUN_18003e910(undefined8 param_1,undefined4 param_2,undefined4 param_3)

{
  int iVar1;
  code *pcVar2;
  undefined8 uVar3;
  ushort uVar4;
  undefined4 uVar5;
  ulonglong uVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  undefined1 *puVar10;
  undefined1 *puVar11;
  longlong unaff_RBP;
  undefined *puStack_8;
  
  puStack_8 = &UNK_18003e91d;
  uVar4 = func_0x00018006c275();
  *(undefined4 *)(unaff_RBP + 0x1b0) = param_3;
  *(undefined4 *)(unaff_RBP + 0x1ac) = param_2;
  *(undefined8 *)(unaff_RBP + 0x1a0) = 0x2191;
  if (*(short *)(unaff_RBP + 0x1fe) < (short)((uVar4 | 0x41) + 0xd63c)) {
    *(undefined4 *)(unaff_RBP + 0x1f0) = *(undefined4 *)(unaff_RBP + 0x1b0);
    *(undefined4 *)(**(longlong **)(unaff_RBP + 0x1a0) + -0x4ae3) =
         *(undefined4 *)(unaff_RBP + 0x1ac);
    if (0x3a77 < *(short *)(unaff_RBP + 0x1fe)) {
      *(undefined2 *)(unaff_RBP + 0x76) = 0x32f4;
      *(longlong *)(unaff_RBP + 0x68) = unaff_RBP + 0x200;
      *(undefined8 *)(unaff_RBP + 0x60) = 0;
      puStack_8 = &UNK_18003f665;
      lVar7 = FUN_180746640();
      lVar7 = -lVar7;
      *(short *)(unaff_RBP + 0x1ee) = *(short *)(unaff_RBP + 0x1ee) + 0x7ace;
      *(undefined1 **)(unaff_RBP + 0x58) =
           &stack0x00000000 + (lVar7 - (*(longlong *)(unaff_RBP + 0x60) + -0x56c6));
      *(longlong *)(unaff_RBP + 0x50) = *(longlong *)(unaff_RBP + 0x68) + 0x138;
      puVar11 = &stack0x00000000 + lVar7;
      if (*(short *)(unaff_RBP + 0x1ee) < *(short *)(unaff_RBP + 0x76)) {
code_r0x00018003f0a1:
        do {
          *(longlong *)(unaff_RBP + 0x100) = unaff_RBP + 0x200;
          if (0x6992 < *(short *)(unaff_RBP + 0x1e8)) {
            iVar1 = *(int *)(*(longlong *)(unaff_RBP + 0x100) + 0x148);
            *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + -0x18;
            *(int *)(*(longlong *)(unaff_RBP + 0x2b8) + -0x4ae3) = iVar1 + -0x5dcb;
            goto code_r0x00018003e9c8;
          }
          *(longlong *)(unaff_RBP + -8) = unaff_RBP + 0x200;
          if (0xb7a < *(short *)(unaff_RBP + 0x1ee)) {
            lVar7 = *(longlong *)(*(longlong *)(*(longlong *)(unaff_RBP + -8) + 0x188) + -0x5979);
            *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + -8;
            *(longlong *)(unaff_RBP + 0x318) = lVar7 + 0x6e5e;
            goto code_r0x00018003e9c8;
          }
          *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + 9;
          *(undefined8 *)(unaff_RBP + 0xf0) = *(undefined8 *)(unaff_RBP + 0x390);
          if (0x36db < *(short *)(unaff_RBP + 0x1ee)) {
            *(short *)(unaff_RBP + 0x1ee) = *(short *)(unaff_RBP + 0x1ee) + 0x66e6;
            *(longlong *)(unaff_RBP + 0x88) = *(longlong *)(unaff_RBP + 0x338) + -0x56c6;
            *(longlong *)(unaff_RBP + 0x80) = *(longlong *)(unaff_RBP + 0x218) + -0x2719;
            if (0x188c < *(short *)(unaff_RBP + 0x1ee)) goto code_r0x00018003f237;
            lVar7 = *(longlong *)(unaff_RBP + 0x340);
            *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + 0x11;
            uVar5 = **(undefined4 **)(unaff_RBP + 0x88);
            uVar3 = **(undefined8 **)(unaff_RBP + 0x80);
            *(longlong *)(unaff_RBP + 0x20) = *(longlong *)(unaff_RBP + 0x2d0) + -0x647f;
            pcVar2 = *(code **)(unaff_RBP + 0x20);
            *(undefined **)(puVar11 + -0x28) = &UNK_18003f9a7;
            uVar5 = (*pcVar2)(lVar7 + -0x300b,uVar3,uVar5);
            *(undefined4 *)(unaff_RBP + 0x1c) = uVar5;
            goto code_r0x00018003e9c8;
          }
          *(longlong *)(unaff_RBP + 0x108) = *(longlong *)(unaff_RBP + 0xf0) + -0x2693;
          if (*(short *)(unaff_RBP + 0x1ee) < 0x7728) {
            *(longlong *)(unaff_RBP + 600) =
                 -(-0x5e65 - *(longlong *)(*(longlong *)(unaff_RBP + 0x108) + 0x58));
            goto code_r0x00018003e9c8;
          }
          *(undefined2 *)(unaff_RBP + 0x16e) = 0x575c;
          *(undefined8 *)(unaff_RBP + 0x160) = 0x2d57ccd594d43717;
          *(undefined **)(puVar11 + -8) = &UNK_18003ecb1;
          lVar7 = FUN_180746640();
          lVar7 = -lVar7;
          puVar10 = puVar11 + lVar7;
          *(undefined1 **)(unaff_RBP + 0x388) = puVar11 + lVar7 + 0x5979;
          if (*(short *)(unaff_RBP + 0x16e) <= *(short *)(unaff_RBP + 0x1ee)) {
            *(undefined2 *)(unaff_RBP + -0x6a) = 0x3cbf;
            *(undefined4 *)(unaff_RBP + -0x70) = 0;
            *(longlong *)(unaff_RBP + -0x78) = unaff_RBP + 0x200;
            *(undefined2 *)(unaff_RBP + -0x7a) = 0;
            *(undefined **)(puVar11 + lVar7 + -8) = &UNK_1800402b6;
            lVar8 = FUN_180746640();
            lVar8 = -lVar8;
            *(int *)(unaff_RBP + 0x1f0) =
                 *(int *)(unaff_RBP + 0x1d4) + *(int *)(unaff_RBP + -0x70) + -7;
            *(short *)(unaff_RBP + 0x1ee) =
                 *(short *)(unaff_RBP + -0x7a) -
                 ((*(short *)(unaff_RBP + -0x7a) - *(short *)(unaff_RBP + 0x1ee)) +
                 *(short *)(unaff_RBP + -0x7a) + -0x194a);
            *(undefined1 **)(unaff_RBP + 0x180) = puVar11 + lVar8 + lVar7;
            *(longlong *)(unaff_RBP + 0x178) = *(longlong *)(unaff_RBP + -0x78) + 0x78;
            if (*(short *)(unaff_RBP + 0x1ee) < *(short *)(unaff_RBP + -0x6a)) {
              **(longlong **)(unaff_RBP + 0x178) = *(longlong *)(unaff_RBP + 0x180) + 0xe85;
              *(undefined8 *)(unaff_RBP + 0x170) = 0x366b8070332bf11f;
              *(undefined **)(puVar11 + lVar8 + lVar7 + -8) = &UNK_18003ebac;
              lVar9 = FUN_180746640(0x40);
              *(undefined1 **)(unaff_RBP + 0x328) = puVar11 + ((lVar8 + lVar7) - lVar9) + 0x20f8;
            }
            else {
              *(longlong *)(unaff_RBP + -0x40) = *(longlong *)(unaff_RBP + 0x200) + -0x5a3f;
              if (0x796 < *(short *)(unaff_RBP + 0x1ee)) goto code_r0x00018003eea3;
              *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + 0x24;
              *(undefined8 *)(*(longlong *)(unaff_RBP + 0x2a8) + -0x6798) =
                   *(undefined8 *)(unaff_RBP + -0x40);
            }
            goto code_r0x00018003e9c8;
          }
code_r0x00018003ed91:
          *(longlong *)(unaff_RBP + 0x1c0) = unaff_RBP + 0x328;
          puVar11 = puVar10;
          if (*(short *)(unaff_RBP + 0x1ee) < 0x6b2c) {
            *(longlong *)(unaff_RBP + 0x1b8) = **(longlong **)(unaff_RBP + 0x1c0) + -0x20f8;
            if (*(short *)(unaff_RBP + 0x1ee) < 0x41d2) {
              *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + -0xf;
              *(longlong *)(unaff_RBP + 0x398) = *(longlong *)(unaff_RBP + 0x1b8) + 0x337d;
            }
            else {
              *(longlong *)(unaff_RBP + 0x118) = unaff_RBP + 0x3a8;
              if (*(short *)(unaff_RBP + 0x1ee) < 0x7d90) {
                *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + 0x1f;
                lVar7 = *(longlong *)(unaff_RBP + 0x328);
                lVar8 = *(longlong *)(unaff_RBP + 0x340);
                pcVar2 = *(code **)(**(longlong **)(unaff_RBP + 0x118) + -0x17ea);
                *(undefined **)(puVar10 + -0x28) = &UNK_18003f589;
                uVar5 = (*pcVar2)(lVar8 + -0x300b,lVar7 + -0x20f8);
                *(undefined4 *)(unaff_RBP + 0x94) = uVar5;
              }
              else {
                while (*(short *)(unaff_RBP + 0x1ee) < 0x979) {
                  *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + 5;
                  *(longlong *)(unaff_RBP + 0xa8) = *(longlong *)(unaff_RBP + 0x340) + -0x300b;
                  if (*(short *)(unaff_RBP + 0x1ee) < 0x2a3f) {
                    uVar3 = *(undefined8 *)(unaff_RBP + 0xa8);
                    *(longlong *)(unaff_RBP + 0x48) = *(longlong *)(unaff_RBP + 600) + -0x5e65;
                    pcVar2 = *(code **)(unaff_RBP + 0x48);
                    *(undefined **)(puVar10 + -0x28) = &UNK_18003f6fc;
                    uVar5 = (*pcVar2)(uVar3);
                    *(undefined4 *)(unaff_RBP + 0x44) = uVar5;
                    goto code_r0x00018003e9c8;
                  }
code_r0x00018003ff43:
                  *(short *)(unaff_RBP + 0x1ee) = *(short *)(unaff_RBP + 0x1ee) + 0x7268;
                  puVar11 = puVar10;
                  if (*(short *)(unaff_RBP + 0x1ee) < 0x47e6) {
                    *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + -6;
                    *(longlong *)(unaff_RBP + 0x248) =
                         (*(longlong *)(unaff_RBP + 0x240) + -0xc24) * 0x80 + 0x180856afe;
                    goto code_r0x00018003e9c8;
                  }
code_r0x00018003f237:
                  *(longlong *)(unaff_RBP + 0x158) = unaff_RBP + 0x278;
                  if (*(short *)(unaff_RBP + 0x1e6) < 0x4536) {
                    iVar1 = *(int *)(**(longlong **)(unaff_RBP + 0x158) + -0xe85);
                    *(undefined1 *)(unaff_RBP + 0x2b0) = 0;
                    *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + -5;
                    *(bool *)(unaff_RBP + 0x2b0) = iVar1 == 0;
                    goto code_r0x00018003e9c8;
                  }
                  *(undefined2 *)(unaff_RBP + -0x42) = 0x6bd5;
                  *(longlong *)(unaff_RBP + -0x50) = unaff_RBP + 0x200;
                  *(undefined **)(puVar11 + -8) = &UNK_18004003e;
                  lVar7 = FUN_180746640(unaff_RBP + 0x200,0x10,0x10);
                  lVar7 = -lVar7;
                  puVar10 = puVar11 + lVar7;
                  *(longlong *)(unaff_RBP + 0xd0) = (longlong)puVar11 + lVar7;
                  *(longlong *)(unaff_RBP + 200) = *(longlong *)(unaff_RBP + -0x50) + 0xb8;
                  if (*(short *)(unaff_RBP + 0x1ee) < *(short *)(unaff_RBP + -0x42)) {
                    **(longlong **)(unaff_RBP + 200) = *(longlong *)(unaff_RBP + 0xd0) + 0x4ae3;
                    *(undefined8 *)(unaff_RBP + 0xc0) = 0;
                    *(undefined8 *)(unaff_RBP + 0xb8) = 0x10;
                    *(undefined **)(puVar11 + lVar7 + -8) = &UNK_18003f2ff;
                    lVar8 = FUN_180746640();
                    lVar8 = -lVar8;
                    *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + 0x16;
                    *(undefined1 **)(unaff_RBP + 0x228) = puVar11 + lVar8 + lVar7 + 0x290;
                    *(undefined **)(puVar11 + lVar8 + lVar7 + -8) = &UNK_18003f330;
                    lVar9 = FUN_180746640();
                    *(undefined1 **)(unaff_RBP + 0x2a8) =
                         puVar11 + (((lVar8 + lVar7) - lVar9) -
                                   (*(longlong *)(unaff_RBP + 0xc0) + -0x6798));
                    goto code_r0x00018003e9c8;
                  }
                }
                while (0x6ee4 < *(short *)(unaff_RBP + 0x1ee)) {
                  while (*(undefined8 *)(unaff_RBP + 0x150) = *(undefined8 *)(unaff_RBP + 0x2b8),
                        0x127a < *(short *)(unaff_RBP + 0x1ec)) {
                    *(short *)(unaff_RBP + 0x1ec) = -(-0x71fa - *(short *)(unaff_RBP + 0x1ec));
                    *(longlong *)(unaff_RBP + 8) = *(longlong *)(unaff_RBP + 0x150) + -0x4ae3;
                    if (*(short *)(unaff_RBP + 0x1ec) < 0x41a8) {
                      *(short *)(unaff_RBP + 0x1ec) = *(short *)(unaff_RBP + 0x1ec) + 0x434e;
                      if (*(short *)(unaff_RBP + 0x1ec) < 0x50c6) {
                        return (ulonglong)**(uint **)(unaff_RBP + 8);
                      }
                      goto code_r0x00018003ed91;
                    }
                    if (*(short *)(unaff_RBP + 0x1ee) < 0x4e2a) {
                      *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + -2;
                      *(longlong *)(unaff_RBP + 0x208) =
                           (longlong)*(int *)(*(longlong *)(unaff_RBP + 0x368) + -0x5c9) + 0x34ca;
                      goto code_r0x00018003e9c8;
                    }
                    *(short *)(unaff_RBP + 0x1e6) = *(short *)(unaff_RBP + 0x1e6) + 0x5290;
                    *(longlong *)(unaff_RBP + 0x130) = unaff_RBP + 0x2b0;
                    if (0x79b1 < *(short *)(unaff_RBP + 0x1e6)) goto code_r0x00018003eea3;
                    *(short *)(unaff_RBP + 0x1e6) = *(short *)(unaff_RBP + 0x1e6) + 0x6e8e;
                    *(undefined8 *)(unaff_RBP + 0xf8) = *(undefined8 *)(unaff_RBP + 0x130);
                    if (0x2791 < *(short *)(unaff_RBP + 0x1e6)) goto code_r0x00018003ff43;
                    *(undefined1 *)(unaff_RBP + 0xe7) = **(undefined1 **)(unaff_RBP + 0xf8);
                    if (*(short *)(unaff_RBP + 0x1e6) < 0x7bfe) {
                      if ((*(byte *)(unaff_RBP + 0xe7) & 1) == 0) {
                        *(undefined2 *)(unaff_RBP + 0x1ea) = 0x181e;
                        *(undefined4 *)(unaff_RBP + 0x1f0) = 0xc;
                      }
                      else {
                        *(undefined4 *)(unaff_RBP + 0x1f0) = 0x13;
                        *(undefined2 *)(unaff_RBP + 0x1fe) = 0x3a67;
                      }
                      goto code_r0x00018003e9c8;
                    }
                    *(short *)(unaff_RBP + 0x1ee) = -(-0x28de - *(short *)(unaff_RBP + 0x1ee));
                    if (0x12ab < *(short *)(unaff_RBP + 0x1ee)) {
                      *(longlong *)(unaff_RBP + 0xe8) = unaff_RBP + 0x200;
                      puVar11 = puVar10;
                      if (0x5d73 < *(short *)(unaff_RBP + 0x1ee)) goto code_r0x00018003f0a1;
                      if (*(int *)(*(longlong *)(unaff_RBP + 0xe8) + 0x158) == 0x639f) {
                        *(undefined2 *)(unaff_RBP + 0x1e6) = 0x3bc5;
                        *(undefined4 *)(unaff_RBP + 0x1f0) = 0x1b;
                      }
                      else {
                        *(undefined2 *)(unaff_RBP + 0x1e8) = 0x7de1;
                        *(undefined4 *)(unaff_RBP + 0x1f0) = 0x22;
                      }
                      goto code_r0x00018003e9c8;
                    }
                    *(short *)(unaff_RBP + 0x1ee) = -(-0x1b1 - *(short *)(unaff_RBP + 0x1ee));
                    if (*(short *)(unaff_RBP + 0x1ee) < 0x6460) {
                      *(int *)(unaff_RBP + 0xa4) = *(int *)(unaff_RBP + 0x1d4) + -9;
                      if (0x3aba < *(short *)(unaff_RBP + 0x1ee)) goto code_r0x00018003eea3;
                      *(undefined4 *)(unaff_RBP + 0x1f0) = *(undefined4 *)(unaff_RBP + 0xa4);
                      *(longlong *)(unaff_RBP + 0x310) =
                           -(-0x1e7d -
                            ((*(longlong *)(unaff_RBP + 0x208) + -0x34ca) * 0x80 + 0x18085256c));
                      goto code_r0x00018003e9c8;
                    }
                  }
                }
                *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) + -7;
                *(int *)(*(longlong *)(unaff_RBP + 0x338) + -0x56c6) =
                     *(int *)(unaff_RBP + 0x230) + -0x3b9b;
              }
            }
            goto code_r0x00018003e9c8;
          }
        } while( true );
      }
      **(undefined8 **)(unaff_RBP + 0x50) = *(undefined8 *)(unaff_RBP + 0x58);
      *(undefined4 *)(unaff_RBP + -0x54) = 0;
      *(undefined8 *)(unaff_RBP + -0x60) = 0x10;
      *(undefined8 *)(unaff_RBP + -0x68) = 0;
      *(undefined **)((longlong)&puStack_8 + lVar7) = &UNK_180040185;
      lVar8 = FUN_180746640();
      lVar8 = -lVar8;
      *(undefined1 **)(unaff_RBP + 0x218) = &stack0x00002719 + lVar8 + lVar7;
      *(undefined **)((longlong)&puStack_8 + lVar8 + lVar7) = &UNK_1800401a1;
      lVar9 = FUN_180746640();
      *(int *)(unaff_RBP + 0x1f0) = *(int *)(unaff_RBP + 0x1d4) - (*(int *)(unaff_RBP + -0x54) + -2)
      ;
      *(longlong *)(unaff_RBP + 0x350) =
           *(longlong *)(unaff_RBP + -0x68) -
           ((*(longlong *)(unaff_RBP + -0x68) -
            (longlong)(&stack0x00000000 + ((lVar8 + lVar7) - lVar9))) +
           *(longlong *)(unaff_RBP + -0x68) + -0x327a);
    }
  }
  else {
code_r0x00018003eea3:
    *(undefined2 *)(unaff_RBP + 0x1ec) = 0x69d6;
    *(undefined4 *)(unaff_RBP + 0x1f0) = 6;
  }
code_r0x00018003e9c8:
  do {
    uVar6 = (ulonglong)*(uint *)(unaff_RBP + 0x1f0);
    *(ulonglong *)(unaff_RBP + 0x1d8) = uVar6;
    *(uint *)(unaff_RBP + 0x1d4) = *(uint *)(unaff_RBP + 0x1f0);
    *(ulonglong *)(unaff_RBP + 0x1c8) = uVar6 - 0x27;
  } while (0x26 < uVar6 && uVar6 - 0x27 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018003ea08. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar6 = (*(code *)(&UNK_180040390 +
                    *(int *)(&UNK_180040390 + *(longlong *)(unaff_RBP + 0x1d8) * 4)))
                    (*(longlong *)(unaff_RBP + 0x1d8),
                     &UNK_180040390 +
                     *(int *)(&UNK_180040390 + *(longlong *)(unaff_RBP + 0x1d8) * 4));
  return uVar6;
}

