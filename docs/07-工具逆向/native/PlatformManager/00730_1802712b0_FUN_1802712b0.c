
/* WARNING: Instruction at (ram,0x00018027132f) overlaps instruction at (ram,0x00018027132e)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x000180271360) */

void FUN_1802712b0(undefined8 param_1,undefined8 param_2,longlong param_3)

{
  short sVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  undefined1 auVar11 [16];
  undefined1 auVar12 [16];
  undefined1 auVar13 [16];
  undefined1 auVar14 [16];
  undefined1 auVar15 [16];
  undefined1 auVar16 [16];
  undefined1 auVar17 [16];
  undefined1 auVar18 [16];
  int iVar19;
  undefined4 uVar20;
  longlong lVar21;
  longlong lVar22;
  ulonglong uVar23;
  char *pcVar24;
  longlong unaff_RBX;
  longlong *plVar25;
  longlong *plVar26;
  ulonglong unaff_RBP;
  ulonglong unaff_RSI;
  longlong lVar27;
  longlong lVar28;
  undefined8 unaff_R12;
  ulonglong unaff_R14;
  longlong unaff_R15;
  bool bVar29;
  
  lVar21 = func_0x0001803372cf();
  lVar27 = param_3 + 0x18;
  plVar26 = (longlong *)&stack0xfffffffffffffff8;
  lRam0000000000005d03 = lRam0000000000005d03 + lVar21;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = *(ulonglong *)(unaff_RBX + 0x13);
  auVar8._8_8_ = *(ulonglong *)(unaff_RBX + 0x13);
  auVar8._0_8_ = lVar21;
  auVar9._8_8_ = 0;
  auVar9._0_8_ = SUB168(auVar8 / auVar5,0);
  auVar14._8_8_ = 0;
  auVar14._0_8_ = unaff_RSI;
  auVar9 = auVar9 * auVar14;
  lVar21 = 0x5cf1;
  bVar29 = false;
  while( true ) {
    *(undefined8 *)((longlong)plVar26 + -8) = unaff_R12;
    uVar23 = *(ulonglong *)((longlong)plVar26 + -8);
    auVar6._8_8_ = 0;
    auVar6._0_8_ = auVar9._8_8_;
    lVar22 = SUB168(auVar9 / auVar6,0);
    LOCK();
    lVar28 = *(longlong *)(uVar23 + 0x19);
    *(longlong *)(uVar23 + 0x19) = param_3;
    UNLOCK();
    plVar25 = plVar26;
    if (bVar29) break;
    while( true ) {
      *(longlong *)(lVar21 + 0x11) = *(longlong *)(lVar21 + 0x11) + lVar22;
      uVar3 = *(undefined8 *)(unaff_RBX + 0x13);
      lVar27 = -lVar27;
      plVar25[-1] = lVar22;
      LOCK();
      param_3 = *(longlong *)(uVar23 + 0x19);
      *(longlong *)(uVar23 + 0x19) = lVar28;
      UNLOCK();
      unaff_RBP = unaff_RBP & 0x1036;
      plVar25[1] = unaff_R12;
      bVar29 = unaff_RSI == *(ulonglong *)(lVar27 + 0x17);
      lVar21 = 0xe72;
                    /* WARNING: Call to offcut address within same function */
      *plVar25 = (longlong)&UNK_180271352;
      uVar23 = func_0x000180271472(0xe72,uVar3,param_3,plVar25[-1]);
      auVar10._8_8_ = 0;
      auVar10._0_8_ = uVar23;
      auVar15._8_8_ = 0;
      auVar15._0_8_ = unaff_RSI;
      auVar9 = auVar10 * auVar15;
      lVar22 = auVar9._0_8_;
      *plVar25 = lVar22;
      plVar25[-1] = unaff_R14;
      *(longlong **)(unaff_RBP + 0x15) = plVar25 + -1;
      plVar26 = plVar25 + -2;
      plVar25[-2] = unaff_R15;
      if (!bVar29) break;
      unaff_R14 = unaff_R14 ^ *(ulonglong *)(unaff_R15 + 0x1f);
      uVar23 = plVar25[-1] | 0x733a;
      plVar25[-1] = unaff_R12;
      if (unaff_RBP == 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
        halt_baddata();
      }
      plVar25[-2] = unaff_R12;
      lRam0000000000004b23 = lRam0000000000004b23 + lVar22;
      bVar29 = lRam0000000000004b23 == 0;
      *(longlong **)(unaff_RBP + 0x15) = plVar25 + -2;
      if (bVar29) {
        *(longlong **)(unaff_RBP + 0x15) = plVar25 + -2;
        *(longlong **)(unaff_RBP + 0x15) = plVar25 + -2;
        uVar23 = lVar22 * unaff_RSI;
        lRam0000000000000f03 = lRam0000000000000f03 + uVar23;
        plVar25[-3] = uVar23;
        auVar11._8_8_ = 0;
        auVar11._0_8_ = uVar23;
        auVar16._8_8_ = 0;
        auVar16._0_8_ = unaff_RSI;
        auVar12._8_8_ = 0;
        auVar12._0_8_ = SUB168(auVar11 * auVar16,0);
        auVar17._8_8_ = 0;
        auVar17._0_8_ = unaff_RSI;
        plVar25[-4] = unaff_R14;
        plVar26 = plVar25 + -2;
        auVar13._8_8_ = 0;
        auVar13._0_8_ = SUB168(auVar12 * auVar17,0);
        auVar18._8_8_ = 0;
        auVar18._0_8_ = unaff_RSI;
        auVar7._8_8_ = 0;
        auVar7._0_8_ = SUB168(auVar13 * auVar18,8);
        pcVar24 = (char *)(SUB168((auVar13 * auVar18) / auVar7,0) * unaff_RSI);
        *pcVar24 = (char)pcVar24;
        *pcVar24 = *pcVar24 + (char)pcVar24;
        *(undefined8 *)(unaff_RBP + 0x5c8) = 0xef1;
        if (*(short *)(unaff_RBP + 0x638) < (short)pcVar24) {
          lVar27 = **(longlong **)(unaff_RBP + 0x5c8);
          *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + -0x15;
          *(longlong *)(unaff_RBP + 0x7b0) = lVar27 + 0x3c7;
          goto code_r0x000180271430;
        }
        *(undefined8 *)(unaff_RBP + 0xe0) = *(undefined8 *)(unaff_RBP + 0x918);
        if (*(short *)(unaff_RBP + 0x618) < 0x3436) {
          iVar19 = *(int *)(*(longlong *)(unaff_RBP + 0xe0) + -0x7626);
          *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + -0x4a;
          *(int *)(unaff_RBP + 0x8e8) = -(-0x52ed - iVar19);
          goto code_r0x000180271430;
        }
        if (*(short *)(unaff_RBP + 0x648) < 0x413a) {
          *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + 0x51;
          *(undefined4 *)(*(longlong *)(unaff_RBP + 0x770) + -0x75fd) = 0;
          goto code_r0x000180271430;
        }
        *(undefined8 *)(unaff_RBP + 0x598) = *(undefined8 *)(unaff_RBP + 0x728);
        if (*(short *)(unaff_RBP + 0x62c) < 0x71ea) {
          *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + 0x2c;
          iVar19 = *(int *)(*(longlong *)(unaff_RBP + 0x598) + -0x94e);
          *(undefined1 *)(unaff_RBP + 0x938) = 0;
          *(bool *)(unaff_RBP + 0x938) = iVar19 == 0;
        }
        else {
          *(short *)(unaff_RBP + 0x61a) = -(-0x6a27 - *(short *)(unaff_RBP + 0x61a));
          if (0x61c0 < *(short *)(unaff_RBP + 0x61a)) goto code_r0x0001802727df;
          iVar19 = *(int *)(unaff_RBP + 0x790);
          uVar3 = *(undefined8 *)(*(longlong *)(unaff_RBP + 0xa78) + -0x6e2);
          *(longlong *)(unaff_RBP + 0x220) = *(longlong *)(unaff_RBP + 0x688) + -0x5c89;
          uVar4 = *(undefined8 *)(unaff_RBP + 0x220);
          *(undefined4 *)(plVar25 + -4) = 0x10;
          *(undefined4 *)(unaff_RBP + 0x21c) = 0x10;
          plVar25[-9] = (longlong)&UNK_18027370b;
          iVar19 = FUN_1801005e0(uVar3,iVar19 + -0x47c9,0,uVar4);
          *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + -0xe;
          *(int *)(unaff_RBP + 0x968) = iVar19 + 0x124f;
        }
        goto code_r0x000180271430;
      }
      lVar21 = plVar25[-2];
      plVar25 = plVar25 + -1;
      lVar28 = param_3;
    }
  }
  iVar19 = SUB164(auVar9 / auVar6,0) + -0x456676e2;
  *(short *)(unaff_RBP + 0x618) = (short)uVar23;
  *(ulonglong *)(unaff_RBP + 0x5f0) = (ulonglong)(uint)((int)lVar21 - iVar19) + 0x418;
  if (*(short *)(unaff_RBP + 0x618) < (short)iVar19) {
    iVar19 = *(int *)(**(longlong **)(unaff_RBP + 0x5f0) + -0x219d);
    *(int *)(unaff_RBP + 0x660) = -(-0x51 - *(int *)(unaff_RBP + 0x604));
    *(int *)(unaff_RBP + 0x6ec) = -(-0x1bb4 - iVar19);
  }
  else {
    *(ulonglong *)(unaff_RBP + 0x228) = unaff_RBP + 0x910;
    if (*(short *)(unaff_RBP + 0x652) < 0x2eb) {
      if ((**(byte **)(unaff_RBP + 0x228) & 1) == 0) {
        *(undefined4 *)(unaff_RBP + 0x660) = 0x10;
        *(undefined2 *)(unaff_RBP + 0x644) = 0x63f7;
      }
      else {
        *(undefined2 *)(unaff_RBP + 0x656) = 0x413;
        *(undefined4 *)(unaff_RBP + 0x660) = 0x5e;
      }
    }
    else if (*(short *)(unaff_RBP + 0x644) < 0x19e8) {
      *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + 0x6c;
      *(ulonglong *)(unaff_RBP + 0x708) =
           (ulonglong)*(uint *)(*(longlong *)(unaff_RBP + 0x918) + -0x7626) + 0x13af;
    }
    else if (*(short *)(unaff_RBP + 0x628) < 0x7a0e) {
      lVar27 = *(longlong *)(unaff_RBP + 0xa20);
      *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + 0x39;
      lVar21 = *(longlong *)(unaff_RBP + 0x6a8);
      iVar19 = *(int *)(unaff_RBP + 0x954);
      *(longlong *)(unaff_RBP + 0x38) = *(longlong *)(unaff_RBP + 0x980) + -0x7f78;
      *(longlong *)(unaff_RBP + 0x30) = *(longlong *)(unaff_RBP + 0x8f8) + -0x1735;
      uVar3 = *(undefined8 *)(unaff_RBP + 0x30);
      *(undefined **)((longlong)plVar26 + -0x28) = &UNK_180275333;
      uVar20 = FUN_1800ff190(lVar27 + -0x1c7,lVar21 + -0x2da7,uVar3,iVar19 + -0x1474);
      **(undefined4 **)(unaff_RBP + 0x38) = uVar20;
    }
    else {
      *(int *)(unaff_RBP + 0x2c) = *(int *)(unaff_RBP + 0x604) + -0x88;
      if (*(short *)(unaff_RBP + 0x62e) < 0x21a1) {
        if (*(short *)(unaff_RBP + 0x636) < 0xb51) {
          *(short *)(unaff_RBP + 0x648) = *(short *)(unaff_RBP + 0x648) + 0x72d;
          *(undefined2 *)(unaff_RBP + 0x366) = 0x36d7;
          *(ulonglong *)(unaff_RBP + 0x358) = unaff_RBP + 0x670;
          *(undefined **)((longlong)plVar26 + -8) = &UNK_1802728de;
          lVar27 = FUN_180746640();
          *(longlong *)(unaff_RBP + 0x350) = (longlong)plVar26 - lVar27;
          *(undefined8 *)(unaff_RBP + 0x348) = *(undefined8 *)(unaff_RBP + 0x358);
          if (*(short *)(unaff_RBP + 0x648) < *(short *)(unaff_RBP + 0x366)) {
            *(undefined4 *)(unaff_RBP + 0x660) = 0x16;
            *(undefined2 *)(unaff_RBP + 0x640) = 0x36c7;
          }
          else {
            *(longlong *)(*(longlong *)(unaff_RBP + 0x348) + 0x100) =
                 *(longlong *)(unaff_RBP + 0x350) + 0x75fd;
            *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + -4;
          }
        }
        else {
          lVar27 = *(longlong *)(*(longlong *)(unaff_RBP + 0x6b8) + -0x506);
          *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + 0x3e;
          *(longlong *)(unaff_RBP + 0x7d8) = -(-0x2e87 - lVar27);
        }
      }
      else {
        *(undefined4 *)(unaff_RBP + 0x660) = *(undefined4 *)(unaff_RBP + 0x2c);
        *(short *)(unaff_RBP + 0x62e) = *(short *)(unaff_RBP + 0x62e) + 0x28c2;
        *(ulonglong *)(unaff_RBP + 0x248) = unaff_RBP + 0x990;
        if (*(short *)(unaff_RBP + 0x62e) < 0x7353) {
          *(undefined4 *)(unaff_RBP + 0x660) = 0x3c;
          *(undefined2 *)(unaff_RBP + 0x632) = 0x2b81;
        }
        else {
          lVar27 = **(longlong **)(unaff_RBP + 0x248);
          *(short *)(unaff_RBP + 0x62e) = *(short *)(unaff_RBP + 0x62e) + 0x7f8c;
          *(longlong *)(unaff_RBP + 0x590) = lVar27 + -0x76ab;
          if (*(short *)(unaff_RBP + 0x62e) < 0x6de) {
            *(longlong *)(unaff_RBP + 0x788) = *(longlong *)(unaff_RBP + 0x590) + 0x64dd;
          }
          else {
code_r0x0001802727df:
            *(short *)(unaff_RBP + 0x634) = *(short *)(unaff_RBP + 0x634) + 0x2a4;
            if (*(short *)(unaff_RBP + 0x634) < 0x795c) {
              *(undefined4 *)(unaff_RBP + 0x4fc) =
                   *(undefined4 *)(*(longlong *)(unaff_RBP + 0x918) + -0x7626);
              if (*(short *)(unaff_RBP + 0x634) < 24999) {
                *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + 0xf;
                *(int *)(unaff_RBP + 0x6e8) = *(int *)(unaff_RBP + 0x4fc) + 0x2fd3;
                goto code_r0x000180271430;
              }
              *(short *)(unaff_RBP + 0x656) = *(short *)(unaff_RBP + 0x656) + 0x1656;
              if (*(short *)(unaff_RBP + 0x656) < 0x7f4) {
                *(undefined2 *)(unaff_RBP + 0x61a) = 0x2ba7;
                *(undefined4 *)(unaff_RBP + 0x660) = 0x89;
                goto code_r0x000180271430;
              }
              sVar1 = *(short *)(unaff_RBP + 0x656);
              *(undefined4 *)(unaff_RBP - 4) = *(undefined4 *)(unaff_RBP + 0x794);
              if (0x214 < sVar1) {
                iVar19 = *(int *)(unaff_RBP - 4);
                *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + -0x28;
                *(int *)(*(longlong *)(unaff_RBP + 0x7c0) + -0x6ae8) = iVar19 + -0x3b33;
                goto code_r0x000180271430;
              }
              *(int *)(unaff_RBP + 0x1dc) = *(int *)(unaff_RBP + 0x604) + 2;
              *(ulonglong *)(unaff_RBP + 0x1d0) = unaff_RBP + 0x7a0;
              if (0x9b7 < *(short *)(unaff_RBP + 0x654)) {
                *(undefined4 *)(unaff_RBP + 0x660) = *(undefined4 *)(unaff_RBP + 0x1dc);
                *(undefined8 *)(unaff_RBP + 0x1c8) = **(undefined8 **)(unaff_RBP + 0x1d0);
                if (*(short *)(unaff_RBP + 0x654) < 0x3d1d) {
                  *(short *)(unaff_RBP + 0x618) = *(short *)(unaff_RBP + 0x618) + 0x271;
                  *(ulonglong *)(unaff_RBP + 0x538) = unaff_RBP + 0x8e0;
                  if (*(short *)(unaff_RBP + 0x618) < 0x4caa) {
                    lVar27 = *(longlong *)(**(longlong **)(unaff_RBP + 0x538) + -0x4141);
                    *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + 0x4e;
                    *(longlong *)(unaff_RBP + 0x740) = -(-0x28a4 - (lVar27 + 8));
                  }
                  else if (*(short *)(unaff_RBP + 0x626) < 0x44ec) {
                    do {
                      *(short *)(unaff_RBP + 0x628) = *(short *)(unaff_RBP + 0x628) + 0x70a5;
                      if (*(short *)(unaff_RBP + 0x628) < 0x1c65) {
                        *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + -0x41;
                        *(longlong *)(unaff_RBP + 0x6a8) =
                             -(-0x2da7 - *(longlong *)(*(longlong *)(unaff_RBP + 0x7a0) + -0x1d1));
                        goto code_r0x000180271430;
                      }
                      *(longlong *)(unaff_RBP + 0x268) = *(longlong *)(unaff_RBP + 0x8e0) + -0x4141;
                      if (0x3830 < *(short *)(unaff_RBP + 0x61a)) {
                        *(short *)(unaff_RBP + 0x658) = *(short *)(unaff_RBP + 0x658) + 0x72b0;
                        if (*(short *)(unaff_RBP + 0x658) < 0xf00) {
                          iVar19 = *(int *)(*(longlong *)(unaff_RBP + 0x980) + -0x7f78);
                          *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + 0x2b;
                          *(undefined1 *)(unaff_RBP + 0x6f0) = 0;
                          *(bool *)(unaff_RBP + 0x6f0) =
                               *(int *)(unaff_RBP + 0x998) + -0x2b60 != iVar19;
                        }
                        else {
                          *(ulonglong *)(unaff_RBP + 0x288) = unaff_RBP + 0x670;
                          if (*(short *)(unaff_RBP + 0x654) < 0x2c6e) {
                            if (*(short *)(unaff_RBP + 0x65c) < 0x35e4) {
                              *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + 0x5e;
                              *(int *)(*(longlong *)(unaff_RBP + 0x7c0) + -0x6ae8) =
                                   *(int *)(unaff_RBP + 0x794) + -0x3b33;
                            }
                            else {
                              *(short *)(unaff_RBP + 0x64e) = *(short *)(unaff_RBP + 0x64e) + 0x1385
                              ;
                              *(ulonglong *)(unaff_RBP + 0x68) = unaff_RBP + 0x6b8;
                              if (*(short *)(unaff_RBP + 0x64e) < 0x6339) {
                                *(undefined4 *)(unaff_RBP + 0x660) = 2;
                                *(undefined2 *)(unaff_RBP + 0x646) = 0x2cbf;
                              }
                              else {
                                lVar27 = *(longlong *)(**(longlong **)(unaff_RBP + 0x68) + -0x506);
                                *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + 5;
                                *(undefined1 *)(unaff_RBP + 0x9f8) = 0;
                                *(bool *)(unaff_RBP + 0x9f8) =
                                     lVar27 == *(longlong *)(unaff_RBP + 0xa40) + -0x45c5;
                              }
                            }
                          }
                          else {
                            *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + -0x46;
                            *(int *)(unaff_RBP + 0x888) =
                                 *(int *)(*(longlong *)(*(longlong *)(unaff_RBP + 0x288) + 0x2a8) +
                                         -0x7626) + 0x392f;
                          }
                        }
                        goto code_r0x000180271430;
                      }
                      lVar27 = **(longlong **)(unaff_RBP + 0x268);
                      *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + -0x13;
                      *(longlong *)(unaff_RBP + 0x188) = lVar27 + 8;
                      if (*(short *)(unaff_RBP + 0x61a) < 0x3c9f) {
                        *(longlong *)(unaff_RBP + 0xa98) = *(longlong *)(unaff_RBP + 0x188) + 0x27c8
                        ;
                        goto code_r0x000180271430;
                      }
                      *(short *)(unaff_RBP + 0x628) = *(short *)(unaff_RBP + 0x628) + 0x7e26;
                      *(ulonglong *)(unaff_RBP + 0x110) = unaff_RBP + 0x670;
                      if (0x5bb6 < *(short *)(unaff_RBP + 0x628)) {
                        *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + 1;
                        iVar19 = *(int *)(*(longlong *)(*(longlong *)(unaff_RBP + 0x110) + 0x310) +
                                         -0x7f78);
                        *(undefined1 *)(unaff_RBP + 0x838) = 0;
                        *(bool *)(unaff_RBP + 0x838) =
                             iVar19 == *(int *)(unaff_RBP + 0x9a8) + -0x1f94;
                        goto code_r0x000180271430;
                      }
                      *(ulonglong *)(unaff_RBP + 0x198) = unaff_RBP + 0x750;
                      if (0xb56 < *(short *)(unaff_RBP + 0x65a)) goto code_r0x0001802755d6;
                      *(undefined8 *)(unaff_RBP + 0x5a0) = **(undefined8 **)(unaff_RBP + 0x198);
                      if (*(short *)(unaff_RBP + 0x65a) < 0x23af) {
                        iVar2 = *(int *)(*(longlong *)(unaff_RBP + 0x5a0) + -0x55e);
                        iVar19 = *(int *)(*(longlong *)(unaff_RBP + 0x918) + -0x7626);
                        *(undefined1 *)(unaff_RBP + 0x768) = 0;
                        *(int *)(unaff_RBP + 0x660) = *(int *)(unaff_RBP + 0x604) + -0x11;
                        *(bool *)(unaff_RBP + 0x768) = iVar2 != iVar19;
                        goto code_r0x000180271430;
                      }
                    } while (*(short *)(unaff_RBP + 0x62c) < 0x293e);
                    if ((*(byte *)(unaff_RBP + 0x938) & 1) == 0) {
                      *(undefined4 *)(unaff_RBP + 0x660) = 0x2b;
                      *(undefined2 *)(unaff_RBP + 0x638) = 0x6238;
                    }
                    else {
                      *(undefined2 *)(unaff_RBP + 0x64a) = 0x27d8;
                      *(undefined4 *)(unaff_RBP + 0x660) = 0xc;
                    }
                  }
                  else if (*(int *)(unaff_RBP + 0x79c) == 0x21f) {
                    *(undefined2 *)(unaff_RBP + 0x618) = 0x9ce;
                    *(undefined4 *)(unaff_RBP + 0x660) = 0x40;
                  }
                  else {
                    *(undefined2 *)(unaff_RBP + 0x636) = 0x1b2f;
                    *(undefined4 *)(unaff_RBP + 0x660) = 0xf;
                  }
                }
                else {
                  *(longlong *)(unaff_RBP + 0x850) =
                       *(longlong *)(*(longlong *)(unaff_RBP + 0x1c8) + -0x1d1) + 0x6ee9;
                }
                goto code_r0x000180271430;
              }
            }
            else {
              *(ulonglong *)(unaff_RBP + 0x48) = unaff_RBP + 0x8e8;
              *(longlong *)(unaff_RBP + 0x40) = *(longlong *)(unaff_RBP + 0x740) + -0x28a4;
              if (*(short *)(unaff_RBP + 0x618) < 0x78d0) {
                iVar19 = **(int **)(unaff_RBP + 0x48);
                iVar2 = *(int *)(unaff_RBP + 0x6ec);
                *(int *)(unaff_RBP + 0x660) = -(-8 - *(int *)(unaff_RBP + 0x604));
                lVar27 = *(longlong *)(unaff_RBP + 0x7f8);
                lVar21 = *(longlong *)(unaff_RBP + 0x750);
                uVar3 = *(undefined8 *)(unaff_RBP + 0x40);
                *(longlong *)(unaff_RBP - 0x20) = *(longlong *)(unaff_RBP + 0x7c0) + -0x6ae8;
                *(longlong *)(unaff_RBP - 0x28) = lVar21 + -0x55e;
                *(undefined8 *)((longlong)plVar26 + -0x10) = *(undefined8 *)(unaff_RBP - 0x28);
                *(undefined **)((longlong)plVar26 + -0x38) = &UNK_180275d53;
                uVar20 = FUN_1804dbfb0(uVar3,iVar19 + -0x52ed,iVar2 + -0x1bb4,lVar27 + -0x561d);
                **(undefined4 **)(unaff_RBP - 0x20) = uVar20;
                goto code_r0x000180271430;
              }
            }
code_r0x0001802755d6:
            *(undefined4 *)(unaff_RBP + 0x660) = 0x73;
            *(undefined2 *)(unaff_RBP + 0x622) = 0x1618;
          }
        }
      }
    }
  }
code_r0x000180271430:
  do {
    uVar23 = (ulonglong)*(uint *)(unaff_RBP + 0x660);
    *(ulonglong *)(unaff_RBP + 0x608) = uVar23;
    *(uint *)(unaff_RBP + 0x604) = *(uint *)(unaff_RBP + 0x660);
    *(ulonglong *)(unaff_RBP + 0x5f8) = uVar23 - 0x92;
  } while (0x91 < uVar23 && uVar23 - 0x92 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180271473. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802769b8 + *(int *)(&UNK_1802769b8 + *(longlong *)(unaff_RBP + 0x608) * 4)))
            (*(longlong *)(unaff_RBP + 0x608),
             &UNK_1802769b8 + *(int *)(&UNK_1802769b8 + *(longlong *)(unaff_RBP + 0x608) * 4));
  return;
}

