
void FUN_180027a70(longlong param_1,ulonglong param_2,ulonglong param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined8 uVar8;
  ulonglong uVar9;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  
  uVar8 = func_0x000180045470();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar3._8_8_ = param_2;
  auVar3._0_8_ = uVar8;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = SUB168(auVar3 / auVar1,0);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = unaff_RSI;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = SUB168(auVar4 * auVar6,0);
  auVar7._8_8_ = 0;
  auVar7._0_8_ = unaff_RSI;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = SUB168(auVar5 * auVar7,8);
  func_0x0001800279f3(param_1 + -2,SUB168((auVar5 * auVar7) % auVar2,0),param_3);
  func_0x000180027b9b();
  func_0x000180027b4d();
  do {
    uVar9 = (ulonglong)*(uint *)(unaff_RBP + 0x50);
    *(ulonglong *)(unaff_RBP + 0x40) = uVar9;
    *(uint *)(unaff_RBP + 0x3c) = *(uint *)(unaff_RBP + 0x50);
    *(ulonglong *)(unaff_RBP + 0x30) = uVar9 - 0xd;
  } while (0xc < uVar9 && uVar9 - 0xd != 0);
                    /* WARNING: Could not recover jumptable at 0x000180027b0f. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180028278 + *(int *)(&UNK_180028278 + *(longlong *)(unaff_RBP + 0x40) * 4)))
            (*(longlong *)(unaff_RBP + 0x40),
             &UNK_180028278 + *(int *)(&UNK_180028278 + *(longlong *)(unaff_RBP + 0x40) * 4),
             ~param_3);
  return;
}

