
/* WARNING: Control flow encountered bad instruction data */

void FUN_1802bda80(void)

{
  int *piVar1;
  int unaff_EDI;
  
  func_0x00018037cece();
  piVar1 = (int *)((ulonglong)(uint)(unaff_EDI >> 1) - 0x60000038);
  *piVar1 = *piVar1 + 1;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

