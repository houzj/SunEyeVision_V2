
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x0001804cdb61) overlaps instruction at (ram,0x0001804cdb5e)
    */
/* WARNING: Removing unreachable block (ram,0x0001804cdb8c) */
/* WARNING: Removing unreachable block (ram,0x00001a5a) */
/* WARNING: Removing unreachable block (ram,0x0001804cddc8) */
/* WARNING: Removing unreachable block (ram,0x0001804cdb61) */

void FUN_1804cdb40(void)

{
  longlong unaff_RBP;
  
  func_0x00018051cc51();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
                    /* WARNING: Bad instruction - Truncating control flow here */
}

