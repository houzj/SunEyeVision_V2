
void FUN_180041130(int param_1,undefined8 param_2)

{
  int iVar1;
  ulonglong uVar2;
  uint *unaff_RBP;
  
  iVar1 = func_0x00018006ddc8();
  *(int *)((longlong)unaff_RBP + -2) = iVar1 + -0x446622c3;
  unaff_RBP[-0xf] = unaff_RBP[-5] + param_1 + -3;
  *(undefined8 *)(unaff_RBP + -0x12) = param_2;
  if (*(short *)((longlong)unaff_RBP + -2) < (short)(iVar1 + -0x446622c3)) {
    return;
  }
  *unaff_RBP = unaff_RBP[-0xf];
  FUN_180014af0(*(longlong *)(*(longlong *)(unaff_RBP + -0x12) + 0x38) + -0x4279);
  do {
    uVar2 = (ulonglong)*unaff_RBP;
    *(ulonglong *)(unaff_RBP + -4) = uVar2;
    unaff_RBP[-5] = *unaff_RBP;
    *(ulonglong *)(unaff_RBP + -8) = uVar2 - 6;
  } while (5 < uVar2 && uVar2 - 6 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180041194. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800414e4 + *(int *)(&UNK_1800414e4 + *(longlong *)(unaff_RBP + -4) * 4)))
            (*(longlong *)(unaff_RBP + -4),
             &UNK_1800414e4 + *(int *)(&UNK_1800414e4 + *(longlong *)(unaff_RBP + -4) * 4));
  return;
}

