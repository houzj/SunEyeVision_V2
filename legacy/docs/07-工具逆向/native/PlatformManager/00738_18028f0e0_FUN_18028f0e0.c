
void FUN_18028f0e0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R12;
  
  func_0x00018035598b();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x4d0);
    *(ulonglong *)(unaff_RBP + 0x4a0) = uVar1;
    *(uint *)(unaff_RBP + 0x49c) = *(uint *)(unaff_RBP + 0x4d0);
    *(ulonglong *)(unaff_RBP + 0x490) = uVar1 - 0x4b;
  } while (0x4a < uVar1 && uVar1 - 0x4b != 0);
                    /* WARNING: Could not recover jumptable at 0x00018028f1f2. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180292a08 + *(int *)(&UNK_180292a08 + *(longlong *)(unaff_RBP + 0x4a0) * 4)))
            (*(longlong *)(unaff_RBP + 0x4a0),
             &UNK_180292a08 + *(int *)(&UNK_180292a08 + *(longlong *)(unaff_RBP + 0x4a0) * 4),
             param_3,unaff_R12);
  return;
}

