
void FUN_1802a8f20(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R13;
  char unaff_R15B;
  
  func_0x000180368560(param_1);
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x90);
    *(ulonglong *)(unaff_RBP + 0x78) = uVar1;
    *(uint *)(unaff_RBP + 0x74) = *(uint *)(unaff_RBP + 0x90);
    *(ulonglong *)(unaff_RBP + 0x68) = uVar1 - 0x11;
  } while (0x10 < uVar1 && uVar1 - 0x11 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802a8fa8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802a9988 + *(int *)(&UNK_1802a9988 + *(longlong *)(unaff_RBP + 0x78) * 4)))
            (*(longlong *)(unaff_RBP + 0x78),
             &UNK_1802a9988 + *(int *)(&UNK_1802a9988 + *(longlong *)(unaff_RBP + 0x78) * 4),
             CONCAT71((int7)(~param_3 >> 8),(char)~param_3 - unaff_R15B),unaff_R13);
  return;
}

