
void FUN_18012a860(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  
  func_0x000180137057(param_1);
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + -0x10);
    *(ulonglong *)(unaff_RBP + -0x20) = uVar1;
    *(uint *)(unaff_RBP + -0x24) = *(uint *)(unaff_RBP + -0x10);
    *(ulonglong *)(unaff_RBP + -0x30) = uVar1 - 5;
  } while (4 < uVar1 && uVar1 - 5 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018012a8c1. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18012abb8 + *(int *)(&UNK_18012abb8 + *(longlong *)(unaff_RBP + -0x20) * 4)))
            (*(longlong *)(unaff_RBP + -0x20),
             &UNK_18012abb8 + *(int *)(&UNK_18012abb8 + *(longlong *)(unaff_RBP + -0x20) * 4),
             ~param_3);
  return;
}

