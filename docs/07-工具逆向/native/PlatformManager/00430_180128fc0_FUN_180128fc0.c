
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x000180128f02) overlaps instruction at (ram,0x000180128f01)
    */

void FUN_180128fc0(longlong param_1)

{
  code *pcVar1;
  int *piVar2;
  
  pcVar1 = (code *)func_0x00018013348d();
  piVar2 = (int *)(param_1 + -1);
  (*pcVar1)();
  *piVar2 = *piVar2 + 1;
  if (piVar2 != (int *)0x0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

