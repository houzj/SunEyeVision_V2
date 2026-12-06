
/* WARNING: Instruction at (ram,0x00018019aaf3) overlaps instruction at (ram,0x00018019aaed)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x00018019aaf3) */

void FUN_18019aae0(char param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4)

{
  int *piVar1;
  undefined8 uVar2;
  undefined1 *unaff_RSI;
  longlong unaff_retaddr;
  
  func_0x0001801a0fbe();
  if ((param_4 | 0x195a) == 0) {
    LOCK();
    *(undefined8 *)(unaff_retaddr + 0x19) = param_3;
    UNLOCK();
    func_0x00018019ab5c();
    func_0x00018019abef();
    func_0x00018019acb7();
    uVar2 = func_0x00018019ab83();
    piVar1 = (int *)CONCAT71((int7)((ulonglong)uVar2 >> 8),*unaff_RSI);
    *piVar1 = *piVar1 + (int)piVar1;
    *(char *)((longlong)piVar1 + -0x77) = *(char *)((longlong)piVar1 + -0x77) + param_1 + -1;
    do {
                    /* WARNING: Do nothing block with infinite loop */
    } while( true );
  }
  return;
}

