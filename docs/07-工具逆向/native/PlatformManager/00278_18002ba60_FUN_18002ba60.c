
void FUN_18002ba60(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R14;
  
  func_0x00018004eb49();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x60);
    *(ulonglong *)(unaff_RBP + 0x50) = uVar1;
    *(uint *)(unaff_RBP + 0x4c) = *(uint *)(unaff_RBP + 0x60);
    *(ulonglong *)(unaff_RBP + 0x40) = uVar1 - 0xc;
  } while (0xb < uVar1 && uVar1 - 0xc != 0);
                    /* WARNING: Could not recover jumptable at 0x00018002bb1a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002c2c4 + *(int *)(&UNK_18002c2c4 + *(longlong *)(unaff_RBP + 0x50) * 4)))
            (*(longlong *)(unaff_RBP + 0x50),
             &UNK_18002c2c4 + *(int *)(&UNK_18002c2c4 + *(longlong *)(unaff_RBP + 0x50) * 4),
             ~param_3,unaff_R14);
  return;
}

