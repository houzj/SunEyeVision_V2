
int FUN_180153a80(void)

{
  int iVar1;
  ulonglong unaff_RBP;
  int *unaff_RSI;
  int unaff_R12D;
  longlong unaff_R13;
  longlong in_stack_00000040;
  longlong in_stack_00000090;
  
  func_0x000180171327();
  func_0x000180746604();
  unaff_RSI[1] = 0;
  *unaff_RSI = *(int *)(unaff_R13 + 0x58) + 0x5c + *(int *)(unaff_R13 + 0x50);
  iVar1 = FUN_180153588();
  if (iVar1 == 0) {
    iVar1 = FUN_1801471a0();
    if (iVar1 != 0) {
      if (iVar1 != 9) {
        iVar1 = 0x2000002;
      }
      if (iVar1 != 0) goto code_r0x000180153a49;
    }
    if (*(int *)(in_stack_00000040 + 0x60) == 0) {
      if ((unaff_R12D == 1) && ((unaff_RBP & 0x6f96) != 0)) {
        iVar1 = FUN_1801534c8(unaff_RBP & 0x6f96,
                              (longlong)*(int *)(in_stack_00000040 + 0x5c) + in_stack_00000040 + 8);
        if (iVar1 != 0) goto code_r0x000180153a49;
      }
      func_0x000180746604(in_stack_00000090,in_stack_00000040 + 8,0x5c);
      if (iVar1 == 0) {
        iVar1 = *(int *)(in_stack_00000090 + 8);
      }
    }
    else {
      iVar1 = 7;
    }
  }
code_r0x000180153a49:
  func_0x00018074608e(unaff_RSI);
  func_0x00018074608e(in_stack_00000040);
  return iVar1;
}

