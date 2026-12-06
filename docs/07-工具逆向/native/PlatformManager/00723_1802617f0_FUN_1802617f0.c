
void FUN_1802617f0(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R13;
  
  func_0x00018031f1db();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x270);
    *(ulonglong *)(unaff_RBP + 0x240) = uVar1;
    *(uint *)(unaff_RBP + 0x23c) = *(uint *)(unaff_RBP + 0x270);
    *(ulonglong *)(unaff_RBP + 0x230) = uVar1 - 0x3d;
  } while (0x3c < uVar1 && uVar1 - 0x3d != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802618bb. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802639a4 + *(int *)(&UNK_1802639a4 + *(longlong *)(unaff_RBP + 0x240) * 4)))
            (*(longlong *)(unaff_RBP + 0x240),
             &UNK_1802639a4 + *(int *)(&UNK_1802639a4 + *(longlong *)(unaff_RBP + 0x240) * 4),
             ~param_3,unaff_R13);
  return;
}

