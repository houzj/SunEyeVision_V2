
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x0001801b35ee) overlaps instruction at (ram,0x0001801b35ed)
    */
/* WARNING: Removing unreachable block (ram,0x0001801b35ee) */

void FUN_1801b35e0(longlong param_1,ulonglong param_2,undefined8 param_3,longlong param_4)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  ulonglong uVar4;
  longlong lVar5;
  ulonglong unaff_RBP;
  longlong unaff_RSI;
  undefined8 unaff_R12;
  longlong unaff_R13;
  undefined8 unaff_R15;
  
  uVar4 = func_0x0001801fdd41();
  while( true ) {
    unaff_R13 = unaff_R13 + 0x4cfe;
    *(undefined8 *)((longlong)register0x00000020 + -8) = unaff_R12;
    if (unaff_R13 == 0) {
      uVar4 = *(ulonglong *)(unaff_RBP + 0x4e0);
      *(ulonglong *)(ulonglong)*(uint *)(unaff_RBP + 0x4e8) = uVar4;
      *(undefined1 *)(unaff_RBP + 0x828) = 0;
      *(bool *)(unaff_RBP + 0x828) = uVar4 == param_2;
      do {
        uVar4 = (ulonglong)*(uint *)(unaff_RBP + 0x560);
        *(ulonglong *)(unaff_RBP + 0x508) = uVar4;
        *(uint *)(unaff_RBP + 0x504) = *(uint *)(unaff_RBP + 0x560);
        *(ulonglong *)(unaff_RBP + 0x4f8) = uVar4 - 0x73;
      } while (0x72 < uVar4 && uVar4 - 0x73 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001801b37f6. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (*(code *)(&UNK_1801b7a80 + *(int *)(&UNK_1801b7a80 + *(longlong *)(unaff_RBP + 0x508) * 4)))
                (*(longlong *)(unaff_RBP + 0x508),
                 &UNK_1801b7a80 + *(int *)(&UNK_1801b7a80 + *(longlong *)(unaff_RBP + 0x508) * 4));
      return;
    }
    auVar1._8_8_ = 0;
    auVar1._0_8_ = param_2;
    auVar2._8_8_ = param_2;
    auVar2._0_8_ = uVar4;
    auVar3 = auVar2 / auVar1;
    lVar5 = auVar3._0_8_;
    param_2 = SUB168(auVar2 % auVar1,0);
    *(longlong *)((longlong)register0x00000020 + -8) = lVar5;
    *(undefined8 *)((longlong)register0x00000020 + -0x10) = unaff_R15;
    *(longlong *)((longlong)register0x00000020 + -0x18) = lVar5;
    param_1 = param_1 + -1;
    if (param_1 == 0) break;
    *(char *)(lVar5 + -9) = *(char *)(lVar5 + -9) + (char)param_1;
    out(0x49,auVar3[0]);
    uVar4 = (ulonglong)~auVar3._0_4_;
    register0x00000020 = (BADSPACEBASE *)((longlong)register0x00000020 + -0x18);
    unaff_RBP = unaff_RBP & 0x4ef6;
  }
  *(longlong *)((longlong)register0x00000020 + -0x20) = lVar5 * unaff_RSI;
  LOCK();
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

