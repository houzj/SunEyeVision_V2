
void FUN_180263ac0(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R12;
  
  func_0x000180321eb8();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x4a0);
    *(ulonglong *)(unaff_RBP + 0x478) = uVar1;
    *(uint *)(unaff_RBP + 0x474) = *(uint *)(unaff_RBP + 0x4a0);
    *(ulonglong *)(unaff_RBP + 0x468) = uVar1 - 0x36;
  } while (0x35 < uVar1 && uVar1 - 0x36 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180263c09. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180266be4 + *(int *)(&UNK_180266be4 + *(longlong *)(unaff_RBP + 0x478) * 4)))
            (*(longlong *)(unaff_RBP + 0x478),
             &UNK_180266be4 + *(int *)(&UNK_180266be4 + *(longlong *)(unaff_RBP + 0x478) * 4),
             ~param_3,unaff_R12);
  return;
}

