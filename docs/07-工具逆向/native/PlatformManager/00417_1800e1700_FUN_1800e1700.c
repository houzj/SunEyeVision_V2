
/* WARNING: Instruction at (ram,0x0001800e181e) overlaps instruction at (ram,0x0001800e181b)
    */

void FUN_1800e1700(longlong param_1,undefined8 param_2,longlong param_3)

{
  byte *pbVar1;
  byte bVar2;
  short sVar3;
  undefined4 uVar4;
  uint5 uVar5;
  int iVar6;
  longlong lVar7;
  undefined1 *puVar8;
  undefined1 *puVar9;
  longlong unaff_RBP;
  bool bVar10;
  bool bVar11;
  bool bVar12;
  
  func_0x00018010ac7c();
  pbVar1 = (byte *)(param_3 + -0x7d);
  bVar2 = *pbVar1;
  *pbVar1 = *pbVar1 >> 1 | bVar2 << 7;
  uVar5 = CONCAT14(bVar2,uRam000000008d48072d) & 0x1ffffffff;
  uRam000000008d48072d = (int)uVar5 << 6 | (uint)(uVar5 >> 0x1b);
  iVar6 = *(int *)(unaff_RBP + -0x42);
  bVar12 = SBORROW4(-0x72b7f8d3,iVar6);
  bVar11 = -0x72b7f8d3 - iVar6 < 0;
  bVar10 = iVar6 == -0x72b7f8d3;
  do {
    *(longlong *)(unaff_RBP + -0x70) = param_1;
    if (bVar10 || bVar12 != bVar11) {
      lVar7 = **(longlong **)(unaff_RBP + -0x70);
      *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1800e1855;
      func_0x000180745f26(lVar7 + -0x6ade);
      return;
    }
code_r0x0001800e176f:
    puVar8 = (undefined1 *)register0x00000020;
    if (*(short *)(unaff_RBP + -0x42) < 0x2cae) {
      while( true ) {
        *(int *)(unaff_RBP + -0x54) = *(int *)(unaff_RBP + -0x48) + -1;
        *(longlong *)(unaff_RBP + -0x60) = *(longlong *)(unaff_RBP + -0x28) + -0xbba;
        register0x00000020 = (BADSPACEBASE *)puVar8;
        if (*(short *)(unaff_RBP + -0x42) < 0xfef) break;
        uVar4 = *(undefined4 *)(unaff_RBP + -0x54);
        *(undefined4 *)(unaff_RBP + -0x40) = uVar4;
        *(undefined8 *)(unaff_RBP + -0x68) = 0xb66234ea1667c0d6;
        *(undefined **)(puVar8 + -8) = &UNK_1800e17f1;
        lVar7 = FUN_180746640(uVar4,0x10,0x10);
        lVar7 = -lVar7;
        register0x00000020 = (BADSPACEBASE *)(puVar8 + lVar7);
        puVar9 = puVar8 + lVar7;
        *(undefined8 *)(puVar8 + lVar7) = *(undefined8 *)(unaff_RBP + -0x60);
        *(longlong *)(unaff_RBP + -0x20) = *(longlong *)(puVar8 + lVar7) + 0x6ade;
        while( true ) {
          *(int *)(unaff_RBP + -0x48) = *(int *)(unaff_RBP + -0x40);
          if (*(int *)(unaff_RBP + -0x40) == 0) goto code_r0x0001800e176f;
          iVar6 = *(int *)(unaff_RBP + -0x48) + -1;
          *(int *)(unaff_RBP + -0x4c) = iVar6;
          puVar8 = puVar9;
          if (iVar6 == 0) break;
          iVar6 = *(int *)(unaff_RBP + -0x48) + -2;
          *(int *)(unaff_RBP + -0x50) = iVar6;
          if (iVar6 == 0) {
            *(bool *)(unaff_RBP + -0x2a) =
                 *(int *)(unaff_RBP + -0x28) + -0x6bf2 != *(int *)(unaff_RBP + -0x30) + -0x1285;
          }
        }
      }
      goto code_r0x0001800e176f;
    }
    param_1 = unaff_RBP + -0x20;
    sVar3 = *(short *)(unaff_RBP + -0x42);
    bVar12 = SBORROW2(0x72d,sVar3);
    bVar11 = (short)(0x72d - sVar3) < 0;
    bVar10 = sVar3 == 0x72d;
  } while( true );
}

