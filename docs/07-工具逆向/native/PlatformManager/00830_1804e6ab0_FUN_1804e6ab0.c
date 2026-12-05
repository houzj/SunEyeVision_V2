
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x0001804e6a6f) */

void FUN_1804e6ab0(void)

{
  ulonglong unaff_RBP;
  
  func_0x000180539ca4();
  *(undefined1 **)((unaff_RBP & 0x1bd6) + 0x15) = &stack0x00000008;
  if ((unaff_RBP & 0x10d6) == 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

