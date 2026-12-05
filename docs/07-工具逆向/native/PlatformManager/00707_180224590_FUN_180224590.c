
/* WARNING: Instruction at (ram,0x0001802245b4) overlaps instruction at (ram,0x0001802245af)
    */

void FUN_180224590(void)

{
  byte *pbVar1;
  short sVar2;
  short sVar3;
  undefined4 uVar4;
  int iVar5;
  longlong lVar6;
  undefined1 *puVar7;
  undefined1 *puVar8;
  undefined1 *puVar9;
  undefined1 *puVar10;
  undefined1 *puVar11;
  ulonglong unaff_RBP;
  undefined1 in_ZF;
  
  while (func_0x0001802f31b5(), puVar7 = (undefined1 *)register0x00000020, !(bool)in_ZF) {
    in_ZF = 0;
  }
  do {
    puVar8 = puVar7 + 8;
    puVar11 = puVar7 + 8;
    unaff_RBP = unaff_RBP & 0x458bc396;
    pbVar1 = (byte *)(unaff_RBP - 0x33ba7640);
    *pbVar1 = *pbVar1 << 1 | (char)*pbVar1 < '\0';
    puVar9 = puVar7 + 8;
    if (unaff_RBP == 0) goto code_r0x000180224651;
    iVar5 = *(int *)(unaff_RBP - 0x34) + -1;
    *(int *)(unaff_RBP - 0x38) = iVar5;
    if (iVar5 == 0) {
      *(longlong *)(unaff_RBP - 0x18) =
           (*(longlong *)(unaff_RBP - 0xc) + -0x6e69) * (*(longlong *)(unaff_RBP - 0x18) + -0x6f49)
           + 0x31b1;
      puVar8 = puVar7 + 8;
    }
    else {
      iVar5 = *(int *)(unaff_RBP - 0x34) + -2;
      *(int *)(unaff_RBP - 0x3c) = iVar5;
      if (iVar5 == 0) {
        do {
          do {
            sVar3 = *(short *)(unaff_RBP - 0x22);
            *(ulonglong *)(unaff_RBP - 0x48) = unaff_RBP - 0xc;
          } while (0x7632 < sVar3);
          sVar3 = *(short *)(unaff_RBP - 0x22);
          *(undefined4 *)(unaff_RBP - 0x4c) = **(undefined4 **)(unaff_RBP - 0x48);
          puVar9 = puVar11;
          if (sVar3 < 0x2cbb) {
            iVar5 = *(int *)(unaff_RBP - 0x4c);
            *(undefined **)(puVar11 + -0x28) = &UNK_1802246b6;
            FUN_180224760(iVar5 + -0x2576);
            return;
          }
code_r0x000180224651:
          do {
            iVar5 = *(int *)(unaff_RBP - 0x10) + -0x4c40;
            *(undefined2 *)(unaff_RBP - 0x66) = 0x74b2;
            *(int *)(unaff_RBP - 0x6c) = iVar5;
            *(undefined **)(puVar9 + -8) = &UNK_180224675;
            lVar6 = FUN_180746640(iVar5,0x10,0x10);
            lVar6 = -lVar6;
            puVar10 = puVar9 + lVar6;
            puVar11 = puVar9 + lVar6;
            *(undefined4 *)(puVar9 + lVar6) = *(undefined4 *)(unaff_RBP - 0x6c);
            sVar3 = *(short *)(unaff_RBP - 0x66);
            sVar2 = *(short *)(unaff_RBP - 0x22);
            *(longlong *)(unaff_RBP - 0x58) = (longlong)puVar9 + lVar6;
            puVar9 = puVar9 + lVar6;
          } while (sVar3 <= sVar2);
          uVar4 = **(undefined4 **)(unaff_RBP - 0x58);
          sVar3 = *(short *)(unaff_RBP - 0x22);
          *(ulonglong *)(unaff_RBP - 0x60) = unaff_RBP - 0xc;
          *(undefined4 *)(unaff_RBP - 100) = uVar4;
        } while (sVar3 < 0x14d);
        **(int **)(unaff_RBP - 0x60) = *(int *)(unaff_RBP - 100) + 0x2576;
        *(int *)(unaff_RBP - 0x30) = *(int *)(unaff_RBP - 0x34) + 2;
        puVar8 = puVar10;
      }
    }
    *(undefined4 *)(unaff_RBP - 0x34) = *(undefined4 *)(unaff_RBP - 0x30);
    puVar7 = puVar8;
  } while( true );
}

