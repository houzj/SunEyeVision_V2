
/* WARNING: Instruction at (ram,0x0001802930ba) overlaps instruction at (ram,0x0001802930b5)
    */

void FUN_180293050(ulonglong param_1,ulonglong param_2)

{
  ulonglong uVar1;
  undefined8 uVar2;
  ulonglong unaff_RBP;
  undefined1 in_ZF;
  
  uVar1 = func_0x0001803576fa();
  if ((bool)in_ZF) {
    unaff_RBP = unaff_RBP & 0x3016;
    *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + uVar1;
    param_1 = 0x3192;
    *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
                    /* WARNING: Call to offcut address within same function */
    uVar2 = func_0x000180293080();
    uVar1 = CONCAT71((int7)((ulonglong)uVar2 >> 8),uRam48c889c189000003);
    param_2 = param_1 & 0xffffffff;
  }
  while( true ) {
    *(ulonglong *)(unaff_RBP + 0x388) = param_1;
    *(int *)(unaff_RBP + 900) = (int)uVar1;
    *(ulonglong *)(unaff_RBP + 0x378) = param_2 - 0x21;
    if (param_2 < 0x21 || param_2 - 0x21 == 0) break;
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x3a0);
    param_1 = uVar1;
    param_2 = uVar1;
  }
                    /* WARNING: Could not recover jumptable at 0x0001802930fa. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802965a8 + *(int *)(&UNK_1802965a8 + *(longlong *)(unaff_RBP + 0x388) * 4)))
            (*(longlong *)(unaff_RBP + 0x388),
             &UNK_1802965a8 + *(int *)(&UNK_1802965a8 + *(longlong *)(unaff_RBP + 0x388) * 4));
  return;
}

