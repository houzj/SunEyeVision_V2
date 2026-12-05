
void FUN_1802490e0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R15;
  
  func_0x000180319e97(param_1);
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x100);
    *(ulonglong *)(unaff_RBP + 0xe0) = uVar1;
    *(uint *)(unaff_RBP + 0xdc) = *(uint *)(unaff_RBP + 0x100);
    *(ulonglong *)(unaff_RBP + 0xd0) = uVar1 - 0x1f;
  } while (0x1e < uVar1 && uVar1 - 0x1f != 0);
                    /* WARNING: Could not recover jumptable at 0x00018024915f. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18024a0c8 + *(int *)(&UNK_18024a0c8 + *(longlong *)(unaff_RBP + 0xe0) * 4)))
            (*(longlong *)(unaff_RBP + 0xe0),
             &UNK_18024a0c8 + *(int *)(&UNK_18024a0c8 + *(longlong *)(unaff_RBP + 0xe0) * 4),param_3
             ,unaff_R15);
  return;
}

