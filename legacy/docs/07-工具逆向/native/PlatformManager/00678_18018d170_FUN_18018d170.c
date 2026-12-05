
/* WARNING: Instruction at (ram,0x00018018d132) overlaps instruction at (ram,0x00018018d131)
    */
/* WARNING: Control flow encountered bad instruction data */

void FUN_18018d170(longlong param_1,undefined8 param_2,ulonglong param_3)

{
  int iVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  ulonglong uVar11;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  ulonglong unaff_R14;
  longlong unaff_R15;
  undefined1 in_ZF;
  
  uVar11 = func_0x000180196348();
  param_3 = ~param_3;
  if ((bool)in_ZF) {
    auVar5._8_8_ = 0;
    auVar5._0_8_ = uVar11;
    auVar8._8_8_ = 0;
    auVar8._0_8_ = unaff_RSI;
    auVar5 = auVar5 * auVar8;
    auVar2._8_8_ = 0;
    auVar2._0_8_ = auVar5._8_8_;
    uVar11 = SUB168(auVar5 % auVar2,0);
    *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff8;
    *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
    if (param_3 == 0xffffffffffffffe8) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    auVar3._8_8_ = 0;
    auVar3._0_8_ = uVar11;
    auVar4._8_8_ = uVar11;
    auVar4._0_8_ = SUB168(auVar5 / auVar2,0);
    auVar6._8_8_ = 0;
    auVar6._0_8_ = SUB168(auVar4 / auVar3,0);
    auVar9._8_8_ = 0;
    auVar9._0_8_ = unaff_RSI;
    auVar7._8_8_ = 0;
    auVar7._0_8_ = SUB168(auVar6 * auVar9,0);
    auVar10._8_8_ = 0;
    auVar10._0_8_ = unaff_RSI;
    auVar7 = auVar7 * auVar10;
    if (param_3 == 0xffffffffffffffe8) {
      func_0x00014418d04d(0x1332,auVar7._8_8_,0xffffffffffffffe8,
                          unaff_R14 ^ *(ulonglong *)(unaff_R15 + 0x1f));
    }
    else {
      *auVar7._0_8_ = *auVar7._0_8_ + auVar7[0];
      iVar1 = *(int *)(**(longlong **)(unaff_RBP + 0x4f0) + -0x6c67);
      *(int *)(unaff_RBP + 0x570) = *(int *)(unaff_RBP + 0x53c) + -0xc;
      *(undefined1 *)(unaff_RBP + 0x908) = 0;
      *(bool *)(unaff_RBP + 0x908) = auVar7._0_4_ != iVar1;
    }
  }
  else {
    *(longlong *)(unaff_RBP + 0x778) =
         (*(longlong *)(param_3 - 0x1f37) + 0x30) - (param_1 + -0x13e0);
  }
  do {
    uVar11 = (ulonglong)*(uint *)(unaff_RBP + 0x570);
    *(ulonglong *)(unaff_RBP + 0x540) = uVar11;
    *(uint *)(unaff_RBP + 0x53c) = *(uint *)(unaff_RBP + 0x570);
    *(ulonglong *)(unaff_RBP + 0x530) = uVar11 - 0x6a;
  } while (0x69 < uVar11 && uVar11 - 0x6a != 0);
                    /* WARNING: Could not recover jumptable at 0x00018018d26d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1801918fc + *(int *)(&UNK_1801918fc + *(longlong *)(unaff_RBP + 0x540) * 4)))
            (*(longlong *)(unaff_RBP + 0x540),
             &UNK_1801918fc + *(int *)(&UNK_1801918fc + *(longlong *)(unaff_RBP + 0x540) * 4));
  return;
}

