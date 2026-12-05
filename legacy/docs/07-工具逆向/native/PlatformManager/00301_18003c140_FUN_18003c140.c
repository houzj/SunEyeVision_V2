
void FUN_18003c140(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R14;
  
  func_0x0001800681c6();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0xa0);
    *(ulonglong *)(unaff_RBP + 0x90) = uVar1;
    *(uint *)(unaff_RBP + 0x8c) = *(uint *)(unaff_RBP + 0xa0);
    *(ulonglong *)(unaff_RBP + 0x80) = uVar1 - 0x11;
  } while (0x10 < uVar1 && uVar1 - 0x11 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018003c1e8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18003cb90 + *(int *)(&UNK_18003cb90 + *(longlong *)(unaff_RBP + 0x90) * 4)))
            (*(longlong *)(unaff_RBP + 0x90),
             &UNK_18003cb90 + *(int *)(&UNK_18003cb90 + *(longlong *)(unaff_RBP + 0x90) * 4),
             ~param_3,unaff_R14);
  return;
}

