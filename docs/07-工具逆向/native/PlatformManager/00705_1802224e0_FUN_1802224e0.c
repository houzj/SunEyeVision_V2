
void FUN_1802224e0(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  char unaff_R12B;
  undefined8 unaff_R13;
  
  func_0x0001802ef44a();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + -0x20);
    *(ulonglong *)(unaff_RBP + -0x30) = uVar1;
    *(uint *)(unaff_RBP + -0x34) = *(uint *)(unaff_RBP + -0x20);
    *(ulonglong *)(unaff_RBP + -0x40) = uVar1 - 6;
  } while (5 < uVar1 && uVar1 - 6 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180222540. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802227d0 + *(int *)(&UNK_1802227d0 + *(longlong *)(unaff_RBP + -0x30) * 4)))
            (*(longlong *)(unaff_RBP + -0x30),
             &UNK_1802227d0 + *(int *)(&UNK_1802227d0 + *(longlong *)(unaff_RBP + -0x30) * 4),
             CONCAT71((int7)(~param_3 >> 8),(char)~param_3 - unaff_R12B),unaff_R13);
  return;
}

