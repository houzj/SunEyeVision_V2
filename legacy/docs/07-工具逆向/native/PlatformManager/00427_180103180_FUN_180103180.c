
void FUN_180103180(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R12;
  
  func_0x000180123e4c(param_1);
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x5c0);
    *(ulonglong *)(unaff_RBP + 0x598) = uVar1;
    *(uint *)(unaff_RBP + 0x594) = *(uint *)(unaff_RBP + 0x5c0);
    *(ulonglong *)(unaff_RBP + 0x588) = uVar1 - 0x66;
  } while (0x65 < uVar1 && uVar1 - 0x66 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180103327. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1801076b4 + *(int *)(&UNK_1801076b4 + *(longlong *)(unaff_RBP + 0x598) * 4)))
            (*(longlong *)(unaff_RBP + 0x598),
             &UNK_1801076b4 + *(int *)(&UNK_1801076b4 + *(longlong *)(unaff_RBP + 0x598) * 4),
             param_3,unaff_R12);
  return;
}

