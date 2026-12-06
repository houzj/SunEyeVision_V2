
/* WARNING: Control flow encountered bad instruction data */

void FUN_1802b26e0(longlong param_1,ulonglong param_2)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined8 uVar5;
  ulonglong unaff_RSI;
  ulonglong unaff_R12;
  longlong unaff_R13;
  
  uVar5 = func_0x000180373d19();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar2._8_8_ = param_2;
  auVar2._0_8_ = uVar5;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = SUB168(auVar2 / auVar1,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = unaff_RSI;
  if ((*(ulonglong *)(unaff_R13 + 0x1d) & unaff_R12) != 0) {
    func_0x0001802b28e1(param_1 + -2,SUB168(auVar3 * auVar4,8));
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

