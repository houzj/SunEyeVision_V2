
void FUN_1800407e0(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  ulonglong uVar6;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  
  uVar6 = func_0x00018006d671();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar6;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = unaff_RSI;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = SUB168(auVar2 * auVar4,8);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = SUB168((auVar2 * auVar4) / auVar1,0) * unaff_RSI;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = unaff_RSI;
  do {
    uVar6 = (ulonglong)*(uint *)(unaff_RBP + 0x60);
    *(ulonglong *)(unaff_RBP + 0x50) = uVar6;
    *(uint *)(unaff_RBP + 0x4c) = *(uint *)(unaff_RBP + 0x60);
    *(ulonglong *)(unaff_RBP + 0x40) = uVar6 - 0x11;
  } while (0x10 < uVar6 && uVar6 - 0x11 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180040870. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800410e4 + *(int *)(&UNK_1800410e4 + *(longlong *)(unaff_RBP + 0x50) * 4)))
            (*(longlong *)(unaff_RBP + 0x50),
             &UNK_1800410e4 + *(int *)(&UNK_1800410e4 + *(longlong *)(unaff_RBP + 0x50) * 4),
             ~param_3,SUB168(auVar3 * auVar5,0));
  return;
}

