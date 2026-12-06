
undefined8 FUN_1803aa4f0(undefined8 param_1)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  ulonglong uVar6;
  ulonglong unaff_RSI;
  
  uVar6 = func_0x0001803c572d(param_1);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar6;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = unaff_RSI;
  auVar4 = auVar4 * auVar5;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = auVar4._8_8_;
  uVar6 = SUB168(auVar4 % auVar1,0);
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar6;
  auVar3._8_8_ = uVar6;
  auVar3._0_8_ = SUB168(auVar4 / auVar1,0);
  return SUB168(auVar3 / auVar2,0);
}

