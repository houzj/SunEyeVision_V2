
/* WARNING: Instruction at (ram,0x00018012a3c0) overlaps instruction at (ram,0x00018012a3bd)
    */

void FUN_18012a390(byte *param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  uint *puVar1;
  undefined8 uVar2;
  longlong *plVar3;
  undefined1 *puVar4;
  int iVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  undefined8 uVar9;
  byte *pbVar10;
  ulonglong uVar11;
  byte *pbVar12;
  uint uVar13;
  byte *pbVar14;
  longlong unaff_RBX;
  undefined1 *puVar15;
  undefined1 *puVar16;
  undefined1 *puVar17;
  uint *unaff_RBP;
  bool bVar18;
  byte in_ZF;
  bool bVar19;
  undefined1 auStackX_8 [32];
  undefined *apuStack_20 [4];
  
  bVar18 = (in_ZF & 1) != 0;
  apuStack_20[3] = &UNK_18012a39f;
  pbVar10 = (byte *)func_0x000180136527();
  puVar17 = auStackX_8;
  LOCK();
  uVar11 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = param_3;
  UNLOCK();
  uVar9 = *(undefined8 *)(unaff_RBX + 0x13);
  if (bVar18) {
    puVar1 = (uint *)(param_1 + -0x3576b739);
    *puVar1 = *puVar1 >> 8 | *puVar1 << 0x18;
    uVar13 = (uint)uVar9;
    bVar18 = uVar13 < 9;
    uVar13 = uVar13 - 9;
    pbVar14 = (byte *)(ulonglong)uVar13;
    bVar19 = uVar13 == 0;
    pbVar12 = param_1 + -1;
    while( true ) {
      *(byte **)(unaff_RBP + -2) = pbVar12;
      unaff_RBP[-3] = (uint)pbVar10;
      *(byte **)(unaff_RBP + -6) = pbVar14;
      if (bVar18 || bVar19) break;
      pbVar10 = (byte *)(ulonglong)*unaff_RBP;
      bVar18 = pbVar10 < (byte *)0x9;
      pbVar14 = pbVar10 + -9;
      bVar19 = pbVar14 == (byte *)0x0;
      pbVar12 = pbVar10;
    }
                    /* WARNING: Could not recover jumptable at 0x00018012a3f1. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_18012a838 + *(int *)(&UNK_18012a838 + *(longlong *)(unaff_RBP + -2) * 4)))
              (*(longlong *)(unaff_RBP + -2),
               &UNK_18012a838 + *(int *)(&UNK_18012a838 + *(longlong *)(unaff_RBP + -2) * 4),~uVar11
              );
    return;
  }
  pbVar12 = (byte *)(unaff_RBX + -0x73 + (longlong)param_1 * 4);
  *pbVar12 = *pbVar12 >> 1 | *pbVar12 << 7;
  *param_1 = *param_1 << 1 | (char)*param_1 < '\0';
  *pbVar10 = *pbVar10 + (char)pbVar10;
  *(byte **)(unaff_RBP + -0x1c) = param_1 + 0x90;
  *(ulonglong *)(unaff_RBP + -0x1e) = param_4 + (uVar11 - 0x5ea8);
  if (*(short *)((longlong)unaff_RBP + 0x17e) < (short)pbVar10) {
    lVar6 = **(longlong **)(unaff_RBP + -0x1c);
    unaff_RBP[0x60] = unaff_RBP[0x5b] + 9;
    *(longlong *)(unaff_RBP + 0x6a) =
         -(-0x832 - ((lVar6 - *(longlong *)(unaff_RBP + -0x1e)) + -0x2e12));
  }
  else {
    *(short *)((longlong)unaff_RBP + 0x17e) = -(-0x259d - *(short *)((longlong)unaff_RBP + 0x17e));
    *(uint **)(unaff_RBP + 0xe) = unaff_RBP + 100;
    if (0x57a < *(short *)((longlong)unaff_RBP + 0x17e)) {
      lVar6 = *(longlong *)(*(longlong *)(unaff_RBP + 0xe) + 0x50);
      unaff_RBP[0x60] = -(-3 - unaff_RBP[0x5b]);
      *(short *)((longlong)unaff_RBP + 0x17e) = -(-0x5afe - *(short *)((longlong)unaff_RBP + 0x17e))
      ;
      *(longlong *)(unaff_RBP + 0x12) = *(longlong *)(unaff_RBP + 0x8c) + -0x7ea3;
      *(longlong *)(unaff_RBP + 0x10) = lVar6 + -0x348f;
      if (0xf42 < *(short *)((longlong)unaff_RBP + 0x17e)) {
        plVar3 = *(longlong **)(unaff_RBP + 0x12);
        *plVar3 = *(longlong *)(unaff_RBP + 0x10);
        *(longlong *)(unaff_RBP + 0xa6) = -(-0x1fb4 - *plVar3);
        goto code_r0x000180129018;
      }
      *(uint **)(unaff_RBP + 0xc) = unaff_RBP + 100;
      *(longlong *)(unaff_RBP + 10) = *(longlong *)(unaff_RBP + 0x6c) + -0x38b2;
      if (0x2a68 < *(short *)((longlong)unaff_RBP + 0x17e)) {
        lVar6 = *(longlong *)(*(longlong *)(unaff_RBP + 0xc) + 0xe8);
        unaff_RBP[0x60] = unaff_RBP[0x5b] - 8;
        *(longlong *)(*(longlong *)(unaff_RBP + 0x9c) + -0x7303) =
             *(longlong *)(unaff_RBP + 10) + lVar6 + -0x17e6;
        goto code_r0x000180129018;
      }
      *(undefined2 *)((longlong)unaff_RBP + 0x11e) = 0x5545;
      unaff_RBP[0x44] = 0x10;
      unaff_RBP[0x45] = 0;
      *(uint **)(unaff_RBP + 0x42) = unaff_RBP + 100;
      lVar6 = FUN_180746640();
      lVar6 = -lVar6;
      *(undefined1 **)(unaff_RBP + 0x76) = &stack0x00006ec8 + lVar6;
      *(undefined **)(auStackX_8 + lVar6 + -8) = &UNK_18012920e;
      lVar7 = FUN_180746640();
      lVar7 = -lVar7;
      puVar17 = auStackX_8 + lVar7 + lVar6;
      puVar16 = auStackX_8 + lVar7 + lVar6;
      *(undefined1 **)(unaff_RBP + 0x40) = auStackX_8 + lVar7 + lVar6;
      *(longlong *)(unaff_RBP + 0x3e) = *(longlong *)(unaff_RBP + 0x42) + 0x120;
      if (*(short *)((longlong)unaff_RBP + 0x11e) <= *(short *)((longlong)unaff_RBP + 0x17e)) {
        do {
          unaff_RBP[0x60] = -(-2 - unaff_RBP[0x5b]);
          *(undefined8 *)(unaff_RBP + -0xe) = *(undefined8 *)(unaff_RBP + 0x9c);
          if (*(short *)((longlong)unaff_RBP + 0x17e) < 0x1dab) goto code_r0x0001801298dd;
          *(short *)((longlong)unaff_RBP + 0x17e) = *(short *)((longlong)unaff_RBP + 0x17e) + 0x58b0
          ;
          *(longlong *)(unaff_RBP + 0x1e) = *(longlong *)(unaff_RBP + -0xe) + -0x7303;
          puVar4 = auStackX_8 + lVar7 + lVar6;
          if (0x19f2 < *(short *)((longlong)unaff_RBP + 0x17e)) goto code_r0x000180129464;
          *(short *)((longlong)unaff_RBP + 0x17e) =
               -(-0x429b - *(short *)((longlong)unaff_RBP + 0x17e));
          *(longlong *)(unaff_RBP + 0x1c) = **(longlong **)(unaff_RBP + 0x1e) + 0x348f;
          *(uint **)(unaff_RBP + 0x1a) = unaff_RBP + 0x78;
          if (*(short *)((longlong)unaff_RBP + 0x17e) < 0x69dd) {
            **(undefined8 **)(unaff_RBP + 0x1a) = *(undefined8 *)(unaff_RBP + 0x1c);
            goto code_r0x000180129018;
          }
          *(ulonglong *)(unaff_RBP + 0x52) =
               *(longlong *)(*(longlong *)(unaff_RBP + 0x9c) + -0x7303) +
               (ulonglong)(unaff_RBP[0x98] - 0x615e);
        } while (0x7e24 < *(short *)((longlong)unaff_RBP + 0x17e));
        unaff_RBP[0x60] = unaff_RBP[0x5b] - 6;
        *(longlong *)(unaff_RBP + 0x70) = *(longlong *)(unaff_RBP + 0x52) + 0x4695;
        goto code_r0x000180129018;
      }
      if (*(short *)((longlong)unaff_RBP + 0x17e) < 0x70c9) {
        **(longlong **)(unaff_RBP + 0x3e) = *(longlong *)(unaff_RBP + 0x40) + 0x2011;
        unaff_RBP[0x36] = 0x9eb07e3b;
        unaff_RBP[0x37] = 0xe683be4;
        *(undefined **)(auStackX_8 + lVar7 + lVar6 + -8) = &UNK_1801293cd;
        lVar8 = FUN_180746640(0x10);
        *(undefined1 **)(unaff_RBP + 0x9c) = &stack0x0000730b + ((lVar7 + lVar6) - lVar8);
        unaff_RBP[0x60] = unaff_RBP[0x5b] - 2;
        goto code_r0x000180129018;
      }
      unaff_RBP[0x60] = unaff_RBP[0x5b] - 2;
      *(longlong *)(unaff_RBP + 0x56) = *(longlong *)(unaff_RBP + 0x92) + -0x6b33;
      if (0x577 < *(short *)((longlong)unaff_RBP + 0x17e)) {
        lVar8 = *(longlong *)(unaff_RBP + 0x8e);
        uVar9 = *(undefined8 *)(unaff_RBP + 0x56);
        unaff_RBP[0x55] = unaff_RBP[100] - 0x6fe5;
        uVar13 = unaff_RBP[0x55];
        *(undefined **)((longlong)apuStack_20 + lVar7 + lVar6) = &UNK_1801290ab;
        uVar13 = FUN_1800145fc(uVar9,lVar8 + -0x1933,uVar13);
        unaff_RBP[0x54] = uVar13;
        goto code_r0x000180129018;
      }
      unaff_RBP[0x60] = unaff_RBP[0x5b] + 9;
      *(short *)((longlong)unaff_RBP + 0x17e) = *(short *)((longlong)unaff_RBP + 0x17e) + 0x538;
      *(uint **)(unaff_RBP + 0x28) = unaff_RBP + 0x8c;
      if (*(short *)((longlong)unaff_RBP + 0x17e) < 0x6252) {
        uVar9 = *(undefined8 *)(**(longlong **)(unaff_RBP + 0x28) + -0x7ea3);
        *(undefined **)((longlong)apuStack_20 + lVar7 + lVar6) = &UNK_1801294f0;
        iVar5 = func_0x000180014760(uVar9);
        unaff_RBP[0x98] = -(-0x615e - iVar5);
        goto code_r0x000180129018;
      }
      do {
        *(undefined8 *)(unaff_RBP + 0x50) = *(undefined8 *)(unaff_RBP + 0xa2);
        *(longlong *)(unaff_RBP + 0x4e) = *(longlong *)(unaff_RBP + 0x9c) + -0x7303;
      } while (*(short *)((longlong)unaff_RBP + 0x17e) < 0x1789);
      unaff_RBP[0x60] = unaff_RBP[0x5b] - 5;
      uVar9 = **(undefined8 **)(unaff_RBP + 0x4e);
      uVar2 = *(undefined8 *)(*(longlong *)(unaff_RBP + 0x50) + -0x4b2c);
      *(uint **)(unaff_RBP + 0x4c) = unaff_RBP + 0x74;
      *(undefined8 *)(unaff_RBP + 0x4a) = uVar2;
      *(undefined8 *)(unaff_RBP + 0x48) = uVar9;
      if (0x6599 < *(short *)((longlong)unaff_RBP + 0x17e)) {
        **(longlong **)(unaff_RBP + 0x4c) = *(longlong *)(unaff_RBP + 0x4a) + 0x5ea8;
        *(longlong *)(unaff_RBP + 0x88) = -(-0x2e12 - *(longlong *)(unaff_RBP + 0x48));
        goto code_r0x000180129018;
      }
    }
    *(short *)((longlong)unaff_RBP + 0x17e) = *(short *)((longlong)unaff_RBP + 0x17e) + 0x1c62;
    *(uint **)(unaff_RBP + -0x12) = unaff_RBP + 100;
    puVar16 = puVar17;
    if (*(short *)((longlong)unaff_RBP + 0x17e) < 0x7c97) {
      lVar6 = *(longlong *)(*(longlong *)(unaff_RBP + -0x12) + 0x100);
      unaff_RBP[0x60] = unaff_RBP[0x5b] - 4;
      *(longlong *)(unaff_RBP + -0x14) = *(longlong *)(unaff_RBP + 0x9c) + -0x7303;
      *(undefined **)(puVar17 + -0x28) = &UNK_180129ecd;
      uVar9 = func_0x000180014748(lVar6 + -0x7ff1);
      **(undefined8 **)(unaff_RBP + -0x14) = uVar9;
    }
    else {
      do {
        unaff_RBP[0x60] = unaff_RBP[0x5b] - 1;
        *(longlong *)(unaff_RBP + -10) = *(longlong *)(unaff_RBP + 0x9c) + -0x7303;
        *(longlong *)(unaff_RBP + -0xc) = *(longlong *)(unaff_RBP + 0xa2) + -0x4b2c;
        if (*(short *)((longlong)unaff_RBP + 0x17e) < 0x68c1) {
          plVar3 = *(longlong **)(unaff_RBP + -10);
          **(longlong **)(unaff_RBP + -0xc) = *plVar3;
          *(longlong *)(unaff_RBP + 0xaa) = *plVar3 + 0x7552;
          goto code_r0x000180129018;
        }
code_r0x0001801298dd:
        *(uint **)(unaff_RBP + 8) = unaff_RBP + 0x86;
        if (*(short *)((longlong)unaff_RBP + 0x17e) < 0x7647) {
          lVar6 = **(longlong **)(unaff_RBP + 8);
          lVar7 = *(longlong *)(unaff_RBP + 0x90);
          unaff_RBP[-3] = unaff_RBP[0x7e] - 0x5dce;
          *(undefined **)(puVar16 + -0x28) = &UNK_180129a7e;
          uVar13 = FUN_1800145fc(lVar6 + -0x6224,lVar7 + -0x3068);
          unaff_RBP[0x60] = -(-0xf - unaff_RBP[0x5b]);
          unaff_RBP[-4] = uVar13;
          goto code_r0x000180129018;
        }
        *(uint **)(unaff_RBP + 0x14) = unaff_RBP + 100;
      } while (*(short *)((longlong)unaff_RBP + 0x17e) < 0x1a);
      lVar6 = *(longlong *)(*(longlong *)(*(longlong *)(unaff_RBP + 0x14) + 0x120) + -0x2011);
      unaff_RBP[0x60] = unaff_RBP[0x5b] + 0x11;
      *(longlong *)(unaff_RBP + 0x92) = lVar6 + 0x6b43;
    }
  }
code_r0x000180129018:
  do {
    uVar11 = (ulonglong)unaff_RBP[0x60];
    *(ulonglong *)(unaff_RBP + 0x5c) = uVar11;
    unaff_RBP[0x5b] = unaff_RBP[0x60];
    *(ulonglong *)(unaff_RBP + 0x58) = uVar11 - 0x18;
  } while (0x17 < uVar11 && uVar11 - 0x18 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180129058. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18012a324 + *(int *)(&UNK_18012a324 + *(longlong *)(unaff_RBP + 0x5c) * 4)))
            (*(longlong *)(unaff_RBP + 0x5c),
             &UNK_18012a324 + *(int *)(&UNK_18012a324 + *(longlong *)(unaff_RBP + 0x5c) * 4));
  return;
code_r0x000180129464:
  do {
    puVar15 = puVar4;
    *(undefined2 *)((longlong)unaff_RBP + 0xc6) = 0x783c;
    *(uint **)(unaff_RBP + 0x2e) = unaff_RBP + 100;
    *(undefined **)(puVar15 + -8) = &UNK_18012948d;
    lVar6 = FUN_180746640(unaff_RBP + 100,0x10,0x10);
    lVar6 = -lVar6;
    *(longlong *)(unaff_RBP + 0x2c) = (longlong)puVar15 + lVar6;
    *(undefined8 *)(unaff_RBP + 0x2a) = *(undefined8 *)(unaff_RBP + 0x2e);
    puVar4 = puVar15 + lVar6;
  } while (*(short *)((longlong)unaff_RBP + 0xc6) <= *(short *)((longlong)unaff_RBP + 0x17e));
  *(longlong *)(*(longlong *)(unaff_RBP + 0x2a) + 0xf8) = *(longlong *)(unaff_RBP + 0x2c) + 0x4b2c;
  unaff_RBP[-0x1a] = 0;
  unaff_RBP[-0x19] = 0;
  *(undefined **)(puVar15 + lVar6 + -8) = &UNK_18012a104;
  lVar7 = FUN_180746640();
  unaff_RBP[0x60] = unaff_RBP[0x5b] + 7;
  *(undefined1 **)(unaff_RBP + 0x8c) =
       puVar15 + ((lVar6 - lVar7) - (*(longlong *)(unaff_RBP + -0x1a) + -0x7ea3));
  goto code_r0x000180129018;
}

