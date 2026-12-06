
/* WARNING: Control flow encountered bad instruction data */

void FUN_180090a50(void)

{
  longlong unaff_RBP;
  
  func_0x0001800afb12();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

