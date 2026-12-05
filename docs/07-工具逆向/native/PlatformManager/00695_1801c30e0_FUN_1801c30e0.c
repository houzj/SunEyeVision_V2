
void FUN_1801c30e0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R13;
  
  func_0x000180212178(param_1,param_2);
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x560);
    *(ulonglong *)(unaff_RBP + 0x528) = uVar1;
    *(uint *)(unaff_RBP + 0x524) = *(uint *)(unaff_RBP + 0x560);
    *(ulonglong *)(unaff_RBP + 0x518) = uVar1 - 0x5e;
  } while (0x5d < uVar1 && uVar1 - 0x5e != 0);
                    /* WARNING: Could not recover jumptable at 0x0001801c32ed. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1801c7124 + *(int *)(&UNK_1801c7124 + *(longlong *)(unaff_RBP + 0x528) * 4)))
            (*(longlong *)(unaff_RBP + 0x528),
             &UNK_1801c7124 + *(int *)(&UNK_1801c7124 + *(longlong *)(unaff_RBP + 0x528) * 4),
             param_3,unaff_R13);
  return;
}

