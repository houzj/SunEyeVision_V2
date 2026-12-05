
void FUN_1803a7780(undefined8 param_1,longlong param_2)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  
  func_0x0001803c1f71();
  *(int *)(unaff_RBP + 0xf0) = *(int *)(unaff_RBP + 0xd4) + 0x17;
  *(longlong *)(*(longlong *)(unaff_RBP + 0x1a0) + -0x5d51) =
       *(longlong *)(unaff_RBP + 0x110) + param_2 + -0x730f;
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0xf0);
    *(ulonglong *)(unaff_RBP + 0xd8) = uVar1;
    *(uint *)(unaff_RBP + 0xd4) = *(uint *)(unaff_RBP + 0xf0);
    *(ulonglong *)(unaff_RBP + 200) = uVar1 - 0x19;
  } while (0x18 < uVar1 && uVar1 - 0x19 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001803a7837. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1803a8568 + *(int *)(&UNK_1803a8568 + *(longlong *)(unaff_RBP + 0xd8) * 4)))
            (*(longlong *)(unaff_RBP + 0xd8),
             &UNK_1803a8568 + *(int *)(&UNK_1803a8568 + *(longlong *)(unaff_RBP + 0xd8) * 4));
  return;
}

