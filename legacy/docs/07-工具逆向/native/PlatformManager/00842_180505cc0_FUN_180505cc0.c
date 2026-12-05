
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x000180505c8a) overlaps instruction at (ram,0x000180505c89)
    */
/* WARNING: Removing unreachable block (ram,0x000180505c8b) */

void FUN_180505cc0(longlong param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  longlong lVar1;
  
  lVar1 = func_0x00018055ebfb();
  LOCK();
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  *(longlong *)(param_1 + 0x10) = *(longlong *)(param_1 + 0x10) + lVar1;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

