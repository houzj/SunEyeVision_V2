
void FUN_1802c5f40(void)

{
  ulonglong uVar1;
  longlong *unaff_RBP;
  
  func_0x000180384630();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 4);
    unaff_RBP[2] = uVar1;
    *(uint *)((longlong)unaff_RBP + 0xc) = *(uint *)(unaff_RBP + 4);
    *unaff_RBP = uVar1 - 9;
  } while (8 < uVar1 && uVar1 - 9 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802c5fac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802c6494 + *(int *)(&UNK_1802c6494 + unaff_RBP[2] * 4)))
            (unaff_RBP[2],&UNK_1802c6494 + *(int *)(&UNK_1802c6494 + unaff_RBP[2] * 4));
  return;
}

