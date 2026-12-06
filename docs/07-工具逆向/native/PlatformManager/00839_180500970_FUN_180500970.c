
/* WARNING: Instruction at (ram,0x000180500a38) overlaps instruction at (ram,0x000180500a36)
    */

void FUN_180500970(undefined8 param_1,ulonglong param_2)

{
  char cVar1;
  short sVar2;
  undefined4 uVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  byte bVar8;
  int iVar9;
  char *pcVar10;
  longlong lVar11;
  longlong lVar12;
  ulonglong uVar13;
  byte *pbVar14;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  undefined **ppuVar15;
  ulonglong unaff_RBP;
  longlong unaff_RSI;
  longlong unaff_RDI;
  uint uVar16;
  undefined8 unaff_R12;
  longlong unaff_R13;
  longlong lVar17;
  ulonglong unaff_R14;
  longlong unaff_R15;
  undefined *puStack_8;
  
  puStack_8 = &UNK_18050097c;
  puStack_8 = (undefined *)func_0x000180556cc5();
  lVar17 = unaff_R13 + 0x19de;
  lVar11 = CONCAT17(uRam00000000000053ca,uRam00000000000053c3);
  uRam00000000000053c3 = SUB87(puStack_8 + lVar11,0);
  uRam00000000000053ca = (undefined1)((ulonglong)(puStack_8 + lVar11) >> 0x38);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = param_2;
  auVar7._8_8_ = param_2;
  auVar7._0_8_ = puStack_8;
  pcVar10 = SUB168(auVar7 / auVar6,0);
  pbVar14 = SUB168(auVar7 % auVar6,0);
  ppuVar15 = (undefined **)&stack0xfffffffffffffff0;
  if (unaff_RSI == *(longlong *)(-unaff_RDI + 0x17)) {
    unaff_RBP = unaff_RBP & 0x3ff6;
    unaff_R14 = unaff_R14 ^ *(ulonglong *)(unaff_R15 + 0x1f);
    lVar17 = unaff_R13 + 0x241c;
    ppuVar15 = &puStack_8;
    if (unaff_RSI == *(longlong *)(-unaff_RDI + 0x17)) {
      uVar16 = *(uint *)(unaff_RBP + 0x21c);
      ppuVar15 = &puStack_8;
      while (*(short *)(unaff_RBP + 0x21c) = (short)uVar16 - ((short)pbVar14 + -0x2b44),
            (short)pcVar10 <= *(short *)(unaff_RBP + 0x21c)) {
        *(undefined2 *)(unaff_RBP + 0x4e) = 0x58cb;
        *(undefined8 *)(unaff_RBP + 0x40) = 0x10;
        *(undefined **)((longlong)ppuVar15 + -8) = &UNK_180501976;
        lVar11 = FUN_180746640();
        lVar11 = -lVar11;
        *(short *)(unaff_RBP + 0x222) = *(short *)(unaff_RBP + 0x222) + 0x4937;
        *(undefined1 **)(unaff_RBP + 0x2e0) = (undefined1 *)((longlong)ppuVar15 + lVar11 + 0x2fd8);
        *(undefined **)((longlong)ppuVar15 + lVar11 + -8) = &UNK_1805019a8;
        lVar17 = FUN_180746640();
        lVar17 = -lVar17;
        *(undefined1 **)(unaff_RBP + 0xd8) = (undefined1 *)((longlong)ppuVar15 + lVar17 + lVar11);
        if (*(short *)(unaff_RBP + 0x4e) <= *(short *)(unaff_RBP + 0x222)) {
          *(short *)(unaff_RBP + 0x224) = *(short *)(unaff_RBP + 0x224) + 0x7e7a;
          sVar2 = *(short *)(unaff_RBP + 0x224);
          *(ulonglong *)(unaff_RBP - 0x50) = unaff_RBP + 0x240;
          if (sVar2 < 0x1015) {
            *(ulonglong *)(unaff_RBP + 0x178) = unaff_RBP + 0x388;
            if (*(short *)(unaff_RBP + 0x222) < 0x4fd3) {
              cVar1 = **(char **)(unaff_RBP + 0x178);
              *(int *)(unaff_RBP + 0x230) = *(int *)(unaff_RBP + 0x204) + 0x20;
              *(char *)(*(longlong *)(unaff_RBP + 0x240) + -0x726b) = cVar1 + -5;
            }
            else {
              *(undefined4 *)(unaff_RBP + 0x230) = 0x2e;
              *(undefined2 *)(unaff_RBP + 0x22a) = 0x47d2;
            }
          }
          else {
            uVar5 = *(undefined8 *)(*(longlong *)(unaff_RBP - 0x50) + 0xe0);
            *(int *)(unaff_RBP + 0x230) = *(int *)(unaff_RBP + 0x204) + 6;
            *(int *)(unaff_RBP + 0x400) = (int)uVar5 + 0x2ffe;
          }
          goto code_r0x000180500a36;
        }
        *(longlong *)(unaff_RBP + 0x348) = *(longlong *)(unaff_RBP + 0xd8) + 0x703d;
        *(undefined2 *)(unaff_RBP + 0xd6) = 0x5da9;
        *(ulonglong *)(unaff_RBP + 200) = unaff_RBP + 0x240;
        *(undefined **)((longlong)ppuVar15 + lVar17 + lVar11 + -8) = &UNK_18050140b;
        lVar12 = FUN_180746640(unaff_RBP + 0x240,0x10);
        lVar12 = -lVar12;
        *(int *)(unaff_RBP + 0x230) = *(int *)(unaff_RBP + 0x204) + 0x24;
        *(undefined1 **)(unaff_RBP + 0x1a0) =
             (undefined1 *)((longlong)ppuVar15 + lVar12 + lVar17 + lVar11);
        *(longlong *)(unaff_RBP + 0x198) = *(longlong *)(unaff_RBP + 200) + 0x80;
        if (*(short *)(unaff_RBP + 0x222) < *(short *)(unaff_RBP + 0xd6)) {
          **(longlong **)(unaff_RBP + 0x198) = -(-0x1ff2 - *(longlong *)(unaff_RBP + 0x1a0));
          goto code_r0x000180500a36;
        }
        *(longlong *)(unaff_RBP + 0x10) = *(longlong *)(unaff_RBP + 0x3e0) + -0x421b;
        if (*(short *)(unaff_RBP + 0x224) < 0x4eee) {
          lVar4 = *(longlong *)(unaff_RBP + 0x340);
          *(int *)(unaff_RBP + 0x230) = *(int *)(unaff_RBP + 0x204) + -0x1f;
          uVar3 = **(undefined4 **)(unaff_RBP + 0x10);
          uVar5 = *(undefined8 *)(*(longlong *)(unaff_RBP + 0x280) + -0x42b5);
          *(int *)((longlong)ppuVar15 + lVar12 + lVar17 + lVar11 + -0x10) =
               *(int *)(unaff_RBP + 0x400) + -0x5a6a;
          *(undefined **)((longlong)ppuVar15 + lVar12 + lVar17 + lVar11 + -0x38) = &UNK_180501d75;
          iVar9 = FUN_180085400(uVar5,uVar3,2,lVar4 + -0x7bc7);
          *(int *)(unaff_RBP + 0x364) = iVar9 + 0x607d;
          goto code_r0x000180500a36;
        }
        *(int *)(unaff_RBP + 0x230) = *(int *)(unaff_RBP + 0x204) + -0xc;
        *(undefined8 *)(unaff_RBP + 0x100) = *(undefined8 *)(unaff_RBP + 0x3b0);
        if (0x4480 < *(short *)(unaff_RBP + 0x224)) {
          *(longlong *)(unaff_RBP + 0x250) =
               *(longlong *)(*(longlong *)(unaff_RBP + 0x100) + -0x248f) + 0x5966;
          goto code_r0x000180500a36;
        }
        pbVar14 = (byte *)0x0;
        uVar16 = (uint)*(ushort *)(unaff_RBP + 0x21c);
        ppuVar15 = (undefined **)((longlong)ppuVar15 + lVar12 + lVar17 + lVar11);
        pcVar10 = (char *)0x52db;
      }
      sVar2 = *(short *)(unaff_RBP + 0x38a);
      lVar11 = *(longlong *)(unaff_RBP + 0x248);
      *(int *)(unaff_RBP + 0x230) = *(int *)(unaff_RBP + 0x204) + 0xf;
      iVar9 = *(int *)(unaff_RBP + 0x350);
      *(undefined **)((longlong)ppuVar15 + -0x28) = &UNK_180500bce;
      lVar11 = FUN_18008d490(sVar2 + -0x7ae8,lVar11 + -0x23aa,iVar9 + -0x63f8);
      *(longlong *)(unaff_RBP + 0x3f8) = lVar11 + 0x435f;
      goto code_r0x000180500a36;
    }
  }
  else {
    pbVar14 = (byte *)(ulonglong)
                      (uint)(SUB164(auVar7 % auVar6,0) -
                            *(int *)(CONCAT71(unaff_00000019,unaff_BL) + 0x1b));
  }
  *(longlong *)((longlong)ppuVar15 + -8) = lVar17;
  lVar11 = CONCAT71(uRam00000000000053c3,uRam00000000000053c2);
  uRam00000000000053c2 = SUB81(pcVar10 + lVar11,0);
  uRam00000000000053c3 = (undefined7)((ulonglong)(pcVar10 + lVar11) >> 8);
  *(longlong *)((longlong)ppuVar15 + -8) = unaff_R15;
  unaff_RBP = unaff_RBP & 0x41d6;
  *(undefined8 *)((longlong)ppuVar15 + -0x10) = unaff_R12;
  *(undefined8 *)((longlong)ppuVar15 + -0x18) = unaff_R12;
  *(undefined1 **)(unaff_RBP + 0x15) = (undefined1 *)((longlong)ppuVar15 + -0x18);
  uVar13 = *(ulonglong *)(unaff_R15 + 0x1f);
  *(longlong *)((longlong)ppuVar15 + -0x20) = unaff_R15;
  if (unaff_R14 != uVar13) {
    bVar8 = SUB161(auVar7 / auVar6,0);
    *pbVar14 = *pbVar14 ^ bVar8;
    *pcVar10 = *pcVar10 + bVar8;
  }
code_r0x000180500a36:
  do {
    uVar13 = (ulonglong)*(uint *)(unaff_RBP + 0x230);
    *(ulonglong *)(unaff_RBP + 0x208) = uVar13;
    *(uint *)(unaff_RBP + 0x204) = *(uint *)(unaff_RBP + 0x230);
    *(ulonglong *)(unaff_RBP + 0x1f8) = uVar13 - 0x39;
  } while (0x38 < uVar13 && uVar13 - 0x39 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180500a76. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180502ba4 + *(int *)(&UNK_180502ba4 + *(longlong *)(unaff_RBP + 0x208) * 4)))
            (*(longlong *)(unaff_RBP + 0x208),
             &UNK_180502ba4 + *(int *)(&UNK_180502ba4 + *(longlong *)(unaff_RBP + 0x208) * 4));
  return;
}

