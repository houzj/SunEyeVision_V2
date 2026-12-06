
void FUN_1804ed6a0(undefined8 param_1)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  ulonglong uVar5;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  
  uVar5 = func_0x00018054157e();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = uVar5;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = unaff_RSI;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = SUB168(auVar1 * auVar3,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = unaff_RSI;
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff0;
                    /* WARNING: Could not recover jumptable at 0x0001804ed60f. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(ulonglong)*(uint *)(unaff_RBP + -0x55000023))(param_1,SUB168(auVar2 * auVar4,8));
  return;
}

