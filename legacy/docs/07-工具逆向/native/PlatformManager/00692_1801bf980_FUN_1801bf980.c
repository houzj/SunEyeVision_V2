
/* WARNING: Instruction at (ram,0x0001801bf9cf) overlaps instruction at (ram,0x0001801bf9cc)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x0001801bf999) */
/* WARNING: Removing unreachable block (ram,0x0001801bf9cf) */
/* WARNING: Removing unreachable block (ram,0x0001801bf9d2) */
/* WARNING: Removing unreachable block (ram,0x0001801c07d4) */
/* WARNING: Removing unreachable block (ram,0x0001801bfae9) */
/* WARNING: Removing unreachable block (ram,0x0001801bfb51) */

void FUN_1801bf980(undefined8 param_1,ulonglong param_2)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  byte bVar4;
  undefined8 uVar5;
  char *pcVar6;
  ulonglong uVar7;
  byte *pbVar8;
  longlong unaff_RBP;
  
  uVar5 = func_0x000180215449();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar2._8_8_ = param_2;
  auVar2._0_8_ = uVar5;
  auVar3 = auVar2 / auVar1;
  pcVar6 = auVar3._0_8_;
  pbVar8 = SUB168(auVar2 % auVar1,0);
  bVar4 = auVar3[0];
  *pcVar6 = *pcVar6 + bVar4;
  if (*pcVar6 != '\0') {
    uRam1dffffef07fffff9 = auVar3._0_4_;
    out(SUB162(auVar2 % auVar1,0),auVar3._0_4_);
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  *(BADSPACEBASE **)(unaff_RBP + -0x7a743ceb) = register0x00000020;
  *pbVar8 = *pbVar8 & bVar4;
  *pcVar6 = *pcVar6 + bVar4;
  do {
    uVar7 = (ulonglong)*(uint *)(unaff_RBP + 0x220);
    *(ulonglong *)(unaff_RBP + 0x1f8) = uVar7;
    *(uint *)(unaff_RBP + 500) = *(uint *)(unaff_RBP + 0x220);
    *(ulonglong *)(unaff_RBP + 0x1e8) = uVar7 - 0x29;
  } while (0x28 < uVar7 && uVar7 - 0x29 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001801bfa98. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1801c163c + *(int *)(&UNK_1801c163c + *(longlong *)(unaff_RBP + 0x1f8) * 4)))
            (*(longlong *)(unaff_RBP + 0x1f8),
             &UNK_1801c163c + *(int *)(&UNK_1801c163c + *(longlong *)(unaff_RBP + 0x1f8) * 4));
  return;
}

