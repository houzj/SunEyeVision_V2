
void FUN_180411380(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R13;
  
  func_0x00018048a4bc();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x710);
    *(ulonglong *)(unaff_RBP + 0x6c8) = uVar1;
    *(uint *)(unaff_RBP + 0x6c4) = *(uint *)(unaff_RBP + 0x710);
    *(ulonglong *)(unaff_RBP + 0x6b8) = uVar1 - 0x7f;
  } while (0x7e < uVar1 && uVar1 - 0x7f != 0);
                    /* WARNING: Could not recover jumptable at 0x00018041155a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180416c60 + *(int *)(&UNK_180416c60 + *(longlong *)(unaff_RBP + 0x6c8) * 4)))
            (*(longlong *)(unaff_RBP + 0x6c8),
             &UNK_180416c60 + *(int *)(&UNK_180416c60 + *(longlong *)(unaff_RBP + 0x6c8) * 4),
             ~param_3,unaff_R13);
  return;
}

