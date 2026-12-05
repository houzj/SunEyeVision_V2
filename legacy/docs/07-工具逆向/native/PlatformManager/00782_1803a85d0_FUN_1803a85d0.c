
void FUN_1803a85d0(longlong param_1)

{
  longlong lVar1;
  char *pcVar2;
  ulonglong uVar3;
  longlong unaff_RBP;
  longlong unaff_RSI;
  ulonglong unaff_R14;
  longlong unaff_R15;
  undefined *puStack_8;
  
  puStack_8 = &UNK_1803a85df;
  lVar1 = func_0x0001803c4230();
  puStack_8 = (undefined *)(unaff_R14 ^ *(ulonglong *)(unaff_R15 + 0x1f));
  *(undefined ***)(unaff_RBP + 0x15) = &puStack_8;
  pcVar2 = (char *)(lVar1 * unaff_RSI);
  *(undefined ***)(unaff_RBP + 0x15) = &puStack_8;
  *(undefined ***)(unaff_RBP + 0x15) = &puStack_8;
  *pcVar2 = *pcVar2 + (char)pcVar2;
  *(longlong *)(unaff_RBP + 0x228) = (longlong)pcVar2 - param_1;
  do {
    uVar3 = (ulonglong)*(uint *)(unaff_RBP + 0x1f0);
    *(ulonglong *)(unaff_RBP + 0x1c8) = uVar3;
    *(uint *)(unaff_RBP + 0x1c4) = *(uint *)(unaff_RBP + 0x1f0);
    *(ulonglong *)(unaff_RBP + 0x1b8) = uVar3 - 0x29;
  } while (0x28 < uVar3 && uVar3 - 0x29 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001803a86de. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1803a9e6c + *(int *)(&UNK_1803a9e6c + *(longlong *)(unaff_RBP + 0x1c8) * 4)))
            (*(longlong *)(unaff_RBP + 0x1c8),
             &UNK_1803a9e6c + *(int *)(&UNK_1803a9e6c + *(longlong *)(unaff_RBP + 0x1c8) * 4));
  return;
}

