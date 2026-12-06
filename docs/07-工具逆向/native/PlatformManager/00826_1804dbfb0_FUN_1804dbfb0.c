
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x0001804dbfd9) overlaps instruction at (ram,0x0001804dbfd7)
    */

void FUN_1804dbfb0(void)

{
  int *piVar1;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  longlong unaff_RBP;
  ulonglong in_R9;
  undefined1 auStackX_8 [32];
  
  func_0x00018052f16d();
  if ((in_R9 | 0x533a) == 0) {
    *(undefined1 **)(unaff_RBP + 0x15) = auStackX_8;
    piVar1 = (int *)(CONCAT71(unaff_00000019,unaff_BL) + -1);
    *piVar1 = *piVar1 + 1;
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

