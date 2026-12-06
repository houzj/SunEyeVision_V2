
/* WARNING: Control flow encountered bad instruction data */

void FUN_1802a99d0(longlong param_1)

{
  longlong lVar1;
  
  lVar1 = func_0x00018036c59d();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar1;
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar1;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

