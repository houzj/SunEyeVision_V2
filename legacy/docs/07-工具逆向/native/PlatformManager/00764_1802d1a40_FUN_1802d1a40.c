
void FUN_1802d1a40(undefined8 param_1,ulonglong param_2)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  uint uVar6;
  undefined **ppuVar7;
  longlong unaff_RBP;
  undefined *puStack_8;
  
  puStack_8 = &UNK_1802d1a4a;
  uVar4 = func_0x000180390a89();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar2._8_8_ = param_2;
  auVar2._0_8_ = uVar4;
  puStack_8 = SUB168(auVar2 / auVar1,0);
  func_0x0001802d1b1c();
  ppuVar7 = &puStack_8;
  do {
    while (*(int *)(unaff_RBP + -0x48) = *(int *)(unaff_RBP + -0x40),
          *(int *)(unaff_RBP + -0x40) == 0) {
      *(longlong *)(unaff_RBP + -0x58) = unaff_RBP + -0x10;
      if (*(short *)(unaff_RBP + -0x42) < 0x4621) {
        lVar5 = **(longlong **)(unaff_RBP + -0x58);
        *(undefined **)((longlong)ppuVar7 + -0x28) = &UNK_1802d1ac7;
        FUN_1803c6aa0(lVar5 + -0x4140);
        return;
      }
code_r0x0001802d1acd:
      do {
        *(int *)(unaff_RBP + -0x40) = *(int *)(unaff_RBP + -0x48) + -1;
        *(longlong *)(unaff_RBP + -0x60) = *(longlong *)(unaff_RBP + -0x20) + -0x5b7b;
      } while (*(short *)(unaff_RBP + -0x42) < 0x2893);
      *(undefined8 *)(unaff_RBP + -0x68) = 0;
      *(undefined **)((longlong)ppuVar7 + -8) = &UNK_1802d1b9f;
      lVar5 = FUN_180746640();
      lVar5 = -lVar5;
      *(undefined8 *)((longlong)ppuVar7 + lVar5) = *(undefined8 *)(unaff_RBP + -0x60);
      *(longlong *)(unaff_RBP + -0x10) =
           *(longlong *)(unaff_RBP + -0x68) -
           ((*(longlong *)(unaff_RBP + -0x68) - *(longlong *)((longlong)ppuVar7 + lVar5)) +
           *(longlong *)(unaff_RBP + -0x68) + -0x4140);
      ppuVar7 = (undefined **)((longlong)ppuVar7 + lVar5);
    }
    iVar3 = *(int *)(unaff_RBP + -0x48) + -1;
    *(int *)(unaff_RBP + -0x4c) = iVar3;
    if (iVar3 == 0) goto code_r0x0001802d1acd;
    iVar3 = *(int *)(unaff_RBP + -0x48) + -2;
    *(int *)(unaff_RBP + -0x50) = iVar3;
    if (iVar3 == 0) {
      uVar6 = *(int *)(unaff_RBP + -0x30) - 0x1959;
      *(uint *)(unaff_RBP + -0x28) =
           -(-0x627c - ((uVar6 ^ *(int *)(unaff_RBP + -0x28) - 0x64a5U ^ 0xffffffff) & uVar6));
    }
  } while( true );
}

