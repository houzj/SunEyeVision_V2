
/* WARNING: Control flow encountered bad instruction data */

void FUN_180406b80(char param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  code *UNRECOVERED_JUMPTABLE;
  longlong unaff_RBP;
  longlong unaff_RSI;
  longlong unaff_RDI;
  ulonglong unaff_R12;
  longlong unaff_R13;
  bool bVar3;
  
  func_0x0001804810ce();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  bVar3 = (*(ulonglong *)(unaff_R13 + 0x15fb) & unaff_R12) == 0;
  lVar1 = func_0x000180406da0();
  if (!bVar3) {
    *(char *)(lVar1 + -0x73) = *(char *)(lVar1 + -0x73) + param_1;
    uVar2 = (ulonglong)((int)lVar1 + 0x54a8);
    UNRECOVERED_JUMPTABLE =
         (code *)((longlong)*(int *)(uVar2 + *(longlong *)(unaff_RBP + 0x620) * 4) + uVar2);
                    /* WARNING: Could not recover jumptable at 0x000180406d42. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*UNRECOVERED_JUMPTABLE)(*(longlong *)(unaff_RBP + 0x620),UNRECOVERED_JUMPTABLE);
    return;
  }
  if (unaff_RSI != *(longlong *)(0x17 - unaff_RDI)) {
    (**(code **)(unaff_RSI + -0x57000033))();
    UNRECOVERED_JUMPTABLE = (code *)swi(3);
    (*UNRECOVERED_JUMPTABLE)();
    return;
  }
  do {
  } while (unaff_RSI < *(longlong *)(0x17 - unaff_RDI));
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

