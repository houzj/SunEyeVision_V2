
void FUN_1801d6a10(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R13;
  
  func_0x000180216b23(param_1);
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x200);
    *(ulonglong *)(unaff_RBP + 0x1e0) = uVar1;
    *(uint *)(unaff_RBP + 0x1dc) = *(uint *)(unaff_RBP + 0x200);
    *(ulonglong *)(unaff_RBP + 0x1d0) = uVar1 - 0x29;
  } while (0x28 < uVar1 && uVar1 - 0x29 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001801d6adc. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1801d82e0 + *(int *)(&UNK_1801d82e0 + *(longlong *)(unaff_RBP + 0x1e0) * 4)))
            (*(longlong *)(unaff_RBP + 0x1e0),
             &UNK_1801d82e0 + *(int *)(&UNK_1801d82e0 + *(longlong *)(unaff_RBP + 0x1e0) * 4),
             ~param_3,unaff_R13);
  return;
}

