
/* WARNING: Instruction at (ram,0x0001800d1603) overlaps instruction at (ram,0x0001800d1600)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x0001d052a1c9) */

void FUN_1800d15c0(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  code *pcVar1;
  uint uVar2;
  ulonglong uVar3;
  longlong unaff_RBP;
  int unaff_EDI;
  ulonglong unaff_R12;
  longlong unaff_R13;
  
  uVar2 = func_0x0001800de268();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  if ((*(ulonglong *)(unaff_R13 + 0x1d) & unaff_R12) == 0) {
    pcVar1 = (code *)swi(1);
    (*pcVar1)(0x7612,(longlong)(param_2 << 0x20 | (ulonglong)uVar2) % (longlong)-unaff_EDI &
                     0xffffffff,param_3);
    return;
  }
  while( true ) {
    uVar3 = (ulonglong)uVar2;
    *(ulonglong *)(unaff_RBP + 0x38) = uVar3;
    *(uint *)(unaff_RBP + 0x34) = uVar2;
    *(ulonglong *)(unaff_RBP + 0x28) = uVar3 - 0x11;
    if (uVar3 < 0x11 || uVar3 - 0x11 == 0) break;
    uVar2 = *(uint *)(unaff_RBP + 0x50);
  }
                    /* WARNING: Could not recover jumptable at 0x0001800d1634. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800d1df8 + *(int *)(&UNK_1800d1df8 + *(longlong *)(unaff_RBP + 0x38) * 4)))
            (*(longlong *)(unaff_RBP + 0x38),
             &UNK_1800d1df8 + *(int *)(&UNK_1800d1df8 + *(longlong *)(unaff_RBP + 0x38) * 4));
  return;
}

