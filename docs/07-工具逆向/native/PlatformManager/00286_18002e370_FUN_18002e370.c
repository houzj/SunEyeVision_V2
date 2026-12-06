
void FUN_18002e370(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R13;
  
  func_0x000180054218();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x30);
    *(ulonglong *)(unaff_RBP + 0x20) = uVar1;
    *(uint *)(unaff_RBP + 0x1c) = *(uint *)(unaff_RBP + 0x30);
    *(ulonglong *)(unaff_RBP + 0x10) = uVar1 - 9;
  } while (8 < uVar1 && uVar1 - 9 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018002e40d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002e9b0 + *(int *)(&UNK_18002e9b0 + *(longlong *)(unaff_RBP + 0x20) * 4)))
            (*(longlong *)(unaff_RBP + 0x20),
             &UNK_18002e9b0 + *(int *)(&UNK_18002e9b0 + *(longlong *)(unaff_RBP + 0x20) * 4),
             ~param_3,unaff_R13);
  return;
}

