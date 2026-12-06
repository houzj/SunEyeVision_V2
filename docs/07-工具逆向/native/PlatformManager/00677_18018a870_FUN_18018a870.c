
/* WARNING: Control flow encountered bad instruction data */

void FUN_18018a870(undefined8 param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  int *piVar1;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  ulonglong unaff_RBP;
  longlong unaff_RSI;
  longlong unaff_RDI;
  
  func_0x000180197d9b();
  *(BADSPACEBASE **)((unaff_RBP & 0x26d6) + 0x15) = register0x00000020;
  if ((unaff_RBP & 0x26d6) != 0) {
                    /* WARNING: Could not recover jumptable at 0x00018018a81b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(ulonglong)*(uint *)(unaff_RDI + -0x61000029))();
    return;
  }
  if (unaff_RSI == *(longlong *)(unaff_RDI + 0x17)) {
    LOCK();
    *(undefined8 *)(param_4 + 0x19) = param_3;
    UNLOCK();
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  piVar1 = (int *)(CONCAT71(unaff_00000019,unaff_BL) + -0x24);
  *piVar1 = *piVar1 + -1;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

