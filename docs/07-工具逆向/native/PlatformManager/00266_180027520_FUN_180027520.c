
void FUN_180027520(char *param_1)

{
  longlong lVar1;
  code *pcVar2;
  char extraout_AH;
  undefined8 uVar3;
  undefined8 unaff_RBX;
  longlong *plVar4;
  longlong unaff_RBP;
  undefined8 unaff_RSI;
  longlong unaff_RDI;
  float10 in_ST0;
  undefined1 auStackX_8 [32];
  
  func_0x00018004467b();
  func_0x00018002746f();
  uVar3 = func_0x0001800276d6();
  *(short *)(unaff_RBP + 0x48) = (short)ROUND(in_ST0);
  plVar4 = (longlong *)((ulonglong)auStackX_8 & 0xffffffff);
  plVar4[-1] = uVar3;
  LOCK();
  lVar1 = *plVar4;
  *plVar4 = *plVar4 + 0x3c;
  UNLOCK();
  *plVar4 = lVar1;
  *plVar4 = unaff_RDI;
  plVar4[-1] = unaff_RBX;
  LOCK();
  lVar1 = *plVar4;
  *plVar4 = *plVar4 + 0x73;
  UNLOCK();
  *plVar4 = lVar1;
  plVar4[-1] = unaff_RSI;
  plVar4[-1] = (longlong)&UNK_18002750f;
  func_0x0001800271ac();
  *param_1 = *param_1 - extraout_AH;
  pcVar2 = (code *)swi(3);
  (*pcVar2)();
  return;
}

