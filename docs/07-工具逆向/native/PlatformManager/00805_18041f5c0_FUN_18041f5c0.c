
/* WARNING: Control flow encountered bad instruction data */

void FUN_18041f5c0(void)

{
  longlong unaff_RBP;
  
  func_0x00018048ff15();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

