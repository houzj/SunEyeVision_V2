
void FUN_18042e010(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R13;
  
  func_0x0001804a06fc();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x460);
    *(ulonglong *)(unaff_RBP + 0x430) = uVar1;
    *(uint *)(unaff_RBP + 0x42c) = *(uint *)(unaff_RBP + 0x460);
    *(ulonglong *)(unaff_RBP + 0x420) = uVar1 - 0x42;
  } while (0x41 < uVar1 && uVar1 - 0x42 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018042e10b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180431504 + *(int *)(&UNK_180431504 + *(longlong *)(unaff_RBP + 0x430) * 4)))
            (*(longlong *)(unaff_RBP + 0x430),
             &UNK_180431504 + *(int *)(&UNK_180431504 + *(longlong *)(unaff_RBP + 0x430) * 4),
             ~param_3,unaff_R13);
  return;
}

