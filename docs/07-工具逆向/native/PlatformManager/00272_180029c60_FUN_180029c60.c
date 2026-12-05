
/* WARNING: Instruction at (ram,0x000180029caf) overlaps instruction at (ram,0x000180029ca9)
    */

void FUN_180029c60(ulonglong param_1,undefined8 param_2,undefined8 param_3)

{
  longlong lVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint *unaff_RBP;
  longlong unaff_retaddr;
  
  lVar1 = func_0x00018004a3cf();
  LOCK();
  *(undefined8 *)(unaff_retaddr + 0x19) = param_3;
  UNLOCK();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar1;
  *(undefined1 **)((longlong)unaff_RBP + 0x15) = &stack0x00000008;
  uVar2 = func_0x000180029c5f();
  *(char *)(unaff_retaddr + 0x48c889c1) =
       *(char *)(unaff_retaddr + 0x48c889c1) + (char)unaff_retaddr;
  uVar3 = param_1 & 0xffffffff;
  while( true ) {
    *(ulonglong *)(unaff_RBP + -4) = param_1;
    unaff_RBP[-5] = (uint)uVar2;
    *(ulonglong *)(unaff_RBP + -8) = uVar3 - 5;
    if (uVar3 < 5 || uVar3 - 5 == 0) break;
    uVar2 = (ulonglong)*unaff_RBP;
    param_1 = uVar2;
    uVar3 = uVar2;
  }
                    /* WARNING: Could not recover jumptable at 0x000180029ce0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002a010 + *(int *)(&UNK_18002a010 + *(longlong *)(unaff_RBP + -4) * 4)))
            (*(longlong *)(unaff_RBP + -4),
             &UNK_18002a010 + *(int *)(&UNK_18002a010 + *(longlong *)(unaff_RBP + -4) * 4));
  return;
}

