
void FUN_18022cbd0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R13;
  
  func_0x0001802fd398();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x1c0);
    *(ulonglong *)(unaff_RBP + 0x1a0) = uVar1;
    *(uint *)(unaff_RBP + 0x19c) = *(uint *)(unaff_RBP + 0x1c0);
    *(ulonglong *)(unaff_RBP + 400) = uVar1 - 0x25;
  } while (0x24 < uVar1 && uVar1 - 0x25 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018022cca8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18022e2d4 + *(int *)(&UNK_18022e2d4 + *(longlong *)(unaff_RBP + 0x1a0) * 4)))
            (*(longlong *)(unaff_RBP + 0x1a0),
             &UNK_18022e2d4 + *(int *)(&UNK_18022e2d4 + *(longlong *)(unaff_RBP + 0x1a0) * 4),
             param_3,unaff_R13);
  return;
}

