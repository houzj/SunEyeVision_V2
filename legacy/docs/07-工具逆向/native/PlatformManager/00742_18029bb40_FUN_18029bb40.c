
void FUN_18029bb40(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  uint *unaff_RBP;
  undefined8 unaff_retaddr;
  
  func_0x00018035c84b();
  do {
    uVar1 = (ulonglong)*unaff_RBP;
    *(ulonglong *)(unaff_RBP + -4) = uVar1;
    unaff_RBP[-5] = *unaff_RBP;
    *(ulonglong *)(unaff_RBP + -8) = uVar1 - 3;
  } while (2 < uVar1 && uVar1 - 3 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018029bbb0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18029be50 + *(int *)(&UNK_18029be50 + *(longlong *)(unaff_RBP + -4) * 4)))
            (*(longlong *)(unaff_RBP + -4),
             &UNK_18029be50 + *(int *)(&UNK_18029be50 + *(longlong *)(unaff_RBP + -4) * 4),~param_3,
             unaff_retaddr);
  return;
}

