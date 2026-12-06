
void FUN_1801de100(void)

{
  ushort uVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  short sVar4;
  int iVar5;
  undefined4 uVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  ulonglong uVar11;
  undefined1 *puVar12;
  undefined1 *puVar13;
  longlong *unaff_RBP;
  
  sVar4 = func_0x00018022060c();
  unaff_RBP[0x4b] = (ulonglong)((int)unaff_RBP + 0x2b0) + 0x108;
  if (*(short *)((longlong)unaff_RBP + 0x282) < sVar4) {
code_r0x0001801de6d8:
    if (*(short *)((longlong)unaff_RBP + 0x28e) < 0x5d4f) {
      if ((*(byte *)(unaff_RBP + 0x82) & 1) == 0) {
        *(undefined2 *)((longlong)unaff_RBP + 0x28c) = 0x76d3;
        *(undefined4 *)(unaff_RBP + 0x54) = 0x34;
      }
      else {
code_r0x0001801dec37:
        *(undefined2 *)((longlong)unaff_RBP + 0x292) = 0x6d33;
        *(undefined4 *)(unaff_RBP + 0x54) = 7;
      }
    }
    else {
      if (*(short *)((longlong)unaff_RBP + 0x29e) < 0x7f18) {
        *(short *)((longlong)unaff_RBP + 0x29e) = *(short *)((longlong)unaff_RBP + 0x29e) + 0x2c90;
        unaff_RBP[0x3f] = unaff_RBP[0x58];
        puVar13 = (undefined1 *)register0x00000020;
        if (*(short *)((longlong)unaff_RBP + 0x29e) < 0xf96) goto code_r0x0001801e01b5;
        goto code_r0x0001801e00dc;
      }
      *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + -0xe;
      *(undefined2 *)((longlong)unaff_RBP + 0x66) = 0x25f1;
      *(undefined **)((longlong)register0x00000020 + -8) = &UNK_1801df46c;
      lVar7 = FUN_180746640(0x60,0x60);
      unaff_RBP[0xb] = (longlong)register0x00000020 - lVar7;
      if (*(short *)((longlong)unaff_RBP + 0x66) <= *(short *)((longlong)unaff_RBP + 0x284))
      goto code_r0x0001801df404;
      unaff_RBP[0x5d] = unaff_RBP[0xb] + 0x5090;
    }
    goto code_r0x0001801de188;
  }
  *(undefined4 *)(*(longlong *)unaff_RBP[0x4b] + -0x7b06) = 4;
  *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + -0x19;
  goto code_r0x0001801de188;
code_r0x0001801e01b5:
  uVar1 = *(ushort *)(unaff_RBP[0x3f] + -0x4184);
  *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + 10;
  *(uint *)((longlong)unaff_RBP + 0x24) = uVar1 + 0x3629;
  unaff_RBP[5] = (longlong)unaff_RBP + 0x2cc;
  if (*(short *)((longlong)unaff_RBP + 0x29e) < 0x6bf1) {
    *(undefined4 *)unaff_RBP[5] = *(undefined4 *)((longlong)unaff_RBP + 0x24);
  }
  else {
    *(short *)(unaff_RBP + 0x52) = -(-0x1667 - (short)unaff_RBP[0x52]);
    puVar12 = (undefined1 *)register0x00000020;
    if (0x361e < (short)unaff_RBP[0x52]) {
      do {
        *(undefined2 *)((longlong)unaff_RBP + 0xf6) = 0x610c;
        unaff_RBP[0x1d] = (longlong)(unaff_RBP + 0x56);
        *(undefined2 *)((longlong)unaff_RBP + 0xe6) = 0;
        *(undefined **)(puVar12 + -8) = &UNK_1801def0a;
        lVar7 = FUN_180746640();
        lVar7 = -lVar7;
        register0x00000020 = (BADSPACEBASE *)(puVar12 + lVar7);
        *(short *)((longlong)unaff_RBP + 0x284) =
             *(short *)((longlong)unaff_RBP + 0xe6) -
             ((*(short *)((longlong)unaff_RBP + 0xe6) - *(short *)((longlong)unaff_RBP + 0x284)) +
             *(short *)((longlong)unaff_RBP + 0xe6) + -0x3423);
        unaff_RBP[0x44] = (longlong)puVar12 + lVar7;
        unaff_RBP[0x43] = unaff_RBP[0x1d] + 8;
        if (*(short *)((longlong)unaff_RBP + 0x284) < *(short *)((longlong)unaff_RBP + 0xf6)) {
          *(short *)((longlong)unaff_RBP + 0x284) = *(short *)((longlong)unaff_RBP + 0x284) + 0x39e6
          ;
          if (*(short *)((longlong)unaff_RBP + 0x284) < 0x11ac) {
            *(longlong *)unaff_RBP[0x43] = unaff_RBP[0x44] + 0x482d;
            unaff_RBP[0x42] = 0;
            unaff_RBP[0x41] = 0x10;
            *(undefined **)(puVar12 + lVar7 + -8) = &UNK_1801de4bf;
            lVar8 = FUN_180746640();
            lVar8 = -lVar8;
            *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + 0x22;
            unaff_RBP[0x62] = (longlong)(puVar12 + lVar8 + lVar7 + 0x297a);
            *(undefined **)(puVar12 + lVar8 + lVar7 + -8) = &UNK_1801de4f8;
            lVar9 = FUN_180746640();
            unaff_RBP[0x80] =
                 (longlong)(puVar12 + (((lVar8 + lVar7) - lVar9) - (unaff_RBP[0x42] + -0x4c5)));
          }
          else {
            if (*(short *)((longlong)unaff_RBP + 0x284) < 0xc4b) goto code_r0x0001801df86b;
            if ((int)unaff_RBP[0x5c] == 0x5c0c) {
              *(undefined4 *)(unaff_RBP + 0x54) = 0x1d;
              *(undefined2 *)((longlong)unaff_RBP + 0x282) = 0x64e4;
            }
            else {
              *(undefined2 *)((longlong)unaff_RBP + 0x29e) = 0x5dd8;
              *(undefined4 *)(unaff_RBP + 0x54) = 0x2b;
            }
          }
          goto code_r0x0001801de188;
        }
        *(int *)((longlong)unaff_RBP + 0x84) = *(int *)((longlong)unaff_RBP + 0x274) + -0x1d;
        unaff_RBP[0xf] = (longlong)(unaff_RBP + 0x95);
        if (*(short *)((longlong)unaff_RBP + 0x284) < 0x2baf) {
          *(undefined4 *)(unaff_RBP + 0x54) = *(undefined4 *)((longlong)unaff_RBP + 0x84);
          unaff_RBP[0xe] = *(longlong *)unaff_RBP[0xf];
          if (*(short *)((longlong)unaff_RBP + 0x284) < 0x59c7) {
            lVar8 = unaff_RBP[0xe];
            *(undefined **)(puVar12 + lVar7 + -0x28) = &UNK_1801df7d8;
            func_0x000180746610(lVar8 + -0x7eba,0,0x200);
            goto code_r0x0001801de188;
          }
          *(short *)((longlong)unaff_RBP + 0x28e) = *(short *)((longlong)unaff_RBP + 0x28e) + 0x7efb
          ;
          if (*(short *)((longlong)unaff_RBP + 0x28e) < 0xc96) {
            *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + -0x29;
            unaff_RBP[0x16] = unaff_RBP[0x95];
            if (0x6ed3 < *(short *)((longlong)unaff_RBP + 0x28e)) goto code_r0x0001801de6d8;
            unaff_RBP[0x15] = (longlong)(unaff_RBP + 0x93);
            *(int *)((longlong)unaff_RBP + 0xa4) = *(int *)((longlong)unaff_RBP + 0x3cc) + -0x107;
            unaff_RBP[0x13] = unaff_RBP[0x16] + -0x7eba;
            if (*(short *)((longlong)unaff_RBP + 0x28e) < 0x5832) {
              lVar8 = unaff_RBP[0x13];
              uVar6 = *(undefined4 *)((longlong)unaff_RBP + 0xa4);
              unaff_RBP[-0xf] = *(longlong *)unaff_RBP[0x15] + -0x1a4c;
              lVar9 = unaff_RBP[-0xf];
              *(undefined **)(puVar12 + lVar7 + -0x28) = &UNK_1801e0359;
              lVar7 = FUN_180085374(lVar8,uVar6,lVar9);
              unaff_RBP[0x66] = lVar7 + 0x33d3;
            }
            else {
              *(undefined4 *)(unaff_RBP + 0x54) = 0x18;
              *(undefined2 *)((longlong)unaff_RBP + 0x29c) = 0x3885;
            }
            goto code_r0x0001801de188;
          }
          *(short *)((longlong)unaff_RBP + 0x286) = *(short *)((longlong)unaff_RBP + 0x286) + 0x3445
          ;
          if (0x4b46 < *(short *)((longlong)unaff_RBP + 0x286)) {
            *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + -0xf;
            lVar8 = unaff_RBP[0x6c];
            lVar9 = unaff_RBP[0x95];
            *(undefined **)(puVar12 + lVar7 + -0x28) = &UNK_1801df14b;
            uVar6 = FUN_180085310(lVar9 + -0x7eba,0x100,lVar8 + -0x110c,4);
            *(undefined4 *)((longlong)unaff_RBP + 0xbc) = uVar6;
            goto code_r0x0001801de188;
          }
        }
        else {
          *(short *)((longlong)unaff_RBP + 0x284) = *(short *)((longlong)unaff_RBP + 0x284) + 0x1f7e
          ;
          unaff_RBP[0x40] = (longlong)(unaff_RBP + 0x56);
          if (*(short *)((longlong)unaff_RBP + 0x284) < 0x6c6a) {
            lVar7 = *(longlong *)(unaff_RBP[0x40] + 0xb0);
            *(int *)(unaff_RBP + 0x54) = -(-0x2c - *(int *)((longlong)unaff_RBP + 0x274));
            *(undefined4 *)(lVar7 + -0x110c) = 0x1b;
            goto code_r0x0001801de188;
          }
          unaff_RBP[0x12] = (longlong)(unaff_RBP + 0x56);
          if (0x425c < *(short *)((longlong)unaff_RBP + 0x28c)) goto code_r0x0001801deac3;
          unaff_RBP[-10] = unaff_RBP[0x12] + 0x158;
          if (*(short *)((longlong)unaff_RBP + 0x28c) < 0x1062) {
            *(undefined1 *)((longlong)unaff_RBP + -0x59) = *(undefined1 *)unaff_RBP[-10];
            if (*(short *)((longlong)unaff_RBP + 0x28c) < 0x7e1) {
              if ((*(byte *)((longlong)unaff_RBP + -0x59) & 1) != 0) goto code_r0x0001801dec37;
              *(undefined4 *)(unaff_RBP + 0x54) = 0x1f;
              *(undefined2 *)((longlong)unaff_RBP + 0x296) = 0x4ada;
            }
            else {
              *(undefined4 *)(unaff_RBP + 0x54) = 0x1e;
              *(undefined2 *)(unaff_RBP + 0x52) = 0x151c;
            }
            goto code_r0x0001801de188;
          }
          unaff_RBP[0x48] = (longlong)(unaff_RBP + 0x97);
          if (*(short *)((longlong)unaff_RBP + 0x29c) < 0x691d) {
            lVar7 = *(longlong *)unaff_RBP[0x48];
            *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + 0x14;
            *(undefined4 *)(unaff_RBP[0x57] + -0x482d) = *(undefined4 *)(lVar7 + -0x2e76);
            goto code_r0x0001801de188;
          }
          *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + 0x11;
          unaff_RBP[0x3a] = unaff_RBP[0x5e] + -0x1bcf;
          if (0x1d57 < (short)unaff_RBP[0x52]) goto code_r0x0001801dfc9c;
        }
        *(short *)(unaff_RBP + 0x52) = (short)unaff_RBP[0x52] + 0x2ae4;
        unaff_RBP[-9] = (longlong)(unaff_RBP + 0x7f);
        puVar12 = puVar12 + lVar7;
        if ((short)unaff_RBP[0x52] < 0x5f30) {
          lVar7 = *(longlong *)unaff_RBP[-9];
          *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + -0x2a;
          unaff_RBP[0x60] = lVar7 + 0x143d;
          goto code_r0x0001801de188;
        }
      } while( true );
    }
    *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + -0x10;
    *(undefined4 *)(unaff_RBP[0x5d] + -0x5090) = 1;
  }
  goto code_r0x0001801de188;
code_r0x0001801dfc9c:
  unaff_RBP[-2] = (longlong)(unaff_RBP + 0x6d);
  puVar13 = puVar12 + lVar7;
  if ((short)unaff_RBP[0x52] < 0x22df) {
code_r0x0001801e00dc:
    unaff_RBP[0x3b] = unaff_RBP[0x91] + -0x6fb;
    if (0x37da < *(short *)((longlong)unaff_RBP + 0x28e)) goto code_r0x0001801de445;
    unaff_RBP[0x3c] = unaff_RBP[0x8c];
    if (*(short *)((longlong)unaff_RBP + 0x28e) < 0x192d) {
      lVar7 = *(longlong *)unaff_RBP[0x3b];
      *(undefined1 *)(unaff_RBP + 0x82) = 0;
      *(bool *)(unaff_RBP + 0x82) = lVar7 == unaff_RBP[0x3c] + -0x46d9;
      *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + 0x18;
      goto code_r0x0001801de188;
    }
    *unaff_RBP = unaff_RBP[0x60];
    if ((short)unaff_RBP[0x52] < 0x2f43) {
      *(short *)(unaff_RBP + 0x52) = (short)unaff_RBP[0x52] + 0x535a;
      unaff_RBP[0x2b] = *unaff_RBP + -0x6466;
      unaff_RBP[0x29] = unaff_RBP[0x5d] + -0x5090;
      if (0x715c < (short)unaff_RBP[0x52]) goto code_r0x0001801df907;
      *(short *)(unaff_RBP + 0x52) = -(-0x566d - (short)unaff_RBP[0x52]);
      unaff_RBP[0x2a] = (longlong)(unaff_RBP + 0x56);
      if ((short)unaff_RBP[0x52] < 0x6e4c) {
        *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + 0x16;
        *(longlong *)(unaff_RBP[0x2a] + 0x188) = -(-0x4d0e - unaff_RBP[0x2b]);
        unaff_RBP[0x89] = -(-0x7ddd - (unaff_RBP[0x29] + 0x14));
        goto code_r0x0001801de188;
      }
      *(undefined2 *)((longlong)unaff_RBP + 0x126) = 0x27bc;
      unaff_RBP[0x23] = (longlong)(unaff_RBP + 0x56);
      *(undefined **)(puVar13 + -8) = &UNK_1801dee33;
      lVar7 = FUN_180746640(unaff_RBP + 0x56,0x200,0x200);
      lVar7 = -lVar7;
      register0x00000020 = (BADSPACEBASE *)(puVar13 + lVar7);
      *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + -0x26;
      unaff_RBP[0x22] = (longlong)puVar13 + lVar7;
      unaff_RBP[0x21] = unaff_RBP[0x23] + 0x1f8;
      if (*(short *)((longlong)unaff_RBP + 0x126) <= *(short *)((longlong)unaff_RBP + 0x284)) {
        unaff_RBP[0x2c] = unaff_RBP[0x62] + -0x297a;
        if (0x31f0 < *(short *)((longlong)unaff_RBP + 0x29e)) {
          unaff_RBP[0x58] = *(longlong *)unaff_RBP[0x2c] + 0x4186;
          *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + -0x23;
          goto code_r0x0001801de188;
        }
        goto code_r0x0001801de6d8;
      }
      *(longlong *)unaff_RBP[0x21] = unaff_RBP[0x22] + 0x7eba;
      *(undefined2 *)((longlong)unaff_RBP + 0x22) = 0x26cd;
      unaff_RBP[3] = 0x10;
      unaff_RBP[2] = (longlong)(unaff_RBP + 0x56);
      *(undefined **)(puVar13 + lVar7 + -8) = &UNK_1801df73c;
      lVar8 = FUN_180746640();
      lVar8 = -lVar8;
      unaff_RBP[0x6c] = (longlong)(puVar13 + lVar8 + lVar7 + 0x110c);
      *(undefined **)(puVar13 + lVar8 + lVar7 + -8) = &UNK_1801df758;
      lVar9 = FUN_180746640();
      unaff_RBP[0x20] = (longlong)(puVar13 + ((lVar8 + lVar7) - lVar9));
      unaff_RBP[0x1f] = unaff_RBP[2] + 0x208;
      if (*(short *)((longlong)unaff_RBP + 0x284) < *(short *)((longlong)unaff_RBP + 0x22)) {
        *(longlong *)unaff_RBP[0x1f] = unaff_RBP[0x20] + 0x2e76;
        goto code_r0x0001801de188;
      }
code_r0x0001801deb14:
      unaff_RBP[0x39] = (longlong)(unaff_RBP + 0x65);
      if (0x2847 < *(short *)((longlong)unaff_RBP + 0x292)) {
        iVar5 = *(int *)unaff_RBP[0x39];
        *(int *)(unaff_RBP + 0x54) = -(-0x2f - *(int *)((longlong)unaff_RBP + 0x274));
        *(int *)(unaff_RBP[0x97] + -0x2e76) = iVar5 + -0xd09;
        goto code_r0x0001801de188;
      }
      goto code_r0x0001801df4ea;
    }
    unaff_RBP[-7] = unaff_RBP[0x62];
    if ((short)unaff_RBP[0x52] < 0x7497) {
      *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + -0xc;
      unaff_RBP[0x5e] = *(longlong *)(unaff_RBP[-7] + -0x297a) + 0x1c2b;
      goto code_r0x0001801de188;
    }
    *(short *)((longlong)unaff_RBP + 0x29a) = *(short *)((longlong)unaff_RBP + 0x29a) + 0x48ec;
    unaff_RBP[0x2e] = unaff_RBP[0x77];
    if (*(short *)((longlong)unaff_RBP + 0x29a) < 0x49b0) {
      *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + 0x30;
      lVar7 = unaff_RBP[0x5b];
      lVar8 = unaff_RBP[0x93];
      iVar5 = *(int *)((longlong)unaff_RBP + 0x474);
      uVar6 = *(undefined4 *)(unaff_RBP[0x2e] + -0x7b06);
      uVar3 = *(undefined8 *)(unaff_RBP[0x80] + -0x4c5);
      *(int *)((longlong)unaff_RBP + 0x4c) = *(int *)((longlong)unaff_RBP + 0x47c) + -0x2aae;
      unaff_RBP[8] = unaff_RBP[0x7c] + -0x6c07;
      uVar2 = *(undefined4 *)((longlong)unaff_RBP + 0x4c);
      *(longlong *)(puVar13 + -0x20) = unaff_RBP[8];
      *(undefined4 *)(puVar13 + -0x18) = 0x200;
      *(longlong *)(puVar13 + -0x10) = lVar8 + -0x1a4c;
      *(int *)(puVar13 + -8) = iVar5 + -0x637d;
      *(undefined4 *)((longlong)unaff_RBP + 0x3c) = 0x200;
      *(undefined **)(puVar13 + -0x48) = &UNK_1801df64b;
      iVar5 = FUN_18056e358(uVar3,uVar6,lVar7 + -0x6ee2,uVar2);
      *(int *)(unaff_RBP + 0x76) = iVar5 + 0x345d;
      goto code_r0x0001801de188;
    }
    *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + -0x10;
    unaff_RBP[0x26] = (longlong)(unaff_RBP + 0x89);
    if (0x3bc < (short)unaff_RBP[0x52]) {
      lVar7 = *(longlong *)unaff_RBP[0x26];
      lVar8 = unaff_RBP[0x87];
      *(undefined **)(puVar13 + -0x28) = &UNK_1801ded2c;
      lVar7 = func_0x0001807466a6(lVar7 + -0x7ddd,lVar8 + -0x4d0e);
      unaff_RBP[0x25] = lVar7;
      goto code_r0x0001801de188;
    }
  }
  else {
    if ((short)unaff_RBP[0x52] < 0x7613) {
      *(longlong *)unaff_RBP[-2] = unaff_RBP[0x3a] + 0x6fc;
      goto code_r0x0001801de188;
    }
    if (*(short *)((longlong)unaff_RBP + 0x284) < 0x10df) {
      *(undefined2 *)((longlong)unaff_RBP + 0x1a6) = 0x4ca;
      unaff_RBP[0x33] = (longlong)(unaff_RBP + 0x56);
      unaff_RBP[0x32] = 0;
      *(undefined **)(puVar12 + lVar7 + -8) = &UNK_1801de8e4;
      lVar8 = FUN_180746640();
      lVar8 = -lVar8;
      unaff_RBP[0x31] =
           unaff_RBP[0x32] -
           ((unaff_RBP[0x32] - (longlong)(puVar12 + lVar8 + lVar7)) + unaff_RBP[0x32] + -0x1a4c);
      unaff_RBP[0x30] = unaff_RBP[0x33] + 0x1e8;
      if (*(short *)((longlong)unaff_RBP + 0x284) < *(short *)((longlong)unaff_RBP + 0x1a6)) {
        *(longlong *)unaff_RBP[0x30] = unaff_RBP[0x31];
        unaff_RBP[-3] = 0x2f267d084a183b33;
        unaff_RBP[-4] = 0x10;
        *(undefined **)(puVar12 + lVar8 + lVar7 + -8) = &UNK_1801dfa85;
        lVar9 = FUN_180746640();
        lVar9 = -lVar9;
        *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + 0x18;
        unaff_RBP[0x91] = (longlong)(puVar12 + lVar9 + lVar8 + lVar7 + 0x6fb);
        *(undefined **)(puVar12 + lVar9 + lVar8 + lVar7 + -8) = &UNK_1801dfab3;
        lVar10 = FUN_180746640();
        unaff_RBP[0x77] = (longlong)(puVar12 + ((lVar9 + lVar8 + lVar7) - lVar10) + 0x7b06);
        goto code_r0x0001801de188;
      }
      goto code_r0x0001801deb14;
    }
code_r0x0001801df86b:
    if ((short)unaff_RBP[0x52] < 0x52c2) {
      *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + 0x19;
      *(undefined2 *)(unaff_RBP[0x5d] + -0x503c) = *(undefined2 *)(unaff_RBP[0x6d] + -0x6fc);
      goto code_r0x0001801de188;
    }
    if (0x19a1 < *(short *)((longlong)unaff_RBP + 0x286)) {
      lVar8 = unaff_RBP[0x95];
      *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + -0x12;
      *(undefined **)(puVar12 + lVar7 + -0x28) = &UNK_1801e0159;
      uVar6 = func_0x0001800852fc(lVar8 + -0x7eba);
      *(undefined4 *)(unaff_RBP + -0xc) = uVar6;
      goto code_r0x0001801de188;
    }
code_r0x0001801df907:
    *(short *)((longlong)unaff_RBP + 0x284) = *(short *)((longlong)unaff_RBP + 0x284) + 0x68c7;
    *(int *)((longlong)unaff_RBP + -4) = *(int *)((longlong)unaff_RBP + 0x274) + 0x1d;
    if (0x1e3a < *(short *)((longlong)unaff_RBP + 0x284)) {
      *(undefined4 *)(unaff_RBP + 0x54) = *(undefined4 *)((longlong)unaff_RBP + -4);
      lVar7 = unaff_RBP[0x62];
      *(undefined4 *)(unaff_RBP[0x77] + -0x7b06) = 0;
      unaff_RBP[0x8a] = *(longlong *)(lVar7 + -0x297a) + 0x76e3;
      goto code_r0x0001801de188;
    }
  }
code_r0x0001801df404:
  *(short *)(unaff_RBP + 0x52) = (short)unaff_RBP[0x52] + 0x2f09;
  unaff_RBP[0x1a] = (longlong)(unaff_RBP + 0x56);
  if (0x7230 < (short)unaff_RBP[0x52]) {
code_r0x0001801deac3:
    *(undefined2 *)((longlong)unaff_RBP + 0x29a) = 0x6f61;
    *(undefined4 *)(unaff_RBP + 0x54) = 0;
    goto code_r0x0001801de188;
  }
  *(int *)((longlong)unaff_RBP + 0x23c) = *(int *)((longlong)unaff_RBP + 0x274) + 0x2b;
  unaff_RBP[0x46] = unaff_RBP[0x1a] + 0x60;
  if (0x5615 < (short)unaff_RBP[0x52]) {
    *(undefined4 *)(unaff_RBP + 0x54) = *(undefined4 *)((longlong)unaff_RBP + 0x23c);
    unaff_RBP[0x7f] = -(-0x5039 - (*(longlong *)(*(longlong *)unaff_RBP[0x46] + -0x297a) + 0xc));
    goto code_r0x0001801de188;
  }
  unaff_RBP[0x45] = unaff_RBP[0x56];
  if (*(short *)((longlong)unaff_RBP + 0x284) < 0x435f) {
    *(int *)(unaff_RBP + 0x54) = -(-1 - *(int *)((longlong)unaff_RBP + 0x274));
    *(longlong *)(unaff_RBP[0x62] + -0x297a) = unaff_RBP[0x45] + -0x7943;
    goto code_r0x0001801de188;
  }
code_r0x0001801df4ea:
  *(undefined4 *)(unaff_RBP + 0x54) = 0x2e;
  *(undefined2 *)((longlong)unaff_RBP + 0x286) = 0x1e26;
  goto code_r0x0001801de188;
  while (unaff_RBP[0x27] = unaff_RBP[0x66], 0x498b < *(short *)((longlong)unaff_RBP + 0x28e)) {
code_r0x0001801de445:
    *(short *)((longlong)unaff_RBP + 0x28c) = *(short *)((longlong)unaff_RBP + 0x28c) + 0xa5a;
    unaff_RBP[0x4a] = unaff_RBP[0x93];
    if (*(short *)((longlong)unaff_RBP + 0x28c) < 0x3a50) {
      *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + 4;
      iVar5 = *(int *)(unaff_RBP[0x4a] + -0x1a4c);
      *(undefined1 *)(unaff_RBP + 0x81) = 0;
      *(bool *)(unaff_RBP + 0x81) = iVar5 == 0;
      goto code_r0x0001801de188;
    }
  }
  *(int *)(unaff_RBP + 0x54) = *(int *)((longlong)unaff_RBP + 0x274) + 2;
  *(longlong *)(unaff_RBP[0x91] + -0x6fb) = unaff_RBP[0x27] + -0x33d3;
code_r0x0001801de188:
  do {
    uVar11 = (ulonglong)*(uint *)(unaff_RBP + 0x54);
    unaff_RBP[0x4f] = uVar11;
    *(uint *)((longlong)unaff_RBP + 0x274) = *(uint *)(unaff_RBP + 0x54);
    unaff_RBP[0x4d] = uVar11 - 0x39;
  } while (0x38 < uVar11 && uVar11 - 0x39 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001801de1c8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1801e03c0 + *(int *)(&UNK_1801e03c0 + unaff_RBP[0x4f] * 4)))
            (unaff_RBP[0x4f],&UNK_1801e03c0 + *(int *)(&UNK_1801e03c0 + unaff_RBP[0x4f] * 4));
  return;
}

