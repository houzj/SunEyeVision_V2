
void FUN_1800c6b80(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  
  func_0x0001800d6c18();
  param_3 = ~param_3;
  func_0x0001800c69b5();
  func_0x0001800c6aba();
  *(char *)(param_3 + 0x48eae22f) = *(char *)(param_3 + 0x48eae22f) + '\x01';
  *(undefined4 *)((ulonglong)*(uint *)(unaff_RBP + 0x310) - 0x6bdf) = 0x100;
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x370);
    *(ulonglong *)(unaff_RBP + 0x348) = uVar1;
    *(uint *)(unaff_RBP + 0x344) = *(uint *)(unaff_RBP + 0x370);
    *(ulonglong *)(unaff_RBP + 0x338) = uVar1 - 0x41;
  } while (0x40 < uVar1 && uVar1 - 0x41 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001800c6cb7. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800c9778 + *(int *)(&UNK_1800c9778 + *(longlong *)(unaff_RBP + 0x348) * 4)))
            (*(longlong *)(unaff_RBP + 0x348),
             &UNK_1800c9778 + *(int *)(&UNK_1800c9778 + *(longlong *)(unaff_RBP + 0x348) * 4));
  return;
}

