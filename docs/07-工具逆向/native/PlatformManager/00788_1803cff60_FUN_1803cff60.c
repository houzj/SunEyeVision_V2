
void FUN_1803cff60(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R13;
  
  func_0x0001803e0242(param_1);
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x2e0);
    *(ulonglong *)(unaff_RBP + 0x2b8) = uVar1;
    *(uint *)(unaff_RBP + 0x2b4) = *(uint *)(unaff_RBP + 0x2e0);
    *(ulonglong *)(unaff_RBP + 0x2a8) = uVar1 - 0x3f;
  } while (0x3e < uVar1 && uVar1 - 0x3f != 0);
                    /* WARNING: Could not recover jumptable at 0x0001803d0071. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1803d25c4 + *(int *)(&UNK_1803d25c4 + *(longlong *)(unaff_RBP + 0x2b8) * 4)))
            (*(longlong *)(unaff_RBP + 0x2b8),
             &UNK_1803d25c4 + *(int *)(&UNK_1803d25c4 + *(longlong *)(unaff_RBP + 0x2b8) * 4),
             ~param_3,unaff_R13);
  return;
}

