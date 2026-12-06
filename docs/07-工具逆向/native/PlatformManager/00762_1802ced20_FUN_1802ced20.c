
void FUN_1802ced20(longlong param_1,undefined8 param_2,ulonglong param_3)

{
  uint uVar1;
  undefined4 uVar2;
  byte *pbVar3;
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  longlong lVar11;
  longlong lVar12;
  undefined8 uVar13;
  ulonglong uVar14;
  longlong lVar15;
  int iVar16;
  longlong lVar17;
  undefined1 *puVar18;
  undefined1 *puVar19;
  ulonglong unaff_RBP;
  ulonglong uVar20;
  ulonglong unaff_RSI;
  short sVar21;
  longlong *plVar22;
  int *piVar23;
  
  uVar14 = func_0x00018038f878();
  uVar20 = unaff_RBP & 0x16;
  plVar22 = (longlong *)~param_3;
  auVar9._8_8_ = 0;
  auVar9._0_8_ = uVar14;
  auVar10._8_8_ = 0;
  auVar10._0_8_ = unaff_RSI;
  auVar9 = auVar9 * auVar10;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = auVar9._8_8_;
  uVar14 = SUB168(auVar9 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar14;
  auVar7._8_8_ = uVar14;
  auVar7._0_8_ = SUB168(auVar9 / auVar4,0);
  lVar15 = SUB168(auVar7 / auVar5,0);
  uVar14 = SUB168(auVar7 % auVar5,0);
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar15;
  puVar19 = &stack0xfffffffffffffff8;
  puVar18 = &stack0xfffffffffffffff8;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar14;
  auVar8._8_8_ = uVar14;
  auVar8._0_8_ = lVar15;
  auVar8 = auVar8 / auVar6;
  *auVar8._0_8_ = *auVar8._0_8_ + auVar8[0];
  sVar21 = *(short *)(uVar20 + 0x2c8);
  *(longlong *)(uVar20 - 0x48) = param_1 + 0x130;
  if (sVar21 < auVar8._0_2_) {
    lVar15 = **(longlong **)(uVar20 - 0x48);
    *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + -0x24;
    *(ulonglong *)(uVar20 + 0xf0) = uVar20 + 0x338;
    *(longlong *)(uVar20 + 0xe8) = lVar15 + -0x6021;
    if (*(short *)(uVar20 + 0x2c8) < 0x55ea) {
      lVar15 = **(longlong **)(uVar20 + 0xf0);
      *(longlong *)(uVar20 + 0xe0) = -(-1 - *(longlong *)(uVar20 + 0xe8));
      func_0x000180746610(lVar15 + -0x7c03,0,*(undefined8 *)(uVar20 + 0xe0));
      goto code_r0x0001802cc70c;
    }
    *(short *)(uVar20 + 0x2da) = *(short *)(uVar20 + 0x2da) + 0x1e3a;
    if (*(short *)(uVar20 + 0x2da) < 0x2f2e) {
      *(ulonglong *)(uVar20 + 0xb0) = uVar20 + 0x308;
      if (*(short *)(uVar20 + 0x2da) < 0x2a19) {
        *(undefined1 *)(uVar20 + 0xa7) = **(undefined1 **)(uVar20 + 0xb0);
        if (*(short *)(uVar20 + 0x2da) < 0x15f) {
          if ((*(byte *)(uVar20 + 0xa7) & 1) == 0) {
            *(undefined2 *)(uVar20 + 0x2c4) = 0x10f4;
            *(undefined4 *)(uVar20 + 0x2e0) = 5;
            goto code_r0x0001802cc70c;
          }
code_r0x0001802ce805:
          *(undefined2 *)(uVar20 + 0x2cc) = 0xa6d;
          *(undefined4 *)(uVar20 + 0x2e0) = 0x3f;
          goto code_r0x0001802cc70c;
        }
        *(short *)(uVar20 + 0x2ca) = *(short *)(uVar20 + 0x2ca) + 0x3863;
        sVar21 = *(short *)(uVar20 + 0x2ca);
        *(ulonglong *)(uVar20 - 0x50) = uVar20 + 0x480;
        if (sVar21 < 0x11f) {
          plVar22 = *(longlong **)(uVar20 - 0x50);
          lVar15 = *plVar22;
          sVar21 = *(short *)(uVar20 + 0x2ca);
          *(ulonglong *)(uVar20 - 0x58) = uVar20 + 0x4a8;
          *(longlong *)(uVar20 + 0x78) = lVar15 + -0x6cc3;
          if (0x23fb < sVar21) {
            *(undefined8 *)(uVar20 + 0x1f0) = *(undefined8 *)(uVar20 + 0x388);
            if (*(short *)(uVar20 + 0x2dc) < 29000) {
              *(undefined8 *)(uVar20 + 0x1e8) = *(undefined8 *)(uVar20 + 1000);
              *(longlong *)(uVar20 + 0x1e0) = *(longlong *)(uVar20 + 0x1f0) + -0x45c8;
              if (*(short *)(uVar20 + 0x2dc) < 0x5f7f) {
                *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + 0x1b;
                lVar15 = **(longlong **)(uVar20 + 0x1e0);
                *(undefined1 *)(uVar20 + 0x4c0) = 0;
                *(bool *)(uVar20 + 0x4c0) = lVar15 == *(longlong *)(uVar20 + 0x1e8) + -0x2971;
                goto code_r0x0001802cc70c;
              }
              if (0x1d38 < *(short *)(uVar20 + 0x2ce)) {
                *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + -0x28;
                uVar13 = *(undefined8 *)(*(longlong *)(uVar20 + 0x4a8) + -0x7ba7);
                *(undefined8 *)(uVar20 - 0x60) = 0xc3e7ebaa172b01f0;
                lVar15 = func_0x00018074668e(uVar13);
                *(longlong *)(uVar20 + 0x348) = lVar15 + 0x3785;
                goto code_r0x0001802cc70c;
              }
              *(ulonglong *)(uVar20 + 0x168) = uVar20 + 0x328;
              if (*(short *)(uVar20 + 0x2c4) < 0x2d2d) {
                uVar1 = *(uint *)(**(longlong **)(uVar20 + 0x168) + -0x33a2);
                *(undefined1 *)(uVar20 + 0x360) = 0;
                *(bool *)(uVar20 + 0x360) = 0x40 < uVar1;
                *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + 0x32;
                goto code_r0x0001802cc70c;
              }
              sVar21 = *(short *)(uVar20 + 0x2d2) + 0x7662;
              plVar22 = (longlong *)CONCAT62((int6)((ulonglong)plVar22 >> 0x10),sVar21);
              *(short *)(uVar20 + 0x2d2) = sVar21;
              *(longlong *)(uVar20 + 0x288) = *(longlong *)(uVar20 + 0x340) + -0x5c64;
              if (*(short *)(uVar20 + 0x2d2) < 0x2e8a) {
                uVar1 = **(uint **)(uVar20 + 0x288);
                *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + -0x1f;
                *(ulonglong *)(uVar20 + 0x3b0) = (ulonglong)uVar1 + 0xacc;
                goto code_r0x0001802cc70c;
              }
              goto code_r0x0001802cce9c;
            }
            if (*(short *)(uVar20 + 0x2ea) < 0x3beb) {
              *(ulonglong *)(uVar20 + 0x180) = uVar20 + 0x3d9;
              if (*(short *)(uVar20 + 0x2ea) < 0x3fc6) {
                if ((**(byte **)(uVar20 + 0x180) & 1) == 0) {
                  *(undefined2 *)(uVar20 + 0x2d8) = 0x56b;
                  *(undefined4 *)(uVar20 + 0x2e0) = 0x3b;
                }
                else {
                  *(undefined4 *)(uVar20 + 0x2e0) = 0x13;
                  *(undefined2 *)(uVar20 + 0x2ee) = 0x3fb9;
                }
                goto code_r0x0001802cc70c;
              }
              if (*(short *)(uVar20 + 0x2ca) < 0x2115) {
                *(short *)(uVar20 + 0x2ca) = *(short *)(uVar20 + 0x2ca) + 0x5ea5;
                *(ulonglong *)(uVar20 + 0x128) = uVar20 + 0x2f0;
                if (*(short *)(uVar20 + 0x2ca) < 0x43d0) {
                  sVar21 = *(short *)(uVar20 + 0x2d6);
                  *(ulonglong *)(uVar20 - 0x68) = uVar20 + 0x3b8;
                  if (0x39d0 < sVar21) goto code_r0x0001802ce9f5;
                  *(int *)(*(longlong *)(uVar20 + 0x378) + -0x5a4) =
                       **(int **)(uVar20 - 0x68) + -0x6819;
                  *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + -4;
                }
                else {
                  *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + -4;
                  lVar15 = *(longlong *)
                            (*(longlong *)(*(longlong *)(uVar20 + 0x128) + 0x1b8) + -0x7ba7);
                  *(undefined1 *)(uVar20 + 0x410) = 0;
                  *(bool *)(uVar20 + 0x410) = lVar15 == *(longlong *)(uVar20 + 1000) + -0x2971;
                }
                goto code_r0x0001802cc70c;
              }
              goto code_r0x0001802ce4bf;
            }
            goto code_r0x0001802cde0c;
          }
          uVar13 = *(undefined8 *)(uVar20 - 0x58);
          *(short *)(uVar20 + 0x2ca) = *(short *)(uVar20 + 0x2ca) + 0x4faa;
          *(undefined8 *)(uVar20 + 0x80) = uVar13;
          if (*(short *)(uVar20 + 0x2ca) < 0x7612) {
            *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + 0x25;
            *(longlong *)(uVar20 + 0x70) = **(longlong **)(uVar20 + 0x80) + -0x7ba7;
            uVar13 = FUN_1802ced20(*(undefined8 *)(uVar20 + 0x78));
            **(undefined8 **)(uVar20 + 0x70) = uVar13;
            goto code_r0x0001802cc70c;
          }
          sVar21 = *(short *)(uVar20 + 0x2ca);
          *(ulonglong *)(uVar20 - 0x40) = uVar20 + 0x410;
          if (sVar21 < 0x6c24) {
            if ((**(byte **)(uVar20 - 0x40) & 1) == 0) {
              *(undefined2 *)(uVar20 + 0x2ce) = 0x7be4;
              *(undefined4 *)(uVar20 + 0x2e0) = 0x36;
            }
            else {
              *(undefined4 *)(uVar20 + 0x2e0) = 0x2a;
              *(undefined2 *)(uVar20 + 0x2c2) = 0x42ac;
            }
            goto code_r0x0001802cc70c;
          }
        }
        else {
code_r0x0001802ce4bf:
          plVar22 = (longlong *)(uVar20 + 0x2f0);
          *(short *)(uVar20 + 0x2be) = *(short *)(uVar20 + 0x2be) + 0x6412;
          *(longlong **)(uVar20 + 400) = plVar22;
          if (0x5b9a < *(short *)(uVar20 + 0x2be)) goto code_r0x0001802cce9c;
          *(longlong *)(uVar20 + 0x188) = *(longlong *)(uVar20 + 400) + 0x1b0;
          if (*(short *)(uVar20 + 0x2be) < 0x5a27) {
            lVar15 = **(longlong **)(uVar20 + 0x188);
            *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + 0xd;
            lVar15 = *(longlong *)(lVar15 + -0x3af0);
            *(undefined1 *)(uVar20 + 0x412) = 0;
            *(bool *)(uVar20 + 0x412) = lVar15 == *(longlong *)(uVar20 + 1000) + -0x2971;
            goto code_r0x0001802cc70c;
          }
          sVar21 = *(short *)(uVar20 + 0x2cc);
          *(ulonglong *)(uVar20 - 0x38) = uVar20 + 0x2f0;
          if (sVar21 < 0x1af9) {
            *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + -0x3e;
            *(undefined8 *)(uVar20 + 0x98) = *(undefined8 *)(*(longlong *)(uVar20 - 0x38) + 0x198);
            if (*(short *)(uVar20 + 0x2cc) < 0x472d) {
              *(undefined4 *)(*(longlong *)(uVar20 + 0x98) + -0x2725) = 2;
            }
            else {
              do {
                if (0xaeb < *(short *)(uVar20 + 0x2d2)) goto code_r0x0001802cd355;
                *(short *)(uVar20 + 0x2d2) = -(-0x726 - *(short *)(uVar20 + 0x2d2));
                *(ulonglong *)(uVar20 + 0x118) = uVar20 + 0x2f0;
                if (*(short *)(uVar20 + 0x2d2) < 0x3bf0) {
                  if (*(longlong *)(*(longlong *)(uVar20 + 0x118) + 0xc0) - 0xaccU <
                      *(longlong *)(uVar20 + 0x468) - 0x58a7U) goto code_r0x0001802cebda;
                  *(undefined2 *)(uVar20 + 0x2c6) = 0x6c3e;
                  *(undefined4 *)(uVar20 + 0x2e0) = 0x20;
                  goto code_r0x0001802cc70c;
                }
                plVar22 = (longlong *)(*(longlong *)(uVar20 + 0x4a8) + -0x7ba7);
                sVar21 = *(short *)(uVar20 + 0x2ea);
                *(ulonglong *)(uVar20 - 0x28) = uVar20 + 1000;
                *(longlong **)(uVar20 - 0x30) = plVar22;
                if (sVar21 < 0x23e2) goto code_r0x0001802cceef;
                lVar15 = **(longlong **)(uVar20 - 0x28);
                lVar11 = **(longlong **)(uVar20 - 0x30);
                *(short *)(uVar20 + 0x2ea) = *(short *)(uVar20 + 0x2ea) + 0x5b1c;
                *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + -0x26;
                *(bool *)(uVar20 + 0xdf) = lVar11 != lVar15 + -0x2971;
                if (0x1f42 < *(short *)(uVar20 + 0x2ea)) {
                  *(longlong *)(uVar20 + 0x1a8) = *(longlong *)(uVar20 + 0x340) + -0x5c64;
                  if (*(short *)(uVar20 + 0x2d4) < 0x141b) goto code_r0x0001802ce0c4;
                  iVar16 = **(int **)(uVar20 + 0x1a8);
                  *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + -0x2d;
                  *(int *)(uVar20 + 0x3c8) = -(-0x73c - iVar16);
                  goto code_r0x0001802cc70c;
                }
                *(ulonglong *)(uVar20 + 0xf8) = uVar20 + 0x3d9;
              } while (0x6bfb < *(short *)(uVar20 + 0x2ea));
              pbVar3 = *(byte **)(uVar20 + 0xf8);
              *pbVar3 = 0;
              *pbVar3 = *(byte *)(uVar20 + 0xdf) & 1;
            }
            goto code_r0x0001802cc70c;
          }
          if (*(short *)(uVar20 + 0x2c8) < 0x541f) {
            plVar22 = *(longlong **)(*(longlong *)(uVar20 + 0x440) + -1);
            *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + 0x12;
            *(longlong *)(uVar20 + 0x338) = -(-0x7c03 - *plVar22);
            goto code_r0x0001802cc70c;
          }
        }
        goto code_r0x0001802cc94d;
      }
code_r0x0001802cd355:
      *(short *)(uVar20 + 0x2ce) = -(-0x6e01 - *(short *)(uVar20 + 0x2ce));
      *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + 0x17;
      *(ulonglong *)(uVar20 + 0xd0) = uVar20 + 0x440;
      *(int *)(uVar20 + 0xcc) = *(int *)(uVar20 + 0x3bc) + -0x3f39;
      if (*(short *)(uVar20 + 0x2ce) < 0x770e) {
        uVar2 = *(undefined4 *)(uVar20 + 0xcc);
        *(longlong *)(uVar20 - 0x80) = **(longlong **)(uVar20 + 0xd0) + -1;
        uVar13 = FUN_18008b400(uVar2);
        *(undefined8 *)**(undefined8 **)(uVar20 - 0x80) = uVar13;
        goto code_r0x0001802cc70c;
      }
      *(short *)(uVar20 + 0x2c6) = -(-0x7baf - *(short *)(uVar20 + 0x2c6));
      *(ulonglong *)(uVar20 + 0x208) = uVar20 + 0x440;
      if (*(short *)(uVar20 + 0x2c6) < 0x7154) {
        *(short *)(uVar20 + 0x2c6) = -(-0x3d82 - *(short *)(uVar20 + 0x2c6));
        sVar21 = *(short *)(uVar20 + 0x2c6);
        *(undefined8 *)(uVar20 - 0x20) = **(undefined8 **)(uVar20 + 0x208);
        if (sVar21 < 0x567c) {
          lVar15 = *(longlong *)(*(longlong *)(uVar20 - 0x20) + -1);
          *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + -5;
          *(undefined1 *)(uVar20 + 0x460) = 0;
          *(bool *)(uVar20 + 0x460) = lVar15 == *(longlong *)(uVar20 + 0x4c8) + -0x5437;
          goto code_r0x0001802cc70c;
        }
        *(ulonglong *)(uVar20 + 0x1a0) = uVar20 + 0x4a8;
        puVar18 = &stack0xfffffffffffffff8;
        if (*(short *)(uVar20 + 0x2c8) < 0x454a) {
          uVar13 = *(undefined8 *)(**(longlong **)(uVar20 + 0x1a0) + -0x7ba7);
          *(undefined8 *)(uVar20 + 0x198) = 0x431912c00428fb83;
          lVar15 = func_0x00018074668e(uVar13);
          *(longlong *)(uVar20 + 0x420) = lVar15 + 0x6021;
          *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + 8;
          goto code_r0x0001802cc70c;
        }
code_r0x0001802cd800:
        do {
          while( true ) {
            *(undefined2 *)(uVar20 + 0x6e) = 0x83b;
            *(ulonglong *)(uVar20 + 0x60) = uVar20 + 0x2f0;
            *(undefined **)(puVar18 + -8) = &UNK_1802cd823;
            lVar15 = FUN_180746640(uVar20 + 0x2f0,0x10,0x10);
            lVar15 = -lVar15;
            *(longlong *)(uVar20 + 0x58) = (longlong)puVar18 + lVar15;
            *(undefined8 *)(uVar20 + 0x50) = *(undefined8 *)(uVar20 + 0x60);
            *(int *)(uVar20 + 0x4c) = *(int *)(uVar20 + 0x2ac) + -0x23;
            if (*(short *)(uVar20 + 0x6e) <= *(short *)(uVar20 + 0x2be)) {
              *(undefined4 *)(uVar20 + 0x2e0) = *(undefined4 *)(uVar20 + 0x4c);
              *(longlong *)(*(longlong *)(uVar20 + 0x50) + 0x198) =
                   *(longlong *)(uVar20 + 0x58) + 0x2725;
              *(undefined8 *)(uVar20 + 0x30) = 0x71f042850582154f;
              *(undefined8 *)(uVar20 + 0x28) = 0x10;
              *(undefined **)(puVar18 + lVar15 + -8) = &UNK_1802cdaf2;
              lVar11 = FUN_180746640();
              lVar11 = -lVar11;
              *(undefined1 **)(uVar20 + 0x440) = puVar18 + lVar11 + lVar15 + 1;
              *(undefined **)(puVar18 + lVar11 + lVar15 + -8) = &UNK_1802cdb15;
              lVar12 = FUN_180746640();
              *(undefined1 **)(uVar20 + 0x340) = puVar18 + ((lVar11 + lVar15) - lVar12) + 0x5c64;
              goto code_r0x0001802cc70c;
            }
            *(undefined2 *)(uVar20 + 0xca) = 0x6f99;
            *(ulonglong *)(uVar20 + 0xc0) = uVar20 + 0x2f0;
            *(undefined **)(puVar18 + lVar15 + -8) = &UNK_1802cd456;
            lVar11 = FUN_180746640(uVar20 + 0x2f0,0x10,0x10);
            lVar11 = -lVar11;
            *(undefined1 **)(uVar20 + 0x240) = puVar18 + lVar11 + lVar15;
            *(undefined8 *)(uVar20 + 0xb8) = *(undefined8 *)(uVar20 + 0xc0);
            if (*(short *)(uVar20 + 0x2be) < *(short *)(uVar20 + 0xca)) break;
            sVar21 = *(short *)(uVar20 + 0x2d4);
            *(ulonglong *)(uVar20 - 0x10) = uVar20 + 0x4b0;
            puVar18 = puVar18 + lVar11 + lVar15;
            if (0x722 < sVar21) {
              if (**(int **)(uVar20 - 0x10) == 0x60ab) {
                *(undefined4 *)(uVar20 + 0x2e0) = 0xd;
                *(undefined2 *)(uVar20 + 0x2ca) = 0x61ad;
              }
              else {
                *(undefined4 *)(uVar20 + 0x2e0) = 0x10;
                *(undefined2 *)(uVar20 + 0x2d6) = 0x1583;
              }
              goto code_r0x0001802cc70c;
            }
          }
          *(longlong *)(uVar20 + 0x238) = *(longlong *)(uVar20 + 0xb8) + 0x98;
          if (0x5f35 < *(short *)(uVar20 + 0x2be)) goto code_r0x0001802cdcf0;
          plVar22 = *(longlong **)(uVar20 + 0x238);
          *plVar22 = *(longlong *)(uVar20 + 0x240) + 0x45c8;
          *(undefined2 *)(uVar20 + 0x236) = 0x6c8c;
          *(undefined **)(puVar18 + lVar11 + lVar15 + -8) = &UNK_1802cca1d;
          lVar12 = FUN_180746640(plVar22,0x10,0x10);
          lVar12 = -lVar12;
          puVar19 = puVar18 + lVar12 + lVar11 + lVar15;
          *(undefined1 **)(uVar20 + 0x228) = puVar18 + lVar12 + lVar11 + lVar15;
          *(int *)(uVar20 + 0x224) = *(int *)(uVar20 + 0x2ac) + 0x2b;
          if (*(short *)(uVar20 + 0x2be) < *(short *)(uVar20 + 0x236)) {
            *(undefined4 *)(uVar20 + 0x2e0) = *(undefined4 *)(uVar20 + 0x224);
            lVar17 = *(longlong *)(uVar20 + 0x228) + 0x33a2;
            *(longlong *)(uVar20 + 0x328) = lVar17;
            *(undefined8 *)(uVar20 + 0x10) = 0;
            *(undefined **)(puVar18 + lVar12 + lVar11 + lVar15 + -8) = &UNK_1802cdd95;
            lVar17 = FUN_180746640(0,lVar17,0x10);
            *(longlong *)(uVar20 + 0x4a0) =
                 *(longlong *)(uVar20 + 0x10) -
                 ((*(longlong *)(uVar20 + 0x10) -
                  (longlong)(puVar18 + ((lVar12 + lVar11 + lVar15) - lVar17))) +
                 *(longlong *)(uVar20 + 0x10) + -0x3af0);
            goto code_r0x0001802cc70c;
          }
code_r0x0001802ce9f5:
          *(short *)(uVar20 + 0x2c0) = *(short *)(uVar20 + 0x2c0) + 0x390e;
          *(ulonglong *)(uVar20 + 0x218) = uVar20 + 0x2f0;
          puVar18 = puVar19;
        } while (0x5c96 < *(short *)(uVar20 + 0x2c0));
        if ((*(byte *)(*(longlong *)(uVar20 + 0x218) + 0x121) & 1) == 0) {
          *(undefined2 *)(uVar20 + 0x2d2) = 0x7373;
          *(undefined4 *)(uVar20 + 0x2e0) = 0x39;
          goto code_r0x0001802cc70c;
        }
code_r0x0001802cebda:
        *(undefined4 *)(uVar20 + 0x2e0) = 0x2e;
        *(undefined2 *)(uVar20 + 0x2ec) = 0x780c;
        goto code_r0x0001802cc70c;
      }
      *(undefined8 *)(uVar20 + 0x108) = *(undefined8 *)(uVar20 + 0x378);
      if (*(short *)(uVar20 + 0x2d4) < 0x7822) {
        *(undefined4 *)(*(longlong *)(uVar20 + 0x108) + -0x5a4) = 0;
        *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + -7;
        goto code_r0x0001802cc70c;
      }
    }
    else {
      *(short *)(uVar20 + 0x2ce) = *(short *)(uVar20 + 0x2ce) + 0x7fbd;
      *(ulonglong *)(uVar20 + 0x298) = uVar20 + 0x2f0;
      if (*(short *)(uVar20 + 0x2ce) < 0x1167) {
        uVar13 = *(undefined8 *)(*(longlong *)(uVar20 + 0x298) + 0x58);
        *(int *)(uVar20 + 0x2e0) = -(-0xf - *(int *)(uVar20 + 0x2ac));
        *(int *)(uVar20 + 0x3bc) = -(-0x3f39 - ((int)uVar13 + -0x3784));
        goto code_r0x0001802cc70c;
      }
      *(short *)(uVar20 + 0x2c4) = *(short *)(uVar20 + 0x2c4) + 0x85c;
      if (*(short *)(uVar20 + 0x2c4) < 0x1b38) {
        if ((*(byte *)(uVar20 + 0x360) & 1) == 0) {
          *(undefined4 *)(uVar20 + 0x2e0) = 0x1c;
          *(undefined2 *)(uVar20 + 0x2d4) = 0x67e0;
          goto code_r0x0001802cc70c;
        }
        goto code_r0x0001802ce805;
      }
      *(ulonglong *)(uVar20 + 0xa8) = uVar20 + 0x2f0;
      if (0x6eb < *(short *)(uVar20 + 0x2d4)) {
        iVar16 = *(int *)(*(longlong *)(uVar20 + 0xa8) + 0xb8);
        *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + 0x23;
        piVar23 = (int *)(*(longlong *)(uVar20 + 0x378) + -0x5a4);
        *piVar23 = iVar16 + -0x59f0;
        *(int *)(uVar20 + 0x4b0) = *piVar23 + 0x60ab;
        goto code_r0x0001802cc70c;
      }
code_r0x0001802ce0c4:
      if (*(short *)(uVar20 + 0x2be) < 0x747b) {
        *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + -0x31;
        *(longlong *)(*(longlong *)(uVar20 + 0x388) + -0x45c8) =
             *(longlong *)(uVar20 + 0x318) + -0x21de;
        goto code_r0x0001802cc70c;
      }
      *(short *)(uVar20 + 0x2be) = -(-0x4dac - *(short *)(uVar20 + 0x2be));
      if (*(short *)(uVar20 + 0x2be) < 0x7de6) {
        *(ulonglong *)(uVar20 + 0x200) = uVar20 + 0x2f0;
        if (0x485f < *(short *)(uVar20 + 0x2be)) goto code_r0x0001802cd800;
        if ((*(byte *)(*(longlong *)(uVar20 + 0x200) + 0x122) & 1) == 0) {
          *(undefined2 *)(uVar20 + 0x2dc) = 0x39a6;
          *(undefined4 *)(uVar20 + 0x2e0) = 0x11;
          goto code_r0x0001802cc70c;
        }
        goto code_r0x0001802cebda;
      }
      *(short *)(uVar20 + 0x2be) = *(short *)(uVar20 + 0x2be) + 0x7db7;
      *(undefined8 *)(uVar20 + 0x40) = *(undefined8 *)(uVar20 + 0x388);
      if (*(short *)(uVar20 + 0x2be) < 0x424e) {
        lVar15 = *(longlong *)(*(longlong *)(uVar20 + 0x40) + -0x45c8);
        *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + -3;
        *(longlong *)(uVar20 + 0x3e0) = lVar15 + 0x7cc1;
        goto code_r0x0001802cc70c;
      }
    }
  }
  else {
code_r0x0001802cceef:
    *(undefined8 *)(uVar20 + 0x248) = *(undefined8 *)(uVar20 + 0x440);
    if (*(short *)(uVar20 + 0x2c8) < 0x438d) {
      *(int *)(uVar20 + 0x2e0) = -(-0x25 - *(int *)(uVar20 + 0x2ac));
      *(longlong *)(uVar20 + 0x448) = **(longlong **)(*(longlong *)(uVar20 + 0x248) + -1) + 0x788d;
      goto code_r0x0001802cc70c;
    }
code_r0x0001802cce9c:
    *(ulonglong *)(uVar20 + 0x170) = uVar20 + 1000;
    if (0x42c3 < *(short *)(uVar20 + 0x2d4)) {
      lVar15 = **(longlong **)(uVar20 + 0x170);
      *(int *)(uVar20 + 0x2e0) = *(int *)(uVar20 + 0x2ac) + 0x1e;
      *(longlong *)(*(longlong *)(uVar20 + 0x4a8) + -0x7ba7) = lVar15 + -0x2971;
      goto code_r0x0001802cc70c;
    }
code_r0x0001802cde0c:
    *(ulonglong *)(uVar20 + 8) = uVar20 + 0x2f0;
    if (0x229e < *(short *)(uVar20 + 0x2be)) {
      *(int *)(uVar20 + 0x2e0) = -(-0x13 - *(int *)(uVar20 + 0x2ac));
      *(longlong *)(*(longlong *)(uVar20 + 0x4a0) + -0x3af0) =
           *(longlong *)(*(longlong *)(uVar20 + 8) + 0x128) + -0x79ba;
      goto code_r0x0001802cc70c;
    }
code_r0x0001802cc94d:
    if (*(short *)(uVar20 + 0x2ee) < 0x421c) {
      iVar16 = *(int *)(uVar20 + 0x2ac) + 0x2d;
      *(int *)(uVar20 + 0x2e0) = iVar16;
      func_0x00018074608e(*(undefined8 *)(*(longlong *)(uVar20 + 0x4a8) + -0x7ba7),iVar16,plVar22);
      goto code_r0x0001802cc70c;
    }
  }
code_r0x0001802cdcf0:
  *(undefined2 *)(uVar20 + 0x2ea) = 0x7073;
  *(undefined4 *)(uVar20 + 0x2e0) = 0x3c;
code_r0x0001802cc70c:
  do {
    uVar14 = (ulonglong)*(uint *)(uVar20 + 0x2e0);
    *(ulonglong *)(uVar20 + 0x2b0) = uVar14;
    *(uint *)(uVar20 + 0x2ac) = *(uint *)(uVar20 + 0x2e0);
    *(ulonglong *)(uVar20 + 0x2a0) = uVar14 - 0x40;
  } while (0x3f < uVar14 && uVar14 - 0x40 != 0);
                    /* WARNING: Could not emulate address calculation at 0x0001802cc73e */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802cec1c + *(int *)(&UNK_1802cec1c + *(longlong *)(uVar20 + 0x2b0) * 4)))
            (*(longlong *)(uVar20 + 0x2b0),
             &UNK_1802cec1c + *(int *)(&UNK_1802cec1c + *(longlong *)(uVar20 + 0x2b0) * 4));
  return;
}

