
void FUN_180187df0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R14;
  
  func_0x000180199ad8(param_1);
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 800);
    *(ulonglong *)(unaff_RBP + 0x2f8) = uVar1;
    *(uint *)(unaff_RBP + 0x2f4) = *(uint *)(unaff_RBP + 800);
    *(ulonglong *)(unaff_RBP + 0x2e8) = uVar1 - 0x3f;
  } while (0x3e < uVar1 && uVar1 - 0x3f != 0);
                    /* WARNING: Could not recover jumptable at 0x000180187ecc. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18018a76c + *(int *)(&UNK_18018a76c + *(longlong *)(unaff_RBP + 0x2f8) * 4)))
            (*(longlong *)(unaff_RBP + 0x2f8),
             &UNK_18018a76c + *(int *)(&UNK_18018a76c + *(longlong *)(unaff_RBP + 0x2f8) * 4),
             param_3,unaff_R14);
  return;
}

