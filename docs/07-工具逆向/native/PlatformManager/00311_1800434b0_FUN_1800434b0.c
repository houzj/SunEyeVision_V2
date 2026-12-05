
void FUN_1800434b0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R14;
  
  func_0x000180073c18();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x30);
    *(ulonglong *)(unaff_RBP + 0x20) = uVar1;
    *(uint *)(unaff_RBP + 0x1c) = *(uint *)(unaff_RBP + 0x30);
    *(ulonglong *)(unaff_RBP + 0x10) = uVar1 - 10;
  } while (9 < uVar1 && uVar1 - 10 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180043553. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180043b40 + *(int *)(&UNK_180043b40 + *(longlong *)(unaff_RBP + 0x20) * 4)))
            (*(longlong *)(unaff_RBP + 0x20),
             &UNK_180043b40 + *(int *)(&UNK_180043b40 + *(longlong *)(unaff_RBP + 0x20) * 4),param_3
             ,unaff_R14);
  return;
}

