
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x00018016f3cd) overlaps instruction at (ram,0x00018016f3cc)
    */
/* WARNING: Removing unreachable block (ram,0x00018016f3cc) */
/* WARNING: Removing unreachable block (ram,0x00018016f123) */

ulonglong FUN_18016f2a0(longlong param_1,ulonglong param_2)

{
  short sVar1;
  short sVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  char *pcVar10;
  longlong lVar11;
  longlong lVar12;
  longlong lVar13;
  ulonglong uVar14;
  longlong unaff_RBX;
  undefined1 *puVar15;
  ulonglong unaff_RBP;
  ulonglong uVar16;
  ulonglong unaff_RSI;
  longlong unaff_RDI;
  undefined *puStack_18;
  undefined8 uStack_10;
  
  func_0x000180185207();
  pcVar10 = (char *)func_0x00018016f13c(param_1 + -1);
  *pcVar10 = *pcVar10 + (char)pcVar10;
  uVar16 = unaff_RBP & 0x28d6;
  if (uVar16 != 0) {
    *pcVar10 = *pcVar10 + (char)pcVar10;
    pcRam00000000000004e2 = pcVar10 + (longlong)pcRam00000000000004e2;
    if (unaff_RDI != 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    goto code_r0x00018016f3d5;
  }
  pcRam00000000000004e2 = pcVar10 + (longlong)pcRam00000000000004e2;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = param_2;
  auVar7._8_8_ = param_2;
  auVar7._0_8_ = pcVar10;
  auVar8._8_8_ = 0;
  auVar8._0_8_ = SUB168(auVar7 / auVar5,0);
  auVar9._8_8_ = 0;
  auVar9._0_8_ = unaff_RSI;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = SUB168(auVar8 * auVar9,8);
  pcVar10 = (char *)(SUB168((auVar8 * auVar9) / auVar6,0) * unaff_RSI);
  uVar4 = *(undefined8 *)(unaff_RBX + 0x13);
  uVar16 = unaff_RBP & 0x896;
  *(BADSPACEBASE **)(uVar16 + 0x15) = register0x00000020;
  uStack_10 = 0x1088d8b;
  *pcVar10 = *pcVar10 + (char)pcVar10;
  *(char **)(uVar16 + 0xf8) = pcVar10;
  *(undefined8 *)(uVar16 + 0xf0) = uVar4;
  *(int *)(uVar16 + 0xec) =
       *(int *)(uVar16 + 0x108) - ((*(int *)(uVar16 + 0x108) + 0x2bee) - *(int *)(uVar16 + 0x11c));
  if (*(short *)(uVar16 + 0x12e) < *(short *)(uVar16 + 0x10e)) {
    *(undefined4 *)(uVar16 + 0x130) = *(undefined4 *)(uVar16 + 0xec);
    **(longlong **)(uVar16 + 0xf0) = *(longlong *)(uVar16 + 0xf8) + 0xa76;
    *(undefined8 *)(uVar16 - 0x70) = 0;
    *(undefined8 *)(uVar16 - 0x78) = 0x10;
    puStack_18 = &UNK_18017029b;
    lVar12 = FUN_180746640();
    lVar12 = -lVar12;
    *(undefined1 **)(uVar16 + 0x158) = &stack0x00006d21 + lVar12;
    *(undefined **)((longlong)&puStack_18 + lVar12) = &UNK_1801702c0;
    lVar13 = FUN_180746640();
    *(longlong *)(uVar16 + 0x1e8) =
         *(longlong *)(uVar16 - 0x70) -
         ((*(longlong *)(uVar16 - 0x70) - ((longlong)&uStack_10 + (lVar12 - lVar13))) +
         *(longlong *)(uVar16 - 0x70) + -0x1e09);
    goto code_r0x00018016f3d5;
  }
  *(undefined2 *)(uVar16 + 0x26) = 0xdae;
  puStack_18 = &UNK_18016fc47;
  lVar12 = FUN_180746640();
  lVar12 = -lVar12;
  *(longlong *)(uVar16 + 0x18) = (longlong)&uStack_10 + lVar12;
  if (*(short *)(uVar16 + 0x12e) < *(short *)(uVar16 + 0x26)) {
    *(ulonglong *)(uVar16 + 0xc0) = uVar16 + 0x178;
    puVar15 = (undefined1 *)((longlong)&uStack_10 + lVar12);
    if (*(short *)(uVar16 + 0x12e) < 0x2fda) {
      uVar3 = *(undefined4 *)(**(longlong **)(uVar16 + 0xc0) + -0x2acf);
      *(int *)(uVar16 + 0xa8) = *(int *)(uVar16 + 0x11c) + 0xc;
      *(undefined4 *)(uVar16 + 0xa4) = uVar3;
      *(ulonglong *)(uVar16 + 0x98) = uVar16 + 0x140;
      if (*(short *)(uVar16 + 0x12e) < 0xce1) {
        *(undefined4 *)(uVar16 + 0x130) = *(undefined4 *)(uVar16 + 0xa8);
        *(int *)(*(longlong *)(uVar16 + 0x98) + 0xd0) = *(int *)(uVar16 + 0xa4) + 0x5298;
        goto code_r0x00018016f3d5;
      }
      goto code_r0x00018017004d;
    }
    do {
      sVar1 = *(short *)(uVar16 + 0x12e);
      *(ulonglong *)(uVar16 - 8) = uVar16 + 0x1c8;
      if (sVar1 < 0xa56) {
        lVar12 = **(longlong **)(uVar16 - 8);
        *(int *)(uVar16 + 0x130) = *(int *)(uVar16 + 0x11c) + -4;
        *(longlong *)(*(longlong *)(uVar16 + 0x198) + -0x6e0a) = lVar12 + -0x3a14;
        goto code_r0x00018016f3d5;
      }
      *(undefined2 *)(uVar16 - 10) = 0x3b07;
      *(ulonglong *)(uVar16 - 0x18) = uVar16 + 0x140;
      *(undefined **)(puVar15 + -8) = &UNK_18016fe53;
      lVar13 = FUN_180746640(uVar16 + 0x140,0x10,0x10);
      lVar13 = -lVar13;
      lVar12 = *(longlong *)(uVar16 - 0x18);
      sVar1 = *(short *)(uVar16 - 10);
      *(longlong *)(uVar16 + 0x90) = (longlong)puVar15 + lVar13;
      *(longlong *)(uVar16 + 0x88) = lVar12 + 0x70;
      if (*(short *)(uVar16 + 0x12e) < sVar1) {
        **(longlong **)(uVar16 + 0x88) = *(longlong *)(uVar16 + 0x90) + 0x6428;
        *(undefined8 *)(uVar16 + 0x80) = 0;
        *(undefined8 *)(uVar16 + 0x78) = 0x10;
        *(undefined **)(puVar15 + lVar13 + -8) = &UNK_18016f89b;
        lVar12 = FUN_180746640();
        lVar12 = -lVar12;
        *(undefined1 **)(uVar16 + 0x178) = puVar15 + lVar12 + lVar13 + 0x2acf;
        *(int *)(uVar16 + 0x130) = *(int *)(uVar16 + 0x11c) + 1;
        *(undefined **)(puVar15 + lVar12 + lVar13 + -8) = &UNK_18016f8c8;
        lVar11 = FUN_180746640();
        *(undefined1 **)(uVar16 + 0x1f0) =
             puVar15 + (((lVar12 + lVar13) - lVar11) - (*(longlong *)(uVar16 + 0x80) + -0x79be));
        goto code_r0x00018016f3d5;
      }
      *(short *)(uVar16 + 0x12e) = *(short *)(uVar16 + 0x12e) + 0x1779;
      if (*(short *)(uVar16 + 0x12e) < 0x4826) {
        *(int *)(uVar16 + 0x130) = *(int *)(uVar16 + 0x11c) + 5;
        *(int *)(uVar16 + 0x1a0) = *(int *)(*(longlong *)(uVar16 + 0x1a8) + -0xa76) + 0x6585;
        goto code_r0x00018016f3d5;
      }
      *(ulonglong *)(uVar16 + 0x60) = uVar16 + 0x20c;
      puVar15 = puVar15 + lVar13;
    } while (0x78c6 < *(short *)(uVar16 + 0x12e));
    *(short *)(uVar16 + 0x12e) = *(short *)(uVar16 + 0x12e) + 0x484;
    *(undefined4 *)(uVar16 + 0xbc) = **(undefined4 **)(uVar16 + 0x60);
    if (*(short *)(uVar16 + 0x12e) < 0xd2a) {
      *(short *)(uVar16 + 0x12e) = *(short *)(uVar16 + 0x12e) + 0xf21;
      *(int *)(uVar16 + 0xb8) = *(int *)(uVar16 + 0xbc) + -0x6ddc;
      if (*(short *)(uVar16 + 0x12e) < 0x7b61) {
        return (ulonglong)*(uint *)(uVar16 + 0xb8);
      }
    }
  }
  else {
    *(ulonglong *)(uVar16 + 0x68) = uVar16 + 0x170;
    if (*(short *)(uVar16 + 0x12e) < 0x2e5f) {
      *(int *)(uVar16 + 0x130) = *(int *)(uVar16 + 0x11c) + 0xe;
      **(longlong **)(uVar16 + 0x68) = *(longlong *)(uVar16 + 0x18) + 0x10eb;
      *(undefined2 *)(uVar16 - 0x4a) = 0x4c2b;
      *(undefined8 *)(uVar16 - 0x58) = 0xe67813afa86cb45d;
      *(ulonglong *)(uVar16 - 0x60) = uVar16 + 0x140;
      *(undefined **)((longlong)&puStack_18 + lVar12) = &UNK_1801701ba;
      lVar13 = FUN_180746640();
      lVar13 = -lVar13;
      sVar1 = *(short *)(uVar16 - 0x4a);
      sVar2 = *(short *)(uVar16 + 0x12e);
      *(longlong *)(uVar16 - 0x30) = *(longlong *)(uVar16 - 0x60) + 0x58;
      *(undefined1 **)(uVar16 - 0x38) = &stack0x00006dfa + lVar13 + lVar12;
      if (sVar2 < sVar1) {
        **(undefined8 **)(uVar16 - 0x30) = *(undefined8 *)(uVar16 - 0x38);
        *(undefined8 *)(uVar16 - 0x40) = 0;
        *(undefined **)((longlong)&puStack_18 + lVar13 + lVar12) = &UNK_18016fffa;
        lVar11 = FUN_180746640();
        *(longlong *)(uVar16 + 0x1d8) =
             (longlong)&uStack_10 +
             (((lVar13 + lVar12) - lVar11) - (*(longlong *)(uVar16 - 0x40) + -0xa7b));
        goto code_r0x00018016f3d5;
      }
    }
code_r0x00018017004d:
    *(short *)(uVar16 + 0x12e) = -(-0x7d73 - *(short *)(uVar16 + 0x12e));
    *(int *)(uVar16 + 0xdc) = *(int *)(uVar16 + 0x208) + -0x552d;
    if (0x26c0 < *(short *)(uVar16 + 0x12e)) {
      *(undefined4 *)(*(longlong *)(uVar16 + 0x1a8) + -0xa76) = *(undefined4 *)(uVar16 + 0xdc);
      *(int *)(uVar16 + 0x130) = *(int *)(uVar16 + 0x11c) + 2;
      goto code_r0x00018016f3d5;
    }
  }
  do {
    *(int *)(uVar16 + 0x130) = *(int *)(uVar16 + 0x11c) + -2;
    *(longlong *)(uVar16 + 200) = *(longlong *)(uVar16 + 0x1f8) + -0x7fb3;
    if (0x139e < *(short *)(uVar16 + 0x12e)) {
      *(undefined8 *)(*(longlong *)(uVar16 + 0x1e8) + -0x1e09) = *(undefined8 *)(uVar16 + 200);
      goto code_r0x00018016f3d5;
    }
    *(ulonglong *)(uVar16 + 0x58) = uVar16 + 0x1d8;
  } while (0x10b0 < *(short *)(uVar16 + 0x12e));
  *(int *)(uVar16 + 0x130) = -(-0xe - *(int *)(uVar16 + 0x11c));
  *(int *)(uVar16 + 0x1c0) = -(-0x7589 - *(int *)(**(longlong **)(uVar16 + 0x58) + -0xa7b));
code_r0x00018016f3d5:
  do {
    uVar14 = (ulonglong)*(uint *)(uVar16 + 0x130);
    *(ulonglong *)(uVar16 + 0x120) = uVar14;
    *(uint *)(uVar16 + 0x11c) = *(uint *)(uVar16 + 0x130);
    *(ulonglong *)(uVar16 + 0x110) = uVar14 - 0x15;
  } while (0x14 < uVar14 && uVar14 - 0x15 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018016f415. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar16 = (*(code *)(&UNK_180170364 + *(int *)(&UNK_180170364 + *(longlong *)(uVar16 + 0x120) * 4))
           )(*(longlong *)(uVar16 + 0x120),
             &UNK_180170364 + *(int *)(&UNK_180170364 + *(longlong *)(uVar16 + 0x120) * 4));
  return uVar16;
}

