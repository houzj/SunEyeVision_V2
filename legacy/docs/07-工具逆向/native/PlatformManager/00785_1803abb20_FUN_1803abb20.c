
/* WARNING: Control flow encountered bad instruction data */

void FUN_1803abb20(void)

{
  longlong unaff_RBP;
  
  func_0x0001803c6952();
  *(int *)(unaff_RBP + -6) = *(int *)(unaff_RBP + -6) + -1;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

