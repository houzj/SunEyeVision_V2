
/* WARNING: Instruction at (ram,0x000180424de5) overlaps instruction at (ram,0x000180424de4)
    */

void FUN_180424de0(longlong param_1)

{
  longlong lVar1;
  longlong unaff_RBP;
  undefined8 unaff_R15;
  
  do {
    *(ulonglong *)register0x00000020 = ~*(ulonglong *)register0x00000020;
    *(ulonglong *)register0x00000020 = ~*(ulonglong *)register0x00000020;
    *(undefined **)((longlong)register0x00000020 + -8) = &UNK_180424ded;
    lVar1 = func_0x000180497ecb();
    *(longlong *)((longlong)register0x00000020 + -8) = lVar1;
    *(undefined8 *)((longlong)register0x00000020 + -0x10) = unaff_R15;
    *(ulonglong **)(unaff_RBP + 0x15) = (ulonglong *)((longlong)register0x00000020 + -0x10);
    *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar1;
    *(uint *)((longlong)register0x00000020 + -0x10) =
         ~(uint)*(ulonglong *)((longlong)register0x00000020 + -0x10);
    register0x00000020 = (BADSPACEBASE *)((longlong)register0x00000020 + -0x10);
  } while( true );
}

