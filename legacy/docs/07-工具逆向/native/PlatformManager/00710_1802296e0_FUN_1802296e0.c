
/* WARNING: Control flow encountered bad instruction data */

longlong FUN_1802296e0(void)

{
  longlong lVar1;
  longlong unaff_RSI;
  byte in_ZF;
  bool bVar2;
  
  bVar2 = (in_ZF & 1) != 0;
  lVar1 = func_0x0001802fbab3();
  if (bVar2) {
    return lVar1 * unaff_RSI;
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

