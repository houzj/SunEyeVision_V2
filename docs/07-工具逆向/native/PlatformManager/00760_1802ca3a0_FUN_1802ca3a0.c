
void FUN_1802ca3a0(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R13;
  
  func_0x00018038ad4e();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x230);
    *(ulonglong *)(unaff_RBP + 0x208) = uVar1;
    *(uint *)(unaff_RBP + 0x204) = *(uint *)(unaff_RBP + 0x230);
    *(ulonglong *)(unaff_RBP + 0x1f8) = uVar1 - 0x3a;
  } while (0x39 < uVar1 && uVar1 - 0x3a != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802ca4e6. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802cc50c + *(int *)(&UNK_1802cc50c + *(longlong *)(unaff_RBP + 0x208) * 4)))
            (*(longlong *)(unaff_RBP + 0x208),
             &UNK_1802cc50c + *(int *)(&UNK_1802cc50c + *(longlong *)(unaff_RBP + 0x208) * 4),
             ~param_3,unaff_R13);
  return;
}

