
void FUN_180041bb0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  
  func_0x00018006fbe0();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x60);
    *(ulonglong *)(unaff_RBP + 0x50) = uVar1;
    *(uint *)(unaff_RBP + 0x4c) = *(uint *)(unaff_RBP + 0x60);
    *(ulonglong *)(unaff_RBP + 0x40) = uVar1 - 10;
  } while (9 < uVar1 && uVar1 - 10 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180041c48. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800422c8 + *(int *)(&UNK_1800422c8 + *(longlong *)(unaff_RBP + 0x50) * 4)))
            (*(longlong *)(unaff_RBP + 0x50),
             &UNK_1800422c8 + *(int *)(&UNK_1800422c8 + *(longlong *)(unaff_RBP + 0x50) * 4),param_3
            );
  return;
}

