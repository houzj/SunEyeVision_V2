
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x00018016aeef) overlaps instruction at (ram,0x00018016aeee)
    */
/* WARNING: Heritage AFTER dead removal. Example location: r0x00000581 : 0x00018016e7c5 */
/* WARNING: Restarted to delay deadcode elimination for space: ram */

undefined4 FUN_18016ace0(longlong param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4)

{
  undefined8 uVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 *puVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  undefined1 *puVar9;
  undefined1 *puVar10;
  undefined1 *puVar11;
  undefined1 *puVar12;
  short sVar13;
  short sVar14;
  byte bVar15;
  undefined1 *puVar16;
  char cVar17;
  uint uVar18;
  undefined4 uVar19;
  int iVar20;
  char *pcVar21;
  int *piVar22;
  longlong lVar23;
  longlong lVar24;
  undefined4 *puVar25;
  longlong *plVar26;
  undefined8 *puVar27;
  longlong *plVar28;
  undefined1 *puVar29;
  undefined1 *puVar30;
  undefined1 *puVar31;
  ulonglong unaff_RBP;
  ulonglong unaff_RSI;
  longlong unaff_RDI;
  undefined4 *puVar32;
  short sVar33;
  longlong in_R10;
  ulonglong uVar34;
  longlong in_R11;
  undefined8 unaff_R12;
  longlong unaff_R13;
  longlong lVar35;
  undefined8 unaff_R14;
  undefined8 unaff_R15;
  bool bVar36;
  longlong lStack_30;
  char *pcStack_28;
  
  func_0x000180182ba9();
  lVar35 = unaff_R13 + 0x115e;
  pcVar21 = (char *)func_0x00018016add9();
  if (in_R10 != *(longlong *)(in_R11 + 0x1b)) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  uVar34 = -*(longlong *)(in_R11 + 0x1b);
  pcStack_28 = pcVar21;
  plVar26 = &lStack_30;
  lStack_30 = lVar35;
  if ((unaff_RBP & 0x3376) != 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  do {
    auVar2._8_8_ = 0;
    auVar2._0_8_ = pcVar21;
    auVar4._8_8_ = 0;
    auVar4._0_8_ = unaff_RSI;
    lVar35 = lVar35 + 0x2bfe;
    plVar26[-1] = unaff_R15;
    if (lVar35 == 0) {
      bVar36 = unaff_RSI == *(ulonglong *)(unaff_RDI + 0x17);
      param_4 = plVar26[-1];
                    /* WARNING: Call to offcut address within same function */
      plVar26[-1] = (longlong)&UNK_18016ad4c;
      piVar22 = (int *)func_0x00018016af2c();
      if (!bVar36) goto code_r0x00018016ad63;
      param_1 = *plVar26;
      plVar26 = plVar26 + 1;
    }
    else {
      *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + SUB168(auVar2 * auVar4,0);
      piVar22 = (int *)(unaff_RSI & 0xffffffff);
      unaff_RSI = (ulonglong)SUB164(auVar2 * auVar4,0);
      plVar26 = plVar26 + -1;
code_r0x00018016ad63:
      puVar27 = (undefined8 *)((longlong)plVar26 + -8);
      plVar26 = (longlong *)((longlong)plVar26 + -8);
      *puVar27 = piVar22;
      *(char *)piVar22 = (char)*piVar22 + (char)piVar22;
    }
    *(longlong *)(param_1 + 0x11) = (longlong)(*(longlong *)(param_1 + 0x11) + (longlong)piVar22);
    LOCK();
    uVar1 = *(undefined8 *)(param_4 + 0x19);
    *(undefined8 *)(param_4 + 0x19) = param_3;
    UNLOCK();
    uRam0000000000000015 = SUB81(plVar26 + 1,0);
    sRam0000000000000016 = (short)((ulonglong)(plVar26 + 1) >> 8);
    uRam0000000000000018 = (undefined5)((ulonglong)(plVar26 + 1) >> 0x18);
    param_4 = plVar26[1];
    bVar36 = uVar34 < *(ulonglong *)(in_R11 + 0x1b);
    uVar34 = uVar34 - *(ulonglong *)(in_R11 + 0x1b);
    uVar18 = ((int)piVar22 - *piVar22) - (uint)bVar36;
    pcVar21 = (char *)CONCAT44(0,uVar18);
    cVar17 = (char)uVar18;
    *pcVar21 = *pcVar21 + cVar17;
    param_1 = 0x4c91;
    plVar26[1] = unaff_R14;
    *plVar26 = unaff_R12;
    param_4 = param_4 | 0x351a;
    if (param_4 == 0) break;
    *pcVar21 = *pcVar21 + cVar17;
    param_3 = uVar1;
  } while( true );
  plVar26[-1] = unaff_R14;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = pcVar21;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = unaff_RSI;
  uVar34 = SUB168(auVar3 * auVar5,0);
  bVar36 = CARRY8(uRam0000000000004ca2,uVar34);
  uRam0000000000004ca2 = uRam0000000000004ca2 + uVar34;
  if (uRam0000000000004ca2 != 0) {
    *plVar26 = lVar35;
    uRam0000000000000015 = SUB81(plVar26,0);
    sRam0000000000000016 = (short)((ulonglong)plVar26 >> 8);
    uRam0000000000000018 = (undefined5)((ulonglong)plVar26 >> 0x18);
    plVar26[-1] = unaff_R15;
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  plVar26[-1] = unaff_RSI;
  plVar26[-2] = unaff_R12;
  plVar28 = plVar26 + -3;
  plVar26[-3] = lVar35;
  cRam0000000048c8a3f3 = cRam0000000048c8a3f3 + '2';
  uRam0000000000000500 = 0x1a32;
  uRam0000000000004ca2 = 0;
  uRam00000000000004fc = (SUB164(auVar3 * auVar5,0) + -0x49000000) - (uint)bVar36;
  do {
    lRam00000000000004f0 = uRam0000000000000500 - 0x77;
    bVar15 = bRam000000000000075c;
    if (0x76 < uRam0000000000000500 && lRam00000000000004f0 != 0) goto code_r0x00018016aee9;
    puVar30 = (undefined1 *)plVar28;
    puVar31 = (undefined1 *)plVar28;
    puVar6 = puRam0000000000000060;
    uVar1 = uRam00000000000000f8;
    uVar7 = uRam0000000000000130;
    puVar8 = puRam00000000000001a8;
    puVar9 = puRam0000000000000208;
    puVar10 = puRam00000000000002e8;
    puVar11 = puRam0000000000000360;
    puVar12 = puRam00000000000004b8;
    sVar13 = sRam0000000000000534;
    sVar14 = sRam0000000000000536;
    sVar33 = sRam000000000000057e;
    puVar16 = puRamffffffffffffffd0;
    switch(&UNK_18016f0c0 + *(int *)(&UNK_18016f0c0 + uRam0000000000000500 * 4)) {
    case (undefined *)0x18016b072:
code_r0x00018016b072:
      goto code_r0x00018016c044;
    case (undefined *)0x18016b112:
code_r0x00018016b112:
      if (sRam0000000000000552 < 0x5f5b) goto code_r0x00018016ca49;
      sRam0000000000000552 = sRam0000000000000552 + 0x584b;
      uRam0000000000000490 = 0x75c;
      if (0x6ee < sRam0000000000000552) goto code_r0x00018016bbb0;
      bVar15 = bRam000000000000075c;
      if ((bRam000000000000075c & 1) == 0) {
        sRam000000000000054a = 0x5a23;
        uRam0000000000000570 = 0x74;
      }
      else {
        uRam0000000000000570 = 0x32;
        sRam000000000000055e = 0x170f;
      }
      break;
    case (undefined *)0x18016b1f8:
code_r0x00018016b1f8:
      lRam0000000000000478 = (longlong)*(int *)(puRam0000000000000688 + -0x75d6);
      uRam0000000000000480 = 0x580;
      if (0x1bdc < sRam0000000000000562) goto code_r0x00018016c1fe;
      lRam00000000000005b8 = lRam0000000000000478 + 0xffc;
      uRam0000000000000570 = uRam00000000000004fc - 5;
      break;
    case (undefined *)0x18016b2c2:
code_r0x00018016b2c2:
      uRam0000000000000570 = uRam00000000000004fc - 0x3f;
      puRam0000000000000460 = (undefined4 *)(puRam0000000000000728 + -0x1add);
      if (0x30a7 < sRam000000000000057e) goto code_r0x00018016df32;
      *puRam0000000000000460 = 0;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016b30f:
code_r0x00018016b30f:
      iRam000000000000045c = iRam0000000000000658;
      if (0x39cf < sRam000000000000057e) goto code_r0x00018016cd8e;
      *(int *)(lRam0000000000000698 + -0x475c) = iRam0000000000000658 + -0x5490;
      uRam0000000000000570 = uRam00000000000004fc + 0x38;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016b331:
code_r0x00018016db62:
      uRam0000000000000570 = 0x67;
      sRam000000000000054e = 0x17d9;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016b336:
code_r0x00018016b336:
      uRam0000000000000570 = uRam00000000000004fc - 0x29;
      if (sRam000000000000054a < 0x1a62) goto code_r0x00018016db7a;
      sRam000000000000054a = sRam000000000000054a + 0x5c16;
      uRam0000000000000488 = 0x580;
      if (0x4e5b < sRam000000000000054a) goto code_r0x00018016e9ca;
      bRam00000000000005f8 = *(int *)(lRam0000000000000608 + -0x359c) == 2;
      break;
    case (undefined *)0x18016b35f:
      uRam0000000000000450 = 2000;
      if (sRam000000000000055a < 0x5e6a) goto code_r0x00018016c9f7;
      lRam0000000000000250 = lRam00000000000007d0;
      sRam000000000000055a = -(-0x55e - sRam000000000000055a);
      uRam000000000000025c = uRam00000000000004fc - 0x11;
      if (0x3bee < sRam000000000000055a) goto code_r0x00018016b336;
      piRam0000000000000248 = (int *)(puRam00000000000006c8 + -0x4e53);
      *(undefined **)((longlong)plVar28 + -0x28) = &UNK_18016c121;
      uRam0000000000000570 = uRam000000000000025c;
      iVar20 = (*(code *)(lRam00000000000007d0 + -0x3baa))();
      iRam00000000000006b0 = (iVar20 - *piRam0000000000000248) + 0x2de7;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016b38a:
      lRam0000000000000448 = lRam0000000000000668 + -0x7b57;
      if (sRam000000000000056e < 0xc6a) goto code_r0x00018016dbdb;
      lRam0000000000000588 = lRam0000000000000668 + -0x225c;
      uRam0000000000000570 = uRam00000000000004fc + 1;
      break;
    case (undefined *)0x18016b3bc:
code_r0x00018016b3bc:
      sRam0000000000000530 = sRam0000000000000530 + 0x2eb3;
      uRam0000000000000440 = 0x640;
      if (0x404a < sRam0000000000000530) goto code_r0x00018016e9ca;
      uRam0000000000000570 = -(-0x54 - uRam00000000000004fc);
      _uRam0000000000000770 = -(-0x46cb - *(longlong *)(puRam0000000000000640 + -0x27cd));
      break;
    case (undefined *)0x18016b43d:
code_r0x00018016b43d:
      sRam000000000000042e = 0xfd5;
      lRam0000000000000420 = 0x580;
      *(undefined **)((longlong)plVar28 + -8) = &UNK_18016b466;
      lVar35 = FUN_180746640();
      lVar35 = -lVar35;
      puRam00000000000004b8 = (undefined1 *)((longlong)plVar28 + lVar35);
      puRam00000000000004b0 = (undefined8 *)(lRam0000000000000420 + 0x1c0);
      puVar30 = (undefined1 *)((longlong)plVar28 + lVar35);
      puVar12 = (undefined1 *)((longlong)plVar28 + lVar35);
      if (sRam000000000000057e < sRam000000000000042e) goto code_r0x00018016d4fc;
      *puRam00000000000004b0 = (undefined1 *)((longlong)plVar28 + lVar35 + 0x550a);
      lRam00000000000004a8 = 0;
      uRam00000000000004a0 = 0x10;
      *(undefined **)((longlong)plVar28 + lVar35 + -8) = &UNK_18016b0b0;
      lVar24 = FUN_180746640();
      lVar24 = -lVar24;
      puRam00000000000007d8 = (undefined1 *)((longlong)plVar28 + lVar24 + lVar35 + 0x216e);
      *(undefined **)((longlong)plVar28 + lVar24 + lVar35 + -8) = &UNK_18016b0cf;
      lVar23 = FUN_180746640();
      uRam0000000000000570 = uRam00000000000004fc + 0x18;
      puRam00000000000005f0 =
           (undefined1 *)
           ((longlong)plVar28 + ((-lVar23 + lVar24 + lVar35) - (lRam00000000000004a8 + -0x394)));
      plVar28 = (longlong *)((longlong)plVar28 + -lVar23 + lVar24 + lVar35);
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016b563:
      uRam0000000000000400 = 0x598;
      if (0x3333 < sRam0000000000000542) goto code_r0x00018016b714;
      puRam00000000000002f8 = (undefined4 *)(puRam0000000000000598 + -0x6148);
      uRam0000000000000304 = uRam00000000000004fc + 0x49;
      sRam0000000000000542 = sRam0000000000000542 + 0x6f30;
      if (0x3bbc < sRam0000000000000542) goto code_r0x00018016e035;
      uRam0000000000000570 = uRam0000000000000304;
      *puRam00000000000002f8 = 7;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016b58b:
      uRam00000000000003f8 = 0x760;
      if (0x2fdb < sRam000000000000053a) goto code_r0x00018016db7a;
      uRam0000000000000570 = uRam00000000000004fc - 0x4c;
      bRam0000000000000780 = *(int *)(puRam0000000000000760 + -0x4d1b) < 0x32;
      break;
    case (undefined *)0x18016b613:
      uRam0000000000000570 = uRam00000000000004fc - 0x11;
      lRam00000000000004d0 = lRam0000000000000668 + -0x7b57;
      if (0x16ea < sRam0000000000000530) goto code_r0x00018016e6c5;
      lRam00000000000006e0 = -(-0x5553 - lRam00000000000004d0);
      break;
    case (undefined *)0x18016b714:
code_r0x00018016b714:
      sRam000000000000052c = sRam000000000000052c + 0x4a53;
      uRam00000000000003c0 = 0x580;
      if (0xbf5 < sRam000000000000052c) goto code_r0x00018016b2c2;
      if ((bRam00000000000005a1 & 1) == 0) {
        sRam0000000000000552 = 0x7767;
        uRam0000000000000570 = 0x2b;
      }
      else {
        uRam0000000000000570 = 0x49;
        sRam0000000000000554 = 0x43af;
      }
      break;
    case (undefined *)0x18016b755:
      goto code_r0x00018016b755;
    case (undefined *)0x18016b780:
code_r0x00018016b780:
      uRam00000000000000f8 = uVar1;
      uRam00000000000003e8 = 0x63c;
      if (0x3d04 < sRam000000000000055a) goto code_r0x00018016e960;
      uRam0000000000000570 = uRam00000000000004fc - 0x12;
      puRam00000000000006f0[-0x7731] = bRam000000000000063c & 1;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016b7db:
      uRam0000000000000570 = -(-6 - uRam00000000000004fc);
      uRam00000000000003b0 = 0x718;
      if (sRam000000000000056e < 0x26ba) goto code_r0x00018016e8eb;
      iRam00000000000005b0 = *(int *)(puRam0000000000000718 + -0x58e4) + 0x226;
      break;
    case (undefined *)0x18016b8c6:
code_r0x00018016b8c6:
      uRam0000000000000570 = uRam00000000000004fc - 0xb;
      uRam0000000000000390 = 0x580;
      if (0x59d5 < sRam0000000000000566) goto code_r0x00018016e392;
      bRam00000000000007a4 = *(int *)(lRam0000000000000698 + -0x475c) == 0xb;
      break;
    case (undefined *)0x18016b9b7:
      goto code_r0x00018016b9b7;
    case (undefined *)0x18016bafc:
      goto code_r0x00018016bafc;
    case (undefined *)0x18016bb80:
      uRam0000000000000310 = 0x698;
      if (0x2c17 < sRam0000000000000530) goto code_r0x00018016dc4f;
      uRam0000000000000130 = 0x698;
      uVar7 = 0x698;
      if (0xc25 < sRam0000000000000530) goto code_r0x00018016bbb0;
      uRam00000000000001dc = uRam00000000000004fc - 0x16;
      if (0x6d10 < sRam0000000000000530) goto code_r0x00018016d9be;
      iRam0000000000000748 = *(int *)(lRam0000000000000698 + -0x475c) + 0x12da;
      uRam0000000000000130 = 0x698;
      uRam0000000000000570 = uRam00000000000001dc;
      break;
    case (undefined *)0x18016bbab:
code_r0x00018016bbab:
code_r0x00018016e9b2:
      uRam0000000000000570 = 0x21;
      uRam000000000000056a = 0x3fd0;
      break;
    case (undefined *)0x18016bbb0:
code_r0x00018016bbb0:
      uRam0000000000000130 = uVar7;
      uRam0000000000000308 = 0x61c;
      if (sRam0000000000000530 < 0x112b) goto code_r0x00018016e0a5;
      uRam00000000000000f8 = 0x61c;
      uVar1 = 0x61c;
      if (sRam0000000000000530 < 0x5ed) goto code_r0x00018016b780;
      bVar15 = bRam000000000000075c;
      if (iRam000000000000061c == 0x39a8) {
        sRam0000000000000546 = 0x24d;
        uRam0000000000000570 = 0x6b;
      }
      else {
        sRam000000000000052a = 0x40b8;
        uRam0000000000000570 = 0xf;
        uRam00000000000000f8 = 0x61c;
      }
      break;
    case (undefined *)0x18016bbf9:
code_r0x00018016bbf9:
      uRam00000000000002f0 = 0x580;
      if (sRam000000000000057e < 0x3d65) goto code_r0x00018016b30f;
      uRam0000000000000570 = -(-7 - uRam00000000000004fc);
      *(undefined **)((longlong)plVar28 + -0x28) = &UNK_18016d4c3;
      func_0x000180746610(lRam0000000000000668 + -0x7b57,0);
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016bd0a:
      goto code_r0x00018016db4a;
    case (undefined *)0x18016bd0f:
      uRam00000000000004c0 = 0x6f0;
      if (0x629c < sRam000000000000052e) goto code_r0x00018016cd2b;
      if ((puRam00000000000006f0[-0x7731] & 1) == 0) goto code_r0x00018016c91c;
      sRam0000000000000530 = 0x5935;
      uRam0000000000000570 = 0x57;
      break;
    case (undefined *)0x18016bd3a:
      goto code_r0x00018016bd3a;
    case (undefined *)0x18016bd6e:
      uRam00000000000002cc = uRam00000000000004fc + 0x31;
      if (0x8a9 < sRam000000000000057e) goto code_r0x00018016c9f7;
      uRam0000000000000570 = uRam00000000000002cc;
      *(int *)(puRam00000000000005e0 + -0x5d8a) = iRam0000000000000710 + -0x6863;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016be62:
      uRam00000000000002b0 = 0x580;
      if (0x6df0 < sRam000000000000055e) goto code_r0x00018016dfdd;
      uRam0000000000000570 = uRam00000000000004fc + 0xd;
      *(int *)(puRam0000000000000728 + -0x1add) = iRam0000000000000618 + -0x5fc9;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016bf04:
code_r0x00018016bf04:
      sRam0000000000000538 = sRam0000000000000538 + 0x1912;
      uRam0000000000000290 = 0x580;
      if (sRam0000000000000538 < 0x2c0c) goto code_r0x00018016c014;
      if ((bRam00000000000007c4 & 1) == 0) {
        sRam000000000000053a = 0x2486;
        uRam0000000000000570 = 0x4c;
      }
      else {
        uRam0000000000000570 = 0x70;
        sRam0000000000000568 = 0x150e;
      }
      break;
    case (undefined *)0x18016bf46:
      sRam0000000000000538 = sRam0000000000000538 + 0x52fa;
      uRam0000000000000288 = 0x6a0;
      if (sRam0000000000000538 < 0x4370) goto code_r0x00018016dc4f;
      bRam00000000000007c4 = *(int *)(puRam00000000000006a0 + -0x1370) == 0;
      uRam0000000000000570 = uRam00000000000004fc - 0x1a;
      break;
    case (undefined *)0x18016bf8e:
code_r0x00018016bf8e:
      if (sRam000000000000057e < 0x2aa0) goto code_r0x00018016bafc;
      sRam000000000000057e = sRam000000000000057e + 0x403d;
      uRam00000000000000e8 = 0x580;
      if (0x6033 < sRam000000000000057e) goto code_r0x00018016bbf9;
      uRam0000000000000570 = uRam00000000000004fc - 0x14;
      *(longlong *)(puRam0000000000000640 + -0x27cd) = lRam0000000000000790 + -0x524d;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016bfa4:
      goto code_r0x00018016bfa4;
    case (undefined *)0x18016c014:
code_r0x00018016c014:
      uRam00000000000003a8 = 0x698;
      if (0xa7b < sRam000000000000056e) goto code_r0x00018016b112;
      uRam0000000000000570 = uRam00000000000004fc - 99;
      iRam0000000000000738 = *(int *)(lRam0000000000000698 + -0x475c) + 0x22d9;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016c03f:
code_r0x00018016c03f:
code_r0x00018016e872:
      uRam0000000000000570 = 0x5c;
      sRam000000000000052e = 0x1296;
      break;
    case (undefined *)0x18016c154:
code_r0x00018016c154:
      uRam00000000000004c8 = 0x5d8;
      if (0x6124 < sRam000000000000056e) goto code_r0x00018016e1d6;
      piVar22 = (int *)(puRam0000000000000728 + -0x1add);
      *piVar22 = iRam00000000000005d8 + -0x2e70;
      uRam0000000000000570 = uRam00000000000004fc - 0x19;
      iRam0000000000000734 = -(-0x156b - *piVar22);
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016c17c:
      goto code_r0x00018016c17c;
    case (undefined *)0x18016c1fe:
code_r0x00018016c1fe:
      sRam000000000000057e = sVar33;
      uRam0000000000000570 = uRam00000000000004fc - 0x27;
      sRam000000000000057e = -(-0x4eb - sRam000000000000057e);
      uRam0000000000000218 = 0x680;
      if (0x7fd5 < sRam000000000000057e) goto code_r0x00018016e123;
      *(int *)(puRam00000000000006e8 + -0x3d8c) = iRam0000000000000680 + -0x75c0;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016c26f:
code_r0x00018016c26f:
      puRam0000000000000060 = puVar6;
      plVar28 = (longlong *)puVar30;
code_r0x00018016de2b:
      sRam0000000000000524 = 0x28d3;
      uRam0000000000000570 = 0x56;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016c518:
code_r0x00018016c518:
      uRam0000000000000570 = uRam00000000000004fc - 10;
      uRam00000000000001d0 = 0x6a0;
      puVar30 = (undefined1 *)plVar28;
      if (0x41fd < sRam000000000000053e) goto code_r0x00018016e336;
      *(int *)(puRam00000000000006a0 + -0x1370) = *(int *)(puRam00000000000006a0 + -0x1370) + 1;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016c55e:
code_r0x00018016c55e:
      goto code_r0x00018016c91c;
    case (undefined *)0x18016c62b:
code_r0x00018016c62b:
      do {
        uRam0000000000000268 = 0x698;
        if (0x56df < sRam000000000000057e) goto code_r0x00018016e501;
        lRam0000000000000260 = lRam0000000000000698;
      } while (0x36d6 < sRam000000000000057e);
      bRam0000000000000650 = *(int *)(lRam0000000000000698 + -0x475c) == 0;
      uRam0000000000000570 = uRam00000000000004fc - 9;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016c7c9:
      uRam00000000000001b0 = 0x670;
      if (sRam000000000000055c < 0x2ebf) goto code_r0x00018016e6ed;
      puRamffffffffffffffe8 = (undefined4 *)(lRam0000000000000670 + -0x3c17);
      if (sRam000000000000055c < 0x2614) goto code_r0x00018016e711;
      uRam0000000000000570 = uRam00000000000004fc - 0x17;
      *puRamffffffffffffffe8 = 2;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016c869:
      goto code_r0x00018016c91c;
    case (undefined *)0x18016c98c:
code_r0x00018016c98c:
      sRam0000000000000534 = sVar13;
      sRam000000000000056e = sRam000000000000056e + 0x14d0;
      puRam0000000000000188 = (undefined4 *)(puRam0000000000000798 + -0x3cc8);
      uRam0000000000000190 = 0x580;
      if (0x71ab < sRam000000000000056e) goto code_r0x00018016c17c;
      puRam0000000000000160 = (undefined8 *)(puRam00000000000007a8 + -0x5be6);
      uRam0000000000000570 = uRam00000000000004fc - 1;
      iRam000000000000016c = iRam00000000000006d0 + -0x1a81;
      if (0x1d8c < sRam000000000000056e) goto code_r0x00018016dea6;
      lRamffffffffffffff88 = lRam0000000000000588 + -0x58fb;
      puRamffffffffffffff90 = puRam0000000000000688 + -0x75d6;
      lRamffffffffffffff98 = lRam0000000000000608 + -0x359c;
      uVar19 = *puRam0000000000000188;
      uVar1 = *puRam0000000000000160;
      *(int *)((longlong)plVar28 + -0x50) = iRam00000000000005cc + -0x474e;
      *(int *)((longlong)plVar28 + -0x48) = iRam00000000000005e8 + -0x21aa;
      *(longlong *)((longlong)plVar28 + -0x40) = lRam00000000000005d0 + -0x761a;
      *(int *)((longlong)plVar28 + -0x38) = iRam0000000000000714 + -0x4232;
      *(longlong *)((longlong)plVar28 + -0x30) = lRamffffffffffffff88;
      *(undefined4 *)((longlong)plVar28 + -0x28) = 0x10;
      *(undefined1 **)((longlong)plVar28 + -0x20) = puRamffffffffffffff90;
      *(longlong *)((longlong)plVar28 + -0x18) = lRamffffffffffffff98;
      *(int *)((longlong)plVar28 + -0x10) = iRam00000000000005b0 + -0x226;
      uRamffffffffffffff84 = 0x10;
      *(undefined **)((longlong)plVar28 + -0x78) = &UNK_18016f041;
      iRam00000000000005d8 =
           FUN_180165970(uVar1,uVar19,iRam000000000000016c,iRam0000000000000738 + -0x22d9);
      iRam00000000000005d8 = iRam00000000000005d8 + 0x2e70;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016c9f7:
code_r0x00018016c9f7:
      sRam000000000000057e = -(-0x533d - sRam000000000000057e);
      uRam0000000000000180 = 0x580;
      if (sRam000000000000057e < 0x176c) goto code_r0x00018016d4fc;
      uRam0000000000000570 = uRam00000000000004fc - 8;
      *(int *)(puRam00000000000007d8 + -0x216e) = iRam0000000000000590 + -0x19ff;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016ca49:
code_r0x00018016ca49:
      sRam0000000000000530 = -(-0x6852 - sRam0000000000000530);
      if (0x13cf < sRam0000000000000530) goto code_r0x00018016f05a;
      uRam0000000000000570 = uRam00000000000004fc - 0x3c;
      iRam00000000000007c0 = *(int *)(puRam00000000000005e0 + -0x5d8a) + 0x761f;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016caec:
code_r0x00018016caec:
      uRam0000000000000170 = 0x5f0;
      if (0x71d0 < sRam0000000000000530) goto code_r0x00018016e123;
      uRam0000000000000570 = uRam00000000000004fc + 0x1e;
      iRam0000000000000634 = -(-0x4453 - *(int *)(puRam00000000000005f0 + -0x394));
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016cc0b:
      if (0x73ab < sRam000000000000057e) goto code_r0x00018016cd2b;
      if ((bRam0000000000000650 & 1) == 0) {
        sRam0000000000000534 = 0x33b8;
        uRam0000000000000570 = 0x20;
        break;
      }
      goto code_r0x00018016de2b;
    case (undefined *)0x18016cd2b:
code_r0x00018016cd2b:
      uRam00000000000003e4 = uRam00000000000004fc - 0x23;
      sVar33 = sRam000000000000057e + 0x2475;
      uRam00000000000003d8 = 0x688;
      if (0x140d < sVar33) goto code_r0x00018016c1fe;
      puRam00000000000003c8 = (undefined4 *)(puRam0000000000000688 + -0x75d6);
      puRam00000000000003d0 = (undefined4 *)(puRam00000000000006c8 + -0x4e53);
      uRam0000000000000570 = uRam00000000000003e4;
      if (0x1e1e < sVar33) goto code_r0x00018016d87f;
      sRam000000000000057e = sRam000000000000057e + -0x735c;
      uRam00000000000000c0 = 0x608;
      if (0xf26 < sRam000000000000057e) goto code_r0x00018016ec16;
      puVar25 = (undefined4 *)(lRam0000000000000608 + -0x359c);
      *puRam00000000000003c8 = 0;
      *puRam00000000000003d0 = 0;
      *puVar25 = 0;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016cd8e:
code_r0x00018016cd8e:
      uRam0000000000000570 = uRam00000000000004fc + 0x33;
      puRam00000000000001c8 = puRam0000000000000718;
      if (0x26ac < sRam000000000000055a) goto code_r0x00018016d365;
      piRam00000000000001b8 = (int *)(puRam0000000000000718 + -0x58e4);
      iRam00000000000001c4 = iRam00000000000006b0;
      puVar31 = (undefined1 *)plVar28;
      if (0x2788 < sRam000000000000055a) goto code_r0x00018016e5d3;
      bRam0000000000000700 = iRam00000000000006b0 + -0x2de7 <= *piRam00000000000001b8;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016ce61:
code_r0x00018016ce61:
      puRam00000000000004e8 = puRam00000000000006a0;
      if (0x6bbd < sRam000000000000057e) goto code_r0x00018016b3bc;
      uRam0000000000000570 = uRam00000000000004fc + 0x41;
      puRam00000000000004d8 = (undefined4 *)(puRam00000000000006a0 + -0x1370);
      uRam00000000000004e0 = 0x580;
      if (0x909 < sRam000000000000057e) goto code_r0x00018016e5d3;
      puVar32 = (undefined4 *)(puRam0000000000000760 + -0x4d1b);
      puVar25 = (undefined4 *)(lRam0000000000000670 + -0x3c17);
      *puRam00000000000004d8 = 0;
      *puVar32 = 0;
      *puVar25 = 0;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016cf28:
code_r0x00018016cf28:
code_r0x00018016db4a:
      uRam0000000000000570 = 0x2e;
      sRam000000000000056e = 0x58f7;
      break;
    case (undefined *)0x18016cf2d:
      uRam0000000000000110 = 0x580;
      if (sRam0000000000000564 < 0x27ac) goto code_r0x00018016bbab;
      uRam0000000000000570 = uRam00000000000004fc + 0x34;
      *(undefined4 *)(puRam0000000000000598 + -0x6148) =
           *(undefined4 *)(puRam0000000000000728 + -0x1add);
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016cf51:
      goto code_r0x00018016cf51;
    case (undefined *)0x18016d095:
code_r0x00018016d095:
      puRam00000000000002e8 = puVar10;
      plVar28 = (longlong *)puVar31;
code_r0x00018016c91c:
      uRam0000000000000570 = 2;
      sRam0000000000000540 = 0x1dca;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016d09a:
      goto code_r0x00018016df02;
    case (undefined *)0x18016d09f:
      uRam0000000000000468 = 0x608;
      if (0x61c8 < sRam0000000000000546) goto code_r0x00018016f0a7;
      bRam0000000000000620 = *(int *)(lRam0000000000000608 + -0x359c) == 0;
      uRam0000000000000570 = uRam00000000000004fc - 0x5b;
      break;
    case (undefined *)0x18016d0ca:
      uRam0000000000000550 = 0xcbf;
      uRam0000000000000570 = 0x5e;
      break;
    case (undefined *)0x18016d18c:
      goto code_r0x00018016d18c;
    case (undefined *)0x18016d191:
code_r0x00018016d191:
      sRam0000000000000540 = sRam0000000000000540 + 0x6bbf;
      if (0x7bc9 < sRam0000000000000540) goto code_r0x00018016f0a7;
      if ((bRam00000000000007f8 & 1) == 0) goto code_r0x00018016db62;
      sRam000000000000053c = 0x315f;
      uRam0000000000000570 = 0x62;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016d29b:
      sRam00000000000000e6 = 0x7754;
      *(undefined **)((longlong)plVar28 + -8) = &UNK_18016d2b5;
      lVar35 = FUN_180746640(0x10,0x10);
      lVar35 = -lVar35;
      puVar31 = (undefined1 *)((longlong)plVar28 + lVar35);
      puRam00000000000002e8 = (undefined1 *)((longlong)plVar28 + lVar35);
      puVar30 = (undefined1 *)((longlong)plVar28 + lVar35);
      puVar10 = (undefined1 *)((longlong)plVar28 + lVar35);
      if (sRam00000000000000e6 <= sRam000000000000057e) goto code_r0x00018016f0a7;
      uRam0000000000000470 = 0x580;
      puVar10 = (undefined1 *)((longlong)plVar28 + lVar35);
      if (sRam000000000000057e < 0x3596) goto code_r0x00018016d095;
      puRam00000000000005e0 = (undefined1 *)((longlong)plVar28 + lVar35 + 0x5d8a);
      lRam00000000000002e0 = 0;
      uRam00000000000002d8 = 0x10;
      *(undefined **)((longlong)plVar28 + lVar35 + -8) = &UNK_18016bc57;
      lVar24 = FUN_180746640();
      lVar24 = -lVar24;
      uRam0000000000000570 = uRam00000000000004fc + 0x11;
      puRam00000000000005a8 = (undefined1 *)((longlong)plVar28 + lVar24 + lVar35 + 0x49d8);
      *(undefined **)((longlong)plVar28 + lVar24 + lVar35 + -8) = &UNK_18016bc88;
      lVar23 = FUN_180746640();
      puRam00000000000006e8 =
           (undefined1 *)
           ((longlong)plVar28 + ((-lVar23 + lVar24 + lVar35) - lRam00000000000002e0) + 0x3d8c);
      plVar28 = (longlong *)((longlong)plVar28 + -lVar23 + lVar24 + lVar35);
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016d34a:
code_r0x00018016d34a:
      if (sRam000000000000053a < 0x277c) {
        uRam0000000000000040 = 0x780;
        if (0x6c30 < sRam000000000000053a) goto code_r0x00018016d9be;
        if ((bRam0000000000000780 & 1) != 0) {
          sRam0000000000000528 = 0x547c;
          uRam0000000000000570 = 0x44;
          break;
        }
        goto code_r0x00018016e9b2;
      }
    case (undefined *)0x18016e0a5:
code_r0x00018016e0a5:
      uRam00000000000003f0 = 0x580;
      if (sRam000000000000053e < 0x22d4) {
code_r0x00018016bfa4:
        sRam0000000000000530 = sRam0000000000000530 + 0x150e;
        uRam0000000000000280 = 0x580;
        if (sRam0000000000000530 < 0x72dd) {
          uRam0000000000000570 = uRam00000000000004fc - 0xb;
          lRam0000000000000720 = *(longlong *)(puRam00000000000005a8 + -0x49d8) + 0x407;
          bVar15 = bRam000000000000075c;
        }
        else {
code_r0x00018016cf51:
          sRam000000000000056e = sRam000000000000056e + 0x4134;
          uRam0000000000000108 = 0x5f0;
          if (sRam000000000000056e < 0x69ec) {
            uRam0000000000000570 = uRam00000000000004fc + 0x43;
            iRam00000000000005cc = *(int *)(puRam00000000000005f0 + -0x394) + 0x474e;
            bVar15 = bRam000000000000075c;
          }
          else {
code_r0x00018016d3a7:
            sRam000000000000052c = -(-0x6855 - sRam000000000000052c);
            if (sRam000000000000052c < 0x1484) {
              uRam0000000000000570 = uRam00000000000004fc - 4;
              bRam00000000000005a1 = *(int *)(lRam0000000000000608 + -0x359c) == 4;
              bVar15 = bRam000000000000075c;
            }
            else {
code_r0x00018016bd3a:
              sRam0000000000000546 = sRam0000000000000546 + 0x526;
              if (sRam0000000000000546 < 0x1635) {
                bVar15 = bRam000000000000075c;
                if ((bRam0000000000000620 & 1) == 0) {
                  uRam0000000000000570 = 0x28;
                  sRam000000000000056c = 0x3d02;
                }
                else {
                  uRam0000000000000570 = 0x77;
                  sRam0000000000000544 = 0x3659;
                }
              }
              else {
code_r0x00018016e6c5:
                uRam0000000000000038 = 0x718;
                if (sRam0000000000000530 < 0xa7e) {
code_r0x00018016e392:
                  uRam00000000000003a0 = 0x580;
                  if (0x7b91 < sRam000000000000057e) {
code_r0x00018016d18c:
                    puRam00000000000001a8 = puVar8;
                    goto code_r0x00018016e8b2;
                  }
                  uRam0000000000000398 = 0x7f0;
                  if (sRam000000000000057e < 0x43f1) {
                    uRam0000000000000570 = uRam00000000000004fc + 0x11;
                    *(longlong *)(puRam00000000000005a8 + -0x49d8) = lRam00000000000007f0 + -0x6bda;
                    bVar15 = bRam000000000000075c;
                  }
                  else {
code_r0x00018016e965:
                    sRamffffffffffffffb6 = 0x408c;
                    lRamffffffffffffffa8 = 0x580;
                    *(undefined **)((longlong)plVar28 + -8) = &UNK_18016e988;
                    lVar35 = FUN_180746640(0x580,0x10,0x10);
                    lVar35 = -lVar35;
                    puRamffffffffffffffd0 = (undefined1 *)((longlong)plVar28 + lVar35);
                    lRamffffffffffffffc8 = lRamffffffffffffffa8;
                    puVar30 = (undefined1 *)((longlong)plVar28 + lVar35);
                    puVar16 = (undefined1 *)((longlong)plVar28 + lVar35);
                    if (sRam000000000000057e < sRamffffffffffffffb6) {
code_r0x00018016c17c:
                      puRamffffffffffffffd0 = puVar16;
                      sRam0000000000000246 = 0x6c60;
                      lRam0000000000000238 = 0x580;
                      lRam0000000000000230 = 0;
                      *(undefined **)(puVar30 + -8) = &UNK_18016c1b0;
                      lVar35 = FUN_180746640();
                      lVar35 = -lVar35;
                      plVar28 = (longlong *)(puVar30 + lVar35);
                      puRam0000000000000220 = (undefined8 *)(lRam0000000000000238 + 0xf0);
                      puRam0000000000000228 = puVar30 + (lVar35 - (lRam0000000000000230 + -0x3c17));
                      if (sRam000000000000057e < sRam0000000000000246) {
                        *puRam0000000000000220 = puRam0000000000000228;
                        lRamffffffffffffffa0 = 0;
                        *(undefined **)(puVar30 + lVar35 + -8) = &UNK_18016ea7a;
                        lVar24 = FUN_180746640();
                        uRam0000000000000570 = uRam00000000000004fc + 0x3d;
                        puRam0000000000000728 =
                             puVar30 + ((-lVar24 + lVar35) - (lRamffffffffffffffa0 + -0x1add));
                        plVar28 = (longlong *)(puVar30 + -lVar24 + lVar35);
                        bVar15 = bRam000000000000075c;
                      }
                      else {
code_r0x00018016d365:
                        if (sRam000000000000056e < 0x3a03) {
code_r0x00018016bafc:
                          uRam0000000000000330 = 0x6d8;
                          puVar30 = (undefined1 *)plVar28;
                          if (sRam0000000000000532 < 0x4675) {
code_r0x00018016e4a7:
                            sRamfffffffffffffffe = 0x3286;
                            lRamfffffffffffffff0 = 0x580;
                            *(undefined **)(puVar30 + -8) = &UNK_18016e4ca;
                            lVar35 = FUN_180746640();
                            lVar35 = -lVar35;
                            plVar28 = (longlong *)(puVar30 + lVar35);
                            puRam0000000000000208 = puVar30 + lVar35;
                            puRam0000000000000200 = (undefined8 *)(lRamfffffffffffffff0 + 0x118);
                            puVar9 = puVar30 + lVar35;
                            if (sRam000000000000057e < sRamfffffffffffffffe) {
code_r0x00018016ee6e:
                              puRam0000000000000208 = puVar9;
                              uRam00000000000000b0 = 0x580;
                              if (sRam000000000000056c < 0x555f) {
                                bVar15 = bRam000000000000075c;
                                if ((bRam00000000000007e0 & 1) == 0) {
                                  sRam000000000000052c = 0x2e99;
                                  uRam0000000000000570 = 0x15;
                                }
                                else {
                                  uRam0000000000000570 = 0x5f;
                                  sRam0000000000000532 = 0x6def;
                                }
                              }
                              else {
code_r0x00018016d9c3:
                                do {
                                  iRam0000000000000414 = iRam000000000000076c + -0x1c00;
                                  uRam0000000000000418 = 0x718;
                                } while (sRam000000000000057e < 0x5334);
                                uRam0000000000000570 = uRam00000000000004fc - 3;
                                *(int *)(puRam0000000000000718 + -0x58e4) = iRam0000000000000414;
                                bVar15 = bRam000000000000075c;
                              }
                            }
                            else {
                              *puRam0000000000000200 = puVar30 + lVar35 + 0x475c;
                              lRam00000000000001f8 = 0;
                              uRam00000000000001f0 = 0x10;
                              *(undefined **)(puVar30 + lVar35 + -8) = &UNK_18016c2fc;
                              lVar24 = FUN_180746640();
                              lVar24 = -lVar24;
                              puRam0000000000000798 = puVar30 + lVar24 + lVar35 + 0x3cc8;
                              uRam0000000000000570 = uRam00000000000004fc + 0x23;
                              *(undefined **)(puVar30 + lVar24 + lVar35 + -8) = &UNK_18016c32d;
                              lVar23 = FUN_180746640();
                              puRam00000000000007a8 =
                                   puVar30 + ((-lVar23 + lVar24 + lVar35) - lRam00000000000001f8) +
                                             0x5be6;
                              plVar28 = (longlong *)(puVar30 + -lVar23 + lVar24 + lVar35);
                              bVar15 = bRam000000000000075c;
                            }
                          }
                          else {
                            uRam0000000000000570 = uRam00000000000004fc + 4;
                            *(int *)(puRam0000000000000728 + -0x1add) =
                                 iRam00000000000006d8 + -0x1f80;
                            bVar15 = bRam000000000000075c;
                          }
                        }
                        else {
                          lRam00000000000005d0 =
                               *(longlong *)(lRam0000000000000740 + -0x550a) + 0x761a;
                          uRam0000000000000570 = -(-0x27 - uRam00000000000004fc);
                          bVar15 = bRam000000000000075c;
                        }
                      }
                    }
                    else {
                      *(undefined1 **)(lRamffffffffffffffa8 + 0xe8) =
                           (undefined1 *)((longlong)plVar28 + lVar35 + 0x7b57);
                      lRamffffffffffffffc0 = 0;
                      uRamffffffffffffffb8 = 0x10;
                      *(undefined **)((longlong)plVar28 + lVar35 + -8) = &UNK_18016e809;
                      lVar24 = FUN_180746640();
                      lVar24 = -lVar24;
                      puRam0000000000000688 =
                           (undefined1 *)((longlong)plVar28 + lVar24 + lVar35 + 0x75d6);
                      *(undefined **)((longlong)plVar28 + lVar24 + lVar35 + -8) = &UNK_18016e825;
                      lVar23 = FUN_180746640();
                      uRam0000000000000570 = uRam00000000000004fc - 0x4d;
                      puRam00000000000006c8 =
                           (undefined1 *)
                           ((longlong)plVar28 +
                           ((-lVar23 + lVar24 + lVar35) - lRamffffffffffffffc0) + 0x4e53);
                      plVar28 = (longlong *)((longlong)plVar28 + -lVar23 + lVar24 + lVar35);
                      bVar15 = bRam000000000000075c;
                    }
                  }
                }
                else {
                  uRam0000000000000570 = uRam00000000000004fc - 0x35;
                  iRam00000000000005c8 = *(int *)(puRam0000000000000718 + -0x58e4) + 0x3449;
                  bVar15 = bRam000000000000075c;
                }
              }
            }
          }
        }
      }
      else {
        uRam0000000000000570 = uRam00000000000004fc + 6;
        uVar19 = *(undefined4 *)(puRam0000000000000760 + -0x4d1b);
        *(undefined **)((longlong)plVar28 + -0x28) = &UNK_18016b60a;
        Sleep(uVar19);
        bVar15 = bRam000000000000075c;
      }
      break;
    case (undefined *)0x18016d360:
code_r0x00018016c044:
      sRam0000000000000556 = 0xfa;
      uRam0000000000000570 = 0x43;
      break;
    case (undefined *)0x18016d365:
      goto code_r0x00018016d365;
    case (undefined *)0x18016d3a7:
      goto code_r0x00018016d3a7;
    case (undefined *)0x18016d415:
      sRam000000000000057e = -(-0x35c3 - sRam000000000000057e);
      uRam00000000000002c0 = 0x580;
      if (sRam000000000000057e < 0x295c) goto code_r0x00018016c154;
      uRam0000000000000570 = uRam00000000000004fc + 5;
      *(int *)(puRam0000000000000798 + -0x3cc8) = iRam0000000000000778 + -0x40ce;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016d4fc:
code_r0x00018016d4fc:
      puRam00000000000004b8 = puVar12;
      plVar28 = (longlong *)puVar30;
      uRam00000000000000c8 = 0x581;
      if (0x5135 < sRam0000000000000534) goto code_r0x00018016caec;
      if ((bRam0000000000000581 & 1) != 0) goto code_r0x00018016de2b;
      uRam0000000000000570 = 0x5d;
      sRam0000000000000566 = 0x4b22;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016d6b1:
      sRam000000000000054e = sRam000000000000054e + 0xef8;
      if (sRam000000000000054e < 0x1649) goto code_r0x00018016b072;
      uRam0000000000000570 = uRam00000000000004fc - 0x59;
      *(undefined4 *)(puRam0000000000000598 + -0x6148) =
           *(undefined4 *)(puRam0000000000000728 + -0x1add);
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016d87f:
code_r0x00018016d87f:
      sRam000000000000057e = sVar33;
      if (0x6e34 < sRam000000000000054a) goto code_r0x00018016ca49;
      uRam00000000000000f0 = 0x580;
      if (0x4584 < sRam000000000000054a) goto code_r0x00018016d34a;
      uRam0000000000000318 = 0x5f8;
      if (0x2b9f < sRam000000000000054a) goto code_r0x00018016eca3;
      if ((bRam00000000000005f8 & 1) == 0) {
        sRam000000000000054c = 0x63b6;
        uRam0000000000000570 = 0x59;
      }
      else {
        uRam0000000000000570 = 0x50;
        sRam0000000000000538 = 0x536;
      }
      break;
    case (undefined *)0x18016d895:
      uRam0000000000000078 = 0x7d8;
      if (sRam000000000000056e < 0x2726) goto code_r0x00018016bf8e;
      uRam0000000000000570 = uRam00000000000004fc - 0x25;
      iRam00000000000005e8 = -(-0x21aa - *(int *)(puRam00000000000007d8 + -0x216e));
      break;
    case (undefined *)0x18016d8bd:
      uRam00000000000000d0 = 0x580;
      if (0x5f20 < sRam0000000000000524) goto code_r0x00018016e7d3;
      if (iRam0000000000000614 == 0x67dc) {
        sRam0000000000000526 = 0x3505;
        uRam0000000000000570 = 0x5b;
      }
      else {
        uRam0000000000000570 = 0x55;
        sRam000000000000055c = 0x384e;
      }
      break;
    case (undefined *)0x18016d963:
      uRam0000000000000100 = 0x5c4;
      sVar14 = sRam0000000000000536 + 0x2a2d;
      if ((short)(sRam0000000000000536 + 0x2a2d) < 0x524e) goto code_r0x00018016e612;
      bRam000000000000017f = bRam00000000000005c4;
      sRam0000000000000536 = sRam0000000000000536 + 0x2ff1;
      if (sRam0000000000000536 < 0x5cbb) goto code_r0x00018016bf04;
      uRam0000000000000570 = uRam00000000000004fc + 0x36;
      puRam00000000000006f0[-0x7731] = bRam00000000000005c4 & 1;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016d9a8:
      goto code_r0x00018016d9a8;
    case (undefined *)0x18016d9be:
code_r0x00018016d9be:
code_r0x00018016df02:
      uRam0000000000000570 = 0x6d;
      sRam000000000000053e = 0x340b;
      break;
    case (undefined *)0x18016d9c3:
      goto code_r0x00018016d9c3;
    case (undefined *)0x18016db7a:
code_r0x00018016db7a:
code_r0x00018016e8b2:
      uRam0000000000000570 = 0x19;
      sRam000000000000055a = 0x7cb6;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016db7f:
      if (0x5d72 < sRam000000000000056e) goto code_r0x00018016e1d6;
      uRam00000000000001e8 = 0x6e8;
      if (0x5cb2 < sRam000000000000056e) goto code_r0x00018016b1f8;
      iRam000000000000013c = *(int *)(puRam00000000000006e8 + -0x3d8c);
      uRam0000000000000140 = uRam00000000000004fc - 0xb;
      if (sRam000000000000056e < 0x279a) goto code_r0x00018016c03f;
      iRam0000000000000714 = -(-0x4232 - iRam000000000000013c);
      uRam0000000000000570 = uRam0000000000000140;
      break;
    case (undefined *)0x18016db95:
      sRam000000000000052a = sRam000000000000052a + 0x96b;
      uRam0000000000000070 = 0x728;
      if (0x5f35 < sRam000000000000052a) goto code_r0x00018016e0a5;
      uRam0000000000000570 = uRam00000000000004fc + 8;
      bRam0000000000000580 = *(int *)(puRam0000000000000728 + -0x1add) != 0;
      break;
    case (undefined *)0x18016dbdb:
code_r0x00018016dbdb:
      sRam000000000000006e = 0x786;
      bRam000000000000006d = bRam000000000000063c;
      *(undefined **)((longlong)plVar28 + -8) = &UNK_18016dbfc;
      lVar35 = FUN_180746640();
      lVar35 = -lVar35;
      puRam0000000000000060 = (undefined1 *)((longlong)plVar28 + lVar35);
      uRam0000000000000570 = uRam00000000000004fc + 1;
      puVar30 = (undefined1 *)((longlong)plVar28 + lVar35);
      puVar6 = (undefined1 *)((longlong)plVar28 + lVar35);
      if (sRam000000000000006e <= sRam000000000000057e) goto code_r0x00018016c26f;
      puRam00000000000006f8 = (undefined1 *)((longlong)plVar28 + lVar35 + 0x45fe);
      *(byte *)((longlong)plVar28 + lVar35) = bRam000000000000006d & 1;
      lRam0000000000000048 = 0;
      *(undefined **)((longlong)plVar28 + lVar35 + -8) = &UNK_18016ddec;
      lVar24 = FUN_180746640();
      puRam00000000000006f0 =
           (undefined1 *)((longlong)plVar28 + ((-lVar24 + lVar35) - lRam0000000000000048) + 0x7731);
      plVar28 = (longlong *)((longlong)plVar28 + -lVar24 + lVar35);
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016dc39:
      if (0x77a9 < sRam0000000000000552) goto code_r0x00018016e392;
      uRam0000000000000570 = uRam00000000000004fc + 0xc;
      uRam0000000000000147 = *(int *)(lRam0000000000000608 + -0x359c) == 3;
      bRam000000000000075c = 0;
      uRam0000000000000148 = 0x75c;
      if (sRam0000000000000552 < 0x550e) goto code_r0x00018016c014;
      uRam0000000000000000 = 0x75c;
      bVar15 = (bool)uRam0000000000000147;
      if (sRam0000000000000552 < 0x6971) goto code_r0x00018016e8eb;
      break;
    case (undefined *)0x18016dc4f:
code_r0x00018016dc4f:
      sRam000000000000053c = sRam000000000000053c + 0x3e61;
      uRam00000000000002d0 = 0x728;
      if (sRam000000000000053c < 0x388e) goto code_r0x00018016c1fe;
      *(undefined4 *)(puRam0000000000000728 + -0x1add) = 9;
      uRam0000000000000570 = uRam00000000000004fc - 0x4e;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016dea6:
code_r0x00018016dea6:
      do {
        puRam0000000000000360 = puVar11;
        iRam000000000000002c = iRam0000000000000704 + -0x56e9;
        uRam0000000000000570 = uRam00000000000004fc - 0xd;
        uRam0000000000000030 = 0x580;
        if (0x246f < sRam000000000000057e) {
          *(int *)(puRam00000000000005f0 + -0x394) = iRam000000000000002c;
          bVar15 = bRam000000000000075c;
          goto code_r0x00018016aee9;
        }
code_r0x00018016b755:
        uRam00000000000003b8 = 0x760;
        puVar30 = (undefined1 *)plVar28;
        puVar11 = puRam0000000000000360;
        if (sRam0000000000000568 < 0x26ee) {
          uRam0000000000000570 = uRam00000000000004fc - 0x21;
          *(undefined4 *)(puRam0000000000000760 + -0x4d1b) = 1;
          bVar15 = bRam000000000000075c;
          goto code_r0x00018016aee9;
        }
code_r0x00018016b9b7:
        do {
          puRam0000000000000360 = puVar11;
          puVar29 = puVar30;
          sRam0000000000000376 = 0x72b9;
          lRam0000000000000368 = 0x580;
          *(undefined **)(puVar29 + -8) = &UNK_18016b9e0;
          lVar35 = FUN_180746640(0x580,0x10,0x10);
          lVar35 = -lVar35;
          plVar28 = (longlong *)(puVar29 + lVar35);
          puRam0000000000000360 = puVar29 + lVar35;
          puRam0000000000000358 = (undefined8 *)(lRam0000000000000368 + 0x88);
          puVar30 = puVar29 + lVar35;
          puVar11 = puVar29 + lVar35;
        } while (sRam0000000000000376 <= sRam000000000000057e);
        uRam0000000000000570 = uRam00000000000004fc + 7;
        puVar11 = puVar29 + lVar35;
      } while (sRam000000000000057e < 0x615);
      *puRam0000000000000358 = puVar29 + lVar35 + 0x359c;
      lRam0000000000000158 = 0;
      uRam0000000000000150 = 0x10;
      *(undefined **)(puVar29 + lVar35 + -8) = &UNK_18016cc5a;
      lVar24 = FUN_180746640();
      lVar24 = -lVar24;
      puRam00000000000006a0 = puVar29 + lVar24 + lVar35 + 0x1370;
      *(undefined **)(puVar29 + lVar24 + lVar35 + -8) = &UNK_18016cc79;
      lVar23 = FUN_180746640();
      puRam0000000000000760 =
           puVar29 + ((-lVar23 + lVar24 + lVar35) - lRam0000000000000158) + 0x4d1b;
      plVar28 = (longlong *)(puVar29 + -lVar23 + lVar24 + lVar35);
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016df32:
code_r0x00018016df32:
      uRam00000000000000b8 = 0x728;
      if (0x6d8e < sRam0000000000000544) goto code_r0x00018016c1fe;
      uRam0000000000000570 = uRam00000000000004fc - 0x46;
      *(undefined4 *)(puRam0000000000000728 + -0x1add) = 0;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016dfa9:
      sRam000000000000056c = sRam000000000000056c + 0x6575;
      if (0x6bc2 < sRam000000000000056c) goto code_r0x00018016b43d;
      uRam0000000000000570 = -(-0x18 - uRam00000000000004fc);
      bRam00000000000007e0 = *(int *)(lRam0000000000000608 + -0x359c) == 1;
      break;
    case (undefined *)0x18016dfdd:
code_r0x00018016dfdd:
      uRam0000000000000570 = uRam00000000000004fc + 0x1c;
      bRam0000000000000277 = bRam000000000000063c;
      sVar13 = sRam0000000000000534 + 0x7107;
      if (0x7ddd < (short)(sRam0000000000000534 + 0x7107)) goto code_r0x00018016c98c;
      sRam0000000000000534 = sRam0000000000000534 + -0x71ff;
      uRam0000000000000278 = 0x580;
      if (0x19ab < sRam0000000000000534) goto code_r0x00018016e8eb;
      puRam00000000000006f8[-0x45fe] = bRam000000000000063c & 1;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016e035:
code_r0x00018016e035:
      do {
        uRam0000000000000388 = 0x598;
        if (0x855 < sRam0000000000000556) goto code_r0x00018016cf28;
        puRam0000000000000380 = puRam0000000000000598;
        sRam0000000000000556 = sRam0000000000000556 + 0x2be0;
        if (sRam0000000000000556 < 0x7a69) {
          return *(undefined4 *)(puRam0000000000000598 + -0x6148);
        }
code_r0x00018016d9a8:
        if (sRam000000000000054c < 0x3174) goto code_r0x00018016c26f;
        uRam0000000000000570 = uRam00000000000004fc + 0x11;
        sRam000000000000054c = -(-0x1f94 - sRam000000000000054c);
        puRam0000000000000408 = (undefined4 *)(puRam0000000000000728 + -0x1add);
        if (0x57d3 < sRam000000000000054c) goto code_r0x00018016e960;
      } while (0x7e18 < sRam000000000000054c);
      *puRam0000000000000408 = 7;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016e123:
code_r0x00018016e123:
      sRam000000000000056e = -(-0x50ae - sRam000000000000056e);
      uRam0000000000000020 = 0x734;
      if (0x4c89 < sRam000000000000056e) goto code_r0x00018016c518;
      bVar15 = bRam000000000000075c;
      if (iRam0000000000000734 == 0x156b) {
        sRam0000000000000562 = 0x1197;
        uRam0000000000000570 = 0x65;
      }
      else {
        uRam0000000000000570 = 4;
        sRam0000000000000564 = 0x5810;
      }
      break;
    case (undefined *)0x18016e1d6:
code_r0x00018016e1d6:
      goto code_r0x00018016e8b2;
    case (undefined *)0x18016e28a:
      uRam00000000000000a8 = 0x700;
      if (0x26c7 < sRam000000000000055a) goto code_r0x00018016b8c6;
      if ((bRam0000000000000700 & 1) == 0) {
        sRam0000000000000536 = 0x254c;
        uRam0000000000000570 = 0x5a;
        break;
      }
      goto code_r0x00018016e872;
    case (undefined *)0x18016e2ed:
      sRam000000000000057e = sRam000000000000057e + 0x37a9;
      uRam0000000000000128 = 0x648;
      if (0x2626 < sRam000000000000057e) goto code_r0x00018016c55e;
      uRam0000000000000570 = uRam00000000000004fc - 0x34;
      *(longlong *)(lRam0000000000000740 + -0x550a) = lRam0000000000000648 + -0x1bee;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016e336:
code_r0x00018016e336:
      sRam0000000000000016 = 0xb2d;
      uRam0000000000000008 = 0x10;
      *(undefined **)(puVar30 + -8) = &UNK_18016e351;
      lVar35 = FUN_180746640();
      lVar35 = -lVar35;
      puRam0000000000000598 = puVar30 + lVar35 + 0x6148;
      *(undefined **)(puVar30 + lVar35 + -8) = &UNK_18016e36d;
      lVar24 = FUN_180746640();
      lVar24 = -lVar24;
      plVar28 = (longlong *)(puVar30 + lVar24 + lVar35);
      puRam00000000000001a8 = puVar30 + lVar24 + lVar35;
      puVar8 = puVar30 + lVar24 + lVar35;
      if (sRam000000000000057e < sRam0000000000000016) goto code_r0x00018016d18c;
      puRam0000000000000718 = puVar30 + lVar24 + lVar35 + 0x58e4;
      uRam00000000000001a0 = 0x5d9a51086124ce0;
      *(undefined **)(puVar30 + lVar24 + lVar35 + -8) = &UNK_18016c829;
      lVar23 = FUN_180746640(0x10);
      uRam0000000000000570 = uRam00000000000004fc - 0x4d;
      puRam0000000000000640 = puVar30 + -lVar23 + lVar24 + lVar35 + 0x27cd;
      plVar28 = (longlong *)(puVar30 + -lVar23 + lVar24 + lVar35);
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016e392:
      goto code_r0x00018016e392;
    case (undefined *)0x18016e43c:
      sRam0000000000000554 = sRam0000000000000554 + 0x6956;
      iRam000000000000011c = iRam00000000000005c0 + -0x5e98;
      uRam0000000000000120 = 0x728;
      if (0x3a54 < sRam0000000000000554) goto code_r0x00018016f0a7;
      uRam0000000000000570 = uRam00000000000004fc + 0x25;
      *(int *)(puRam0000000000000728 + -0x1add) = iRam000000000000011c;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016e4a7:
      goto code_r0x00018016e4a7;
    case (undefined *)0x18016e501:
code_r0x00018016e501:
      goto code_r0x00018016c91c;
    case (undefined *)0x18016e506:
      sRam0000000000000664 = uRam0000000000000770._4_2_ + sRam0000000000000664 + 0x7b1f;
      break;
    case (undefined *)0x18016e5d3:
code_r0x00018016e5d3:
      uRam0000000000000570 = uRam00000000000004fc - 0x25;
      uRam0000000000000498 = 0x580;
      puVar10 = puRam00000000000002e8;
      if (0x5afc < sRam0000000000000566) goto code_r0x00018016d095;
      puRam00000000000006f8[-0x45fe] = bRam00000000000007a4 & 1;
      plVar28 = (longlong *)puVar31;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016e612:
code_r0x00018016e612:
      sRam0000000000000536 = sVar14;
      uRam0000000000000570 = uRam00000000000004fc - 0x14;
      pcRam0000000000000328 = (code *)(lRam00000000000007d0 + -0x3baa);
      if (0x45b0 < sRam000000000000057e) goto code_r0x00018016e711;
      puRam0000000000000320 = (undefined4 *)(puRam00000000000006c8 + -0x4e53);
      *(undefined **)((longlong)plVar28 + -0x28) = &UNK_18016bb59;
      uVar19 = (*pcRam0000000000000328)();
      *puRam0000000000000320 = uVar19;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016e66d:
      sRam0000000000000536 = sRam0000000000000536 + 0xd96;
      piRam0000000000000210 = (int *)(puRam0000000000000718 + -0x58e4);
      if (sRam0000000000000536 < 0xdfa) goto code_r0x00018016ce61;
      bRam00000000000005c4 = iRam00000000000007b0 + -0x70e == *piRam0000000000000210;
      uRam0000000000000570 = uRam00000000000004fc - 0x57;
      break;
    case (undefined *)0x18016e6c5:
      goto code_r0x00018016e6c5;
    case (undefined *)0x18016e6ed:
code_r0x00018016e6ed:
      uRam0000000000000348 = 0x580;
      if (sRam0000000000000528 < 0x39f3) goto code_r0x00018016e5d3;
      uRam0000000000000354 = uRam00000000000004fc + 1;
      puVar30 = (undefined1 *)plVar28;
      puVar11 = puRam0000000000000360;
      if (sRam0000000000000528 < 0x4612) goto code_r0x00018016b9b7;
      piRam0000000000000338 = (int *)(puRam0000000000000760 + -0x4d1b);
      iRam0000000000000344 = *piRam0000000000000338;
      uRam0000000000000570 = uRam0000000000000354;
      if (sRam0000000000000528 < 0x4a5a) goto code_r0x00018016e8eb;
      *piRam0000000000000338 = iRam0000000000000344 + 10;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016e711:
code_r0x00018016e711:
      if (sRam000000000000057e < 0x2bf) goto code_r0x00018016bf8e;
      uRam0000000000000570 = uRam00000000000004fc - 1;
      *(longlong *)(puRam00000000000007a8 + -0x5be6) = lRam0000000000000750 + -0x5bba;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016e7d3:
code_r0x00018016e7d3:
      goto code_r0x00018016c91c;
    case (undefined *)0x18016e8ca:
      uRam0000000000000018 = 0x580;
      uRam000000000000001d = 0;
      if (0x7cca < sRam0000000000000526) goto code_r0x00018016e7d3;
      uRam0000000000000570 = uRam00000000000004fc - 0x3f;
      *(undefined4 *)(lRam0000000000000670 + -0x3c17) = 0;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016e8eb:
code_r0x00018016e8eb:
      if (0x6270 < sRam0000000000000530) goto code_r0x00018016c62b;
      lRam00000000000002b8 = lRam0000000000000670;
      if (0x2206 < sRam0000000000000530) goto code_r0x00018016ed6f;
      iRam0000000000000438 = *(int *)(lRam0000000000000670 + -0x3c17);
      uRam000000000000043c = uRam00000000000004fc - 0xb;
      uRam0000000000000430 = 0x580;
      if (0x5bf1 < sRam0000000000000530) goto code_r0x00018016e711;
      iRam00000000000005fc = -(-0x4822 - iRam0000000000000438);
      uRam0000000000000570 = uRam000000000000043c;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016e960:
code_r0x00018016e960:
      goto code_r0x00018016c91c;
    case (undefined *)0x18016e965:
      goto code_r0x00018016e965;
    case (undefined *)0x18016e9ca:
code_r0x00018016e9ca:
      puRam00000000000000a0 = (undefined4 *)(puRam0000000000000798 + -0x3cc8);
      puRam0000000000000098 = (undefined8 *)(puRam00000000000007a8 + -0x5be6);
      if (0x3160 < sRam0000000000000530) goto code_r0x00018016bf04;
      sRam0000000000000530 = sRam0000000000000530 + 0x745a;
      if (sRam0000000000000530 < 0x3d59) goto code_r0x00018016cd2b;
      sRam0000000000000530 = -(-0x5339 - sRam0000000000000530);
      iRam0000000000000198 = iRam00000000000005fc + -0x4822;
      uRam0000000000000570 = uRam00000000000004fc + 8;
      iRam000000000000019c = iRam0000000000000748 + -0x12da;
      if (0x59bb < sRam0000000000000530) goto code_r0x00018016bbb0;
      lRam0000000000000088 = lRam0000000000000608 + -0x359c;
      uVar19 = *puRam00000000000000a0;
      uVar1 = *puRam0000000000000098;
      uRam0000000000000094 = 0x10;
      *(int *)((longlong)plVar28 + -0x50) = iRam0000000000000634 + -0x4453;
      *(undefined4 *)((longlong)plVar28 + -0x48) = 0x80;
      *(longlong *)((longlong)plVar28 + -0x40) = lRam00000000000006e0 + -0x5553;
      *(undefined4 *)((longlong)plVar28 + -0x38) = 0x10;
      *(longlong *)((longlong)plVar28 + -0x30) = lRam0000000000000720 + -0x407;
      *(int *)((longlong)plVar28 + -0x28) = iRam00000000000007c0 + -0x761f;
      *(longlong *)((longlong)plVar28 + -0x20) = _uRam0000000000000770 + -0x46cb;
      *(longlong *)((longlong)plVar28 + -0x18) = lRam0000000000000088;
      *(int *)((longlong)plVar28 + -0x10) = iRam00000000000005c8 + -0x3449;
      uRam0000000000000084 = 0x80;
      *(undefined **)((longlong)plVar28 + -0x78) = &UNK_18016d843;
      iVar20 = FUN_180165970(uVar1,uVar19,iRam0000000000000198,iRam000000000000019c);
      iRam0000000000000584 = -(-0x75be - iVar20);
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016eae1:
      uRam00000000000001e0 = 0x670;
      if (0x2430 < sRam000000000000056e) goto code_r0x00018016c03f;
      uRam0000000000000570 = uRam00000000000004fc + 0x66;
      iRam00000000000006d0 = -(-0x1a81 - *(int *)(lRam0000000000000670 + -0x3c17));
      break;
    case (undefined *)0x18016ec16:
code_r0x00018016ec16:
      uRam00000000000000d8 = 0x6f8;
      if (sRam0000000000000524 < 0x1761) goto code_r0x00018016e501;
      uRam0000000000000570 = uRam00000000000004fc - 0x32;
      iRam0000000000000614 = -(-0x67db - (uint)((puRam00000000000006f8[-0x45fe] & 1) != 0));
      break;
    case (undefined *)0x18016eca3:
code_r0x00018016eca3:
      uRam0000000000000570 = uRam00000000000004fc - 0xd;
      sRam0000000000000530 = -(-0x57e2 - sRam0000000000000530);
      iRamffffffffffffffdc = iRam0000000000000584 + -0x75be;
      puRamffffffffffffffe0 = puRam0000000000000728;
      if (sRam0000000000000530 < 0x327) goto code_r0x00018016e6c5;
      piVar22 = (int *)(puRam0000000000000728 + -0x1add);
      *piVar22 = iRamffffffffffffffdc;
      iRam000000000000061c = *piVar22 + 0x39a8;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016ed28:
      goto code_r0x00018016c044;
    case (undefined *)0x18016ed6f:
code_r0x00018016ed6f:
      sRam0000000000000540 = sRam0000000000000540 + 0x3a6;
      uRam00000000000002a8 = 0x580;
      if (0x3707 < sRam0000000000000540) goto code_r0x00018016d191;
      uRam000000000000029f = *(int *)(lRam0000000000000608 + -0x359c) == 2;
      uRam00000000000002a0 = 0x580;
      if (0x5d90 < sRam0000000000000540) goto code_r0x00018016c9f7;
      uRam0000000000000570 = uRam00000000000004fc + 7;
      bVar15 = bRam000000000000075c;
      bRam00000000000007f8 = uRam000000000000029f;
      break;
    case (undefined *)0x18016edb0:
      if (0x6a7a < sRam000000000000052a) goto code_r0x00018016e336;
      if ((bRam0000000000000580 & 1) == 0) {
        uRam0000000000000548 = 0x1667;
        uRam0000000000000570 = 0x61;
      }
      else {
        uRam0000000000000570 = 0x6c;
        uRam0000000000000560 = 0x2427;
      }
      break;
    case (undefined *)0x18016ee6e:
      goto code_r0x00018016ee6e;
    case (undefined *)0x18016f05a:
code_r0x00018016f05a:
      uRam000000000000005c = uRam00000000000004fc - 0x1f;
      uRam0000000000000050 = 0x698;
      if (sRam0000000000000534 < 0x2796) goto code_r0x00018016cd8e;
      bRam0000000000000581 = *(int *)(lRam0000000000000698 + -0x475c) == 2;
      uRam0000000000000570 = uRam000000000000005c;
      bVar15 = bRam000000000000075c;
      break;
    case (undefined *)0x18016f0a7:
code_r0x00018016f0a7:
      puRam00000000000002e8 = puVar10;
      plVar28 = (longlong *)puVar30;
      if (0x4971 < sRam0000000000000562) goto code_r0x00018016cd8e;
      uRam0000000000000378 = 0x5b8;
      puVar9 = puRam0000000000000208;
      if (0x7279 < sRam0000000000000562) goto code_r0x00018016ee6e;
      bVar15 = bRam000000000000075c;
      if (lRam00000000000005b8 == 0x100c) {
        uRam0000000000000570 = 0x4d;
        uRam0000000000000558 = 0x75a2;
      }
      else {
        sRam0000000000000542 = 0x2541;
        uRam0000000000000570 = 0x1f;
      }
    }
code_r0x00018016aee9:
    bRam000000000000075c = bVar15;
    uRam0000000000000500 = (ulonglong)uRam0000000000000570;
    uRam00000000000004fc = uRam0000000000000570;
  } while( true );
}

