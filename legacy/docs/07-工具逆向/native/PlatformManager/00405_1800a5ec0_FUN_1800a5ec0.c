
/* WARNING: Instruction at (ram,0x0001800a5eef) overlaps instruction at (ram,0x0001800a5eec)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x0001800a5e40) */

void FUN_1800a5ec0(undefined8 param_1,undefined8 param_2,ulonglong param_3,ulonglong param_4)

{
  ulonglong uVar1;
  code *pcVar2;
  char *pcVar3;
  ulonglong unaff_RSI;
  undefined8 unaff_R12;
  undefined8 unaff_R13;
  
  while( true ) {
    *(ulonglong *)register0x00000020 = ~*(ulonglong *)register0x00000020;
    *(ulonglong *)register0x00000020 = ~*(ulonglong *)register0x00000020;
    *(undefined **)((longlong)register0x00000020 + -8) = &UNK_1800a5ecd;
    pcVar3 = (char *)func_0x0001800be8ef(param_1);
    LOCK();
    uVar1 = *(ulonglong *)(param_4 + 0x19);
    *(ulonglong *)(param_4 + 0x19) = ~param_3;
    UNLOCK();
    param_4 = param_4 | 0x79da;
    *(char **)((longlong)register0x00000020 + -8) = pcVar3;
    if (param_4 == 0) break;
    param_3 = ~uVar1;
    *(char **)((longlong)register0x00000020 + -0x10) = pcVar3;
    *(undefined8 *)((longlong)register0x00000020 + -0x18) = unaff_R12;
    param_1 = 0x3f31;
    uVar1 = *(ulonglong *)(0x17 - (uVar1 + 0x18));
    *(undefined8 *)((longlong)register0x00000020 + -0x20) = unaff_R13;
    *pcVar3 = (*pcVar3 - (char)pcVar3) - (unaff_RSI < uVar1);
    *pcVar3 = *pcVar3 + (char)pcVar3;
    register0x00000020 = (BADSPACEBASE *)((longlong)register0x00000020 + -0x18);
  }
  pcVar2 = (code *)swi(1);
  (*pcVar2)();
  return;
}

