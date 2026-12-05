
/* WARNING: Control flow encountered bad instruction data */

void FUN_1802e89e0(longlong param_1,undefined8 param_2,longlong param_3,ulonglong param_4)

{
  longlong *plVar1;
  ulonglong uVar2;
  longlong unaff_RBP;
  longlong unaff_RSI;
  longlong unaff_RDI;
  longlong lVar3;
  ulonglong unaff_R12;
  longlong unaff_R13;
  bool bVar4;
  
  func_0x0001803248df();
  bVar4 = (*(ulonglong *)(unaff_R13 + 0x69fb) & unaff_R12) == 0;
  func_0x0001802e8864();
  if (bVar4) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  if (unaff_RDI == 0) {
    *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff0;
    if (unaff_RSI == *(longlong *)(0x17 - (param_3 + 0x18))) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    *(undefined1 **)(unaff_RBP + 0x15) = &stack0xffffffffffffffe8;
    LOCK();
    plVar1 = (longlong *)((param_4 | 0x13da) + 0x19);
    lVar3 = *plVar1;
    *plVar1 = param_3;
    UNLOCK();
    *(undefined1 **)(unaff_RBP + 0x15) = &stack0xffffffffffffffe0;
  }
  else {
    lVar3 = *(longlong *)(param_3 + -0x30bc);
    *(int *)(unaff_RBP + 0x180) = (*(int *)(unaff_RBP + 0x16c) - *(int *)(unaff_RBP + 0x158)) + 6;
    lVar3 = (param_1 * 2 - lVar3) + -0x61e3;
    *(longlong *)(unaff_RBP + 0x1e0) = param_1 - lVar3;
  }
  do {
    uVar2 = (ulonglong)*(uint *)(unaff_RBP + 0x180);
    *(ulonglong *)(unaff_RBP + 0x170) = uVar2;
    *(uint *)(unaff_RBP + 0x16c) = *(uint *)(unaff_RBP + 0x180);
    *(ulonglong *)(unaff_RBP + 0x160) = uVar2 - 0x1a;
  } while (0x19 < uVar2 && uVar2 - 0x1a != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802e8ada. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802e9cd0 + *(int *)(&UNK_1802e9cd0 + *(longlong *)(unaff_RBP + 0x170) * 4)))
            (*(longlong *)(unaff_RBP + 0x170),
             &UNK_1802e9cd0 + *(int *)(&UNK_1802e9cd0 + *(longlong *)(unaff_RBP + 0x170) * 4),lVar3)
  ;
  return;
}

