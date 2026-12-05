
void FUN_1801a75e0(undefined8 param_1,undefined8 param_2,ulonglong param_3,ulonglong param_4)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 uStack_10;
  
  uStack_10 = func_0x0001801e1d31();
  *(undefined8 **)(unaff_RBP + 0x15) = &uStack_10;
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + -0x10);
    *(ulonglong *)(unaff_RBP + -0x28) = uVar1;
    *(uint *)(unaff_RBP + -0x2c) = *(uint *)(unaff_RBP + -0x10);
    *(ulonglong *)(unaff_RBP + -0x38) = uVar1 - 0xb;
  } while (10 < uVar1 && uVar1 - 0xb != 0);
                    /* WARNING: Could not recover jumptable at 0x0001801a7652. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1801a7a50 + *(int *)(&UNK_1801a7a50 + *(longlong *)(unaff_RBP + -0x28) * 4)))
            (*(longlong *)(unaff_RBP + -0x28),
             &UNK_1801a7a50 + *(int *)(&UNK_1801a7a50 + *(longlong *)(unaff_RBP + -0x28) * 4),
             ~param_3,param_4 | 0x779a);
  return;
}

