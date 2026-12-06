
/* WARNING: Instruction at (ram,0x0001802dcea2) overlaps instruction at (ram,0x0001802dce9e)
    */
/* WARNING: Removing unreachable block (ram,0x0001802dce7c) */

void FUN_1802dcca0(longlong param_1,longlong param_2,ulonglong param_3,ulonglong param_4)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auVar4 [16];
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
  char cVar15;
  int iVar16;
  undefined4 uVar17;
  longlong lVar18;
  char *pcVar19;
  longlong lVar20;
  longlong lVar21;
  ulonglong uVar22;
  longlong unaff_RBX;
  longlong **pplVar23;
  ulonglong *puVar24;
  ulonglong *puVar25;
  undefined1 *puVar26;
  undefined1 *puVar27;
  longlong *unaff_RBP;
  ulonglong unaff_RSI;
  ulonglong unaff_R12;
  longlong unaff_R13;
  longlong unaff_R14;
  longlong unaff_R15;
  float10 in_ST0;
  undefined8 auStack_38 [4];
  longlong *plStack_18;
  
  lVar18 = func_0x000180319631();
  puVar24 = (ulonglong *)&stack0xfffffffffffffff8;
  if (unaff_R14 == *(longlong *)(unaff_R15 + 0x1f)) {
    pcVar19 = (char *)0x18;
code_r0x0001802dce18:
    *(ulonglong **)((longlong)unaff_RBP + 0x15) = puVar24;
    *(ulonglong *)((longlong)puVar24 + -8) = unaff_R12;
    LOCK();
    *(ulonglong *)(param_4 + 0x19) = param_3;
    UNLOCK();
    puVar25 = (ulonglong *)((longlong)puVar24 + 8);
    lVar18 = 0x6215;
    *pcVar19 = *pcVar19 + (char)pcVar19;
code_r0x0001802dcff6:
    unaff_RBP[0xec] = (longlong)pcVar19 - param_2;
    unaff_RBP[0xeb] = lVar18;
    if ((short)unaff_RBP[0xfc] < *(short *)((longlong)unaff_RBP + 0x77e)) {
      *(longlong *)unaff_RBP[0xeb] = unaff_RBP[0xec];
      goto code_r0x0001802dce9e;
    }
    unaff_RBP[0x78] = (longlong)unaff_RBP + 0xab4;
    if (*(short *)((longlong)unaff_RBP + 0x7fc) < 0x1f3e) {
      unaff_RBP[0x3f] = (longlong)(unaff_RBP + 0x19f);
      if (0x6cf2 < *(short *)((longlong)unaff_RBP + 0x7fe)) goto code_r0x0001802e06a8;
      unaff_RBP[0x70] = *(longlong *)unaff_RBP[0x3f];
      if (*(short *)((longlong)unaff_RBP + 0x7fe) < 0x7f02) {
        *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + 0x66;
        *(undefined4 *)(unaff_RBP[0x70] + -0x31) = 0;
        goto code_r0x0001802dce9e;
      }
      *(short *)((longlong)unaff_RBP + 0x7d4) = *(short *)((longlong)unaff_RBP + 0x7d4) + 0x50ed;
      unaff_RBP[0xc6] = unaff_RBP[0x193] + -0x60e;
      if (0x61f5 < *(short *)((longlong)unaff_RBP + 0x7d4)) {
        *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + 0x4f;
        *(short *)((longlong)unaff_RBP + 0x7d4) =
             -(-0x50f - *(short *)((longlong)unaff_RBP + 0x7d4));
        unaff_RBP[199] = (longlong)(unaff_RBP + 0x17f);
        unaff_RBP[0xc5] = unaff_RBP[0x104] + -0x204e;
        if (0x968 < *(short *)((longlong)unaff_RBP + 0x7d4)) {
          iVar16 = *(int *)unaff_RBP[199];
          uVar3 = *(undefined8 *)unaff_RBP[0xc6];
          uVar2 = *(undefined8 *)unaff_RBP[0xc5];
          *(int *)((longlong)unaff_RBP + 0x624) = *(int *)((longlong)unaff_RBP + 0xb4c) + -0x2118;
          uVar17 = *(undefined4 *)((longlong)unaff_RBP + 0x624);
          *(undefined **)((longlong)puVar25 + -0x28) = &UNK_1802dd815;
          uVar17 = FUN_180085310(uVar2,iVar16 + -0x200c,uVar3,uVar17);
          *(undefined4 *)(unaff_RBP + 0xc4) = uVar17;
          goto code_r0x0001802dce9e;
        }
        goto code_r0x0001802e08b8;
      }
      *(undefined2 *)((longlong)unaff_RBP + 0x34e) = 0x1de;
      unaff_RBP[0x68] = (longlong)(unaff_RBP + 0x102);
      *(undefined **)((longlong)puVar25 + -8) = &UNK_1802def7b;
      lVar18 = FUN_180746640(unaff_RBP + 0x102,0x10,0x10);
      lVar18 = -lVar18;
      puVar26 = (undefined1 *)((longlong)puVar25 + lVar18);
      puVar27 = (undefined1 *)((longlong)puVar25 + lVar18);
      unaff_RBP[0x67] = (longlong)puVar25 + lVar18;
      unaff_RBP[0x66] = unaff_RBP[0x68] + 0x128;
      if (*(short *)((longlong)unaff_RBP + 0x34e) <= *(short *)((longlong)unaff_RBP + 0x7fe)) {
        *(longlong *)unaff_RBP[0x66] = unaff_RBP[0x67] + 0x2764;
        *unaff_RBP = 0;
        unaff_RBP[-1] = 0x10;
        *(undefined **)((longlong)puVar25 + lVar18 + -8) = &UNK_1802e1efc;
        lVar20 = FUN_180746640();
        lVar20 = -lVar20;
        *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + 6;
        unaff_RBP[0x178] = (longlong)((longlong)puVar25 + lVar20 + lVar18 + 0x1ad0);
        *(undefined **)((longlong)puVar25 + lVar20 + lVar18 + -8) = &UNK_1802e1f2a;
        lVar21 = FUN_180746640();
        unaff_RBP[0x11d] =
             *unaff_RBP -
             ((*unaff_RBP - (longlong)((longlong)puVar25 + ((lVar20 + lVar18) - lVar21))) +
             *unaff_RBP + -0x3a51);
        goto code_r0x0001802dce9e;
      }
      *(short *)((longlong)unaff_RBP + 0x7c2) = *(short *)((longlong)unaff_RBP + 0x7c2) + 0x4124;
      *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + -99;
      unaff_RBP[0x2c] = (longlong)(unaff_RBP + 0x102);
      if (*(short *)((longlong)unaff_RBP + 0x7c2) < 0x7675) {
        unaff_RBP[0x41] = unaff_RBP[0x2c] + 0x240;
        if (*(short *)((longlong)unaff_RBP + 0x7c2) < 0x55cf) {
          unaff_RBP[0xa0] = *(longlong *)unaff_RBP[0x41] + -0x132a;
          if (0x3a1a < *(short *)((longlong)unaff_RBP + 0x7c2)) {
            *(undefined4 *)unaff_RBP[0xa0] = 4;
            goto code_r0x0001802dce9e;
          }
          unaff_RBP[0x99] = (longlong)(unaff_RBP + 0x15c);
          if (*(short *)((longlong)unaff_RBP + 0x7fe) < 0x3d0c) {
            lVar18 = *(longlong *)unaff_RBP[0x99];
            *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + -0x46;
            *(longlong *)(unaff_RBP[0x15a] + -0x5e63) = lVar18 + -0x1af7;
            goto code_r0x0001802dce9e;
          }
          goto code_r0x0001802df0ba;
        }
        if (*(short *)((longlong)unaff_RBP + 0x7de) < 0x26b6) goto code_r0x0001802e0f40;
        *(short *)((longlong)unaff_RBP + 0x7de) = *(short *)((longlong)unaff_RBP + 0x7de) + 0x433d;
        unaff_RBP[0xde] = (longlong)(unaff_RBP + 0x109);
        if (0x53c7 < *(short *)((longlong)unaff_RBP + 0x7de)) {
          *(undefined2 *)(unaff_RBP + 0xff) = 0x6f99;
          *(undefined4 *)(unaff_RBP + 0x100) = 0x13;
          goto code_r0x0001802dce9e;
        }
        unaff_RBP[0x8a] = *(longlong *)unaff_RBP[0xde];
        if (*(short *)((longlong)unaff_RBP + 0x7de) < 0x6728) {
          if (unaff_RBP[0x8a] == 0x46c0) {
            *(undefined4 *)(unaff_RBP + 0x100) = 0x27;
            *(undefined2 *)((longlong)unaff_RBP + 0x7f4) = 0x6e50;
          }
          else {
            *(undefined4 *)(unaff_RBP + 0x100) = 0x3e;
            *(undefined2 *)((longlong)unaff_RBP + 0x7e6) = 0x61cc;
          }
          goto code_r0x0001802dce9e;
        }
        unaff_RBP[0x9e] = (longlong)(unaff_RBP + 0x192);
        if (0x3701 < *(short *)((longlong)unaff_RBP + 0x7e6)) {
          *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + 2;
          *(int *)(unaff_RBP + 0x186) = (int)*(undefined8 *)unaff_RBP[0x9e] + 0x1dad;
          goto code_r0x0001802dce9e;
        }
        *(int *)((longlong)unaff_RBP + 0x24c) = *(int *)((longlong)unaff_RBP + 0x7a4) + 1;
        unaff_RBP[0x48] = (longlong)(unaff_RBP + 0x1a0);
        if (*(short *)((longlong)unaff_RBP + 0x7fe) < 0x651) {
          *(undefined4 *)(unaff_RBP + 0x100) = *(undefined4 *)((longlong)unaff_RBP + 0x24c);
          *(longlong *)(unaff_RBP[0x13a] + -0x1def) = *(longlong *)unaff_RBP[0x48] + -0x7d41;
          goto code_r0x0001802dce9e;
        }
        *(short *)((longlong)unaff_RBP + 0x7ca) = *(short *)((longlong)unaff_RBP + 0x7ca) + 0x337a;
        unaff_RBP[0x9d] = (longlong)(unaff_RBP + 0x19f);
        if (0x3202 < *(short *)((longlong)unaff_RBP + 0x7ca)) {
          iVar16 = *(int *)(*(longlong *)unaff_RBP[0x9d] + -0x31);
          *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + -0x32;
          unaff_RBP[0x188] = (longlong)iVar16 + 0x2895;
          goto code_r0x0001802dce9e;
        }
        goto code_r0x0001802dd951;
      }
      unaff_RBP[0x46] = lRam0000000180853bd0;
      if (0x5628 < (short)unaff_RBP[0xfa]) {
        *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + 0x7d;
        lVar20 = unaff_RBP[0x46];
        unaff_RBP[0x45] = 0x48cb81edc1681356;
        *(undefined **)((longlong)puVar25 + lVar18 + -0x28) = &UNK_1802dfe2b;
        lVar18 = func_0x00018074668e(lVar20);
        unaff_RBP[0x125] = lVar18 + 0x1110;
        goto code_r0x0001802dce9e;
      }
    }
    else {
      *(short *)((longlong)unaff_RBP + 0x7fc) = -(-0x6703 - *(short *)((longlong)unaff_RBP + 0x7fc))
      ;
      *(int *)((longlong)unaff_RBP + 0x3bc) = *(int *)unaff_RBP[0x78] + -0x709f;
      if (*(short *)((longlong)unaff_RBP + 0x7fc) < 0x908) {
        *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + -0x20;
        unaff_RBP[0x7a] = unaff_RBP[0x14a];
        puVar27 = (undefined1 *)puVar25;
        if (*(short *)((longlong)unaff_RBP + 0x7fc) < 0x6c9a) {
          lVar18 = unaff_RBP[0x7a];
          *(int *)(lVar18 + -0x132a) = *(int *)((longlong)unaff_RBP + 0x3bc);
          *(int *)(unaff_RBP + 0x191) = *(int *)(lVar18 + -0x132a) + 0x6e71;
          goto code_r0x0001802dce9e;
        }
code_r0x0001802e0f40:
        unaff_RBP[0x76] = (longlong)(unaff_RBP + 0x160);
        if (*(short *)((longlong)unaff_RBP + 0x7fc) < 0x3d87) {
          lVar18 = *(longlong *)unaff_RBP[0x76];
          *(short *)((longlong)unaff_RBP + 0x7fc) = *(short *)((longlong)unaff_RBP + 0x7fc) + 0x372e
          ;
          unaff_RBP[0x75] = lVar18;
          if (0x43e2 < *(short *)((longlong)unaff_RBP + 0x7fc)) {
            lVar18 = unaff_RBP[0x75];
            *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + -4;
            unaff_RBP[0x29] = unaff_RBP[0x19f] + -0x31;
            *(int *)((longlong)unaff_RBP + 0x144) = *(int *)((longlong)unaff_RBP + 0xa1c) + -0x510;
            unaff_RBP[0x27] = unaff_RBP[0x137] + -0xdb1;
            unaff_RBP[0x26] = unaff_RBP[0x104] + -0x204e;
            *(undefined **)(puVar27 + -0x28) = &UNK_1802e10ce;
            iVar16 = FUN_180085144(lVar18 + -0x236d);
            lVar18 = *(longlong *)unaff_RBP[0x26];
            unaff_RBP[0x1b0] = unaff_RBP[0x29] + 0x2edc;
            *(int *)((longlong)unaff_RBP + 0xda4) =
                 -(-0x6ffc - *(int *)((longlong)unaff_RBP + 0x144));
            unaff_RBP[0x1b5] = unaff_RBP[0x27] + 0x25bf;
            *(int *)(unaff_RBP + 0x1ad) = -(-0x6ce2 - iVar16);
            unaff_RBP[0x1ab] = -(-0x5932 - lVar18);
            *(undefined4 *)(unaff_RBP + 0x1af) = 0x572d;
            *(undefined2 *)((longlong)unaff_RBP + 0xdc6) = 0x732f;
            *(undefined4 *)(unaff_RBP + 0x1a2) = 9;
            unaff_RBP[0x25] = (longlong)puVar27;
            do {
              uVar22 = (ulonglong)*(uint *)(unaff_RBP + 0x1a2);
              unaff_RBP[0x24] = uVar22;
              *(uint *)((longlong)unaff_RBP + 0x11c) = *(uint *)(unaff_RBP + 0x1a2);
              unaff_RBP[0x22] = uVar22 - 0xf;
            } while (0xe < uVar22 && uVar22 - 0xf != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802e11eb. Too many branches */
                    /* WARNING: Treating indirect jump as call */
            (*(code *)(&UNK_1802e3064 + *(int *)(&UNK_1802e3064 + unaff_RBP[0x24] * 4)))
                      (unaff_RBP[0x24],
                       &UNK_1802e3064 + *(int *)(&UNK_1802e3064 + unaff_RBP[0x24] * 4));
            return;
          }
code_r0x0001802ddd52:
          unaff_RBP[0xac] = (longlong)(unaff_RBP + 0x127);
          if (*(short *)((longlong)unaff_RBP + 0x7ba) < 0x56eb) {
            *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + 0x3f;
            lVar18 = *(longlong *)unaff_RBP[0xac];
            **(int **)(lVar18 + -0x2764) = (int)unaff_RBP[0x123] + -0x934;
            unaff_RBP[0x126] = *(longlong *)(lVar18 + -0x2764) + 0x73cc;
          }
          else {
            *(undefined2 *)((longlong)unaff_RBP + 0x7fc) = 0x2a06;
            *(undefined4 *)(unaff_RBP + 0x100) = 0x55;
          }
          goto code_r0x0001802dce9e;
        }
        unaff_RBP[0x94] = unaff_RBP[0x179] + -0x15b0;
        if ((short)unaff_RBP[0xfc] < 0x1265) {
          *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + -8;
          *(int *)(unaff_RBP + 0x169) = (int)unaff_RBP[0x94] + 0x7108;
          goto code_r0x0001802dce9e;
        }
        *(int *)(unaff_RBP + 0xf2) = *(int *)((longlong)unaff_RBP + 0x7a4) + 0x17;
        unaff_RBP[0xf1] = (longlong)(unaff_RBP + 0x149);
        if (*(short *)((longlong)unaff_RBP + 0x7d6) < 0x62d6) {
          *(int *)(unaff_RBP + 0x100) = (int)unaff_RBP[0xf2];
          unaff_RBP[0xd9] = *(longlong *)unaff_RBP[0xf1] + -0x43d7;
          if (0x1a76 < *(short *)((longlong)unaff_RBP + 0x7d6)) {
            lVar18 = unaff_RBP[0xd9];
            *(undefined **)(puVar27 + -0x28) = &UNK_1802e1f6c;
            uVar17 = FUN_18000296c(lVar18,0x104);
            *(undefined4 *)((longlong)unaff_RBP + -0xc) = uVar17;
            goto code_r0x0001802dce9e;
          }
          goto code_r0x0001802dd951;
        }
        *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + 0x26;
        *(short *)((longlong)unaff_RBP + 0x7d6) = *(short *)((longlong)unaff_RBP + 0x7d6) + 0x66c2;
        unaff_RBP[0x81] = (longlong)(unaff_RBP + 0x193);
        if (*(short *)((longlong)unaff_RBP + 0x7d6) < 0x64de) {
          lVar18 = *(longlong *)(*(longlong *)unaff_RBP[0x81] + -0x60e);
          *(undefined1 *)(unaff_RBP + 0x128) = 0;
          *(bool *)(unaff_RBP + 0x128) = lVar18 != unaff_RBP[0x14f] + -0x1cd8;
          goto code_r0x0001802dce9e;
        }
        *(short *)((longlong)unaff_RBP + 0x7f6) = *(short *)((longlong)unaff_RBP + 0x7f6) + 0x4af7;
        unaff_RBP[0x2d] = (longlong)(unaff_RBP + 0x151);
        puVar26 = puVar27;
        if (*(short *)((longlong)unaff_RBP + 0x7f6) < 0x40e) {
          *(short *)((longlong)unaff_RBP + 0x7f6) =
               -(-0x4b63 - *(short *)((longlong)unaff_RBP + 0x7f6));
          unaff_RBP[0x79] = *(longlong *)unaff_RBP[0x2d];
          if (*(short *)((longlong)unaff_RBP + 0x7f6) < 0x7f41) {
            *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + -0x54;
            lVar18 = *(longlong *)(unaff_RBP[0x79] + -0x3ce);
            *(undefined1 *)((longlong)unaff_RBP + 0x811) = 0;
            *(bool *)((longlong)unaff_RBP + 0x811) = lVar18 == unaff_RBP[0x175] + -0x6104;
            goto code_r0x0001802dce9e;
          }
          unaff_RBP[0x3e] = (longlong)(unaff_RBP + 0x11a);
          lVar18 = lRam0000000180853bd0;
          if (0x718 < *(short *)((longlong)unaff_RBP + 0x7cc)) {
            uVar3 = *(undefined8 *)unaff_RBP[0x3e];
            *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + -8;
            *(int *)(unaff_RBP + 0x10d) = (int)uVar3 + 0x4172;
            goto code_r0x0001802dce9e;
          }
          *(undefined2 *)((longlong)unaff_RBP + 0x25a) = 0x6c91;
          *(undefined **)(puVar27 + -0x28) = &UNK_1802dfbba;
          lVar18 = func_0x00018074668e(lVar18);
          unaff_RBP[0x4a] = lVar18;
          if (*(short *)((longlong)unaff_RBP + 0x7de) < *(short *)((longlong)unaff_RBP + 0x25a)) {
            *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + -0x37;
            unaff_RBP[0x109] = unaff_RBP[0x4a] + 0x46c0;
            goto code_r0x0001802dce9e;
          }
        }
        else {
code_r0x0001802df0ba:
          *(undefined2 *)((longlong)unaff_RBP + 0x32e) = 0x46a;
          unaff_RBP[100] = 0x10;
          *(undefined2 *)((longlong)unaff_RBP + 0x31e) = 0;
          unaff_RBP[0x62] = (longlong)(unaff_RBP + 0x102);
          *(undefined **)(puVar26 + -8) = &UNK_1802df0f6;
          lVar18 = FUN_180746640();
          lVar18 = -lVar18;
          unaff_RBP[0x104] = (longlong)(puVar26 + lVar18 + 0x204e);
          *(undefined **)(puVar26 + lVar18 + -8) = &UNK_1802df115;
          lVar20 = FUN_180746640();
          lVar20 = -lVar20;
          unaff_RBP[400] = (longlong)(puVar26 + lVar20 + lVar18 + 0x69c9);
          *(undefined **)(puVar26 + lVar20 + lVar18 + -8) = &UNK_1802df13c;
          lVar21 = FUN_180746640();
          *(short *)((longlong)unaff_RBP + 0x7fe) =
               *(short *)((longlong)unaff_RBP + 0x31e) -
               ((*(short *)((longlong)unaff_RBP + 0x31e) - *(short *)((longlong)unaff_RBP + 0x7fe))
               + *(short *)((longlong)unaff_RBP + 0x31e) + -0x5b69);
          unaff_RBP[0x61] = (longlong)(puVar26 + ((lVar20 + lVar18) - lVar21));
          unaff_RBP[0x60] = unaff_RBP[0x62] + 0x4e8;
          if (*(short *)((longlong)unaff_RBP + 0x7fe) < *(short *)((longlong)unaff_RBP + 0x32e))
          goto code_r0x0001802ddd52;
          unaff_RBP[0x55] = unaff_RBP[0x60];
          if (0x26d0 < *(short *)((longlong)unaff_RBP + 0x7fe)) {
            *(longlong *)unaff_RBP[0x55] = unaff_RBP[0x61] + 0x31;
            *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + 0x15;
            goto code_r0x0001802dce9e;
          }
        }
      }
    }
    *(undefined4 *)(unaff_RBP + 0x100) = 0x5c;
    *(undefined2 *)(unaff_RBP + 0xf8) = 0x1c8c;
  }
  else {
    unaff_RBP = (longlong *)((ulonglong)unaff_RBP & 0x2d76);
    uVar22 = *(ulonglong *)(unaff_RBX + 0x13);
    if ((param_4 | 0x689a) == 0) {
      return;
    }
    *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar18 * unaff_RSI;
    auVar4._8_8_ = 0;
    auVar4._0_8_ = uVar22;
    auVar7._8_8_ = uVar22;
    auVar7._0_8_ = lVar18 * unaff_RSI;
    *(undefined1 **)((longlong)unaff_RBP + 0x15) = &stack0xfffffffffffffff8;
    uVar22 = *(ulonglong *)(unaff_RBX + 0x13);
    *(BADSPACEBASE **)((longlong)unaff_RBP + 0x15) = register0x00000020;
    auVar5._8_8_ = 0;
    auVar5._0_8_ = uVar22;
    auVar8._8_8_ = uVar22;
    auVar8._0_8_ = SUB168(auVar7 / auVar4,0);
    auVar9._8_8_ = 0;
    auVar9._0_8_ = SUB168(auVar8 / auVar5,0);
    auVar12._8_8_ = 0;
    auVar12._0_8_ = unaff_RSI;
    pcVar19 = SUB168(auVar9 * auVar12,0);
    pplVar23 = (longlong **)&stack0xfffffffffffffff0;
    if ((*(ulonglong *)(unaff_R13 + 0x1d) & unaff_R12) == 0) {
      pplVar23 = &plStack_18;
      plStack_18 = unaff_RBP;
    }
    *pplVar23 = (longlong *)unaff_R13;
    *(int *)(pcVar19 + -9) = (int)in_ST0;
    cVar15 = SUB161(auVar9 * auVar12,0);
    out(0x48,cVar15);
    if ((int)unaff_RSI != *(int *)(~param_3 + 0x2f)) {
      *(longlong ***)((longlong)unaff_RBP + 0x15) = pplVar23;
      pplVar23[-1] = (longlong *)unaff_R12;
      lVar18 = (longlong)pplVar23[-1];
      pplVar23[-1] = (longlong *)pcVar19;
      *(longlong ***)((longlong)unaff_RBP + 0x15) = pplVar23 + -1;
      LOCK();
      uVar22 = *(ulonglong *)(lVar18 + 0x19);
      *(ulonglong *)(lVar18 + 0x19) = param_3;
      UNLOCK();
      param_4 = (ulonglong)pplVar23[-1];
      puVar24 = (ulonglong *)(pplVar23 + 1);
      puVar25 = (ulonglong *)(pplVar23 + 1);
      LOCK();
      param_3 = *(ulonglong *)(param_4 + 0x19);
      *(ulonglong *)(param_4 + 0x19) = uVar22;
      UNLOCK();
      *pplVar23 = (longlong *)unaff_R12;
      auVar10._8_8_ = 0;
      auVar10._0_8_ = pcVar19;
      auVar13._8_8_ = 0;
      auVar13._0_8_ = unaff_RSI;
      auVar11._8_8_ = 0;
      auVar11._0_8_ = SUB168(auVar10 * auVar13,0);
      auVar14._8_8_ = 0;
      auVar14._0_8_ = unaff_RSI;
      auVar11 = auVar11 * auVar14;
      auVar6._8_8_ = 0;
      auVar6._0_8_ = auVar11._8_8_;
      pcVar19 = SUB168(auVar11 / auVar6,0);
      param_2 = SUB168(auVar11 % auVar6,0);
      if (unaff_RSI != *(ulonglong *)(param_3 + 0x2f)) goto code_r0x0001802dce18;
      lVar18 = 0x338a;
      param_2 = unaff_RBP[0xee] + -0x15b1;
      goto code_r0x0001802dcff6;
    }
    cVar1 = *pcVar19;
    *pcVar19 = *pcVar19 + cVar15;
    if (*pcVar19 == '\0' || SCARRY1(cVar1,cVar15) != *pcVar19 < '\0') {
      *(undefined4 *)(*(longlong *)unaff_RBP[0xab] + -0x132a) = 0;
      goto code_r0x0001802dce9e;
    }
    if (0x307f < *(short *)((longlong)unaff_RBP + 0x7e2)) {
      unaff_RBP[200] = (longlong)(unaff_RBP + 0x102);
      if (0x1b84 < *(short *)((longlong)unaff_RBP + 0x7e2)) {
        if (*(longlong *)(unaff_RBP[200] + 0x370) == 0x6d5e) {
          *(undefined2 *)(unaff_RBP + 0xfa) = 0x6efa;
          *(undefined4 *)(unaff_RBP + 0x100) = 7;
        }
        else {
          *(undefined4 *)(unaff_RBP + 0x100) = 0x1f;
          *(undefined2 *)(unaff_RBP + 0xfc) = 0x4ce2;
        }
        goto code_r0x0001802dce9e;
      }
      unaff_RBP[0xe1] = (longlong)(unaff_RBP + 0x102);
      if (*(short *)((longlong)unaff_RBP + 0x7c6) < 0x73c1) {
        *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + 0x15;
        *(longlong *)(unaff_RBP[0x142] + -0x5420) = *(longlong *)(unaff_RBP[0xe1] + 0x218) + -0x5263
        ;
        goto code_r0x0001802dce9e;
      }
      unaff_RBP[0xe5] = unaff_RBP[0x175] + -0x6104;
      if (*(short *)((longlong)unaff_RBP + 0x7fe) < 0x5bc1) {
        lVar18 = unaff_RBP[0x151];
        *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + -0x10;
        lVar20 = unaff_RBP[0xe5];
        *(longlong *)(unaff_RBP[0x142] + -0x5420) = lVar20;
        *(longlong *)(lVar18 + -0x3ce) = lVar20;
        goto code_r0x0001802dce9e;
      }
code_r0x0001802e08b8:
      *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + -0x57;
      unaff_RBP[0xd8] = unaff_RBP[0x161] + -0xc5c;
      if (*(short *)((longlong)unaff_RBP + 0x7d4) < 0x24c0) {
        *(int *)((longlong)unaff_RBP + 0xb4c) = (int)unaff_RBP[0xd8] + 0x2118;
        goto code_r0x0001802dce9e;
      }
code_r0x0001802dd951:
      unaff_RBP[0xc0] = (longlong)(unaff_RBP + 0x102);
      if (*(short *)((longlong)unaff_RBP + 0x7ba) < 0x4b15) {
        iVar16 = *(int *)(*(longlong *)(unaff_RBP[0xc0] + 0x4e8) + -0x31);
        *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + 2;
        unaff_RBP[0x13d] = (longlong)iVar16 + 0x61e4;
        goto code_r0x0001802dce9e;
      }
    }
code_r0x0001802e06a8:
    do {
      unaff_RBP[0xdb] = (longlong)(unaff_RBP + 0x128);
      if (*(short *)((longlong)unaff_RBP + 0x7d6) < 0x6ca4) {
        if ((*(byte *)unaff_RBP[0xdb] & 1) == 0) {
          *(undefined2 *)((longlong)unaff_RBP + 0x7de) = 0x6b21;
          *(undefined4 *)(unaff_RBP + 0x100) = 0x50;
        }
        else {
          *(undefined4 *)(unaff_RBP + 0x100) = 0x2b;
          *(undefined2 *)((longlong)unaff_RBP + 0x7da) = 0x6a4;
        }
        goto code_r0x0001802dce9e;
      }
      unaff_RBP[0xd0] = (longlong)(unaff_RBP + 0x14a);
      *(int *)((longlong)unaff_RBP + 0x67c) = (int)unaff_RBP[0x16c] + -0x7ec2;
    } while (0x53f2 < *(short *)((longlong)unaff_RBP + 0x7f2));
    lVar18 = *(longlong *)unaff_RBP[0xd0];
    *(int *)(unaff_RBP + 0x100) = *(int *)((longlong)unaff_RBP + 0x7a4) + -0x3a;
    *(undefined4 *)(lVar18 + -0x132a) = *(undefined4 *)((longlong)unaff_RBP + 0x67c);
  }
code_r0x0001802dce9e:
  do {
    uVar22 = (ulonglong)*(uint *)(unaff_RBP + 0x100);
    unaff_RBP[0xf5] = uVar22;
    *(uint *)((longlong)unaff_RBP + 0x7a4) = *(uint *)(unaff_RBP + 0x100);
    unaff_RBP[0xf3] = uVar22 - 0x86;
  } while (0x85 < uVar22 && uVar22 - 0x86 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802dcee1. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802e2e48 + *(int *)(&UNK_1802e2e48 + unaff_RBP[0xf5] * 4)))
            (unaff_RBP[0xf5],&UNK_1802e2e48 + *(int *)(&UNK_1802e2e48 + unaff_RBP[0xf5] * 4));
  return;
}

