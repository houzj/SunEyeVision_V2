
void FUN_18012ec70(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R12;
  
  func_0x000180135886(param_1);
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x290);
    *(ulonglong *)(unaff_RBP + 0x280) = uVar1;
    *(uint *)(unaff_RBP + 0x27c) = *(uint *)(unaff_RBP + 0x290);
    *(ulonglong *)(unaff_RBP + 0x270) = uVar1 - 0x35;
  } while (0x34 < uVar1 && uVar1 - 0x35 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018012ed06. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18013119c + *(int *)(&UNK_18013119c + *(longlong *)(unaff_RBP + 0x280) * 4)))
            (*(longlong *)(unaff_RBP + 0x280),
             &UNK_18013119c + *(int *)(&UNK_18013119c + *(longlong *)(unaff_RBP + 0x280) * 4),
             param_3,unaff_R12);
  return;
}

