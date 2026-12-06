
/* WARNING: Instruction at (ram,0x0001802684e5) overlaps instruction at (ram,0x0001802684e0)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Type propagation algorithm not settling */

ulonglong FUN_180268430(undefined8 param_1,ulonglong param_2,longlong param_3,ulonglong param_4)

{
  longlong *plVar1;
  undefined4 uVar2;
  uint uVar3;
  byte *pbVar4;
  undefined8 uVar5;
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  undefined1 auVar11 [16];
  undefined1 auVar12 [16];
  char cVar13;
  int iVar14;
  char *pcVar15;
  longlong lVar16;
  ulonglong uVar17;
  longlong lVar18;
  longlong lVar19;
  longlong unaff_RBX;
  undefined1 *puVar20;
  undefined8 *unaff_RBP;
  ulonglong unaff_RSI;
  longlong unaff_RDI;
  
  pcVar15 = (char *)func_0x00018032d350();
  if (unaff_RDI != 0) {
    *pcVar15 = *pcVar15 + (char)pcVar15;
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  auVar6._8_8_ = 0;
  auVar6._0_8_ = param_2;
  auVar9._8_8_ = param_2;
  auVar9._0_8_ = pcVar15;
  auVar11._8_8_ = 0;
  auVar11._0_8_ = SUB168(auVar9 / auVar6,0);
  auVar12._8_8_ = 0;
  auVar12._0_8_ = unaff_RSI;
  auVar7._8_8_ = 0;
  auVar7._0_8_ = SUB168(auVar11 * auVar12,8);
  *(undefined1 **)((longlong)unaff_RBP + 0x15) = &stack0xfffffffffffffff8;
  puVar20 = &stack0xfffffffffffffff0;
  lVar16 = SUB168((auVar11 * auVar12) / auVar7,0) * unaff_RSI;
  uVar17 = *(ulonglong *)(unaff_RBX + 0x13);
  if (unaff_RSI != *(ulonglong *)(0x17 - (param_3 + 0x18))) {
    *(undefined1 **)((longlong)unaff_RBP + 0x15) = &stack0xfffffffffffffff0;
    auVar8._8_8_ = 0;
    auVar8._0_8_ = uVar17;
    auVar10._8_8_ = uVar17;
    auVar10._0_8_ = lVar16;
    pcVar15 = SUB168(auVar10 / auVar8,0);
    LOCK();
    plVar1 = (longlong *)((param_4 | 0x13da) + 0x19);
    lVar16 = *plVar1;
    *plVar1 = param_3;
    UNLOCK();
    *(undefined1 **)((longlong)unaff_RBP + 0x15) = &stack0xffffffffffffffe8;
    pcRam000000000000387e = pcRam000000000000387e + (longlong)pcVar15;
    LOCK();
    *(longlong *)((param_4 | 0x7fda) - 0x7a743ce7) = lVar16;
    UNLOCK();
    cVar13 = SUB161(auVar10 / auVar8,0);
    cRam000000000000386d = cRam000000000000386d + cVar13;
    *pcVar15 = *pcVar15 + cVar13;
    goto code_r0x0001802684eb;
  }
  *(int *)(unaff_RBP + 0x22) = *(int *)((longlong)unaff_RBP + 0xec) + -7;
  unaff_RBP[0x16] = unaff_RBP[0x27] + -0x63e8;
  if (*(short *)((longlong)unaff_RBP + 0x10a) < (short)lVar16) {
    *(undefined2 *)((longlong)unaff_RBP + 0x3e) = 0x5161;
    unaff_RBP[6] = unaff_RBP + 0x24;
    lVar16 = FUN_180746640(unaff_RBP + 0x24,0x10,0x10);
    lVar16 = -lVar16;
    puVar20 = &stack0xfffffffffffffff0 + lVar16;
    *(short *)((longlong)unaff_RBP + 0xfc) = *(short *)((longlong)unaff_RBP + 0xfc) + 0x3429;
    unaff_RBP[5] = &stack0xfffffffffffffff0 + lVar16;
    unaff_RBP[4] = unaff_RBP[6];
    if (*(short *)((longlong)unaff_RBP + 0xfc) < *(short *)((longlong)unaff_RBP + 0x3e)) {
      *(longlong *)(unaff_RBP[4] + 0x18) = unaff_RBP[5] + 0x63e8;
      *(undefined4 *)((longlong)unaff_RBP + -0x6c) = 0;
      unaff_RBP[-0xf] = 0;
      unaff_RBP[-0x10] = 0x10;
      *(undefined **)(&stack0xffffffffffffffe8 + lVar16) = &UNK_18026951b;
      lVar18 = FUN_180746640();
      lVar18 = -lVar18;
      unaff_RBP[0x2f] = &stack0x00003730 + lVar18 + lVar16;
      *(undefined **)(&stack0xffffffffffffffe8 + lVar18 + lVar16) = &UNK_180269537;
      lVar19 = FUN_180746640();
      *(int *)(unaff_RBP + 0x22) =
           *(int *)((longlong)unaff_RBP + -0x6c) -
           ((*(int *)((longlong)unaff_RBP + -0x6c) - *(int *)((longlong)unaff_RBP + 0xec)) +
           *(int *)((longlong)unaff_RBP + -0x6c) + -0xe);
      unaff_RBP[0x3a] =
           &stack0xfffffffffffffff0 + (((lVar18 + lVar16) - lVar19) - (unaff_RBP[-0xf] + -0xb7d));
    }
    else {
      do {
        unaff_RBP[0xe] = (longlong)unaff_RBP + 0x1a1;
        if (*(short *)((longlong)unaff_RBP + 0x106) < 0x2341) {
          if ((*(byte *)unaff_RBP[0xe] & 1) != 0) goto code_r0x000180268fce;
          *(undefined4 *)(unaff_RBP + 0x22) = 0x10;
          *(undefined2 *)((longlong)unaff_RBP + 0xfe) = 0x5ce5;
          goto code_r0x0001802684e5;
        }
        if (*(short *)((longlong)unaff_RBP + 0x10c) < 0x562b) {
          *(int *)(unaff_RBP + 0x22) = *(int *)((longlong)unaff_RBP + 0xec) + -0x10;
          *(undefined4 *)(unaff_RBP[0x38] + -0x6d63) = 2;
          goto code_r0x0001802684e5;
        }
        *(short *)((longlong)unaff_RBP + 0x10e) = *(short *)((longlong)unaff_RBP + 0x10e) + 0x7a1e;
        if (0x39a9 < *(short *)((longlong)unaff_RBP + 0x10e)) {
          uVar3 = *(uint *)(unaff_RBP[0x31] + -0x21ab);
          *(int *)(unaff_RBP + 0x22) = *(int *)((longlong)unaff_RBP + 0xec) + -10;
          *(undefined1 *)((longlong)unaff_RBP + 0x164) = 0;
          unaff_RBP[-7] = (longlong)unaff_RBP + 0x164;
          *(bool *)((longlong)unaff_RBP + -0x39) = 0x100 < uVar3;
          if (*(short *)((longlong)unaff_RBP + 0xfe) < 0x545f) {
            if (0x140d < *(short *)((longlong)unaff_RBP + 0x1ee)) {
              return (ulonglong)*(uint *)(unaff_RBP[0x38] + -0x6d63);
            }
            goto code_r0x000180269438;
          }
          *(byte *)unaff_RBP[-7] = *(byte *)((longlong)unaff_RBP + -0x39) & 1;
          goto code_r0x0001802684e5;
        }
        unaff_RBP[0x13] = unaff_RBP + 0x24;
        if (*(short *)((longlong)unaff_RBP + 0x10e) < 0x65b4) {
          if ((*(byte *)(unaff_RBP[0x13] + 0x74) & 1) == 0) {
            *(undefined4 *)(unaff_RBP + 0x22) = 0x11;
            *(undefined2 *)(unaff_RBP + 0x21) = 0x456e;
          }
          else {
code_r0x000180268fce:
            *(undefined4 *)(unaff_RBP + 0x22) = 0x1a;
            *(undefined2 *)((longlong)unaff_RBP + 0x10c) = 0x1d52;
          }
          goto code_r0x0001802684e5;
        }
code_r0x000180268f34:
        *(short *)((longlong)unaff_RBP + 0xfc) = -(-0x5af0 - *(short *)((longlong)unaff_RBP + 0xfc))
        ;
        *(undefined4 *)((longlong)unaff_RBP + 0xac) = *(undefined4 *)(unaff_RBP + 0x25);
        if (*(short *)((longlong)unaff_RBP + 0xfc) < 0x6cf) {
          *(int *)(unaff_RBP + 0x22) = *(int *)((longlong)unaff_RBP + 0xec) + 0x10;
          *(int *)(unaff_RBP[0x31] + -0x21ab) = *(int *)((longlong)unaff_RBP + 0xac) + -0x30dd;
          goto code_r0x0001802684e5;
        }
        unaff_RBP[0x10] = (longlong)unaff_RBP + 0x164;
        if (0x1807 < *(short *)((longlong)unaff_RBP + 0xfe)) {
          if ((*(byte *)unaff_RBP[0x10] & 1) != 0) goto code_r0x000180268fce;
          *(undefined2 *)(unaff_RBP + 0x20) = 0x4147;
          *(undefined4 *)(unaff_RBP + 0x22) = 0x16;
          goto code_r0x0001802684e5;
        }
        *(short *)((longlong)unaff_RBP + 0x104) = *(short *)((longlong)unaff_RBP + 0x104) + 0xc2c;
        unaff_RBP[1] = unaff_RBP + 0x24;
      } while (0x41ca < *(short *)((longlong)unaff_RBP + 0x104));
      lVar16 = unaff_RBP[0x36];
      lVar18 = unaff_RBP[0x33];
      uVar5 = *(undefined8 *)(*(longlong *)(unaff_RBP[1] + 0xb0) + -0xb7d);
      uVar2 = *(undefined4 *)(unaff_RBP[0x31] + -0x21ab);
      *(int *)(unaff_RBP + 0x22) = *(int *)((longlong)unaff_RBP + 0xec) + 6;
      *unaff_RBP = uVar5;
      *(int *)((longlong)unaff_RBP + -4) = *(int *)(unaff_RBP + 0x2c) + -0x6701;
      *(undefined8 *)(puVar20 + -0x30) = *unaff_RBP;
      *(longlong *)(puVar20 + -0x28) = lVar16 + -0x22;
      *(undefined4 *)(puVar20 + -0x20) = *(undefined4 *)((longlong)unaff_RBP + -4);
      *(longlong *)(puVar20 + -0x18) = lVar18 + -0x38c8;
      *(undefined4 *)(puVar20 + -0x10) = 0;
      *(undefined **)(puVar20 + -0x58) = &UNK_180268cac;
      iVar14 = FUN_1802696b0(uVar2,7,3,0);
      *(int *)(unaff_RBP + 0x2e) = iVar14 + 0x6517;
    }
  }
  else {
    uVar3 = *(uint *)unaff_RBP[0x16];
    unaff_RBP[0xc] = unaff_RBP + 0x35;
    *(bool *)((longlong)unaff_RBP + 0x5f) = 0x5f0 < uVar3;
    if (*(short *)((longlong)unaff_RBP + 0x10a) < 0x308b) goto code_r0x000180268f34;
    pbVar4 = (byte *)unaff_RBP[0xc];
    *pbVar4 = 0;
    *pbVar4 = *(byte *)((longlong)unaff_RBP + 0x5f) & 1;
  }
  goto code_r0x0001802684e5;
  while( true ) {
    *(short *)((longlong)unaff_RBP + 0xfc) = *(short *)((longlong)unaff_RBP + 0xfc) + 0x47ba;
    unaff_RBP[0xf] = unaff_RBP + 0x2b;
    if (*(short *)((longlong)unaff_RBP + 0xfc) < 0x9de) {
      lVar16 = *(longlong *)unaff_RBP[0xf];
      *(int *)(unaff_RBP + 0x22) = *(int *)((longlong)unaff_RBP + 0xec) + 0x10;
      *(longlong *)(unaff_RBP[0x2f] + -0x3740) = lVar16 + -0x18;
      goto code_r0x0001802684e5;
    }
    *(short *)(unaff_RBP + 0x21) = -(-0x2362 - *(short *)(unaff_RBP + 0x21));
    unaff_RBP[-0xb] = unaff_RBP + 0x2f;
    if (0x4466 < *(short *)(unaff_RBP + 0x21)) break;
code_r0x000180269438:
    if (*(short *)((longlong)unaff_RBP + 0xfc) < 0x50bc) {
      *(int *)(unaff_RBP + 0x22) = *(int *)((longlong)unaff_RBP + 0xec) + -4;
      *(longlong *)(unaff_RBP[0x3a] + -0xb7d) = unaff_RBP[0x26] + -0x7b4b;
      goto code_r0x0001802684e5;
    }
    *(short *)(unaff_RBP + 0x20) = *(short *)(unaff_RBP + 0x20) + 0x350a;
    unaff_RBP[10] = unaff_RBP[0x31] + -0x21ab;
    if (0xdb7 < *(short *)(unaff_RBP + 0x20)) {
      iVar14 = *(int *)unaff_RBP[10];
      *(undefined1 *)(unaff_RBP + 0x37) = 0;
      *(bool *)(unaff_RBP + 0x37) = iVar14 == 0;
      *(int *)(unaff_RBP + 0x22) = *(int *)((longlong)unaff_RBP + 0xec) + -0x12;
      goto code_r0x0001802684e5;
    }
  }
  lVar16 = *(longlong *)unaff_RBP[-0xb];
  *(int *)(unaff_RBP + 0x22) = *(int *)((longlong)unaff_RBP + 0xec) + -0x11;
  lVar16 = *(longlong *)(lVar16 + -0x3740);
  *(undefined1 *)(unaff_RBP + 0x34) = 0;
  *(bool *)(unaff_RBP + 0x34) = lVar16 == unaff_RBP[0x33] + -0x38c8;
code_r0x0001802684e5:
  do {
    pcVar15 = (char *)(ulonglong)*(uint *)(unaff_RBP + 0x22);
code_r0x0001802684eb:
    uVar17 = (ulonglong)pcVar15 & 0xffffffff;
    unaff_RBP[0x1e] = uVar17;
    *(int *)((longlong)unaff_RBP + 0xec) = (int)pcVar15;
    unaff_RBP[0x1c] = uVar17 - 0x1e;
  } while (0x1d < uVar17 && uVar17 - 0x1e != 0);
                    /* WARNING: Could not recover jumptable at 0x000180268525. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar17 = (*(code *)(&UNK_180269630 + *(int *)(&UNK_180269630 + unaff_RBP[0x1e] * 4)))
                     (unaff_RBP[0x1e],
                      &UNK_180269630 + *(int *)(&UNK_180269630 + unaff_RBP[0x1e] * 4));
  return uVar17;
}

