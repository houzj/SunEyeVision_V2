
void FUN_180186980(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  ulonglong uVar4;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  
  uVar4 = func_0x00018019415d();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar4;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = unaff_RSI;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = SUB168(auVar2 * auVar3,8);
  do {
    uVar4 = (ulonglong)*(uint *)(unaff_RBP + 0x130);
    *(ulonglong *)(unaff_RBP + 0x110) = uVar4;
    *(uint *)(unaff_RBP + 0x10c) = *(uint *)(unaff_RBP + 0x130);
    *(ulonglong *)(unaff_RBP + 0x100) = uVar4 - 0x25;
  } while (0x24 < uVar4 && uVar4 - 0x25 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180186a11. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180187d4c + *(int *)(&UNK_180187d4c + *(longlong *)(unaff_RBP + 0x110) * 4)))
            (*(longlong *)(unaff_RBP + 0x110),
             &UNK_180187d4c + *(int *)(&UNK_180187d4c + *(longlong *)(unaff_RBP + 0x110) * 4),
             ~param_3,SUB168((auVar2 * auVar3) / auVar1,0));
  return;
}

