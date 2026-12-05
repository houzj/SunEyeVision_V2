
/* WARNING: Control flow encountered bad instruction data */

void FUN_180224760(undefined1 *param_1,undefined8 param_2,ulonglong param_3)

{
  longlong *plVar1;
  longlong lVar2;
  ulonglong uVar3;
  longlong unaff_RBP;
  longlong unaff_RDI;
  longlong unaff_R15;
  
  lVar2 = func_0x0001802f474f();
  plVar1 = (longlong *)(param_1 + 0x11);
  *plVar1 = *plVar1 + lVar2;
  if (*plVar1 != 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  if (unaff_RDI == 0) {
    *param_1 = *param_1;
    *(char *)(lVar2 + 1) = *(char *)(lVar2 + 1) + (char)param_1;
    return;
  }
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0x00000008;
  func_0x0001802248de();
  LOCK();
  uVar3 = *(ulonglong *)(unaff_R15 + 0x19);
  *(ulonglong *)(unaff_R15 + 0x19) = ~param_3;
  UNLOCK();
  LOCK();
  *(ulonglong *)(unaff_R15 + 0x19) = uVar3;
  UNLOCK();
  func_0x00018022469d(param_1 + -1);
  func_0x000180224742();
  do {
    uVar3 = (ulonglong)*(uint *)(unaff_RBP + 0x120);
    *(ulonglong *)(unaff_RBP + 0x100) = uVar3;
    *(uint *)(unaff_RBP + 0xfc) = *(uint *)(unaff_RBP + 0x120);
    *(ulonglong *)(unaff_RBP + 0xf0) = uVar3 - 0x2b;
  } while (0x2a < uVar3 && uVar3 - 0x2b != 0);
                    /* WARNING: Could not recover jumptable at 0x000180224804. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180225f44 + *(int *)(&UNK_180225f44 + *(longlong *)(unaff_RBP + 0x100) * 4)))
            (*(longlong *)(unaff_RBP + 0x100),
             &UNK_180225f44 + *(int *)(&UNK_180225f44 + *(longlong *)(unaff_RBP + 0x100) * 4));
  return;
}

