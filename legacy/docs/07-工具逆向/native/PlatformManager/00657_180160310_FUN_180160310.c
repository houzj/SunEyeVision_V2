
/* WARNING: Instruction at (ram,0x000180160394) overlaps instruction at (ram,0x000180160391)
    */

void FUN_180160310(undefined8 param_1,ulonglong param_2,ulonglong param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined8 uVar3;
  char *pcVar4;
  ulonglong uVar5;
  longlong unaff_RBP;
  longlong unaff_RSI;
  undefined8 unaff_R14;
  
  uVar3 = func_0x000180173681();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar2._8_8_ = param_2;
  auVar2._0_8_ = uVar3;
  pcVar4 = (char *)(SUB168(auVar2 / auVar1,0) * unaff_RSI * unaff_RSI);
  *pcVar4 = *pcVar4 + (char)pcVar4;
  while( true ) {
    uVar5 = (ulonglong)pcVar4 & 0xffffffff;
    *(ulonglong *)(unaff_RBP + 0x2e8) = uVar5;
    *(int *)(unaff_RBP + 0x2e4) = (int)pcVar4;
    *(ulonglong *)(unaff_RBP + 0x2d8) = uVar5 - 0x49;
    if (uVar5 < 0x49 || uVar5 - 0x49 == 0) break;
    pcVar4 = (char *)(ulonglong)*(uint *)(unaff_RBP + 0x310);
  }
                    /* WARNING: Could not recover jumptable at 0x0001801603d4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18016301c + *(int *)(&UNK_18016301c + *(longlong *)(unaff_RBP + 0x2e8) * 4)))
            (*(longlong *)(unaff_RBP + 0x2e8),
             &UNK_18016301c + *(int *)(&UNK_18016301c + *(longlong *)(unaff_RBP + 0x2e8) * 4),
             ~param_3,unaff_R14);
  return;
}

