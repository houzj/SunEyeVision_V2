
void FUN_18002a030(ulonglong param_1,ulonglong param_2)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined8 uVar8;
  longlong lVar9;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  
  uVar8 = func_0x00018004acfb();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar2._8_8_ = param_2;
  auVar2._0_8_ = uVar8;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = SUB168(auVar2 / auVar1,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = unaff_RSI;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = SUB168(auVar3 * auVar5,0);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = unaff_RSI;
  auVar7 = auVar4 * auVar6;
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  while( true ) {
    lVar9 = auVar7._8_8_ - 5;
    *(ulonglong *)(unaff_RBP + -0x20) = param_1;
    *(int *)(unaff_RBP + -0x24) = auVar7._0_4_;
    *(longlong *)(unaff_RBP + -0x30) = lVar9;
    if (auVar7._8_8_ < 5 || lVar9 == 0) break;
    param_1 = CONCAT44(0,*(uint *)(unaff_RBP + -0x10));
    auVar7._8_4_ = *(uint *)(unaff_RBP + -0x10);
    auVar7._0_8_ = param_1;
    auVar7._12_4_ = 0;
  }
                    /* WARNING: Could not recover jumptable at 0x00018002a0ad. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002a3ec + *(int *)(&UNK_18002a3ec + *(longlong *)(unaff_RBP + -0x20) * 4)))
            (*(longlong *)(unaff_RBP + -0x20),
             &UNK_18002a3ec + *(int *)(&UNK_18002a3ec + *(longlong *)(unaff_RBP + -0x20) * 4));
  return;
}

