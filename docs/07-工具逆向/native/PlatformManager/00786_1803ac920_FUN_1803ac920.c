
/* WARNING: Heritage AFTER dead removal. Example location: r0x00000480 : 0x0001803b05f9 */
/* WARNING: Restarted to delay deadcode elimination for space: ram */

ulonglong FUN_1803ac920(longlong param_1,undefined4 param_2,ulonglong param_3,ulonglong param_4)

{
  short sVar1;
  undefined8 uVar2;
  uint uVar3;
  undefined1 *puVar4;
  undefined1 *puVar5;
  undefined1 *puVar6;
  short sVar7;
  short sVar8;
  short sVar9;
  undefined4 uVar10;
  ulonglong uVar11;
  longlong lVar12;
  longlong lVar13;
  longlong lVar14;
  longlong *plVar15;
  undefined1 *puVar16;
  undefined1 *puVar17;
  undefined1 *puVar18;
  ulonglong unaff_RBP;
  longlong unaff_RSI;
  longlong unaff_RDI;
  char *pcVar19;
  undefined *apuStack_28 [3];
  
  lVar12 = func_0x0001803be04d();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar12;
  lVar12 = *(longlong *)(unaff_RDI + 0x17);
  LOCK();
  uVar11 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = ~param_3;
  UNLOCK();
  if (unaff_RSI == lVar12) {
    param_4 = param_4 | 0x269a;
    puVar16 = &stack0xfffffffffffffff0;
    lVar12 = 0x48b2;
                    /* WARNING: Call to offcut address within same function */
    apuStack_28[2] = &UNK_1803ac98a;
    sVar9 = func_0x0001803acaca();
    unaff_RBP = unaff_RBP & 0x276;
    pcVar19 = (char *)~uVar11;
    if (unaff_RBP == 0) {
code_r0x0001803acb64:
      iRam00000000000003ec = (int)pcVar19;
      lRam00000000000003f0 = lVar12;
      if (sRam000000000000043e < sVar9) goto code_r0x0001803acf52;
      sRam000000000000043e = sRam000000000000043e + 0x5815;
      plRam00000000000000e0 = (longlong *)(lVar12 + 0x338);
      if (0x4630 < sRam000000000000043e) goto code_r0x0001803b0772;
      lRam00000000000004a8 = *plRam00000000000000e0 + (longlong)iRam00000000000003ec + -0x7731;
      uRam0000000000000470 = (int)param_4 + 0x40ddd367;
code_r0x0001803ac9a2:
      do {
        uVar3 = uRam0000000000000470;
        uRam0000000000000430 = (ulonglong)uRam0000000000000470;
        lRam0000000000000420 = uRam0000000000000430 - 0x6d;
        uRam000000000000042c = uRam0000000000000470;
      } while (0x6c < uRam0000000000000430 && lRam0000000000000420 != 0);
      puVar18 = puVar16;
      puVar17 = puVar16;
      puVar4 = puRam0000000000000168;
      puVar5 = puRam0000000000000278;
      puVar6 = puRam0000000000000370;
      sVar9 = sRam0000000000000442;
      sVar1 = sRam000000000000044c;
      sVar7 = sRam000000000000045c;
      sVar8 = sRam000000000000046e;
      switch(&UNK_1803b0a78 + *(int *)(&UNK_1803b0a78 + uRam0000000000000430 * 4)) {
      case (undefined *)0x1803aca97:
        goto code_r0x0001803aca97;
      case (undefined *)0x1803acacd:
        goto code_r0x0001803acacd;
      case (undefined *)0x1803acb0e:
        goto code_r0x0001803acb0e;
      case (undefined *)0x1803acc0a:
        goto code_r0x0001803acc0a;
      case (undefined *)0x1803acc20:
        goto code_r0x0001803acc20;
      case (undefined *)0x1803acc66:
code_r0x0001803acc66:
        sRam0000000000000446 = sRam0000000000000446 + 0x3ea2;
        uRam00000000000003b8 = 0x548;
        if (0x61c7 < sRam0000000000000446) goto code_r0x0001803aeb3b;
        uRam0000000000000470 = uRam0000000000000470 - 0x2a;
        *(char *)(lRam0000000000000548 + lRam0000000000000658 + -0x68c7) =
             cRam0000000000000734 + '\a';
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803accae:
        goto code_r0x0001803accae;
      case (undefined *)0x1803accf9:
        goto code_r0x0001803accf9;
      case (undefined *)0x1803acd24:
code_r0x0001803acd24:
        uRam0000000000000390 = 0x570;
        if (sRam000000000000046c < 0x3f5e) {
          cRam0000000000000670 = (char)iRam0000000000000570 + -0x42;
          uRam0000000000000470 = uRam0000000000000470 - 99;
        }
        else {
code_r0x0001803af0ea:
          sRam0000000000000468 = sRam0000000000000468 + 0x7cb7;
          uRam0000000000000040 = 0x700;
          if (sRam0000000000000468 < 0xe8c) goto code_r0x0001803ad34b;
          iRam0000000000000494 =
               iRam00000000000006cc + *(int *)(lRam0000000000000700 + -0x4b1b) + 0xbac;
          uRam0000000000000470 = -(-0x3d - uRam0000000000000470);
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803acd4f:
        goto code_r0x0001803acd4f;
      case (undefined *)0x1803ace65:
        uRam0000000000000470 = 0x53;
        sRam000000000000046e = 0x53d1;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803aceae:
        uRam0000000000000470 = uRam0000000000000470 - 0x1e;
        iRam00000000000003cc = iRam0000000000000500 + -0xced;
        lRam00000000000003d0 = lRam0000000000000518;
        if (sRam0000000000000446 < 0x698e) {
          lRam00000000000006d0 = lRam0000000000000518 + iRam00000000000003cc + 0x314;
        }
        else {
code_r0x0001803ad926:
          uRam0000000000000228 = 0x610;
          if (sRam0000000000000466 < 0x480e) {
code_r0x0001803afbb6:
            uRamffffffffffffffc0 = 0x590;
            if (0x46da < sRam000000000000045e) goto code_r0x0001803accae;
            bRam0000000000000684 =
                 *(longlong *)(lRam0000000000000590 + -0x445c) == lRam0000000000000678 + -0x31cc;
            uRam0000000000000470 = uVar3 - 7;
          }
          else {
            iRam00000000000006b4 = *(char *)(lRam0000000000000610 + -0x4a65) + 0x60e;
            uRam0000000000000470 = uVar3 + 0x1c;
          }
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803acf4d:
        goto code_r0x0001803aeb51;
      case (undefined *)0x1803acf52:
code_r0x0001803acf52:
code_r0x0001803ad8a3:
        uRam0000000000000470 = 0x57;
        sRam0000000000000458 = 0x18d3;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803acf57:
code_r0x0001803acf57:
        uRam0000000000000470 = uRam000000000000042c + 0x42;
        uRam0000000000000340 = 0x6d0;
        puVar18 = puVar17;
        puVar6 = puRam0000000000000370;
        if (0x699b < sRam0000000000000446) goto code_r0x0001803af0c9;
        iRamffffffffffffffd8 = (int)*(char *)(lRam00000000000006d0 + -0x44ac);
        if (0x4f72 < sRam0000000000000446) goto code_r0x0001803ad951;
        uRam0000000000000248 = 0x480;
        puVar16 = puVar17;
        if (0xaae < sRam0000000000000446) {
          iRam0000000000000728 = iRamffffffffffffffd8 + 0x5938;
          goto code_r0x0001803ac9a2;
        }
        break;
      case (undefined *)0x1803acf9d:
        uRam0000000000000338 = 0x4e8;
        if (0x34e7 < sRam0000000000000446) goto code_r0x0001803aec1f;
        uRam0000000000000470 = -(-0x54 - uRam0000000000000470);
        iRam00000000000004d0 = *(int *)(puRam00000000000004e8 + -0x4102) * 2 + 0x3bb9;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803acfec:
        goto code_r0x0001803ad77a;
      case (undefined *)0x1803ad043:
code_r0x0001803ad043:
        sRam0000000000000442 = sVar9;
        sRam0000000000000464 = sRam0000000000000464 + 0x3476;
        lRam0000000000000320 = *(longlong *)(lRam0000000000000590 + -0x445c);
        if (sRam0000000000000464 < 0x12cd) goto code_r0x0001803ad604;
        uRam0000000000000470 = uRam0000000000000470 + 0xe;
        lRam0000000000000618 = lRam0000000000000320 + 0x66cd;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ad0a8:
code_r0x0001803ad0a8:
        bRam0000000000000317 = cRam00000000000006a8 + 0x59;
        uRam0000000000000318 = 0x6bc;
        if (sRam0000000000000464 < 0x65ee) {
          iRam0000000000000524 =
               0x27a4 - (-(uint)bRam0000000000000317 - (iRam00000000000006bc + -0x6d22));
          uRam0000000000000470 = uRam000000000000042c - 0x22;
          goto code_r0x0001803ac9a2;
        }
        break;
      case (undefined *)0x1803ad0e8:
        uRam0000000000000308 = 0x480;
        if (0x7209 < sRam0000000000000448) goto code_r0x0001803b01f4;
        lRam00000000000007a0 = -(-0x2df4 - *(longlong *)(puRam0000000000000638 + -0x76fb));
        uRam0000000000000470 = uRam0000000000000470 - 6;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ad124:
        uRam0000000000000300 = 0x480;
        if (0x29ce < sRam0000000000000440) goto code_r0x0001803ada31;
        uRam0000000000000470 = uRam0000000000000470 + 0x68;
        iRam00000000000006d8 = -(-0x17cf - *(char *)(lRam0000000000000768 + -0x488b));
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ad160:
        sRam0000000000000468 = -(-0x1e89 - sRam0000000000000468);
        lRam0000000000000350 = lRam00000000000004b8;
        uRam000000000000035c = uRam0000000000000470 + 0xf;
        if (sRam0000000000000468 < 0x3fac) goto code_r0x0001803ad926;
        iRam0000000000000688 = *(char *)(lRam00000000000004b8 + -0x7813) + 0xb3e;
        uRam0000000000000470 = uRam000000000000035c;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ad21d:
        goto code_r0x0001803ad21d;
      case (undefined *)0x1803ad27b:
        goto code_r0x0001803ad27b;
      case (undefined *)0x1803ad34b:
        goto code_r0x0001803ad34b;
      case (undefined *)0x1803ad578:
        goto code_r0x0001803ad578;
      case (undefined *)0x1803ad604:
code_r0x0001803ad604:
        sRam0000000000000458 = -(-0x30db - sRam0000000000000458);
        puRam0000000000000268 = puRam00000000000004e8;
        if (sRam0000000000000458 < 0x6792) {
          piRam0000000000000328 = (int *)(puRam0000000000000798 + -0x72a0);
          iRam0000000000000334 = *(int *)(puRam00000000000004e8 + -0x4102);
          if (sRam0000000000000458 < 0x3704) goto code_r0x0001803af148;
          bRam00000000000006c8 = iRam0000000000000334 != *piRam0000000000000328;
          uRam0000000000000470 = uRam0000000000000470 - 9;
        }
        else {
code_r0x0001803aeae3:
          if (sRam0000000000000440 < 0x659) {
            iRam0000000000000124 = iRam0000000000000564 + -0x293d;
            lRam0000000000000128 = lRam00000000000004a0;
            if (sRam0000000000000440 < 0x23c9) {
              lRam0000000000000188 = lRam00000000000004a0 + -0x255c;
              lRam0000000000000180 = (longlong)iRam0000000000000124;
              uRam0000000000000194 = uRam0000000000000470 - 5;
              sRam0000000000000440 = sRam0000000000000440 + 0xde4;
              if (0x71b9 < sRam0000000000000440) goto code_r0x0001803b052b;
              lRam0000000000000768 = -(-0x488b - (lRam0000000000000188 + lRam0000000000000180));
              uRam0000000000000470 = uRam0000000000000194;
            }
            else {
code_r0x0001803b062a:
              do {
                sRam000000000000045c = sVar7;
                uRamffffffffffffff90 = 0x480;
                if (0x5258 < sRam000000000000044c) goto code_r0x0001803aeb3b;
                iRamffffffffffffff8c = iRam0000000000000480;
                sVar1 = sRam000000000000044c + 0x7f9e;
                if ((short)(sRam000000000000044c + 0x7f9e) < 0x1bc4) goto code_r0x0001803ae75e;
                sRam000000000000044c = sRam000000000000044c + -0x12b7;
                lRam0000000000000058 = lRam00000000000005a8 + -0xc7c;
                lRam0000000000000050 = (longlong)(iRam0000000000000480 + -0x4de5);
                if (sRam000000000000044c < 0x2897) {
                  lRam0000000000000608 = lRam0000000000000058 + lRam0000000000000050 + 0x56bf;
                  uRam0000000000000470 = uRam0000000000000470 + 1;
                  goto code_r0x0001803ac9a2;
                }
code_r0x0001803ad967:
                sRam0000000000000442 = sRam0000000000000442 + 0xf71;
                if (0x2b25 < sRam0000000000000442) {
                  iRam0000000000000588 =
                       0x48a2 - (-*(int *)(lRam0000000000000700 + -0x4b1b) -
                                (iRam0000000000000490 + -0x49e9));
                  uRam0000000000000470 = uRam0000000000000470 - 0x34;
                  goto code_r0x0001803ac9a2;
                }
code_r0x0001803b034d:
                sRam0000000000000446 = sRam0000000000000446 + 0x10b1;
                uRam00000000000001f0 = 0x480;
                if (sRam0000000000000446 < 0x6ab2) {
                  iRam0000000000000500 =
                       iRam00000000000004d0 + *(int *)(lRam0000000000000700 + -0x4b1b) + -0x2ecc;
                  uRam0000000000000470 = uRam0000000000000470 - 0x1b;
                  goto code_r0x0001803ac9a2;
                }
code_r0x0001803adbf8:
                uRam00000000000001f8 = 0x480;
                sVar7 = sRam000000000000045c + 0x1146;
              } while (0x438b < (short)(sRam000000000000045c + 0x1146));
              uRam0000000000000198 = 0x758;
              sRam000000000000045c = sRam000000000000045c + 0x3d47;
              if (0x5d4b < sRam000000000000045c) goto code_r0x0001803af148;
              uRam0000000000000470 = uRam0000000000000470 + 0x13;
              *(undefined4 *)(puRam0000000000000758 + -0x4439) = 1;
            }
          }
          else {
code_r0x0001803aeb3b:
            if (sRam0000000000000456 < 0x66f2) {
              uRam0000000000000470 = uRam0000000000000470 + 0xc;
              plVar15 = (longlong *)(puRam0000000000000638 + -0x76fb);
              *plVar15 = CONCAT44(uRam0000000000000644,iRam0000000000000640) + -0x53f4;
              lRam00000000000004d8 = *plVar15 + 0x2beb;
            }
            else {
code_r0x0001803b09f7:
              sRam0000000000000466 = sRam0000000000000466 + 0x5bdf;
              uRamffffffffffffff98 = 0x558;
              if (sRam0000000000000466 < 0x148) {
code_r0x0001803afd5e:
                goto code_r0x0001803b006c;
              }
              cRam000000000000062d = (char)iRam0000000000000558 + -0x6e;
              uRam0000000000000470 = -(-0x4d - uRam000000000000042c);
            }
          }
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ad792:
code_r0x0001803ad792:
        sRam000000000000044c = sRam000000000000044c + 0x50d3;
        if (0x590d < sRam000000000000044c) goto code_r0x0001803b01b7;
        lRam00000000000005a8 = -(-0xc7c - *(longlong *)(puRam0000000000000638 + -0x76fb));
        uRam0000000000000470 = uRam0000000000000470 + 6;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ad7c5:
        uRam0000000000000238 = 0x480;
        if (0x6717 < sRam000000000000046a) goto code_r0x0001803ad604;
        uRam0000000000000470 = -(-4 - uRam0000000000000470);
        *(undefined4 *)(lRam0000000000000700 + -0x4b1b) = 0;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ad7fb:
        iRam00000000000006f3 = iRam0000000000000640 + iRam00000000000006f3 + -0x3ae2;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ad926:
        goto code_r0x0001803ad926;
      case (undefined *)0x1803ad951:
code_r0x0001803ad951:
        puVar16 = puVar17;
        if (0x42ab < sRam0000000000000464) goto code_r0x0001803b09f7;
        uRam0000000000000224 = -(-0xe - uRam000000000000042c);
        if (sRam0000000000000464 < 0xff1) goto code_r0x0001803afcce;
        cRam00000000000006a8 = -('Y' - *(char *)(lRam0000000000000548 + -0x2adf));
        uRam0000000000000470 = uRam0000000000000224;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ad967:
        goto code_r0x0001803ad967;
      case (undefined *)0x1803ad9e2:
code_r0x0001803ad9e2:
        uRam00000000000002e0 = 0x638;
        if (sRam0000000000000440 < 0x6bf3) goto code_r0x0001803ad792;
        lRam00000000000004a0 = -(-0x255c - *(longlong *)(puRam0000000000000638 + -0x76fb));
        uRam0000000000000470 = uRam0000000000000470 + 0x1d;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ada0d:
        lRam0000000000000218 = lRam0000000000000718;
        if (sRam000000000000044a < 0x1d25) goto code_r0x0001803addfa;
        iRam00000000000005b0 = (int)lRam0000000000000718 + 0x6ea7;
        uRam0000000000000470 = -(-0x45 - uRam0000000000000470);
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ada31:
        goto code_r0x0001803ada31;
      case (undefined *)0x1803adbf8:
        goto code_r0x0001803adbf8;
      case (undefined *)0x1803add2f:
        goto code_r0x0001803add2f;
      case (undefined *)0x1803addb3:
        goto code_r0x0001803addb3;
      case (undefined *)0x1803addfa:
code_r0x0001803addfa:
        sRam0000000000000468 = -(-0x6669 - sRam0000000000000468);
        if (sRam0000000000000468 < 0x3c52) {
code_r0x0001803b01b7:
          uRamffffffffffffffc8 = 0x4e8;
          if (sRam0000000000000450 < 0x3645) {
            uRam0000000000000088 = 0x4e8;
            uRam0000000000000470 = uRam0000000000000470 - 6;
            if (sRam0000000000000450 < 0x2903) {
              *(undefined4 *)(puRam00000000000004e8 + -0x4102) = 0;
            }
            else {
code_r0x0001803ae9ba:
              if (sRam0000000000000442 < 0xcd4) {
                iRam0000000000000674 = -(-0x7544 - *(char *)(lRam0000000000000690 + -0x64c8));
                uRam0000000000000470 = uVar3 - 0x35;
              }
              else {
code_r0x0001803ada31:
                uRam0000000000000210 = 0x758;
                if (0x520a < sRam0000000000000462) {
                  return (ulonglong)*(uint *)(puRam0000000000000758 + -0x4439);
                }
code_r0x0001803aee23:
                uRam0000000000000068 = 0x674;
                if (sRam0000000000000442 < 0x5be) {
                  if (iRam0000000000000674 + -0x7544 < 0x67) {
                    sRam0000000000000466 = 0x7506;
                    uRam0000000000000470 = 0x4d;
                  }
                  else {
code_r0x0001803b075a:
                    sRam0000000000000444 = 0x20f0;
                    uRam0000000000000470 = 0x32;
                  }
                }
                else {
code_r0x0001803af202:
                  if (sRam0000000000000466 < 0x5d6b) {
                    lRam0000000000000598 =
                         (longlong)*(int *)(lRam0000000000000700 + -0x4b1b) + 0x4580;
                    uRam0000000000000470 = uVar3 - 0x5e;
                  }
                  else {
code_r0x0001803ae931:
                    sRam000000000000044e = 0x6013;
                    uRam0000000000000470 = 0x68;
                  }
                }
              }
            }
          }
          else {
code_r0x0001803af476:
code_r0x0001803af28f:
            sRam0000000000000460 = 0x1692;
            uRam0000000000000470 = 0x55;
          }
        }
        else {
          lRam0000000000000720 = *(longlong *)(puRam0000000000000638 + -0x76fb) + 0x2c36;
          uRam0000000000000470 = uRam0000000000000470 - 0x52;
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ade3e:
        uRam00000000000001d8 = 0x638;
        if (sRam0000000000000466 < 0x20de) goto code_r0x0001803ae4bb;
        lRam0000000000000550 = *(longlong *)(puRam0000000000000638 + -0x76fb) + 0x20f;
        uRam0000000000000470 = uRam0000000000000470 - 0xd;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803adecd:
        uRam00000000000002d0 = 0x480;
        sVar9 = sRam0000000000000442 + 0xd73;
        if ((short)(sRam0000000000000442 + 0xd73) < 0x99b) goto code_r0x0001803ad043;
        sRam0000000000000442 = sRam0000000000000442 + 0x258c;
        uRam00000000000002c8 = 0x638;
        if (sRam0000000000000442 < 0xcc0) goto code_r0x0001803af6df;
        uRam0000000000000470 = uRam0000000000000470 + 0x3e;
        lRam00000000000005d8 = *(longlong *)(puRam0000000000000638 + -0x76fb) + 0x4fbf;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803adf5f:
        puRam0000000000000260 = puRam00000000000004e8;
        sRam0000000000000464 = sRam0000000000000464 + 0xb0;
        if (0x1c34 < sRam0000000000000464) {
          lRam0000000000000250 = (longlong)*(int *)(puRam00000000000004e8 + -0x4102);
          uRam0000000000000258 = 0x580;
          if (sRam0000000000000464 < 0x3936) goto code_r0x0001803addb3;
          lRam0000000000000580 = lRam0000000000000250 + 0x1419;
          uRam0000000000000470 = uRam0000000000000470 + 4;
          goto code_r0x0001803ac9a2;
        }
        break;
      case (undefined *)0x1803ae0f4:
        goto code_r0x0001803ae0f4;
      case (undefined *)0x1803ae188:
        uRam00000000000001a0 = 0x688;
        if (sRam0000000000000468 < 0x4b8f) goto code_r0x0001803ad21d;
        uRamffffffffffffffd0 = 0x688;
        if (0x67b3 < sRam0000000000000468) goto code_r0x0001803acd24;
        if (0x46 < iRam0000000000000688 + -0xb3e) goto code_r0x0001803b0857;
        uRam0000000000000470 = 0x58;
        sRam000000000000046c = 0x5908;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ae309:
        goto code_r0x0001803ae309;
      case (undefined *)0x1803ae38b:
        goto code_r0x0001803ae38b;
      case (undefined *)0x1803ae4bb:
code_r0x0001803ae4bb:
        sRam0000000000000448 = sRam0000000000000448 + 0x455f;
        piRam00000000000001c8 = (int *)(lRam0000000000000700 + -0x4b1b);
        if (0x1e33 < sRam0000000000000448) goto code_r0x0001803acd4f;
        iRam0000000000000414 = iRam00000000000005e0 + *piRam00000000000001c8 + -0x1584;
        sRam0000000000000448 = -(-0x353b - sRam0000000000000448);
        uRam0000000000000408 = 0x66c;
        if (0x2256 < sRam0000000000000448) goto code_r0x0001803b01b7;
        iRam000000000000066c = iRam00000000000005e0 + *piRam00000000000001c8 + 0x6289;
        uRam0000000000000470 = uRam0000000000000470 + 8;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ae50f:
code_r0x0001803ae50f:
        puRam0000000000000168 = puVar4;
        sRam0000000000000466 = sRam0000000000000466 + 0x4905;
        uRam0000000000000130 = 0x480;
        if (sRam0000000000000466 < 0x490b) {
          uRam0000000000000470 = uRam000000000000042c - 0x1b;
          iRamffffffffffffffdc = iRam00000000000006b4 + -0x60e;
          puVar6 = puRam0000000000000370;
          if (0x2178 < sRam0000000000000466) goto code_r0x0001803af0c9;
          iRam0000000000000558 = -(-0x7b52 - (iRam00000000000006b4 + -0x66f));
          puVar16 = puVar18;
        }
        else {
code_r0x0001803ad27b:
          uRam0000000000000470 = 0x5e;
          uRam0000000000000452 = 0x1107;
          puVar16 = puVar18;
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ae75e:
code_r0x0001803ae75e:
        sRam000000000000044c = sVar1;
        uRam00000000000000e8 = 0x480;
        if (0x3e9a < sRam000000000000044c) goto code_r0x0001803ae0f4;
        uRam0000000000000208 = 0x510;
        if (0x5a3d < sRam000000000000044c) goto code_r0x0001803aef9c;
        uRam0000000000000207 = 0x2f < iRam0000000000000510 + -0x38a7;
        if (0x43ad < sRam000000000000044c) goto code_r0x0001803aeef3;
        if (!(bool)uRam0000000000000207) goto code_r0x0001803af5c3;
        sRam000000000000043e = 0x701;
        uRam0000000000000470 = 0x37;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ae782:
        goto code_r0x0001803ae782;
      case (undefined *)0x1803ae931:
        goto code_r0x0001803ae931;
      case (undefined *)0x1803ae996:
code_r0x0001803ae996:
        uRam0000000000000118 = 0x480;
        if (0x6332 < sRam0000000000000448) goto code_r0x0001803afd5e;
        if (iRam000000000000058c + -0x11f3 < 0x41) {
code_r0x0001803b0857:
          sRam0000000000000440 = 0x7046;
          uRam0000000000000470 = 0x35;
        }
        else {
          sRam0000000000000468 = 0xde3;
          uRam0000000000000470 = 0x61;
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803ae9ba:
        goto code_r0x0001803ae9ba;
      case (undefined *)0x1803aea4f:
        iRam00000000000002a8 = iRam0000000000000524;
        if (sRam0000000000000464 < 0x3354) {
code_r0x0001803aca97:
          if (0x7db6 < sRam000000000000043e) goto code_r0x0001803ae931;
          iRam0000000000000538 = -(-0x3bde - *(char *)(lRam00000000000004a8 + -0x418));
          uRam0000000000000470 = -(-0x67 - uRam000000000000042c);
        }
        else {
          cRam00000000000007c0 = -('W' - ((char)iRam0000000000000524 + '\\'));
          uRam0000000000000470 = uRam0000000000000470 - 0x1e;
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803aea71:
        goto code_r0x0001803aea71;
      case (undefined *)0x1803aeae3:
        goto code_r0x0001803aeae3;
      case (undefined *)0x1803aeb3b:
        goto code_r0x0001803aeb3b;
      case (undefined *)0x1803aeb69:
        goto code_r0x0001803af28f;
      case (undefined *)0x1803aebaf:
        do {
          sRam0000000000000448 = -(-0x5728 - sRam0000000000000448);
          uRam0000000000000098 = 0x4e8;
          if (sRam0000000000000448 < 0x6008) goto code_r0x0001803aca97;
          puRam00000000000003e0 = puRam00000000000004e8;
        } while (sRam0000000000000448 < 0x2d5b);
        iRam00000000000003dc = *(int *)(puRam00000000000004e8 + -0x4102);
        if (sRam0000000000000448 < 0x6d05) {
code_r0x0001803aeef3:
          if (0x5569 < sRam000000000000046c) goto code_r0x0001803af708;
          sRam000000000000046c = sRam000000000000046c + 0x6738;
          uRam0000000000000100 = 0x6e0;
          if (0x49b7 < sRam000000000000046c) goto code_r0x0001803b086f;
          iRam000000000000072c = *(char *)(lRam00000000000006e0 + -0x4769) + 0x1e1c;
          uRam0000000000000470 = uRam0000000000000470 + 0x3d;
        }
        else {
          iRam00000000000005e0 = iRam00000000000003dc * 2 + 0x1584;
          uRam0000000000000470 = uRam0000000000000470 + 0x13;
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803aec1a:
        goto code_r0x0001803b006c;
      case (undefined *)0x1803aec1f:
code_r0x0001803aec1f:
        lRam0000000000000178 = lRam0000000000000738 + -0x71bb;
        uRam0000000000000470 = uRam0000000000000470 - 0x36;
        uRam0000000000000090 = 0x480;
        if (0x5575 < sRam0000000000000456) goto code_r0x0001803ae50f;
        uRam00000000000003a8 = 0x590;
        sRam0000000000000456 = sRam0000000000000456 + 0x4c3c;
        if (sRam0000000000000456 < 0x4ac) {
code_r0x0001803b0149:
          piRamffffffffffffffa0 = (int *)(lRam0000000000000700 + -0x4b1b);
          if (0x950 < sRam000000000000044c) goto code_r0x0001803b086f;
          sRam000000000000044c = sRam000000000000044c + 0x5dcd;
          iRam00000000000000a0 = iRam0000000000000698 + -0x6cc2;
          if (0x3b0 < sRam000000000000044c) goto code_r0x0001803aea71;
          iRam00000000000000a4 = *piRamffffffffffffffa0;
          uRam00000000000000a8 = -(-0x1e - uVar3);
          if (sRam000000000000044c < 0x2db4) {
            iRam0000000000000480 = iRam00000000000000a0 + iRam00000000000000a4 + 0x4de5;
            uRam0000000000000470 = uRam00000000000000a8;
          }
          else {
code_r0x0001803accf9:
            uRam0000000000000398 = 0x684;
            if (0x3db1 < sRam000000000000045e) goto code_r0x0001803aca97;
            if ((bRam0000000000000684 & 1) != 0) goto code_r0x0001803acff1;
            sRam000000000000044a = 0x6a11;
            uRam0000000000000470 = 0x25;
          }
        }
        else {
          lRam00000000000003a0 = lRam0000000000000590;
          if (sRam0000000000000456 < 0x2ba3) goto code_r0x0001803ada31;
          *(longlong *)(lRam0000000000000590 + -0x445c) = lRam0000000000000178;
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803aee23:
        goto code_r0x0001803aee23;
      case (undefined *)0x1803aeef3:
        goto code_r0x0001803aeef3;
      case (undefined *)0x1803aef9c:
        goto code_r0x0001803aef9c;
      case (undefined *)0x1803af0c9:
        goto code_r0x0001803af0c9;
      case (undefined *)0x1803af0ea:
        goto code_r0x0001803af0ea;
      case (undefined *)0x1803af148:
        goto code_r0x0001803af148;
      case (undefined *)0x1803af18f:
        goto code_r0x0001803af18f;
      case (undefined *)0x1803af202:
        goto code_r0x0001803af202;
      case (undefined *)0x1803af2a7:
        do {
          sRam000000000000046c = sRam000000000000046c + 0x62af;
          uRam0000000000000010 = 0x700;
          if (0x34c < sRam000000000000046c) {
            lRam0000000000000540 = -(-0x96e - (longlong)*(int *)(lRam0000000000000700 + -0x4b1b));
            puVar16 = puVar17;
            uRam0000000000000470 = -(-0x39 - uRam000000000000042c);
            goto code_r0x0001803ac9a2;
          }
code_r0x0001803aef9c:
          sVar9 = -sRam000000000000043e;
          sRam000000000000043e = -(sVar9 + -0x61b0);
          uRam00000000000000d0 = 0x700;
          puVar16 = puVar17;
          if (sRam000000000000043e < 0x2d3b) {
            sRam000000000000043e = -(sVar9 + -0x7da0);
            uRam00000000000000c8 = 0x700;
            if (0x6b4c < sRam000000000000043e) goto code_r0x0001803ad0a8;
            iRam00000000000006ac =
                 iRam0000000000000630 + *(int *)(lRam0000000000000700 + -0x4b1b) + 0x564e;
            uRam0000000000000470 = uRam000000000000042c - 0x1d;
            goto code_r0x0001803ac9a2;
          }
code_r0x0001803b052b:
          sRam0000000000000440 = sRam0000000000000440 + 0x6f63;
          piRam0000000000000150 = (int *)(puRam00000000000004e8 + -0x4102);
          if (sRam0000000000000440 < 0x409) {
            iRam000000000000053c = *piRam0000000000000150 * 2 + 0x25ad;
            uRam0000000000000470 = uRam000000000000042c + 0x17;
            goto code_r0x0001803ac9a2;
          }
code_r0x0001803b07a5:
          uRam00000000000002f8 = 0x638;
          puVar17 = puVar16;
          if (sRam000000000000046c < 0x7673) {
            lRam00000000000002e8 = *(longlong *)(puRam0000000000000638 + -0x76fb);
            uRam00000000000002f0 = 0x790;
            if (sRam000000000000046c < 0x3a32) goto code_r0x0001803aca97;
            lRam0000000000000790 = -(-0x199e - lRam00000000000002e8);
            uRam0000000000000470 = uRam000000000000042c - 0x29;
            goto code_r0x0001803ac9a2;
          }
code_r0x0001803addb3:
          iRam00000000000001e4 = iRam0000000000000740 + -0x3139;
          puVar4 = puRam0000000000000168;
          if (sRam000000000000046c < 0x7b45) {
            lRam00000000000006e0 =
                 -(-0x4769 - (lRam0000000000000790 + -0x199e + (longlong)iRam00000000000001e4));
            puVar16 = puVar17;
            uRam0000000000000470 = uRam000000000000042c - 0x40;
            goto code_r0x0001803ac9a2;
          }
code_r0x0001803acacd:
          while( true ) {
            puRam0000000000000168 = puVar4;
            sRam0000000000000456 = sRam0000000000000456 + 0x78d6;
            lRam00000000000003f8 = lRam00000000000004d8;
            if (sRam0000000000000456 < 0x24ef) {
              lRam00000000000000f0 = lRam00000000000004d8 + -0x2beb;
              uRam00000000000000f8 = 0x678;
              if (0x65cd < sRam0000000000000456) goto code_r0x0001803acf57;
              puVar16 = puVar17;
              if (lRam00000000000000f0 == lRam0000000000000678 + -0x31cc) goto code_r0x0001803acff1;
              uRam0000000000000470 = 0x1e;
              sRam000000000000045e = 0x35e4;
              goto code_r0x0001803ac9a2;
            }
code_r0x0001803af148:
            piRam0000000000000030 = (int *)(lRam0000000000000700 + -0x4b1b);
            uRam0000000000000038 = 0x4b0;
            if (0x7f20 < sRam000000000000046c) break;
            sRam000000000000046c = sRam000000000000046c + 0x2bd9;
            iRamffffffffffffffac = iRam00000000000004b0 + *piRam0000000000000030 + -0x716e;
            puVar4 = puRam0000000000000168;
            if (sRam000000000000046c < 0xfdf) {
              iRam0000000000000740 = iRam00000000000004b0 + *piRam0000000000000030 + -0x4035;
              puVar16 = puVar17;
              uRam0000000000000470 = uRam000000000000042c + 0x1a;
              goto code_r0x0001803ac9a2;
            }
          }
code_r0x0001803ad34b:
          puRam00000000000002c0 = puRam0000000000000638;
        } while (0x2738 < sRam0000000000000446);
        lRam0000000000000518 = *(longlong *)(puRam0000000000000638 + -0x76fb) + 0x4198;
        puVar16 = puVar17;
        uRam0000000000000470 = uRam000000000000042c - 0x3c;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803af476:
        goto code_r0x0001803af476;
      case (undefined *)0x1803af582:
        sRam0000000000000464 = sRam0000000000000464 + 0x21df;
        lRam00000000000002b8 = lRam0000000000000548;
        if (0x3289 < sRam0000000000000464) goto code_r0x0001803b086f;
        pcRam00000000000002b0 = (char *)(lRam0000000000000548 + -0x2ae0);
        if (0x58ad < sRam0000000000000464) goto code_r0x0001803ae4bb;
        uRam0000000000000470 = uRam0000000000000470 - 0x11;
        cRam000000000000052d = *pcRam00000000000002b0 + '\x0f';
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803af6df:
code_r0x0001803af6df:
        uRam00000000000002ac = uRam0000000000000470 - 0x16;
        if (sRam000000000000044c < 0x1302) {
          iRam0000000000000510 = *(char *)(lRam0000000000000608 + -0x56bf) + 0x38a7;
          uRam0000000000000470 = uRam00000000000002ac;
        }
        else {
code_r0x0001803ae38b:
code_r0x0001803ad77a:
          uRam0000000000000470 = 0x1f;
          uRam000000000000045a = 0x39a0;
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803af708:
        goto code_r0x0001803af708;
      case (undefined *)0x1803af70d:
        goto code_r0x0001803af70d;
      case (undefined *)0x1803af736:
        if (sRam000000000000046e < 899) goto code_r0x0001803acd4f;
        uRam00000000000001c0 = 0x480;
        sVar8 = sRam000000000000046e + 0x4d5b;
        if (0x839 < (short)(sRam000000000000046e + 0x4d5b)) goto code_r0x0001803ad578;
        lRam0000000000000008 = lRam0000000000000700;
        sRam000000000000046e = sRam000000000000046e + -0x5ab0;
        if (0x1c7b < sRam000000000000046e) goto code_r0x0001803af0c9;
        uRam0000000000000470 = uRam0000000000000470 - 0x4d;
        *(int *)(lRam0000000000000700 + -0x4b1b) = *(int *)(lRam0000000000000700 + -0x4b1b) + 1;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803af74c:
        goto code_r0x0001803af74c;
      case (undefined *)0x1803af82e:
        if (sRam0000000000000460 < 0x19b) {
code_r0x0001803ae309:
          if (sRam0000000000000466 < 0x40f4) {
            uRam0000000000000470 = uRam0000000000000470 + 0x67;
            *(char *)(lRam0000000000000548 + lRam0000000000000598 + -0x7060) =
                 cRam000000000000062d + '&';
          }
          else {
code_r0x0001803af74c:
            sRam000000000000043e = sRam000000000000043e + 0x72e;
            uRam00000000000000d8 = 0x480;
            if (sRam000000000000043e < 0x388e) {
              if (iRam0000000000000538 + -0x3bde < 0x3a) {
                uRam0000000000000470 = 0x45;
                sRam0000000000000446 = 0x20cf;
              }
              else {
code_r0x0001803af5c3:
                sRam0000000000000448 = 0x2082;
                uRam0000000000000470 = 0x44;
              }
            }
            else {
code_r0x0001803ad578:
              sRam000000000000046e = sVar8;
              sRam0000000000000296 = 0x36b4;
              uRam0000000000000288 = 0x10;
              lRam0000000000000280 = 0x480;
              *(undefined **)(puVar16 + -8) = &UNK_1803ad5a8;
              lVar12 = FUN_180746640();
              lVar12 = -lVar12;
              puRam0000000000000758 = puVar16 + lVar12 + 0x4439;
              *(undefined **)(puVar16 + lVar12 + -8) = &UNK_1803ad5ce;
              lVar13 = FUN_180746640();
              lVar13 = -lVar13;
              puVar18 = puVar16 + lVar13 + lVar12;
              puRam0000000000000278 = puVar16 + lVar13 + lVar12;
              lRam0000000000000270 = lRam0000000000000280;
              puVar5 = puVar16 + lVar13 + lVar12;
              if (sRam0000000000000456 < sRam0000000000000296) {
code_r0x0001803af70d:
                puRam0000000000000278 = puVar5;
                iRamffffffffffffffec = iRam00000000000005b0 + -0x6f0f;
                puVar17 = puVar18;
                if (sRam000000000000044a < 0x67cc) goto code_r0x0001803addb3;
                puVar16 = puVar18;
                if (iRam0000000000000600 + -0x4eed < iRamffffffffffffffec) {
code_r0x0001803acff1:
                  sRam000000000000045c = 0x170;
                  uRam0000000000000470 = 10;
                }
                else {
                  uRam0000000000000470 = 0x39;
                  sRam0000000000000450 = 0x285b;
                }
              }
              else {
                *(undefined1 **)(lRam0000000000000280 + 0x110) = puVar16 + lVar13 + lVar12 + 0x445c;
                uRam0000000000000470 = uRam000000000000042c - 0x3f;
                lRam0000000000000048 = 0;
                *(undefined **)(puVar16 + lVar13 + lVar12 + -8) = &UNK_1803af09c;
                lVar14 = FUN_180746640();
                puRam0000000000000798 =
                     puVar16 + ((-lVar14 + lVar13 + lVar12) - lRam0000000000000048) + 0x72a0;
                puVar16 = puVar16 + -lVar14 + lVar13 + lVar12;
              }
            }
          }
        }
        else if ((bRam00000000000005b4 & 1) == 0) {
          uRam0000000000000470 = 0x2d;
          sRam0000000000000464 = 0x300;
        }
        else {
          sRam000000000000044c = 0x482d;
          uRam0000000000000470 = 0x50;
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803af971:
        goto code_r0x0001803af971;
      case (undefined *)0x1803af9ee:
        uRam0000000000000470 = uRam0000000000000470 - 0x1d;
        uRam00000000000001d0 = 0x480;
        if (sRam0000000000000466 < 0x3b2e) goto code_r0x0001803ada31;
        iRam0000000000000780 = -(*(int *)(puRam00000000000004e8 + -0x4102) * -2 + -0x6863);
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803afaf4:
        uRam0000000000000020 = 0x728;
        if (sRam0000000000000446 < 0x2ec6) {
code_r0x0001803acc20:
          uRam0000000000000470 = uVar3 + 5;
          uRam00000000000003c0 = 0x72c;
          if (sRam000000000000046c < 0x26d1) {
            iRam0000000000000570 = iRam000000000000072c + 0x3d85;
          }
          else {
code_r0x0001803afcce:
            if (sRam0000000000000440 < 0x3348) {
              iRam0000000000000564 =
                   iRam000000000000053c + *(int *)(lRam0000000000000700 + -0x4b1b) + 0x390;
              puVar16 = puVar17;
              uRam0000000000000470 = uRam000000000000042c - 0x62;
            }
            else {
code_r0x0001803b01f4:
              uRamffffffffffffffb0 = 0x7cc;
              if (sRam0000000000000466 < 0x1348) {
code_r0x0001803aea71:
                lRam00000000000000c0 = lRam0000000000000700;
                if (sRam0000000000000460 < 0x4e50) {
                  uRam00000000000000af = *(int *)(lRam0000000000000700 + -0x4b1b) != 2;
                  puVar16 = puVar17;
                  if (sRam0000000000000460 < 0x3c65) {
                    uRam0000000000000470 = uRam000000000000042c - 0x42;
                    bRam00000000000005b4 = uRam00000000000000af;
                  }
                  else {
code_r0x0001803acd4f:
                    do {
                      sRam000000000000038e = 0x2dba;
                      uRam0000000000000380 = 0x10;
                      lRam0000000000000378 = 0x480;
                      *(undefined **)(puVar16 + -8) = &UNK_1803acd7f;
                      lVar12 = FUN_180746640();
                      lVar12 = -lVar12;
                      sRam0000000000000456 = sRam0000000000000456 + 0x6573;
                      puRam0000000000000638 = puVar16 + lVar12 + 0x76fb;
                      *(undefined **)(puVar16 + lVar12 + -8) = &UNK_1803acdb4;
                      lVar13 = FUN_180746640();
                      lVar13 = -lVar13;
                      puVar18 = puVar16 + lVar13 + lVar12;
                      puRam0000000000000370 = puVar16 + lVar13 + lVar12;
                      puRam0000000000000368 = (undefined8 *)(lRam0000000000000378 + 200);
                      puVar6 = puVar16 + lVar13 + lVar12;
                      if (sRam0000000000000456 < sRam000000000000038e) {
                        *puRam0000000000000368 = puVar16 + lVar13 + lVar12 + 0x2ae0;
                        uRam0000000000000110 = 0x287789850bc8e69;
                        iRam000000000000010c = 0;
                        *(undefined **)(puVar16 + lVar13 + lVar12 + -8) = &UNK_1803ae691;
                        lVar14 = FUN_180746640();
                        puRam00000000000004e8 = puVar16 + -lVar14 + lVar13 + lVar12 + 0x4102;
                        puVar16 = puVar16 + -lVar14 + lVar13 + lVar12;
                        uRam0000000000000470 = uRam000000000000042c - (iRam000000000000010c + -9);
                        goto code_r0x0001803ac9a2;
                      }
code_r0x0001803af0c9:
                      puRam0000000000000370 = puVar6;
                      puRam0000000000000070 = puRam00000000000004e8;
                      puVar16 = puVar18;
                    } while (sRam000000000000044e < 0x2503);
                    uRam0000000000000470 = uRam000000000000042c - 0x29;
                    *(int *)(puRam00000000000004e8 + -0x4102) =
                         *(int *)(puRam00000000000004e8 + -0x4102) + 1;
                  }
                }
                else {
code_r0x0001803af708:
                  puVar16 = puVar17;
code_r0x0001803b006c:
                  uRam0000000000000470 = 0x5b;
                  sRam0000000000000462 = 0x7074;
                }
              }
              else {
                iRam000000000000013c = iRam00000000000007cc + -0x6f06;
                uRam0000000000000470 = uRam000000000000042c - 0x47;
                uRam0000000000000140 = 0x480;
                if (sRam0000000000000466 < 0x13ff) {
code_r0x0001803ae782:
                  piRam0000000000000298 = (int *)(lRam0000000000000700 + -0x4b1b);
                  uRam00000000000002a4 = uRam000000000000042c + 0x39;
                  if (sRam0000000000000466 < 6000) {
code_r0x0001803b001a:
                    uRam0000000000000418 = 0x480;
                    puVar16 = puVar17;
                    if (sRam0000000000000464 < 0x4cd9) {
code_r0x0001803accae:
                      puRam00000000000003b0 = puRam00000000000004e8;
                      puVar18 = puVar16;
                      puVar6 = puRam0000000000000370;
                      if (0x4f22 < sRam0000000000000442) goto code_r0x0001803af0c9;
                      iRam0000000000000490 = *(int *)(puRam00000000000004e8 + -0x4102) * 2 + 0x49e9;
                      uRam0000000000000470 = uRam000000000000042c + 0xb;
                    }
                    else {
                      uRam0000000000000470 = uRam000000000000042c - 3;
                      *(char *)(lRam0000000000000618 + lRam0000000000000580 + -0x7ae6) =
                           cRam00000000000007c0 + 'W';
                    }
                  }
                  else {
                    iRam00000000000007cc = iRam0000000000000780 + *piRam0000000000000298 + 0x6a3;
                    puVar16 = puVar17;
                    uRam0000000000000470 = uRam00000000000002a4;
                  }
                }
                else {
                  lRam0000000000000610 = lRam0000000000000550 + iRam000000000000013c + 0x4856;
                  puVar16 = puVar17;
                }
              }
            }
          }
        }
        else {
          cRam0000000000000734 = (char)iRam0000000000000728 + -0x6f;
          uRam0000000000000470 = uRam0000000000000470 - 0x29;
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803afbb6:
        goto code_r0x0001803afbb6;
      case (undefined *)0x1803afbde:
        goto code_r0x0001803afbde;
      case (undefined *)0x1803afcce:
        goto code_r0x0001803afcce;
      case (undefined *)0x1803afd5e:
        goto code_r0x0001803afd5e;
      case (undefined *)0x1803aff3e:
        uRam0000000000000078 = 0x4e8;
        if (sRam000000000000044c < 0x4b8c) {
          iRam0000000000000698 = *(int *)(puRam00000000000004e8 + -0x4102) * 2 + 0x6cc2;
          uRam0000000000000470 = uRam0000000000000470 - 0x4e;
        }
        else {
code_r0x0001803af971:
          sRam0000000000000442 = -(-0x536e - sRam0000000000000442);
          uRam0000000000000360 = 0x588;
          if (0x7c9e < sRam0000000000000442) goto code_r0x0001803b01f4;
          lRam0000000000000690 = lRam00000000000005d8 + (iRam0000000000000588 + -0x48a2) + 0x1509;
          uRam0000000000000470 = uRam0000000000000470 + 0x45;
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803aff63:
        uRamffffffffffffffe0 = 0x480;
        if (sRam0000000000000444 < 0x1889) goto code_r0x0001803acf52;
        uRam0000000000000470 = uRam0000000000000470 + 0x3b;
        *(undefined4 *)(puRam0000000000000758 + -0x4439) = 1;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803b001a:
        goto code_r0x0001803b001a;
      case (undefined *)0x1803b0108:
        sRam000000000000046c = sRam000000000000046c + 0x37f9;
        uRam0000000000000240 = 0x480;
        if (sRam000000000000046c < 0x135c) {
          uRam0000000000000470 = uRam0000000000000470 + 0x10;
          *(char *)(lRam0000000000000548 + lRam0000000000000540 + -0x344e) =
               cRam0000000000000670 + 'j';
        }
        else {
code_r0x0001803b07d0:
          sRam000000000000043e = sRam000000000000043e + 0x38f8;
          uRam00000000000002d8 = 0x480;
          if (sRam000000000000043e < 0x7db2) {
code_r0x0001803b021c:
            uRam0000000000000060 = 0x480;
            if (sRam000000000000044a < 0x176b) goto code_r0x0001803b086f;
            uRam00000000000001b0 = *(undefined8 *)(puRam0000000000000638 + -0x76fb);
            if (sRam000000000000044a < 0x59fe) {
code_r0x0001803b064b:
              if (sRam0000000000000468 < 0x6104) {
                iRam000000000000001c = iRam0000000000000494;
                uRam0000000000000470 = uRam0000000000000470 - 0x59;
                if (0x7dd7 < sRam0000000000000468) goto code_r0x0001803b01f4;
                iRam00000000000000bc = iRam0000000000000494 + -0x6483;
                lRam00000000000000b0 = lRam0000000000000720 + -0x2c36;
                if (0x4055 < sRam0000000000000468) goto code_r0x0001803af476;
                lRam00000000000004b8 = lRam00000000000000b0 + iRam00000000000000bc + 0x7813;
              }
              else {
code_r0x0001803add2f:
                uRam00000000000001e8 = 0x700;
                if (sRam0000000000000446 < 0x6a35) {
                  sRam0000000000000446 = -(-0x21a2 - sRam0000000000000446);
                  lRam0000000000000170 = (longlong)*(int *)(lRam0000000000000700 + -0x4b1b);
                  if (sRam0000000000000446 < 0x1454) goto code_r0x0001803acf52;
                  lRam0000000000000658 = lRam0000000000000170 + 0x3de7;
                  uRam0000000000000470 = uRam0000000000000470 - 7;
                }
                else {
code_r0x0001803af18f:
                  uRam0000000000000028 = 0x480;
                  if (0x68ae < sRam0000000000000456) goto code_r0x0001803aea71;
                  uRam0000000000000470 = -(-0x22 - uRam0000000000000470);
                  *(int *)(puRam0000000000000798 + -0x72a0) = iRam000000000000056c + -0x18b4;
                }
              }
            }
            else {
              lRam00000000000001a8 = 0;
              *(undefined **)(puVar16 + -0x28) = &UNK_1803ae136;
              lVar12 = func_0x00018074668e(uRam00000000000001b0);
              uRam0000000000000470 = uRam000000000000042c - 10;
              lRam0000000000000718 = (lVar12 - lRam00000000000001a8) + 0x68;
            }
          }
          else {
            uRam0000000000000470 = uRam0000000000000470 + 0x1b;
            iRam0000000000000630 = *(int *)(puRam00000000000004e8 + -0x4102) * 2 + 0x255;
          }
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803b0149:
        goto code_r0x0001803b0149;
      case (undefined *)0x1803b01b7:
        goto code_r0x0001803b01b7;
      case (undefined *)0x1803b01f4:
        goto code_r0x0001803b01f4;
      case (undefined *)0x1803b021c:
        goto code_r0x0001803b021c;
      case (undefined *)0x1803b023d:
        goto code_r0x0001803ad8a3;
      case (undefined *)0x1803b034d:
        goto code_r0x0001803b034d;
      case (undefined *)0x1803b03d9:
        sVar9 = -(-0x7c5a - sRam0000000000000440);
        sRam0000000000000440 = sVar9;
        if (sVar9 < 0x652a) goto code_r0x0001803ad578;
        sRam0000000000000440 = sVar9 + 0x2c5d;
        uRam0000000000000148 = 0x6d8;
        if (0x65c5 < sRam0000000000000440) goto code_r0x0001803ad9e2;
        sRam0000000000000440 = sVar9 + 0x74cb;
        uRam0000000000000407 = 0x60 < iRam00000000000006d8 + -0x17cf;
        if (0x476e < sRam0000000000000440) goto code_r0x0001803af74c;
        if ((bool)uRam0000000000000407) goto code_r0x0001803adb4c;
        goto code_r0x0001803b075a;
      case (undefined *)0x1803b0484:
        sRam0000000000000448 = -(-0x21bf - sRam0000000000000448);
        iRam0000000000000084 = iRam000000000000066c;
        if (0x38b6 < sRam0000000000000448) goto code_r0x0001803acd4f;
        lRam00000000000005c0 = lRam00000000000007a0 + (iRam000000000000066c + -0x780d) + 0x39f0;
        uRam0000000000000470 = uRam0000000000000470 - 0x1d;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803b052b:
        goto code_r0x0001803b052b;
      case (undefined *)0x1803b062a:
        goto code_r0x0001803b062a;
      case (undefined *)0x1803b064b:
        goto code_r0x0001803b064b;
      case (undefined *)0x1803b06d8:
        iRam0000000000000120 = *(int *)(puRam0000000000000798 + -0x72a0);
        if (sRam000000000000044a < 0x4a3) {
code_r0x0001803ae0f4:
          puRam00000000000001b8 = puRam00000000000004e8;
          if (sRam0000000000000468 < 0x1ad2) goto code_r0x0001803addfa;
          sRam0000000000000468 = sRam0000000000000468 + 0x3fa3;
          piRam0000000000000158 = (int *)(puRam00000000000004e8 + -0x4102);
          if (0x516c < sRam0000000000000468) goto code_r0x0001803af202;
          iRam00000000000006cc = *piRam0000000000000158 * 2 + 0x58d7;
          uRam0000000000000470 = uRam0000000000000470 + 0x1f;
        }
        else {
          iRam0000000000000600 = -(iRam0000000000000120 * -2 + -0x4eed);
          uRam0000000000000470 = uRam0000000000000470 - 0x1f;
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803b0716:
        sRam0000000000000458 = -(-0x2333 - sRam0000000000000458);
        if (sRam0000000000000458 < 0x36d3) {
code_r0x0001803acc0a:
          if (0x574a < sRam0000000000000448) goto code_r0x0001803aef9c;
          iRam000000000000058c = *(char *)(lRam00000000000005c0 + -0x67e4) + 0x11f3;
          uRam0000000000000470 = uRam0000000000000470 + 0xf;
        }
        else if ((bRam00000000000006c8 & 1) == 0) {
          uRam0000000000000470 = 0x34;
          sRam0000000000000454 = 0x6c0a;
        }
        else {
          uRam0000000000000470 = 0x14;
          sRam000000000000046a = 0x2af0;
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803b0772:
code_r0x0001803b0772:
        sRam000000000000043e = sRam000000000000043e + 0x3f91;
        if (0x6d35 < sRam000000000000043e) goto code_r0x0001803ae996;
        lRam00000000000007b8 = *(longlong *)(puRam0000000000000638 + -0x76fb) + 0x7b49;
        uRam0000000000000470 = uRam000000000000042c - 0x27;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803b07a5:
        goto code_r0x0001803b07a5;
      case (undefined *)0x1803b07d0:
        goto code_r0x0001803b07d0;
      case (undefined *)0x1803b086f:
code_r0x0001803b086f:
        uRam0000000000000230 = 0x4e8;
        if (sRam000000000000046c < 0x53f9) {
code_r0x0001803afbde:
          uRamffffffffffffffb8 = 0x758;
          if (sRam0000000000000454 < 0x160e) goto code_r0x0001803acc20;
          uRam0000000000000470 = uVar3 - 0x31;
          *(undefined4 *)(puRam0000000000000758 + -0x4439) = 0;
        }
        else {
          iRam00000000000004b0 = -(*(int *)(puRam00000000000004e8 + -0x4102) * -2 + -0x716e);
          uRam0000000000000470 = -(-0x19 - uVar3);
        }
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803b092a:
        sRam0000000000000456 = sRam0000000000000456 + 0x2ed8;
        if (0x11e3 < sRam0000000000000456) goto code_r0x0001803acc66;
        uRam0000000000000006 = 0x7fbd;
        lRamfffffffffffffff8 = 0x480;
        *(undefined **)(puVar16 + -8) = &UNK_1803af3d5;
        lVar12 = FUN_180746640(0x480,0x10,0x10);
        lVar12 = -lVar12;
        puVar17 = puVar16 + lVar12;
        puRam0000000000000168 = puVar16 + lVar12;
        plRamfffffffffffffff0 = (longlong *)(lRamfffffffffffffff8 + 0x280);
        puVar18 = puVar16 + lVar12;
        puVar4 = puVar16 + lVar12;
        if (0x7fbc < sRam0000000000000456) goto code_r0x0001803ae50f;
        uRam0000000000000470 = uRam000000000000042c + 0x42;
        plRam0000000000000160 = plRamfffffffffffffff0;
        puVar4 = puVar16 + lVar12;
        if (0x3838 < sRam0000000000000456) goto code_r0x0001803acacd;
        *plRamfffffffffffffff0 = (longlong)(puVar16 + lVar12 + 0x4b1b);
        puVar16 = puVar16 + lVar12;
        goto code_r0x0001803ac9a2;
      case (undefined *)0x1803b09f7:
        goto code_r0x0001803b09f7;
      }
      sRam0000000000000464 = sRam0000000000000464 + 0x144e;
      cRam000000000000034f = cRam000000000000052d;
      if (sRam0000000000000464 < 0x4707) {
        iRam00000000000006bc = (uint)(byte)(cRam000000000000052d - 0xf) * 0x10 + 0x6d22;
        uRam0000000000000470 = uRam000000000000042c + 0x30;
      }
      else {
code_r0x0001803ad21d:
code_r0x0001803aeb51:
        uRam0000000000000470 = 0x2a;
        uRam000000000000043c = 0x2499;
      }
      goto code_r0x0001803ac9a2;
    }
    *pcVar19 = *pcVar19 + (char)sVar9;
    *(undefined4 *)(pcVar19 + lVar12) = param_2;
    goto code_r0x0001803abb82;
  }
  *(undefined2 *)(unaff_RBP - 0x72) = 0x7241;
  lVar12 = FUN_180746640(0x10,0x10);
  sVar9 = *(short *)(unaff_RBP - 0x72);
  sVar1 = *(short *)(unaff_RBP + 0x9a);
  *(longlong *)(unaff_RBP - 0x40) = (longlong)&stack0x00000000 + -lVar12;
  if (sVar1 < sVar9) {
    *(short *)(unaff_RBP + 0x9a) = *(short *)(unaff_RBP + 0x9a) + 0x577f;
    sVar9 = *(short *)(unaff_RBP + 0x9a);
    *(ulonglong *)(unaff_RBP - 0x48) = unaff_RBP + 0xb8;
    if (sVar9 < 0x663b) {
      *(int *)(unaff_RBP + 0xa0) = -(-0x10 - *(int *)(unaff_RBP + 0x7c));
      **(longlong **)(unaff_RBP - 0x48) = -(-0x3e1c - *(longlong *)(unaff_RBP - 0x40));
      goto code_r0x0001803abb82;
    }
    *(short *)(unaff_RBP + 0x8c) = *(short *)(unaff_RBP + 0x8c) + 0x6ed4;
    lVar13 = *(longlong *)(unaff_RBP + 0xb8);
    uVar2 = *(undefined8 *)(*(longlong *)(unaff_RBP + 0xd0) + -0x73a8);
    *(undefined **)((longlong)apuStack_28 + -lVar12) = &UNK_1803ac3a5;
    uVar10 = FUN_180394040(uVar2,lVar13 + -0x3e1c);
    sVar9 = *(short *)(unaff_RBP + 0x8c);
    *(undefined4 *)(unaff_RBP - 0x2c) = uVar10;
    *(ulonglong *)(unaff_RBP - 0x38) = unaff_RBP + 0x110;
    if (sVar9 < 0x1afe) {
      *(int *)(unaff_RBP + 0xa0) = *(int *)(unaff_RBP + 0x7c) + -8;
      **(int **)(unaff_RBP - 0x38) = -(-0x4fce - *(int *)(unaff_RBP - 0x2c));
      goto code_r0x0001803abb82;
    }
  }
  else {
    *(short *)(unaff_RBP + 0x9a) = *(short *)(unaff_RBP + 0x9a) + 0x2cdb;
    if (*(short *)(unaff_RBP + 0x9a) < 0x660f) {
      if ((*(byte *)(unaff_RBP + 0x150) & 1) == 0) {
        *(undefined4 *)(unaff_RBP + 0xa0) = 0x13;
        *(undefined2 *)(unaff_RBP + 0x8c) = 0x7fd7;
      }
      else {
        *(undefined2 *)(unaff_RBP + 0x9c) = 0x1bd6;
        *(undefined4 *)(unaff_RBP + 0xa0) = 0x11;
      }
      goto code_r0x0001803abb82;
    }
  }
  *(short *)(unaff_RBP + 0x8a) = *(short *)(unaff_RBP + 0x8a) + 0x518f;
  sVar9 = *(short *)(unaff_RBP + 0x8a);
  *(ulonglong *)(unaff_RBP - 0x70) = unaff_RBP + 0xb0;
  if (sVar9 < 0x4856) {
    *(undefined4 *)(unaff_RBP + 0xa0) = 8;
    *(undefined2 *)(unaff_RBP + 0x92) = 0x216;
  }
  else {
    lVar12 = *(longlong *)(*(longlong *)(unaff_RBP - 0x70) + 8);
    sVar9 = *(short *)(unaff_RBP + 0x8a);
    *(ulonglong *)(unaff_RBP - 0x58) = unaff_RBP + 0xb0;
    *(longlong *)(unaff_RBP - 0x60) = lVar12 + -0x3e1c;
    if (sVar9 < 0x7fee) {
      *(int *)(unaff_RBP + 0xa0) = -(-9 - *(int *)(unaff_RBP + 0x7c));
      lVar12 = *(longlong *)(*(longlong *)(unaff_RBP - 0x58) + 0x30);
      lVar13 = **(longlong **)(unaff_RBP - 0x60);
      *(undefined1 *)(unaff_RBP + 0xb0) = 0;
      *(bool *)(unaff_RBP + 0xb0) = lVar13 == lVar12 + -0x5c51;
    }
    else {
      *(undefined2 *)(unaff_RBP + 0x98) = 0x3268;
      *(undefined4 *)(unaff_RBP + 0xa0) = 0xe;
    }
  }
code_r0x0001803abb82:
  do {
    uVar11 = (ulonglong)*(uint *)(unaff_RBP + 0xa0);
    *(ulonglong *)(unaff_RBP + 0x80) = uVar11;
    *(uint *)(unaff_RBP + 0x7c) = *(uint *)(unaff_RBP + 0xa0);
    *(ulonglong *)(unaff_RBP + 0x70) = uVar11 - 0x1a;
  } while (0x19 < uVar11 && uVar11 - 0x1a != 0);
                    /* WARNING: Could not recover jumptable at 0x0001803abbbc. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar11 = (*(code *)(&UNK_1803ac8a8 +
                     *(int *)(&UNK_1803ac8a8 + *(longlong *)(unaff_RBP + 0x80) * 4)))
                     (*(longlong *)(unaff_RBP + 0x80),
                      &UNK_1803ac8a8 +
                      *(int *)(&UNK_1803ac8a8 + *(longlong *)(unaff_RBP + 0x80) * 4));
  return uVar11;
code_r0x0001803adb4c:
  uRam0000000000000470 = 0xb;
  sRam0000000000000442 = 0x431;
  goto code_r0x0001803ac9a2;
code_r0x0001803acb0e:
  sVar9 = 0x3315;
  lVar12 = 0x480;
  sRam000000000000043e = sRam000000000000043e + 0x6fe6;
  pcVar19 = (char *)(ulonglong)(iRam00000000000006ac - 0x58a3);
  param_4 = (ulonglong)(uRam0000000000000470 + 0xbf222c8b);
  goto code_r0x0001803acb64;
}

