
ulonglong FUN_1800cc020(longlong param_1)

{
  char cVar1;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  char cVar8;
  undefined4 uVar9;
  int iVar10;
  longlong lVar11;
  longlong lVar12;
  longlong lVar13;
  ulonglong uVar14;
  char *pcVar15;
  undefined1 *puVar16;
  undefined1 *puVar17;
  undefined1 *puVar18;
  undefined1 *puVar19;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  int *piVar20;
  char cVar2;
  char cVar3;
  
  uVar14 = func_0x0001800db852();
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar14;
  auVar7._8_8_ = 0;
  auVar7._0_8_ = unaff_RSI;
  param_1 = param_1 + -3;
  pcVar15 = (char *)func_0x0001800cc1e1(param_1,SUB168(auVar6 * auVar7,8));
  puVar18 = &stack0xfffffffffffffff8;
  cVar8 = (char)pcVar15;
  out(2,cVar8);
  cVar1 = *pcVar15;
  *pcVar15 = *pcVar15 + cVar8;
  cVar2 = *pcVar15;
  cVar3 = *pcVar15;
  *(longlong *)(unaff_RBP + -0x60) = param_1;
  if (cVar3 == '\0' || SCARRY1(cVar1,cVar8) != cVar2 < '\0') {
    if (*(int *)(*(longlong *)(unaff_RBP + -0x60) + 0x118) + -0x38b3 <
        *(int *)(unaff_RBP + 0x4d0) + -0x508e) {
      *(undefined2 *)(unaff_RBP + 0x2e0) = 0x6469;
      *(undefined4 *)(unaff_RBP + 0x2f0) = 0x23;
    }
    else {
      *(undefined2 *)(unaff_RBP + 0x2d4) = 0x688a;
      *(undefined4 *)(unaff_RBP + 0x2f0) = 0x13;
    }
    goto code_r0x0001800c9943;
  }
  *(undefined8 *)(unaff_RBP + 0x198) = *(undefined8 *)(unaff_RBP + 0x3a0);
  if (0x7b7f < *(short *)(unaff_RBP + 0x2e6)) {
code_r0x0001800c9add:
    *(undefined4 *)(unaff_RBP + 0x2f0) = 0x1c;
    *(undefined2 *)(unaff_RBP + 0x2e6) = 0x5e1b;
    goto code_r0x0001800c9943;
  }
  *(longlong *)(unaff_RBP + -0x48) = *(longlong *)(unaff_RBP + 0x198) + -0x3aa0;
  if (0x6956 < *(short *)(unaff_RBP + 0x2e6)) goto code_r0x0001800cb0e5;
  iVar10 = **(int **)(unaff_RBP + -0x48);
  *(undefined2 *)(unaff_RBP + -0x72) = 0x75b1;
  *(undefined4 *)(unaff_RBP + -0x78) = 0x10;
  *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + -0x23;
  *(longlong *)(unaff_RBP + 600) = unaff_RBP + 0x4d0;
  *(int *)(unaff_RBP + 0x254) = iVar10 % *(int *)(unaff_RBP + -0x78) + 0x508e;
  puVar16 = &stack0xfffffffffffffff8;
  if (*(short *)(unaff_RBP + 0x2e6) < *(short *)(unaff_RBP + -0x72)) {
    **(undefined4 **)(unaff_RBP + 600) = *(undefined4 *)(unaff_RBP + 0x254);
    goto code_r0x0001800c9943;
  }
  while( true ) {
    *(short *)(unaff_RBP + 0x2ec) = *(short *)(unaff_RBP + 0x2ec) + 0x4871;
    *(undefined2 *)(unaff_RBP + 0xf6) = 0x978;
    *(longlong *)(unaff_RBP + 0xe8) = unaff_RBP + 0x300;
    *(undefined **)(puVar16 + -8) = &UNK_1800ca972;
    lVar11 = FUN_180746640();
    lVar11 = -lVar11;
    puVar18 = puVar16 + lVar11;
    puVar19 = puVar16 + lVar11;
    puVar17 = puVar16 + lVar11;
    *(longlong *)(unaff_RBP + 0xe0) = (longlong)puVar16 + lVar11;
    *(longlong *)(unaff_RBP + 0x1a8) = *(longlong *)(unaff_RBP + 0xe8) + 0x1b8;
    if (*(short *)(unaff_RBP + 0xf6) <= *(short *)(unaff_RBP + 0x2ec)) goto code_r0x0001800cbc54;
    *(undefined8 *)(unaff_RBP + 0x1a0) = *(undefined8 *)(unaff_RBP + 0x1a8);
    if (*(short *)(unaff_RBP + 0x2ec) < 0x6b2d) {
      *(short *)(unaff_RBP + 0x2ec) = -(-0x37e - *(short *)(unaff_RBP + 0x2ec));
      *(longlong *)(unaff_RBP + 0x108) = *(longlong *)(unaff_RBP + 0xe0) + 0x518f;
      if (0x14b3 < *(short *)(unaff_RBP + 0x2ec)) goto code_r0x0001800cada4;
      **(undefined8 **)(unaff_RBP + 0x1a0) = *(undefined8 *)(unaff_RBP + 0x108);
      *(undefined8 *)(unaff_RBP + 0x100) = 0x2bae32505218288d;
      *(undefined8 *)(unaff_RBP + 0xf8) = 0x10;
      *(undefined **)(puVar16 + lVar11 + -8) = &UNK_1800ca8d7;
      lVar12 = FUN_180746640();
      lVar12 = -lVar12;
      *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + 10;
      *(undefined1 **)(unaff_RBP + 0x3c0) = puVar16 + lVar12 + lVar11 + 0x3725;
      *(undefined **)(puVar16 + lVar12 + lVar11 + -8) = &UNK_1800ca910;
      lVar13 = FUN_180746640();
      *(undefined1 **)(unaff_RBP + 0x438) = puVar16 + ((lVar12 + lVar11) - lVar13) + 0x79b9;
      goto code_r0x0001800c9943;
    }
    *(longlong *)(unaff_RBP + 0x218) = unaff_RBP + 0x4a8;
    if (0x29c9 < *(short *)(unaff_RBP + 0x2da)) {
      piVar20 = (int *)(**(longlong **)(unaff_RBP + 0x218) + -0x2bbf);
      *piVar20 = *piVar20 + 1;
      *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + 0x19;
      goto code_r0x0001800c9943;
    }
    if (*(short *)(unaff_RBP + 0x2e2) < 0x570d) break;
    *(longlong *)(unaff_RBP + -0x30) = unaff_RBP + 0x300;
    if (*(short *)(unaff_RBP + 0x2e2) < 0xd19) goto code_r0x0001800cb2d7;
    uVar9 = *(undefined4 *)(*(longlong *)(*(longlong *)(unaff_RBP + -0x30) + 0x178) + -0xc76);
    *(longlong *)(unaff_RBP + -0x18) = unaff_RBP + 0x378;
    *(undefined4 *)(unaff_RBP + -0xc) = uVar9;
    puVar16 = puVar16 + lVar11;
    if (0x37a3 < *(short *)(unaff_RBP + 0x2e2)) goto code_r0x0001800cb4f1;
  }
  *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + -0xc;
  *(short *)(unaff_RBP + 0x2ea) = *(short *)(unaff_RBP + 0x2ea) + 0x2180;
  *(longlong *)(unaff_RBP + 400) = unaff_RBP + 0x440;
  *(int *)(unaff_RBP + 0x18c) = *(int *)(unaff_RBP + 0x4b0) + -0x2c4;
  if (*(short *)(unaff_RBP + 0x2ea) < 0x7d24) {
    *(short *)(unaff_RBP + 0x2ea) = *(short *)(unaff_RBP + 0x2ea) + 0xa8a;
    *(undefined8 *)(unaff_RBP + -8) = *(undefined8 *)(unaff_RBP + 400);
    if (0x4bea < *(short *)(unaff_RBP + 0x2ea)) goto code_r0x0001800cb364;
    *(longlong *)(unaff_RBP + -0x70) = **(longlong **)(unaff_RBP + -8) + -0x4817;
    if (0x2917 < *(short *)(unaff_RBP + 0x2ea)) {
      **(undefined4 **)(unaff_RBP + -0x70) = *(undefined4 *)(unaff_RBP + 0x18c);
      goto code_r0x0001800c9943;
    }
    *(longlong *)(unaff_RBP + 0x200) = unaff_RBP + 0x300;
    if (0x60af < *(short *)(unaff_RBP + 0x2d8)) {
      *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + -6;
      *(longlong *)(unaff_RBP + 0x268) = unaff_RBP + 0x3b0;
      if (*(short *)(unaff_RBP + 0x2ec) < 0x33ee) {
        *(longlong *)(unaff_RBP + 0x4a0) =
             -(-0x788f - *(longlong *)(**(longlong **)(unaff_RBP + 0x268) + -0x44e3));
      }
      else if (*(short *)(unaff_RBP + 0x2ee) < 0x2182) {
        *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + -0x2f;
        *(longlong *)(unaff_RBP + 0x160) = *(longlong *)(unaff_RBP + 0x3f8) + -0x5db7;
        *(longlong *)(unaff_RBP + 0x158) = *(longlong *)(unaff_RBP + 0x4b8) + -0x518f;
        if (0x71d1 < *(short *)(unaff_RBP + 0x2e2)) goto code_r0x0001800cb43b;
        lVar12 = *(longlong *)(unaff_RBP + 0x4c8);
        uVar4 = **(undefined8 **)(unaff_RBP + 0x160);
        uVar5 = **(undefined8 **)(unaff_RBP + 0x158);
        *(int *)(unaff_RBP + 0x154) = *(int *)(unaff_RBP + 0x378) + -0x2d8;
        *(undefined **)(puVar16 + lVar11 + -0x28) = &UNK_1800ca61d;
        iVar10 = FUN_180030c60(lVar12 + -0x1f59,uVar5,uVar4);
        *(int *)(unaff_RBP + 0x448) = -(-0x6eb7 - iVar10);
      }
      else {
        *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + -0x2b;
        *(undefined8 *)(unaff_RBP + 0x10) = *(undefined8 *)(unaff_RBP + 0x4a8);
        if ((*(short *)(unaff_RBP + 0x2ee) < 0x4b6d) && (*(short *)(unaff_RBP + 0x2ee) < 0x3f87)) {
          *(undefined4 *)(*(longlong *)(unaff_RBP + 0x10) + -0x2bbf) = 0;
        }
        else {
          *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + -0xf;
          *(undefined8 *)(unaff_RBP + -0x40) = *(undefined8 *)(unaff_RBP + 0x370);
          puVar18 = puVar16 + lVar11;
          if (*(short *)(unaff_RBP + 0x2d4) < 0x11eb) goto code_r0x0001800cbed5;
          *(longlong *)(unaff_RBP + 0x390) =
               *(longlong *)(unaff_RBP + -0x40) + *(longlong *)(unaff_RBP + 0x3c8) + 0x20e0;
        }
      }
      goto code_r0x0001800c9943;
    }
    *(longlong *)(unaff_RBP + 0x1f8) = *(longlong *)(unaff_RBP + 0x200) + 0x1b0;
    if (*(short *)(unaff_RBP + 0x2d8) < 0x1e3e) goto code_r0x0001800cb9c1;
    iVar10 = **(int **)(unaff_RBP + 0x1f8);
    *(undefined8 *)(unaff_RBP + 0x128) = *(undefined8 *)(unaff_RBP + 0x440);
    *(int *)(unaff_RBP + 0x124) = iVar10 + -0x2c4;
    if (*(short *)(unaff_RBP + 0x2d8) < 0x6c31) {
      *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + -5;
      *(undefined4 *)(*(longlong *)(unaff_RBP + 0x128) + -0x4817) =
           *(undefined4 *)(unaff_RBP + 0x124);
      goto code_r0x0001800c9943;
    }
  }
code_r0x0001800cb9c1:
  *(undefined4 *)(unaff_RBP + 0x1cc) = *(undefined4 *)(unaff_RBP + 0x4b0);
  if (*(short *)(unaff_RBP + 0x2dc) < 0x5d86) {
    *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + -0x14;
    *(int *)(*(longlong *)(unaff_RBP + 0x440) + -0x4817) = *(int *)(unaff_RBP + 0x1cc) + -0x2c4;
    goto code_r0x0001800c9943;
  }
code_r0x0001800cb364:
  *(longlong *)(unaff_RBP + 8) = unaff_RBP + 0x4b8;
  if (*(short *)(unaff_RBP + 0x2e0) < 0x438) goto code_r0x0001800cbc54;
  lVar11 = *(longlong *)(**(longlong **)(unaff_RBP + 8) + -0x518f);
  *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + -5;
  *(longlong *)(unaff_RBP + 0x4d8) = lVar11 + 0x6b50;
  goto code_r0x0001800c9943;
code_r0x0001800cbc54:
  *(undefined4 *)(unaff_RBP + 0x2f0) = 9;
  *(undefined2 *)(unaff_RBP + 0x2e4) = 0x5697;
  goto code_r0x0001800c9943;
code_r0x0001800cb4f1:
  *(int *)(unaff_RBP + 0x2f0) = -(-0xe - *(int *)(unaff_RBP + 0x2c4));
  **(int **)(unaff_RBP + -0x18) = *(int *)(unaff_RBP + -0xc) + 0x2d8;
  goto code_r0x0001800c9943;
code_r0x0001800cbed5:
  while (*(short *)(unaff_RBP + 0x2d4) < 0xe97) {
code_r0x0001800cb2d7:
    *(longlong *)(unaff_RBP + 0x210) = unaff_RBP + 0x300;
    if (*(short *)(unaff_RBP + 0x2d2) < 0x3937) {
code_r0x0001800cb0e5:
      *(undefined2 *)(unaff_RBP + 0x46) = 0x6cb7;
      *(undefined2 *)(unaff_RBP + 0x44) = 0;
      *(undefined8 *)(unaff_RBP + 0x38) = 0;
      *(longlong *)(unaff_RBP + 0x30) = unaff_RBP + 0x300;
      *(undefined **)(puVar18 + -8) = &UNK_1800cb11b;
      lVar11 = FUN_180746640(0x400);
      lVar11 = -lVar11;
      puVar19 = puVar18 + lVar11;
      *(short *)(unaff_RBP + 0x2ec) =
           *(short *)(unaff_RBP + 0x44) -
           ((*(short *)(unaff_RBP + 0x44) - *(short *)(unaff_RBP + 0x2ec)) +
           *(short *)(unaff_RBP + 0x44) + -0x59da);
      *(undefined1 **)(unaff_RBP + 0x28) =
           puVar18 + (lVar11 - (*(longlong *)(unaff_RBP + 0x38) + -0x1f59));
      *(longlong *)(unaff_RBP + 0x20) = *(longlong *)(unaff_RBP + 0x30) + 0x1c8;
      if (*(short *)(unaff_RBP + 0x2ec) < *(short *)(unaff_RBP + 0x46)) {
        **(undefined8 **)(unaff_RBP + 0x20) = *(undefined8 *)(unaff_RBP + 0x28);
        *(undefined8 *)(unaff_RBP + -0x50) = 0x8257686f9ea9341d;
        *(undefined8 *)(unaff_RBP + -0x58) = 0x10;
        *(undefined **)(puVar18 + lVar11 + -8) = &UNK_1800cb82a;
        lVar12 = FUN_180746640();
        lVar12 = -lVar12;
        *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + 0x16;
        *(undefined1 **)(unaff_RBP + 0x370) = puVar18 + lVar12 + lVar11 + 0x1e85;
        *(undefined **)(puVar18 + lVar12 + lVar11 + -8) = &UNK_1800cb861;
        lVar13 = FUN_180746640();
        *(undefined1 **)(unaff_RBP + 0x310) = puVar18 + ((lVar12 + lVar11) - lVar13) + 0x34b2;
        goto code_r0x0001800c9943;
      }
      if (0x76b < *(short *)(unaff_RBP + 0x2de)) {
        *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + 0x2c;
        *(longlong *)(unaff_RBP + 0x78) = unaff_RBP + 0x448;
        if (*(short *)(unaff_RBP + 0x2e2) < 0x4be5) {
          *(short *)(unaff_RBP + 0x2ec) = *(short *)(unaff_RBP + 0x2ec) + 0x2ac5;
          *(undefined8 *)(unaff_RBP + 0x2b0) = *(undefined8 *)(unaff_RBP + 0x3c0);
          if (*(short *)(unaff_RBP + 0x2ec) < 0x4f46) {
            *(longlong *)(unaff_RBP + 0x468) =
                 *(longlong *)(*(longlong *)(unaff_RBP + 0x2b0) + -0x3725) + 0x5d63;
            *(int *)(unaff_RBP + 0x2f0) = -(-0xf - *(int *)(unaff_RBP + 0x2c4));
          }
          else {
            *(undefined2 *)(unaff_RBP + 0x2da) = 0x5e97;
            *(undefined4 *)(unaff_RBP + 0x2f0) = 0x20;
          }
        }
        else {
          iVar10 = **(int **)(unaff_RBP + 0x78);
          *(undefined8 *)(unaff_RBP + 0x228) = *(undefined8 *)(unaff_RBP + 0x438);
          *(int *)(unaff_RBP + 0x224) = iVar10 + -0x6eb7;
          if (*(short *)(unaff_RBP + 0x2e2) < 0x5644) goto code_r0x0001800c9add;
          piVar20 = (int *)(*(longlong *)(unaff_RBP + 0x228) + -0x79b9);
          *piVar20 = *(int *)(unaff_RBP + 0x224);
          *(int *)(unaff_RBP + 0x3ac) = *piVar20 + 0x1083;
        }
        goto code_r0x0001800c9943;
      }
      *(longlong *)(unaff_RBP + 0x1d8) = unaff_RBP + 0x300;
      if (0x154e < *(short *)(unaff_RBP + 0x2de)) goto code_r0x0001800cbc54;
      *(short *)(unaff_RBP + 0x2de) = *(short *)(unaff_RBP + 0x2de) + 0x1ca;
      *(longlong *)(unaff_RBP + 0x1d0) = *(longlong *)(unaff_RBP + 0x1d8) + 0x164;
      if (*(short *)(unaff_RBP + 0x2de) < 0x7356) {
        if ((**(byte **)(unaff_RBP + 0x1d0) & 1) == 0) goto code_r0x0001800c9e32;
        *(undefined4 *)(unaff_RBP + 0x2f0) = 0x2f;
        *(undefined2 *)(unaff_RBP + 0x2e2) = 0x5d89;
        goto code_r0x0001800c9943;
      }
code_r0x0001800cb43b:
      *(undefined8 *)(unaff_RBP + 0x168) = *(undefined8 *)(unaff_RBP + 0x478);
      if (*(short *)(unaff_RBP + 0x2de) < 0x5732) {
        iVar10 = *(int *)(*(longlong *)(unaff_RBP + 0x168) + -0xc76);
        *(undefined1 *)(unaff_RBP + 0x464) = 0;
        *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + 0x12;
        *(bool *)(unaff_RBP + 0x464) = 0 < iVar10;
        goto code_r0x0001800c9943;
      }
      *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + -0x2c;
      *(undefined8 *)(unaff_RBP + -0x68) =
           *(undefined8 *)(*(longlong *)(unaff_RBP + 0x310) + -0x34b2);
      if (*(short *)(unaff_RBP + 0x2e8) < 0x4033) {
        *(longlong *)(unaff_RBP + 0x318) = *(longlong *)(unaff_RBP + -0x68) + 0x1bb5;
        goto code_r0x0001800c9943;
      }
      *(longlong *)(unaff_RBP + -0x38) = unaff_RBP + 0x300;
      puVar17 = puVar19;
      if (0xe63 < *(short *)(unaff_RBP + 0x2e4)) {
        return (ulonglong)
               *(uint *)(*(longlong *)(*(longlong *)(unaff_RBP + -0x38) + 0x140) + -0x4817);
      }
code_r0x0001800cada4:
      if (*(short *)(unaff_RBP + 0x2d4) < 0x43c9) {
        *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + 0x15;
        *(undefined4 *)(*(longlong *)(unaff_RBP + 0x300) + -0x73ea) =
             *(undefined4 *)(*(longlong *)(unaff_RBP + 0x478) + -0xc76);
        goto code_r0x0001800c9943;
      }
      puVar18 = puVar17;
      if (*(short *)(unaff_RBP + 0x2ec) < 0x6f9) {
        *(longlong *)(*(longlong *)(unaff_RBP + 0x4b8) + -0x518f) =
             *(longlong *)(unaff_RBP + 0x360) + -0x6c44;
        *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + 0x12;
        goto code_r0x0001800c9943;
      }
    }
    else {
      *(undefined8 *)(unaff_RBP + 0x208) = *(undefined8 *)(unaff_RBP + 0x210);
      if (0x1325 < *(short *)(unaff_RBP + 0x2d2)) {
        piVar20 = (int *)(**(longlong **)(unaff_RBP + 0x208) + -0x73ea);
        iVar10 = *piVar20;
        *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + -0x28;
        *piVar20 = iVar10 + 0x10;
        goto code_r0x0001800c9943;
      }
    }
  }
  *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + -0x28;
  *(longlong *)(unaff_RBP + 0x58) = *(longlong *)(unaff_RBP + 0x300) + -0x73ea;
  if (*(short *)(unaff_RBP + 0x2d4) < 0x7ec5) {
    *(longlong *)(unaff_RBP + 0x340) = (longlong)**(int **)(unaff_RBP + 0x58) + 0x2f9b;
  }
  else if (*(short *)(unaff_RBP + 0x2de) < 0x35bb) {
    *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + 0x2d;
    *(undefined8 *)(unaff_RBP + 0x180) = *(undefined8 *)(unaff_RBP + 0x300);
    if (*(short *)(unaff_RBP + 0x2d2) < 0x5952) {
      *(undefined4 *)(*(longlong *)(unaff_RBP + 0x440) + -0x4817) =
           *(undefined4 *)(*(longlong *)(unaff_RBP + 0x180) + -0x73ea);
    }
    else {
code_r0x0001800c9e32:
      *(undefined4 *)(unaff_RBP + 0x2f0) = 0x2d;
      *(undefined2 *)(unaff_RBP + 0x2ee) = 0x3d02;
    }
  }
  else {
    lVar11 = *(longlong *)(unaff_RBP + 0x458);
    lVar12 = *(longlong *)(unaff_RBP + 0x4c8);
    *(int *)(unaff_RBP + 0x2f0) = *(int *)(unaff_RBP + 0x2c4) + 10;
    *(longlong *)(unaff_RBP + 0x1b8) = *(longlong *)(unaff_RBP + 0x308) + -0x19a;
    uVar4 = *(undefined8 *)(unaff_RBP + 0x1b8);
    *(undefined **)(puVar18 + -0x28) = &UNK_1800ca2a1;
    uVar9 = FUN_18002fb10(lVar12 + -0x1f59,lVar11 + -0x321a,0x100,uVar4);
    *(undefined4 *)(unaff_RBP + 0x1b4) = uVar9;
  }
code_r0x0001800c9943:
  do {
    uVar14 = (ulonglong)*(uint *)(unaff_RBP + 0x2f0);
    *(ulonglong *)(unaff_RBP + 0x2c8) = uVar14;
    *(uint *)(unaff_RBP + 0x2c4) = *(uint *)(unaff_RBP + 0x2f0);
    *(ulonglong *)(unaff_RBP + 0x2b8) = uVar14 - 0x3e;
  } while (0x3d < uVar14 && uVar14 - 0x3e != 0);
                    /* WARNING: Could not recover jumptable at 0x0001800c9983. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar14 = (*(code *)(&UNK_1800cbf20 +
                     *(int *)(&UNK_1800cbf20 + *(longlong *)(unaff_RBP + 0x2c8) * 4)))
                     (*(longlong *)(unaff_RBP + 0x2c8),
                      &UNK_1800cbf20 +
                      *(int *)(&UNK_1800cbf20 + *(longlong *)(unaff_RBP + 0x2c8) * 4));
  return uVar14;
}

