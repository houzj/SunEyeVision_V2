
void FUN_1803d7520(int param_1,longlong param_2,int param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  
  func_0x0001803e82bd();
  *(int *)(unaff_RBP + 0x3f0) = *(int *)(unaff_RBP + 0x3b4) + *(int *)(unaff_RBP + 0x3a4) + -8;
  *(int *)(*(longlong *)(unaff_RBP + 0x478) + param_2 + -0x1e4d) = param_3 + param_1;
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x3f0);
    *(ulonglong *)(unaff_RBP + 0x3b8) = uVar1;
    *(uint *)(unaff_RBP + 0x3b4) = *(uint *)(unaff_RBP + 0x3f0);
    *(ulonglong *)(unaff_RBP + 0x3a8) = uVar1 - 0x55;
  } while (0x54 < uVar1 && uVar1 - 0x55 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001803d7686. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1803da780 + *(int *)(&UNK_1803da780 + *(longlong *)(unaff_RBP + 0x3b8) * 4)))
            (*(longlong *)(unaff_RBP + 0x3b8),
             &UNK_1803da780 + *(int *)(&UNK_1803da780 + *(longlong *)(unaff_RBP + 0x3b8) * 4));
  return;
}

