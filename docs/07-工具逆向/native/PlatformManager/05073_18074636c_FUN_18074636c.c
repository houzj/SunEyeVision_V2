
/* WARNING: Control flow encountered bad instruction data */

void FUN_18074636c(void)

{
  int *unaff_RSI;
  
  func_0x0001809d0400();
  *unaff_RSI = *unaff_RSI >> 3;
  func_0x00017d3ddba3();
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

