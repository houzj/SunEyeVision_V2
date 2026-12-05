
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x0001803fdcf6) overlaps instruction at (ram,0x0001803fdcf5)
    */
/* WARNING: Removing unreachable block (ram,0x0001803fdbeb) */

void FUN_1803fdca0(undefined8 param_1,ulonglong param_2,undefined8 param_3,ulonglong param_4)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  char *pcVar3;
  uint unaff_EBX;
  undefined1 *puVar4;
  ulonglong unaff_RBP;
  longlong unaff_RSI;
  longlong unaff_RDI;
  ulonglong unaff_R12;
  longlong unaff_R13;
  char *pcStack_10;
  
  pcStack_10 = (char *)func_0x000180476263();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  param_4 = param_4 | 0x57a;
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff8;
  *(char ***)(unaff_RBP + 0x15) = &pcStack_10;
  if ((*(ulonglong *)(unaff_R13 + 0x1d) & unaff_R12) == 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  puVar4 = &stack0xffffffffffffffd8;
  pcVar3 = pcStack_10;
  if (unaff_RSI != *(longlong *)(unaff_RDI + 0x17)) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  while( true ) {
    if ((*(ulonglong *)(unaff_R13 + 0x1d) & unaff_R12) != 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    *(undefined1 **)(unaff_RBP + 0x15) = puVar4;
    unaff_RBP = unaff_RBP & 0x16;
    auVar1._8_8_ = 0;
    auVar1._0_8_ = param_2;
    auVar2._8_8_ = param_2;
    auVar2._0_8_ = pcVar3;
    param_2 = SUB168(auVar2 % auVar1,0);
    if ((param_4 | 0x3a9a) != 0) break;
    puVar4 = puVar4 + 0x10;
    pcVar3 = (char *)(ulonglong)(unaff_EBX - *(int *)(ulonglong)unaff_EBX);
    *pcVar3 = *pcVar3 + (char)(unaff_EBX - *(int *)(ulonglong)unaff_EBX);
    param_4 = 0;
    unaff_EBX = SUB164(auVar2 / auVar1,0);
  }
                    /* WARNING: Could not recover jumptable at 0x0001803fdc2b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*pcRam0000000000007adf)(0x7b12,param_2,param_3);
  return;
}

