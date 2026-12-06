
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Heritage AFTER dead removal. Example location: r0x00000250 : 0x000180286f58 */
/* WARNING: Restarted to delay deadcode elimination for space: ram */

undefined4 FUN_180286520(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  undefined8 uVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 *puVar4;
  undefined1 *puVar5;
  undefined1 *puVar6;
  short sVar7;
  undefined4 uVar8;
  longlong lVar9;
  ulonglong uVar10;
  longlong lVar11;
  longlong lVar12;
  undefined4 *puVar13;
  int *piVar14;
  longlong unaff_RBX;
  undefined **ppuVar15;
  undefined1 *puVar16;
  ulonglong unaff_RBP;
  ulonglong unaff_RSI;
  ulonglong uVar17;
  ulonglong uVar18;
  int *piVar19;
  longlong *plVar20;
  longlong unaff_R13;
  ulonglong unaff_R14;
  ulonglong uVar21;
  longlong unaff_R15;
  undefined1 uVar22;
  ulonglong uStack_28;
  undefined *puStack_20;
  
  lVar9 = func_0x000180349016(param_1,param_2);
  if (unaff_R13 == -0x3a1e) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  lVar12 = 0x7812;
  param_3 = ~param_3;
  uVar21 = unaff_R14 ^ *(ulonglong *)(unaff_R15 + 0x1f) ^ *(ulonglong *)(unaff_R15 + 0x1f);
  lRam0000000000007823 = lRam0000000000007823 + lVar9;
  uVar18 = uVar21;
  lVar9 = func_0x0001802864bb(0x7812,*(undefined8 *)(unaff_RBX + 0x13));
  *(longlong *)(lVar12 + 0x11) = *(longlong *)(lVar12 + 0x11) + lVar9;
  uVar17 = *(ulonglong *)(unaff_R15 + 0x1f);
  uVar22 = lVar12 == 1;
                    /* WARNING: Call to offcut address within same function */
  puStack_20 = &UNK_180286596;
  func_0x0001802865f6();
  puStack_20 = &UNK_18028659b;
  uVar10 = func_0x00018028649b();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar10;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = unaff_RSI;
  puStack_20 = SUB168(auVar2 * auVar3,0);
  if (!(bool)uVar22) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  *(ulonglong **)(unaff_RBP + 0x15) = &uStack_28;
  if ((unaff_RBP & 0x37f6) != 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  LOCK();
  *(ulonglong *)(uVar18 + 0x19) = param_3;
  UNLOCK();
  ppuVar15 = &puStack_20;
  uStack_28 = uVar21 ^ uVar17;
  lVar9 = CONCAT44(lRam00000000000003a0._4_4_,(undefined4)lRam00000000000003a0);
code_r0x0001802865df:
  do {
    lRam00000000000003a0._4_4_ = (undefined4)((ulonglong)lVar9 >> 0x20);
    lRam00000000000003a0._0_4_ = (undefined4)lVar9;
    uRam0000000000000208 = (ulonglong)uRam0000000000000230;
    lRam00000000000001f8 = uRam0000000000000208 - 0x36;
    uRam0000000000000204 = uRam0000000000000230;
  } while (0x35 < uRam0000000000000208 && lRam00000000000001f8 != 0);
  puVar16 = (undefined1 *)ppuVar15;
  puVar4 = puRam00000000000000a8;
  puVar5 = puRam0000000000000128;
  puVar6 = puRam0000000000000180;
  sVar7 = sRam0000000000000218;
  lRam00000000000003a0 = lVar9;
  switch(&UNK_1802884e4 + *(int *)(&UNK_1802884e4 + uRam0000000000000208 * 4)) {
  case (undefined *)0x1802866ef:
    goto code_r0x0001802866ef;
  case (undefined *)0x180286772:
code_r0x000180286772:
    if (sRam000000000000021e < 0x4aa6) {
      uRam0000000000000230 = uRam0000000000000204 + 0x1f;
      lRam00000000000003a0 = lVar9;
      *(longlong *)(puRam0000000000000368 + -0x493b) = lRam00000000000003c0 + -0x43c4;
      lVar9 = lRam00000000000003a0;
      goto code_r0x0001802865df;
    }
    break;
  case (undefined *)0x180286788:
    goto code_r0x000180286788;
  case (undefined *)0x1802867ac:
    goto code_r0x0001802867ac;
  case (undefined *)0x180286877:
code_r0x000180286877:
    sRam000000000000022a = sRam000000000000022a + 0x3dd7;
    if (0x767e < sRam000000000000022a) goto code_r0x000180286bcb;
    if ((bRam00000000000002d8 & 1) == 0) {
code_r0x0001802870f1:
      sRam0000000000000224 = 0x157e;
      uRam0000000000000230 = 0x33;
    }
    else {
      uRam0000000000000230 = 0x12;
      sRam0000000000000220 = 0x620c;
    }
    goto code_r0x0001802865df;
  case (undefined *)0x1802868ab:
    iRam00000000000001ac = iRam0000000000000330 + -0x21b5;
    puRam00000000000001b0 = puRam0000000000000270;
    if (0xa85 < sRam000000000000021e) goto code_r0x00018028839a;
    uRam0000000000000230 = uRam0000000000000230 - 0x28;
    *(int *)(puRam0000000000000270 + -0x6669) = iRam00000000000001ac;
    lVar9 = lRam00000000000003a0;
    goto code_r0x0001802865df;
  case (undefined *)0x180286abb:
    uRam0000000000000130 = 0x380;
    if (0x7522 < sRam000000000000021a) goto code_r0x000180287a81;
    lRam00000000000001e8 = lRam0000000000000380;
    if (sRam000000000000021a < 0x2179) {
code_r0x000180287c1e:
      uRam0000000000000040 = 0x2f8;
      if (sRam000000000000021e < 0x37e5) {
code_r0x00018028702c:
        do {
          uRam00000000000000c0 = 0x250;
        } while (sRam000000000000021a < 0x4b11);
        lRam0000000000000248 = *(longlong *)(puRam0000000000000250 + -0x17a2) + 0x462b;
        uRam0000000000000230 = -(-0x21 - uRam0000000000000204);
      }
      else {
        uRam0000000000000230 = uRam0000000000000230 - 0xc;
        *(int *)(puRam0000000000000340 + -0x1ed6) = iRam00000000000002f8 + -0x592a;
        lVar9 = lRam00000000000003a0;
      }
    }
    else {
      iRam00000000000003c8 = *(ushort *)(lRam0000000000000380 + -0x19e2) + 0x7a8c;
      uRam0000000000000230 = uRam0000000000000230 + 9;
    }
    goto code_r0x0001802865df;
  case (undefined *)0x180286bb5:
    goto code_r0x000180286bb5;
  case (undefined *)0x180286bcb:
code_r0x000180286bcb:
    sRam000000000000021e = -(-0x5434 - sRam000000000000021e);
    uRam0000000000000108 = 0x240;
    if (0x11c < sRam000000000000021e) goto code_r0x000180287c46;
    uRam0000000000000230 = uRam0000000000000230 + 0xf;
    *(longlong *)(puRam0000000000000360 + -0x5373) = lRam0000000000000298 + -0x67aa;
    lVar9 = lRam00000000000003a0;
    goto code_r0x0001802865df;
  case (undefined *)0x180286c1f:
    uRam0000000000000100 = 0x240;
    if (sRam0000000000000220 < 0x4e9d) {
code_r0x000180286d5f:
      uRam00000000000000d8 = 0x240;
      if (sRam0000000000000220 < 0x5ce3) {
        lRam0000000000000028 = *(longlong *)(puRam0000000000000250 + -0x17a2) + 8;
        sRam0000000000000220 = sRam0000000000000220 + 0x69f4;
        uRam0000000000000020 = 0x378;
        if (sRam0000000000000220 < 0x2a84) {
code_r0x000180286788:
          lRam00000000000001d0 = lRam00000000000003a8;
          if (sRam0000000000000214 < 0x1e4c) {
code_r0x0001802876f9:
            sRam0000000000000220 = sRam0000000000000220 + 0x1d4c;
            uRam0000000000000018 = 0x368;
            if (0x7226 < sRam0000000000000220) goto code_r0x0001802878e7;
            lRam0000000000000278 = -(-0x1541 - *(longlong *)(puRam0000000000000368 + -0x493b));
            uRam0000000000000230 = uRam0000000000000230 - 0x2e;
          }
          else {
            iRam00000000000003b0 = *(ushort *)(lRam00000000000003a8 + -0x7e78) + 0x171d;
            uRam0000000000000230 = uRam0000000000000230 + 0xc;
          }
        }
        else {
          lRam0000000000000378 = *(longlong *)(puRam0000000000000250 + -0x17a2) + 0xe2b;
          uRam0000000000000230 = uRam0000000000000230 + 5;
        }
      }
      else {
code_r0x00018028823f:
        uRamffffffffffffffb0 = 0x240;
        if (sRam000000000000022a < 0x15ec) {
code_r0x000180286bb5:
          if (sRam000000000000021e < 0x183e) goto code_r0x00018028792c;
          if ((bRam0000000000000372 & 1) != 0) goto code_r0x000180287fff;
          sRam000000000000022c = 0x2e70;
          uRam0000000000000230 = 3;
        }
        else {
          bRam00000000000002d8 = *(int *)(lRam00000000000002b0 + -30999) == 2;
          uRam0000000000000230 = uRam0000000000000230 + 0xe;
        }
      }
    }
    else {
      uRam0000000000000230 = -(-1 - uRam0000000000000230);
      iRamffffffffffffffac = iRam00000000000002c8 + -0x5502;
      puRamffffffffffffffa0 = (undefined4 *)(lRam0000000000000300 + -0x1c27);
      *(undefined **)((longlong)ppuVar15 + -0x28) = &UNK_18028813d;
      uVar8 = FUN_180503150(lRam0000000000000378 + -0xe23,lRam0000000000000278 + -0x1541,
                            iRamffffffffffffffac,lRam0000000000000280 + -0x274a);
      *puRamffffffffffffffa0 = uVar8;
      lVar9 = lRam00000000000003a0;
    }
    goto code_r0x0001802865df;
  case (undefined *)0x180286cba:
    puRam00000000000000f0 = puRam0000000000000360;
    sRam0000000000000220 = sRam0000000000000220 + 0x2a6f;
    if (0x5ecd < sRam0000000000000220) goto code_r0x00018028702c;
    lRam0000000000000280 = -(-0x274a - *(longlong *)(puRam0000000000000360 + -0x5373));
    uRam0000000000000230 = uRam0000000000000230 - 5;
    goto code_r0x0001802865df;
  case (undefined *)0x180286d5f:
    goto code_r0x000180286d5f;
  case (undefined *)0x180286f88:
    sRam00000000000000be = 0x7b70;
    lRam00000000000000b0 = 0x240;
    *(undefined **)((longlong)ppuVar15 + -8) = &UNK_180286fb1;
    lVar12 = FUN_180746640(0x240,0x10,0x10);
    lVar12 = -lVar12;
    puRam00000000000000a8 = (undefined1 *)((longlong)ppuVar15 + lVar12);
    sRam000000000000021e = sRam000000000000021e + 0x2e1c;
    lRam00000000000000a0 = lRam00000000000000b0;
    puVar16 = (undefined1 *)((longlong)ppuVar15 + lVar12);
    puVar4 = (undefined1 *)((longlong)ppuVar15 + lVar12);
    lVar9 = lRam00000000000003a0;
    if (sRam00000000000000be <= sRam000000000000021e) goto code_r0x000180287004;
    *(undefined1 **)(lRam00000000000000b0 + 0x70) =
         (undefined1 *)((longlong)ppuVar15 + lVar12 + 30999);
    lRamffffffffffffffc0 = 0;
    uRamffffffffffffffb8 = 0x10;
    *(undefined **)((longlong)ppuVar15 + lVar12 + -8) = &UNK_180287e5e;
    lVar9 = FUN_180746640();
    lVar9 = -lVar9;
    uRam0000000000000230 = uRam0000000000000204 + 0x12;
    puRam00000000000002c0 = (undefined1 *)((longlong)ppuVar15 + lVar9 + lVar12 + 0x1e3a);
    *(undefined **)((longlong)ppuVar15 + lVar9 + lVar12 + -8) = &UNK_180287e95;
    lVar11 = FUN_180746640();
    puRam0000000000000250 =
         (undefined1 *)
         ((longlong)ppuVar15 + ((-lVar11 + lVar9 + lVar12) - (lRamffffffffffffffc0 + -0x17a2)));
    ppuVar15 = (undefined **)((longlong)ppuVar15 + -lVar11 + lVar9 + lVar12);
    lVar9 = lRam00000000000003a0;
    goto code_r0x0001802865df;
  case (undefined *)0x180287004:
code_r0x000180287004:
    puRam00000000000000a8 = puVar4;
    ppuVar15 = (undefined **)puVar16;
    uRam00000000000001b8 = 0x260;
    if (0x3ac0 < sRam000000000000021c) goto code_r0x0001802866ef;
    uRam0000000000000230 = uRam0000000000000204 - 0x24;
    plVar20 = (longlong *)(puRam0000000000000250 + -0x17a2);
    lRam00000000000003a0 = lVar9;
    *plVar20 = lRam0000000000000260 + -0x7573;
    lRam00000000000003d0 = *plVar20 + 0x374;
    lVar9 = lRam00000000000003a0;
    goto code_r0x0001802865df;
  case (undefined *)0x18028702c:
    goto code_r0x00018028702c;
  case (undefined *)0x180287054:
code_r0x000180287054:
    sRam000000000000021c = sRam000000000000021c + 0x5d35;
    lRam00000000000001c0 = lRam00000000000003d0 + -0x374;
    uRam00000000000001c8 = 0x3b8;
    if (0x31c2 < sRam000000000000021c) goto code_r0x00018028702c;
    if (lRam00000000000001c0 == lRam00000000000003b8 + -0x886) {
      uRam0000000000000230 = 2;
      sRam0000000000000216 = 0x6f02;
    }
    else {
      sRam000000000000021a = 0x534e;
      uRam0000000000000230 = 0xb;
    }
    goto code_r0x0001802865df;
  case (undefined *)0x1802870c6:
    goto code_r0x0001802870c6;
  case (undefined *)0x180287109:
    uRam0000000000000090 = 0x348;
    if (0x42f8 < sRam0000000000000214) goto code_r0x000180287ef4;
    lRam00000000000003a8 = lRam0000000000000348 + 0x4c3e;
    uRam0000000000000230 = uRam0000000000000230 + 6;
    goto code_r0x0001802865df;
  case (undefined *)0x180287134:
    sRam000000000000021e = sRam000000000000021e + 0x28a3;
    uRam0000000000000088 = 0x240;
    if (sRam000000000000021e < 0x5426) goto code_r0x000180287967;
    puRam0000000000000078 = (uint *)(puRam00000000000002c0 + -0x1e3a);
    if (sRam000000000000021e < 0x419c) goto code_r0x0001802872e3;
    bRam0000000000000372 = 0x100 < *puRam0000000000000078;
    uRam0000000000000230 = uRam0000000000000230 - 0x11;
    goto code_r0x0001802865df;
  case (undefined *)0x180287175:
    goto code_r0x000180287175;
  case (undefined *)0x18028718b:
code_r0x00018028718b:
    uRam0000000000000080 = 0x3c8;
    if (sRam000000000000021a < 0x1a07) goto code_r0x0001802870c6;
    if (iRam00000000000003c8 == 0x7a8c) {
code_r0x000180287d35:
      uRam0000000000000230 = 0x29;
      sRam0000000000000218 = 0x2a71;
    }
    else {
      sRam0000000000000214 = 0xa13;
      uRam0000000000000230 = 0x35;
    }
    goto code_r0x0001802865df;
  case (undefined *)0x18028721b:
code_r0x00018028721b:
    uRam0000000000000230 = uRam0000000000000230 - 10;
    lRam0000000000000160 = lRam0000000000000248;
    if (sRam000000000000021a < 0x1009) goto code_r0x00018028754c;
    lRam0000000000000150 = lRam0000000000000248 + -0x45fb;
    uRam0000000000000158 = 0x380;
    if (sRam000000000000021a < 0x1cd1) goto code_r0x0001802873e7;
    lRam0000000000000380 = lRam0000000000000248 + -0x2c19;
    goto code_r0x0001802865df;
  case (undefined *)0x180287252:
    uRam0000000000000230 = uRam0000000000000230 - 6;
    if (sRam000000000000021e < 0x6565) {
      puVar13 = (undefined4 *)(puRam0000000000000258 + -0x7ad1);
      *(undefined4 *)(lRam0000000000000300 + -0x1c27) = 0;
      *puVar13 = 0;
      lVar9 = lRam00000000000003a0;
    }
    else {
code_r0x0001802877d8:
      sRam0000000000000016 = 0x1c7b;
      *(undefined **)((longlong)ppuVar15 + -8) = &UNK_1802877ef;
      lVar12 = FUN_180746640(0x10,0x10);
      lVar12 = -lVar12;
      puVar16 = (undefined1 *)((longlong)ppuVar15 + lVar12);
      puRam0000000000000180 = (undefined1 *)((longlong)ppuVar15 + lVar12);
      puVar6 = (undefined1 *)((longlong)ppuVar15 + lVar12);
      lVar9 = lRam00000000000003a0;
      if (sRam000000000000021e < sRam0000000000000016) {
code_r0x0001802873e7:
        puRam0000000000000180 = puVar6;
        sRam000000000000021e = sRam000000000000021e + 0x591;
        sRam0000000000000056 = 0x46fc;
        lRam0000000000000048 = 0x240;
        *(undefined **)(puVar16 + -8) = &UNK_18028741e;
        lRam00000000000003a0 = lVar9;
        lVar12 = FUN_180746640();
        lVar12 = -lVar12;
        ppuVar15 = (undefined **)(puVar16 + lVar12);
        puRam0000000000000128 = puVar16 + lVar12;
        puRam0000000000000120 = (undefined8 *)(lRam0000000000000048 + 0xc0);
        puVar5 = puVar16 + lVar12;
        lVar9 = lRam00000000000003a0;
        if (sRam000000000000021e < sRam0000000000000056) goto code_r0x00018028754c;
        uRam0000000000000230 = uRam0000000000000204 - 7;
        *puRam0000000000000120 = puVar16 + lVar12 + 0x1c27;
        lRam0000000000000118 = 0;
        uRam0000000000000110 = 0x10;
        *(undefined **)(puVar16 + lVar12 + -8) = &UNK_180286b36;
        lVar9 = FUN_180746640();
        lVar9 = -lVar9;
        puRam0000000000000258 = puVar16 + lVar9 + lVar12 + 0x7ad1;
        *(undefined **)(puVar16 + lVar9 + lVar12 + -8) = &UNK_180286b55;
        lVar11 = FUN_180746640();
        puRam0000000000000340 =
             puVar16 + ((-lVar11 + lVar9 + lVar12) - lRam0000000000000118) + 0x1ed6;
        ppuVar15 = (undefined **)(puVar16 + -lVar11 + lVar9 + lVar12);
        lVar9 = lRam00000000000003a0;
      }
      else {
        puRam0000000000000360 = (undefined1 *)((longlong)ppuVar15 + lVar12 + 0x5373);
        iRam000000000000017c = 0;
        lRam0000000000000170 = 0;
        uRam0000000000000168 = 0x10;
        *(undefined **)((longlong)ppuVar15 + lVar12 + -8) = &UNK_180286995;
        lVar9 = FUN_180746640();
        lVar9 = -lVar9;
        puRam0000000000000270 = (undefined1 *)((longlong)ppuVar15 + lVar9 + lVar12 + 0x6669);
        *(undefined **)((longlong)ppuVar15 + lVar9 + lVar12 + -8) = &UNK_1802869b4;
        lVar11 = FUN_180746640();
        puRam0000000000000368 =
             (undefined1 *)
             ((longlong)ppuVar15 + ((-lVar11 + lVar9 + lVar12) - lRam0000000000000170) + 0x493b);
        ppuVar15 = (undefined **)((longlong)ppuVar15 + -lVar11 + lVar9 + lVar12);
        uRam0000000000000230 = uRam0000000000000204 + iRam000000000000017c + -8;
        lVar9 = lRam00000000000003a0;
      }
    }
    goto code_r0x0001802865df;
  case (undefined *)0x180287283:
    goto code_r0x000180287283;
  case (undefined *)0x1802872e3:
code_r0x0001802872e3:
    uRam00000000000000c8 = 0x270;
    if (sRam0000000000000218 < 0x1808) goto code_r0x000180287523;
    iRam0000000000000358 = *(int *)(puRam0000000000000270 + -0x6669) + 0x3310;
    uRam0000000000000230 = uRam0000000000000230 + 0x16;
    goto code_r0x0001802865df;
  case (undefined *)0x18028730b:
    goto code_r0x00018028730b;
  case (undefined *)0x180287370:
    goto code_r0x000180287370;
  case (undefined *)0x1802873c6:
    goto code_r0x0001802873c6;
  case (undefined *)0x1802873e7:
    goto code_r0x0001802873e7;
  case (undefined *)0x180287523:
    goto code_r0x000180287523;
  case (undefined *)0x18028754c:
    goto code_r0x00018028754c;
  case (undefined *)0x180287613:
    if (sRam0000000000000214 < 0x1376) goto code_r0x000180287ef4;
    if (iRam00000000000003b0 == 0x171e) goto code_r0x000180287d35;
    uRam0000000000000230 = 0x24;
    sRam000000000000022e = 0x578;
    goto code_r0x0001802865df;
  case (undefined *)0x1802876f9:
    goto code_r0x0001802876f9;
  case (undefined *)0x1802877d8:
    goto code_r0x0001802877d8;
  case (undefined *)0x180287898:
    goto code_r0x000180287898;
  case (undefined *)0x1802878e7:
    goto code_r0x0001802878e7;
  case (undefined *)0x18028792c:
    goto code_r0x00018028792c;
  case (undefined *)0x180287967:
    goto code_r0x000180287967;
  case (undefined *)0x180287a81:
    goto code_r0x000180287a81;
  case (undefined *)0x180287b84:
code_r0x000180287b84:
    if (sRam0000000000000224 < 0x7176) {
      uRam0000000000000230 = uRam0000000000000230 - 0x32;
      *(undefined4 *)(lRam0000000000000300 + -0x1c27) = 0x10;
      lVar9 = lRam00000000000003a0;
    }
    else {
code_r0x000180287370:
      puRam0000000000000060 = (ushort *)(lVar9 + -0x253f);
      sRam000000000000022e = sRam000000000000022e + 0x6b75;
      if (sRam000000000000022e < 0x15f7) {
code_r0x00018028754c:
        puRam0000000000000128 = puVar5;
        sRam0000000000000218 = sRam0000000000000218 + 0x524b;
        lRam0000000000000030 = *(longlong *)(puRam0000000000000250 + -0x17a2) + 8;
        if (0x7b7a < sRam0000000000000218) {
code_r0x000180287175:
          if (sRam000000000000022c < 0x6bb7) {
            if ((bRam0000000000000240 & 1) == 0) {
              uRam0000000000000230 = 0x1e;
              sRam000000000000021c = 0x23c6;
            }
            else {
code_r0x000180287fff:
              uRam0000000000000230 = 0x34;
              sRam0000000000000222 = 0x6c2a;
            }
            goto code_r0x0001802865df;
          }
code_r0x000180287967:
          sRam0000000000000220 = sRam0000000000000220 + 0x5796;
          puRamfffffffffffffff8 = puRam0000000000000270;
          if (sRam0000000000000220 < 0x60a3) {
            iRam0000000000000010 = *(int *)(puRam0000000000000270 + -0x6669);
            uRam0000000000000008 = 0x2c8;
            if (sRam0000000000000220 < 0x25b4) {
              iRam00000000000002c8 = iRam0000000000000010 + 0x5502;
              uRam0000000000000230 = uRam0000000000000204 + 0x25;
              goto code_r0x0001802865df;
            }
code_r0x000180287523:
            uRam0000000000000230 = uRam0000000000000204 + 0x16;
            if (sRam000000000000021e < 0x7ee1) {
              lRam00000000000001a0 = lRam00000000000003b8;
              if (0x42be < sRam000000000000021e) {
                lRam00000000000003a0 = lVar9;
                *(longlong *)(puRam0000000000000250 + -0x17a2) = lRam00000000000003b8 + -0x886;
                lVar9 = lRam00000000000003a0;
                goto code_r0x0001802865df;
              }
code_r0x0001802866ef:
              uRam0000000000000230 = uRam0000000000000204 - 0xc;
              iRam00000000000001dc = iRam00000000000002a8 + -0x27ec;
              sRam000000000000021e = -(-0x7fba - sRam000000000000021e);
              lRam00000000000001e0 = lRam00000000000002b0;
              if (0x5629 < sRam000000000000021e) {
code_r0x0001802867ac:
                sVar7 = sRam0000000000000218 + 0x2c84;
                if ((short)(sRam0000000000000218 + 0x2c84) < 0x5183) {
code_r0x000180287898:
                  do {
                    while( true ) {
                      sRam0000000000000218 = sVar7;
                      sRam0000000000000218 = sRam0000000000000218 + 0x6ce4;
                      if (sRam0000000000000218 < 0x4ce5) break;
code_r0x0001802873c6:
                      puRam0000000000000058 = puRam0000000000000250;
                      sVar7 = sRam0000000000000218;
                      if (sRam000000000000022e < 0x17e3) {
                        lRam0000000000000338 =
                             *(longlong *)(puRam0000000000000250 + -0x17a2) + 0x3a1a;
                        uRam0000000000000230 = uRam0000000000000204 + 0x12;
                        goto code_r0x0001802865df;
                      }
                    }
                    piRam0000000000000198 = (int *)(puRam0000000000000340 + -0x1ed6);
                    if (0x3c7f < sRam0000000000000218) goto code_r0x000180287054;
                    iRam000000000000018c = *piRam0000000000000198;
                    uRam0000000000000190 = 0x240;
                    if (sRam0000000000000218 < 0x329b) {
                      iRam0000000000000294 = -(-0x3219 - iRam000000000000018c);
                      uRam0000000000000230 = uRam0000000000000204 + 0x19;
                      goto code_r0x0001802865df;
                    }
code_r0x0001802870c6:
                    uRam0000000000000098 = 0x360;
                    if (sRam0000000000000218 < 0xa42) goto code_r0x000180286772;
                    puRam0000000000000038 = puRam0000000000000360;
                    if (sRam0000000000000218 < 0x3e31) {
                      lRam00000000000002f0 = *(longlong *)(puRam0000000000000360 + -0x5373) + 0xb55;
                      uRam0000000000000230 = uRam0000000000000204 - 0x18;
                      goto code_r0x0001802865df;
                    }
code_r0x000180287a81:
                    uRamffffffffffffffe8 = 0x240;
                    sVar7 = sRam0000000000000218;
                  } while (0x4de0 < sRam000000000000021c);
                  uRam0000000000000230 = -(-0x12 - uRam0000000000000204);
                  uVar8 = *(undefined4 *)(puRam00000000000002c0 + -0x1e3a);
                  *(undefined **)((longlong)ppuVar15 + -0x28) = &UNK_180288374;
                  lRam00000000000003a0 = lVar9;
                  lRam0000000000000260 = FUN_180221470(uVar8);
                  lRam0000000000000260 = lRam0000000000000260 + 0x7573;
                  lVar9 = lRam00000000000003a0;
                }
                else {
                  sRam0000000000000218 = sRam0000000000000218 + 0x60b5;
                  uRam00000000000001f0 = 0x240;
                  if (0x328 < sRam0000000000000218) goto code_r0x00018028792c;
                  lRam0000000000000288 = *(longlong *)(puRam0000000000000368 + -0x493b) + 0x7547;
                  uRam0000000000000230 = uRam0000000000000204 - 0xf;
                }
                goto code_r0x0001802865df;
              }
              piVar19 = (int *)(lRam00000000000002b0 + -30999);
              iRam000000000000013c = iRam00000000000002e0 + -0x2c4c;
              uRam0000000000000148 = 0x2c0;
              piRam0000000000000140 = piVar19;
              if (sRam000000000000021e < 0x6d2e) {
                piVar14 = (int *)(puRam00000000000002c0 + -0x1e3a);
                lRam00000000000003a0 = lVar9;
                *piVar19 = iRam00000000000001dc;
                *piVar14 = iRam000000000000013c;
                iRam00000000000002f8 = *piVar19 + 0x592a;
                lVar9 = lRam00000000000003a0;
                goto code_r0x0001802865df;
              }
code_r0x00018028730b:
              sRam0000000000000218 = sRam0000000000000218 + 0xec3;
              lRam0000000000000068 = lRam0000000000000388 + -0xb86;
              uRam0000000000000070 = 0x240;
              if (0x2ab9 < sRam0000000000000218) {
                iRamffffffffffffff9c = iRam0000000000000294 + -0x3219;
                lRamffffffffffffff90 = lRam00000000000002f0 + -0xb55;
                puRamffffffffffffff88 = (undefined4 *)(lRam0000000000000300 + -0x1c27);
                uRam0000000000000230 = uRam0000000000000204 + 0x1e;
                *(longlong *)((longlong)ppuVar15 + -0x10) = lRamffffffffffffff90;
                *(undefined **)((longlong)ppuVar15 + -0x38) = &UNK_1802884d3;
                lRam00000000000003a0 = lVar9;
                uVar8 = FUN_18043ea80(lRam0000000000000068,iRamffffffffffffff9c,
                                      lRam0000000000000288 + -0x7547,iRam0000000000000358 + -0x3310)
                ;
                *puRamffffffffffffff88 = uVar8;
                lVar9 = lRam00000000000003a0;
                goto code_r0x0001802865df;
              }
code_r0x000180287283:
            }
            else {
code_r0x0001802878e7:
              sRam000000000000022c = sRam000000000000022c + 0x1d1b;
              uRam0000000000000000 = 0x2c0;
              if (0x17ca < sRam000000000000022c) {
                bRam0000000000000240 = *(int *)(puRam00000000000002c0 + -0x1e3a) == 0;
                uRam0000000000000230 = -(-0xd - uRam0000000000000204);
                goto code_r0x0001802865df;
              }
code_r0x000180287b9a:
            }
          }
          else {
code_r0x00018028792c:
          }
          uRam0000000000000230 = 0x1b;
          sRam0000000000000228 = 0x44ec;
          goto code_r0x0001802865df;
        }
        lRam0000000000000388 = *(longlong *)(puRam0000000000000250 + -0x17a2) + 0xb8e;
        uRam0000000000000230 = uRam0000000000000204 - 0x22;
      }
      else {
        iRam00000000000002e4 = *puRam0000000000000060 + 0x7074;
        uRam0000000000000230 = uRam0000000000000230 + 0xd;
      }
    }
    goto code_r0x0001802865df;
  case (undefined *)0x180287b9a:
    goto code_r0x000180287b9a;
  case (undefined *)0x180287bc6:
    uVar17 = CONCAT44((undefined4)lRam00000000000003a0,uRam000000000000039c) - 0x1bba;
    lRam0000000000000390 =
         (uVar17 & lRam0000000000000390 - 0x7f84U | uVar17 ^ lRam0000000000000390 - 0x7f84U) +
         0x4395;
    goto code_r0x0001802865df;
  case (undefined *)0x180287c1e:
    goto code_r0x000180287c1e;
  case (undefined *)0x180287c46:
code_r0x000180287c46:
    sRam0000000000000228 = sRam0000000000000228 + 0x4e6a;
    uRam00000000000000f8 = 0x240;
    if (sRam0000000000000228 < 0x1960) {
      return *(undefined4 *)(lRam0000000000000300 + -0x1c27);
    }
    goto code_r0x000180287967;
  case (undefined *)0x180287cf0:
    sRam0000000000000228 = sRam0000000000000228 + 0x35af;
    uRamffffffffffffffc8 = 0x250;
    if (sRam0000000000000228 < 0x732a) goto code_r0x000180287b84;
    uRam0000000000000230 = uRam0000000000000230 + 0x14;
    uVar1 = *(undefined8 *)(puRam0000000000000250 + -0x17a2);
    *(undefined **)((longlong)ppuVar15 + -0x28) = &UNK_1802883fa;
    FUN_1802224e0(uVar1);
    lVar9 = lRam00000000000003a0;
    goto code_r0x0001802865df;
  case (undefined *)0x180287d5f:
    goto code_r0x000180287f48;
  case (undefined *)0x180287d64:
    uRamfffffffffffffff0 = 0x240;
    if (0x2f87 < sRam000000000000022e) goto code_r0x000180287370;
    uRam0000000000000230 = uRam0000000000000230 - 0x2e;
    lVar9 = lRam0000000000000338 + -0x14ab;
    goto code_r0x0001802865df;
  case (undefined *)0x180287d85:
    if (sRam000000000000022e < 0x3963) goto code_r0x000180286877;
    uRam00000000000000d0 = 0x240;
    if (sRam000000000000022e < 0x3380) goto code_r0x0001802873e7;
    if (iRam00000000000002e4 != 0x7076) goto code_r0x0001802870f1;
    uRam0000000000000230 = 0x1c;
    sRam000000000000022a = 0x6d7e;
    goto code_r0x0001802865df;
  case (undefined *)0x180287ef4:
code_r0x000180287ef4:
code_r0x000180288065:
    uRam0000000000000230 = 5;
    uRam0000000000000212 = 0x2101;
    goto code_r0x0001802865df;
  case (undefined *)0x180287ef9:
    goto code_r0x000180288065;
  case (undefined *)0x180288229:
    do {
      if (0x1512 < sRam0000000000000214) goto code_r0x000180286772;
      sRam0000000000000214 = sRam0000000000000214 + 0x2c0c;
      uRamffffffffffffffdc = uRam0000000000000230 - 0x21;
      uRamffffffffffffffd0 = 0x250;
    } while (0x4801 < sRam0000000000000214);
    uRamffffffffffffffe0 = 0x250;
    if (sRam0000000000000214 < 0x503a) {
      lRam0000000000000348 = *(longlong *)(puRam0000000000000250 + -0x17a2) + 0x326a;
      uRam0000000000000230 = uRamffffffffffffffdc;
      uRamffffffffffffffe0 = 0x250;
      goto code_r0x0001802865df;
    }
    break;
  case (undefined *)0x18028823f:
    goto code_r0x00018028823f;
  case (undefined *)0x180288260:
    sRam0000000000000216 = -(-0x652d - sRam0000000000000216);
    lRam00000000000000e8 = lRam0000000000000300;
    if (sRam0000000000000216 < 0x39f) {
      puRam00000000000000e0 = (undefined4 *)(lRam0000000000000300 + -0x1c27);
      if (0x50d7 < sRam0000000000000216) goto code_r0x00018028718b;
      if (0x7590 < sRam0000000000000216) goto code_r0x00018028721b;
      uRam0000000000000230 = uRam0000000000000230 + 0x1f;
      *puRam00000000000000e0 = 8;
      lVar9 = lRam00000000000003a0;
      goto code_r0x0001802865df;
    }
    break;
  case (undefined *)0x18028839a:
code_r0x00018028839a:
    if (sRam0000000000000222 < 0x44c0) goto code_r0x000180287175;
    uRam0000000000000230 = uRam0000000000000230 - 6;
    *(undefined4 *)(lRam0000000000000300 + -0x1c27) = 2;
    lVar9 = lRam00000000000003a0;
    goto code_r0x0001802865df;
  }
code_r0x000180287f48:
  uRam0000000000000230 = 0x25;
  uRam0000000000000226 = 0x2552;
  goto code_r0x0001802865df;
}

