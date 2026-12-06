
void FUN_18029d210(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R14;
  
  func_0x00018035f7b7();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x270);
    *(ulonglong *)(unaff_RBP + 0x240) = uVar1;
    *(uint *)(unaff_RBP + 0x23c) = *(uint *)(unaff_RBP + 0x270);
    *(ulonglong *)(unaff_RBP + 0x230) = uVar1 - 0x3d;
  } while (0x3c < uVar1 && uVar1 - 0x3d != 0);
                    /* WARNING: Could not recover jumptable at 0x00018029d2f0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18029f694 + *(int *)(&UNK_18029f694 + *(longlong *)(unaff_RBP + 0x240) * 4)))
            (*(longlong *)(unaff_RBP + 0x240),
             &UNK_18029f694 + *(int *)(&UNK_18029f694 + *(longlong *)(unaff_RBP + 0x240) * 4),
             param_3,unaff_R14);
  return;
}

