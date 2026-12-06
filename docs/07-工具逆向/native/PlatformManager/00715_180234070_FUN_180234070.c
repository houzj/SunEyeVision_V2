
/* WARNING: Control flow encountered bad instruction data */

void FUN_180234070(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  longlong lVar1;
  undefined1 unaff_BL;
  char unaff_BH;
  undefined6 unaff_0000001a;
  longlong unaff_RSI;
  longlong unaff_RDI;
  undefined8 unaff_retaddr;
  
  lVar1 = func_0x000180308b30();
  if (unaff_RSI == *(longlong *)(unaff_RDI + 0x17)) {
    lRam0000000000000763 = lRam0000000000000763 + lVar1;
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
                    /* WARNING: Could not recover jumptable at 0x000180233f1b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(ulonglong)*(uint *)(CONCAT62(unaff_0000001a,CONCAT11(unaff_BH >> 1,unaff_BL)) + -0x19))
            (0x752,param_2,~param_3,unaff_retaddr);
  return;
}

