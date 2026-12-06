
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x00018002884e) */

void FUN_1800288b0(undefined8 param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  longlong unaff_RBP;
  
  func_0x0001800479e0();
  LOCK();
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

