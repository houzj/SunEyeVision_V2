
void FUN_1802b6360(longlong param_1,undefined8 param_2,ulonglong param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  ulonglong uVar6;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  
  func_0x000180374b5a();
  param_3 = ~param_3;
  uVar6 = func_0x0001802b6357();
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
  func_0x0001442b623c(param_1 + -1,SUB168(auVar3 * auVar5,8),param_3,uVar6);
  do {
    uVar6 = (ulonglong)*(uint *)(unaff_RBP + 0x280);
    *(ulonglong *)(unaff_RBP + 0x250) = uVar6;
    *(uint *)(unaff_RBP + 0x24c) = *(uint *)(unaff_RBP + 0x280);
    *(ulonglong *)(unaff_RBP + 0x240) = uVar6 - 0x3c;
  } while (0x3b < uVar6 && uVar6 - 0x3c != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802b63fc. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802b83c8 + *(int *)(&UNK_1802b83c8 + *(longlong *)(unaff_RBP + 0x250) * 4)))
            (*(longlong *)(unaff_RBP + 0x250),
             &UNK_1802b83c8 + *(int *)(&UNK_1802b83c8 + *(longlong *)(unaff_RBP + 0x250) * 4));
  return;
}

