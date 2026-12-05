
void FUN_1803d5660(longlong param_1,int param_2,undefined8 param_3,code *param_4)

{
  short sVar1;
  undefined4 uVar2;
  uint uVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  ulonglong uVar7;
  undefined1 *puVar8;
  longlong unaff_RBP;
  byte in_ZF;
  bool bVar9;
  undefined *puStack_18;
  uint *puStack_10;
  
  bVar9 = (in_ZF & 1) != 0;
  func_0x0001803e54b2();
  if (bVar9) {
    uVar2 = (*param_4)();
    **(undefined4 **)(unaff_RBP + -0x80) = uVar2;
code_r0x0001803d41f5:
    do {
      uVar7 = (ulonglong)*(uint *)(unaff_RBP + 0x170);
      *(ulonglong *)(unaff_RBP + 0x150) = uVar7;
      *(uint *)(unaff_RBP + 0x14c) = *(uint *)(unaff_RBP + 0x170);
      *(ulonglong *)(unaff_RBP + 0x140) = uVar7 - 0x22;
    } while (0x21 < uVar7 && uVar7 - 0x22 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001803d4235. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_1803d55d0 + *(int *)(&UNK_1803d55d0 + *(longlong *)(unaff_RBP + 0x150) * 4)))
              (*(longlong *)(unaff_RBP + 0x150),
               &UNK_1803d55d0 + *(int *)(&UNK_1803d55d0 + *(longlong *)(unaff_RBP + 0x150) * 4));
    return;
  }
                    /* WARNING: Call to offcut address within same function */
  puStack_10 = (uint *)func_0x0001803d571a();
  if (param_1 == 1) {
    out((short)param_2,(char)puStack_10);
    sVar1 = (short)uRam0000000000000000;
    *(int *)(unaff_RBP + -0x70) = -param_2;
    if (*(short *)(unaff_RBP + 0x15e) < (short)((short)puStack_10 + sVar1)) {
      *(undefined4 *)(unaff_RBP + 0x170) = *(undefined4 *)(unaff_RBP + -0x70);
      *(longlong *)(unaff_RBP + 0x210) =
           *(longlong *)(*(longlong *)(unaff_RBP + 0x208) + -0x45a0) + 0x5b5f;
    }
    else {
      *(undefined2 *)(unaff_RBP + 0x162) = 0x42c;
      *(undefined4 *)(unaff_RBP + 0x170) = 0xb;
    }
    goto code_r0x0001803d41f5;
  }
  uVar3 = (uint)puStack_10 | *puStack_10;
  *(char *)(ulonglong)uVar3 = *(char *)(ulonglong)uVar3 + (char)uVar3;
  *(short *)(unaff_RBP + 0x20a) = *(short *)(unaff_RBP + 0x20a) + 0x5c5d;
  *(longlong *)(unaff_RBP + 0x1b0) = *(longlong *)(unaff_RBP + 0x1b8) + 0xa8;
  if (*(short *)(unaff_RBP + 0x20a) < 0x176e) {
    if (0x29a3 < *(short *)(unaff_RBP + 0x202)) {
      *(int *)(unaff_RBP + 0x210) = *(int *)(unaff_RBP + 0x1ec) + -0x1b;
      FUN_1802224e0(*(undefined8 *)(*(longlong *)(unaff_RBP + 0x3a0) + -0x5351));
      goto code_r0x0001803d56d9;
    }
    *(undefined2 *)(unaff_RBP + -0x52) = 0x5a7a;
    *(undefined2 *)(unaff_RBP + -0x54) = 0;
    *(longlong *)(unaff_RBP + -0x60) = unaff_RBP + 0x220;
    puStack_18 = &UNK_1803d734b;
    lVar6 = FUN_180746640();
    lVar6 = -lVar6;
    *(short *)(unaff_RBP + 0x20a) =
         *(short *)(unaff_RBP + 0x20a) - (*(short *)(unaff_RBP + -0x54) + -0x6b37);
    *(longlong *)(unaff_RBP + -0x68) = (longlong)&puStack_10 + lVar6;
    *(longlong *)(unaff_RBP + -0x20) = *(longlong *)(unaff_RBP + -0x60) + 0x180;
    puVar8 = (undefined1 *)((longlong)&puStack_10 + lVar6);
    if (*(short *)(unaff_RBP + -0x52) <= *(short *)(unaff_RBP + 0x20a)) {
      do {
        *(undefined8 *)(unaff_RBP + 0x140) = *(undefined8 *)(unaff_RBP + 0x368);
        if (*(short *)(unaff_RBP + 0x20a) < 0x7bcc) {
          *(int *)(unaff_RBP + 0x210) = *(int *)(unaff_RBP + 0x1ec) + 0xf;
          uVar3 = *(uint *)(*(longlong *)(unaff_RBP + 0x140) + -0x4f32);
          *(undefined1 *)(unaff_RBP + 0x2d0) = 0;
          *(bool *)(unaff_RBP + 0x2d0) = *(int *)(unaff_RBP + 0x2b4) - 0x4a79U <= uVar3;
          goto code_r0x0001803d56d9;
        }
        *(undefined2 *)(unaff_RBP + 0x4e) = 0x5f4b;
        *(undefined4 *)(unaff_RBP + 0x48) = 0;
        *(undefined **)(puVar8 + -8) = &UNK_1803d64f2;
        lVar6 = FUN_180746640(0,0x10,0x10);
        lVar6 = -lVar6;
        *(int *)(unaff_RBP + 0x210) = *(int *)(unaff_RBP + 0x1ec) + *(int *)(unaff_RBP + 0x48) + -4;
        *(longlong *)(unaff_RBP + 0x118) = (longlong)puVar8 + lVar6;
        if (*(short *)(unaff_RBP + 0x4e) <= *(short *)(unaff_RBP + 0x20a)) {
          *(longlong *)(unaff_RBP + 0x350) = *(longlong *)(unaff_RBP + 0x118) + 0x6866;
          *(undefined8 *)(unaff_RBP + 0x110) = 0;
          *(undefined8 *)(unaff_RBP + 0x108) = 0x10;
          *(undefined **)(puVar8 + lVar6 + -8) = &UNK_1803d5c6e;
          lVar4 = FUN_180746640();
          lVar4 = -lVar4;
          *(longlong *)(unaff_RBP + 0x368) = (longlong)puVar8 + lVar4 + lVar6 + 0x4f32;
          *(undefined **)(puVar8 + lVar4 + lVar6 + -8) = &UNK_1803d5c8d;
          lVar5 = FUN_180746640();
          *(longlong *)(unaff_RBP + 0x278) =
               *(longlong *)(unaff_RBP + 0x110) -
               ((*(longlong *)(unaff_RBP + 0x110) - ((longlong)puVar8 + ((lVar4 + lVar6) - lVar5)))
               + *(longlong *)(unaff_RBP + 0x110) + -0x5439);
          goto code_r0x0001803d56d9;
        }
        *(int *)(unaff_RBP + 200) = *(int *)(unaff_RBP + 0x1ec) + -0x1c;
        *(longlong *)(unaff_RBP + 0xc0) = unaff_RBP + 0x278;
        puVar8 = puVar8 + lVar6;
      } while (0x338c < *(short *)(unaff_RBP + 0x3be));
      *(short *)(unaff_RBP + 0x3be) = *(short *)(unaff_RBP + 0x3be) + 0x528b;
      *(undefined4 *)(unaff_RBP + 0x210) = *(undefined4 *)(unaff_RBP + 200);
      if (*(short *)(unaff_RBP + 0x3be) < 0x5464) {
        do {
          *(longlong *)(unaff_RBP + 0x168) = unaff_RBP + 0x3b0;
          if (*(short *)(unaff_RBP + 0x20e) < 0x5de9) {
            lVar6 = **(longlong **)(unaff_RBP + 0x168);
            *(int *)(unaff_RBP + 0x210) = *(int *)(unaff_RBP + 0x1ec) + -0xc;
            *(longlong *)(unaff_RBP + 0x300) = *(longlong *)(lVar6 + -0x44a8) + 0xf8b;
            goto code_r0x0001803d56d9;
          }
          *(short *)(unaff_RBP + 0x1fc) = *(short *)(unaff_RBP + 0x1fc) + 0x674f;
          *(longlong *)(unaff_RBP + 0xa0) = unaff_RBP + 0x378;
        } while (0x67ad < *(short *)(unaff_RBP + 0x1fc));
        lVar6 = **(longlong **)(unaff_RBP + 0xa0);
        *(int *)(unaff_RBP + 0x210) = *(int *)(unaff_RBP + 0x1ec) + -7;
        *(undefined4 *)(*(longlong *)(unaff_RBP + 0x278) + -0x5439) =
             *(undefined4 *)(lVar6 + -0x59a9);
      }
      else {
        *(undefined4 *)(**(longlong **)(unaff_RBP + 0xc0) + -0x5439) = 8;
      }
      goto code_r0x0001803d56d9;
    }
    *(undefined8 *)(unaff_RBP + -0x28) = *(undefined8 *)(unaff_RBP + -0x20);
    if (*(short *)(unaff_RBP + 0x20a) < 0x24ed) {
      **(longlong **)(unaff_RBP + -0x28) = *(longlong *)(unaff_RBP + -0x68) + 0x5351;
      *(undefined4 *)(unaff_RBP + -0x6c) = 0;
      *(undefined8 *)(unaff_RBP + -0x78) = 0;
      *(undefined **)((longlong)&puStack_18 + lVar6) = &UNK_1803d73e2;
      lVar4 = FUN_180746640(0x10,0,0x10);
      lVar4 = -lVar4;
      *(undefined1 **)(unaff_RBP + 0x310) = &stack0x00003c24 + lVar4 + lVar6;
      *(undefined **)((longlong)&puStack_18 + lVar4 + lVar6) = &UNK_1803d7401;
      lVar5 = FUN_180746640(0x2000);
      *(longlong *)(unaff_RBP + 0x2e8) =
           *(longlong *)(unaff_RBP + -0x78) -
           ((*(longlong *)(unaff_RBP + -0x78) - ((longlong)&puStack_10 + ((lVar4 + lVar6) - lVar5)))
           + *(longlong *)(unaff_RBP + -0x78) + -0x5cf9);
      *(int *)(unaff_RBP + 0x210) =
           *(int *)(unaff_RBP + 0x1ec) + *(int *)(unaff_RBP + -0x6c) + -0x1b;
      goto code_r0x0001803d56d9;
    }
  }
  else {
    **(longlong **)(unaff_RBP + 0x1b0) = *(longlong *)(unaff_RBP + 8) + 0x3e46;
    if (0x7265 < *(short *)(unaff_RBP + 0x20a)) goto code_r0x0001803d56d9;
  }
  *(short *)(unaff_RBP + 0x20c) = -(-0x7aef - *(short *)(unaff_RBP + 0x20c));
  if (*(short *)(unaff_RBP + 0x20c) < 0x2078) {
    if (*(short *)(unaff_RBP + 0x204) < 0x2fff) {
      *(undefined4 *)(unaff_RBP + 0x1ac) = *(undefined4 *)(unaff_RBP + 0x348);
      if (*(short *)(unaff_RBP + 0x20e) < 0x2937) {
        *(int *)(unaff_RBP + 0x210) = *(int *)(unaff_RBP + 0x1ec) + 0x16;
        *(int *)(*(longlong *)(unaff_RBP + 0x298) + -0x7cb) = *(int *)(unaff_RBP + 0x1ac) + -0x7c2b;
      }
      else {
        *(undefined4 *)(unaff_RBP + 0x210) = 0x2c;
        *(undefined2 *)(unaff_RBP + 0x202) = 0x7a5b;
      }
    }
    else if ((*(byte *)(unaff_RBP + 0x234) & 1) == 0) {
      *(undefined2 *)(unaff_RBP + 0x1fe) = 0x1b94;
      *(undefined4 *)(unaff_RBP + 0x210) = 0x2e;
    }
    else {
      *(undefined2 *)(unaff_RBP + 0x1fc) = 0x4145;
      *(undefined4 *)(unaff_RBP + 0x210) = 0xb;
    }
  }
  else if ((*(byte *)(unaff_RBP + 0x3a8) & 1) == 0) {
    *(undefined4 *)(unaff_RBP + 0x210) = 0xd;
    *(undefined2 *)(unaff_RBP + 0x206) = 0x391e;
  }
  else {
    *(undefined4 *)(unaff_RBP + 0x210) = 2;
    *(undefined2 *)(unaff_RBP + 0x208) = 0x80e;
  }
code_r0x0001803d56d9:
  do {
    uVar7 = (ulonglong)*(uint *)(unaff_RBP + 0x210);
    *(ulonglong *)(unaff_RBP + 0x1f0) = uVar7;
    *(uint *)(unaff_RBP + 0x1ec) = *(uint *)(unaff_RBP + 0x210);
    *(ulonglong *)(unaff_RBP + 0x1e0) = uVar7 - 0x2f;
  } while (0x2e < uVar7 && uVar7 - 0x2f != 0);
                    /* WARNING: Could not recover jumptable at 0x0001803d5719. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1803d7460 + *(int *)(&UNK_1803d7460 + *(longlong *)(unaff_RBP + 0x1f0) * 4)))
            (*(longlong *)(unaff_RBP + 0x1f0),
             &UNK_1803d7460 + *(int *)(&UNK_1803d7460 + *(longlong *)(unaff_RBP + 0x1f0) * 4));
  return;
}

