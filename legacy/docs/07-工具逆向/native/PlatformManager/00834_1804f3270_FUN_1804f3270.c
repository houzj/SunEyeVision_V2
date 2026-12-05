
/* WARNING: Control flow encountered bad instruction data */

void FUN_1804f3270(undefined8 param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  ulonglong uVar3;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 uVar4;
  
  uVar3 = func_0x0001805488d3();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = uVar3;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = unaff_RSI;
  LOCK();
  uVar4 = *(undefined8 *)(param_4 + 0x19);
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  func_0x0001804f3461(0x2af2,SUB168(auVar1 * auVar2,8));
  LOCK();
  *(undefined8 *)(param_4 + 0x19) = uVar4;
  UNLOCK();
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

