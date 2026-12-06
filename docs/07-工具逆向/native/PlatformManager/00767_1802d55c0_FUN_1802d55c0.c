
/* WARNING: Instruction at (ram,0x0001802d56b4) overlaps instruction at (ram,0x0001802d56b3)
    */

ulonglong FUN_1802d55c0(undefined8 *param_1,ulonglong param_2,int param_3,longlong param_4)

{
  uint *puVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined4 uVar6;
  longlong lVar7;
  undefined8 uVar8;
  longlong lVar9;
  longlong lVar10;
  undefined1 *puVar11;
  undefined1 *puVar12;
  ulonglong unaff_RBP;
  undefined8 *puVar13;
  longlong unaff_RSI;
  longlong in_R10;
  ulonglong uVar14;
  longlong in_R11;
  
  lVar7 = func_0x000180305a4b();
  puVar13 = (undefined8 *)(unaff_RBP & 0x7356);
  *(BADSPACEBASE **)((longlong)puVar13 + 0x15) = register0x00000020;
  plVar2 = (longlong *)((longlong)param_1 + 0x11);
  *plVar2 = *plVar2 + lVar7;
  if (*plVar2 != 0) {
    *(int *)(puVar13 + 0x6c) = (int)lVar7 - ((int)param_1 + param_3 + -0xc);
    *(int *)(puVar13[0x62] + 0x108) = *(int *)((longlong)puVar13 + 0x30c) - ((int)lVar7 + -0xd45);
    do {
      uVar14 = (ulonglong)*(uint *)(puVar13 + 0x6c);
      puVar13[0x69] = uVar14;
      *(uint *)((longlong)puVar13 + 0x344) = *(uint *)(puVar13 + 0x6c);
      puVar13[0x67] = uVar14 - 0x1f;
    } while (0x1e < uVar14 && uVar14 - 0x1f != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802d2248. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    uVar14 = (*(code *)(&UNK_1802d5468 + *(int *)(&UNK_1802d5468 + puVar13[0x69] * 4)))
                       (puVar13[0x69],&UNK_1802d5468 + *(int *)(&UNK_1802d5468 + puVar13[0x69] * 4))
    ;
    return uVar14;
  }
  auVar4._8_8_ = 0;
  auVar4._0_8_ = param_2;
  auVar5._8_8_ = param_2;
  auVar5._0_8_ = lVar7;
  lVar7 = SUB168(auVar5 / auVar4,0);
  uVar14 = in_R10 - *(longlong *)(in_R11 + 0x1b);
  puVar1 = (uint *)(lVar7 + -0x7d);
  *puVar1 = *puVar1 >> 1 | *puVar1 << 0x1f;
  *(byte *)(unaff_RSI + 0x44) = *(byte *)(unaff_RSI + 0x44) & SUB161(auVar5 / auVar4,1);
  puVar12 = (undefined1 *)register0x00000020;
  do {
    *(short *)((longlong)puVar13 + 0x8e) = (short)uVar14 + 0x397d;
    puVar13[0xb] = param_1;
    puVar13[10] = param_4;
    if (*(short *)((longlong)puVar13 + 0x8e) < (short)lVar7) {
      lVar7 = *(longlong *)puVar13[0xb];
      uVar8 = *(undefined8 *)puVar13[10];
      *(undefined **)(puVar12 + -0x28) = &UNK_1802d5a53;
      uVar8 = func_0x0001807466ca(uVar8,lVar7 + -0x1e7a);
      puVar13[-4] = uVar8;
code_r0x0001802d562b:
      do {
        uVar14 = (ulonglong)*(uint *)(puVar13 + 0x12);
        puVar13[0x10] = uVar14;
        *(uint *)((longlong)puVar13 + 0x7c) = *(uint *)(puVar13 + 0x12);
        puVar13[0xe] = uVar14 - 0xb;
      } while (10 < uVar14 && uVar14 - 0xb != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802d5665. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      uVar14 = (*(code *)(&UNK_1802d5d78 + *(int *)(&UNK_1802d5d78 + puVar13[0x10] * 4)))
                         (puVar13[0x10],
                          &UNK_1802d5d78 + *(int *)(&UNK_1802d5d78 + puVar13[0x10] * 4));
      return uVar14;
    }
    puVar13[9] = puVar13[0x14];
    if (*(short *)((longlong)puVar13 + 0x8e) < 0x4a42) {
      return (ulonglong)*(uint *)(puVar13[9] + -0x24c6);
    }
    *(short *)((longlong)puVar13 + 0x8e) = *(short *)((longlong)puVar13 + 0x8e) + 0x2f60;
    puVar13[7] = puVar13[0x21] + -0x3ce3;
    if (*(short *)((longlong)puVar13 + 0x8e) < 0x5ee6) {
      uVar8 = puVar13[7];
      puVar13[-2] = 0;
      *(undefined4 *)((longlong)puVar13 + -0x14) = 0;
      *(undefined **)(puVar12 + -0x28) = &UNK_1802d596b;
      func_0x000180746610(uVar8,0,0x104);
      puVar13[0x1b] = puVar13[7] - (puVar13[-2] + -0x793f);
      *(int *)(puVar13 + 0x12) =
           *(int *)((longlong)puVar13 + 0x7c) + *(int *)((longlong)puVar13 + -0x14) + -1;
      goto code_r0x0001802d562b;
    }
code_r0x0001802d5adf:
    do {
      if (*(short *)((longlong)puVar13 + 0x8e) < 0xb39) {
        lVar7 = puVar13[0x21];
        *(int *)(puVar13 + 0x12) = *(int *)((longlong)puVar13 + 0x7c) + -4;
        uVar8 = *(undefined8 *)(puVar13[0x20] + -0x5d2);
        *(undefined **)(puVar12 + -0x28) = &UNK_1802d58f5;
        uVar8 = func_0x0001807466a6(uVar8,lVar7 + -0x3ce3);
        *puVar13 = uVar8;
        goto code_r0x0001802d562b;
      }
      puVar13[0xd] = puVar13 + 0x1b;
      if (*(short *)((longlong)puVar13 + 0x8e) < 0x58fc) {
        lVar7 = *(longlong *)puVar13[0xd];
        *(short *)((longlong)puVar13 + 0x8e) = *(short *)((longlong)puVar13 + 0x8e) + 0x5b9f;
        puVar13[2] = puVar13 + 0x14;
        puVar13[-5] = lVar7 + -0x793f;
        if (0x589 < *(short *)((longlong)puVar13 + 0x8e)) {
          puVar13[4] = puVar13 + 0x23;
          if (*(short *)((longlong)puVar13 + 0x8e) < 0x49eb) {
            lVar7 = *(longlong *)puVar13[4];
            *(int *)(puVar13 + 0x12) = -(-5 - *(int *)((longlong)puVar13 + 0x7c));
            uVar8 = *(undefined8 *)(lVar7 + -0x78f0);
            uVar3 = *(undefined8 *)(puVar13[0x20] + -0x5d2);
            *(undefined **)(puVar12 + -0x28) = &UNK_1802d584e;
            uVar8 = func_0x0001807466ca(uVar3,uVar8);
            puVar13[3] = uVar8;
            goto code_r0x0001802d562b;
          }
          goto code_r0x0001802d5adf;
        }
        puVar13[1] = *(undefined8 *)puVar13[2];
        puVar11 = puVar12;
        if (*(short *)((longlong)puVar13 + 0x8e) < 0x4672) {
          *(int *)(puVar13 + 0x12) = -(-7 - *(int *)((longlong)puVar13 + 0x7c));
          uVar8 = puVar13[-5];
          puVar13[-6] = puVar13[1] + -0x24c6;
          *(undefined **)(puVar12 + -0x28) = &UNK_1802d5ab0;
          uVar6 = FUN_180002a10(uVar8,0x104);
          *(undefined4 *)puVar13[-6] = uVar6;
          goto code_r0x0001802d562b;
        }
      }
      else {
        *(undefined2 *)((longlong)puVar13 + -0x4a) = 0x5646;
        puVar13[-0xb] = puVar13 + 0x14;
        *(undefined **)(puVar12 + -8) = &UNK_1802d5c42;
        lVar7 = FUN_180746640(puVar13 + 0x14,0x10,0x10);
        lVar7 = -lVar7;
        *(short *)((longlong)puVar13 + 0x8e) = *(short *)((longlong)puVar13 + 0x8e) + 0x4d02;
        puVar13[-0xc] = (longlong)puVar12 + lVar7;
        puVar13[-0xd] = puVar13[-0xb];
        if (*(short *)((longlong)puVar13 + 0x8e) < *(short *)((longlong)puVar13 + -0x4a)) {
          *(longlong *)(puVar13[-0xd] + 0x60) = puVar13[-0xc] + 0x5d2;
          puVar13[-0xe] = 0x9c50f33c746db683;
          puVar13[-0xf] = 0x10;
          *(undefined **)(puVar12 + lVar7 + -8) = &UNK_1802d5cc5;
          lVar9 = FUN_180746640();
          lVar9 = -lVar9;
          *(int *)(puVar13 + 0x12) = *(int *)((longlong)puVar13 + 0x7c) + -3;
          puVar13[0x23] = puVar12 + lVar9 + lVar7 + 0x78f0;
          *(undefined **)(puVar12 + lVar9 + lVar7 + -8) = &UNK_1802d5cf4;
          lVar10 = FUN_180746640();
          puVar13[0x14] = puVar12 + ((lVar9 + lVar7) - lVar10) + 0x24c6;
          goto code_r0x0001802d562b;
        }
        *(undefined2 *)((longlong)puVar13 + -0x3a) = 0x43f2;
        puVar13[-9] = puVar13 + 0x14;
        *(undefined **)(puVar12 + lVar7 + -8) = &UNK_1802d5bf1;
        lVar9 = FUN_180746640(puVar13 + 0x14,0x110,0x110);
        puVar11 = puVar12 + -lVar9 + lVar7;
        puVar13[6] = puVar12 + -lVar9 + lVar7;
        puVar13[5] = puVar13[-9] + 0x68;
        if (*(short *)((longlong)puVar13 + -0x3a) <= *(short *)((longlong)puVar13 + 0x8e)) {
          *(int *)(puVar13 + 0x12) = *(int *)((longlong)puVar13 + 0x7c) + -4;
          *(longlong *)puVar13[5] = puVar13[6] + 0x3ce3;
          goto code_r0x0001802d562b;
        }
      }
      *(short *)((longlong)puVar13 + 0x8e) = *(short *)((longlong)puVar13 + 0x8e) + 0x7750;
      *(int *)(puVar13 + 0x12) = *(int *)((longlong)puVar13 + 0x7c) + -4;
      puVar13[0xc] = puVar13[0x20];
      puVar12 = puVar11;
    } while (*(short *)((longlong)puVar13 + 0x8e) < 0x52ef);
    lVar7 = 0xb53;
    param_4 = puVar13[0xc] + -0x5d2;
    param_1 = puVar13 + 0x18;
    uVar14 = (ulonglong)*(ushort *)((longlong)puVar13 + 0x8e);
  } while( true );
}

