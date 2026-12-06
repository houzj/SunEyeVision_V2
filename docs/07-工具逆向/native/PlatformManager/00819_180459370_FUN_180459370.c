
/* WARNING: Control flow encountered bad instruction data */

void FUN_180459370(void)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  ulonglong uVar3;
  int *piVar4;
  ulonglong unaff_RSI;
  
  uVar3 = func_0x0001804ccdb0();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = uVar3;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = unaff_RSI;
  piVar4 = SUB168(auVar1 * auVar2,8);
  out(0xff,SUB161(auVar1 * auVar2,0));
  *piVar4 = *piVar4 + 1;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

