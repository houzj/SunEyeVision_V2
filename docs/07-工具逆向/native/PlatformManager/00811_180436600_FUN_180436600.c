
void FUN_180436600(void)

{
  longlong lVar1;
  undefined1 *puVar2;
  longlong *plVar3;
  longlong unaff_RBP;
  longlong unaff_RSI;
  undefined1 auStackX_8 [32];
  
  func_0x0001804a9cc6();
  puVar2 = auStackX_8;
  *(undefined1 **)(unaff_RBP + 0x15) = auStackX_8;
  do {
    *(undefined **)(puVar2 + -8) = &UNK_180436629;
    lVar1 = func_0x0001804365c9();
    plVar3 = (longlong *)(puVar2 + -8);
    puVar2 = puVar2 + -8;
    *plVar3 = lVar1 * unaff_RSI;
  } while( true );
}

