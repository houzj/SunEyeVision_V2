
undefined8 FUN_1802885c0(undefined8 param_1,ulonglong param_2)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined8 uVar6;
  ulonglong unaff_RSI;
  
  uVar6 = func_0x00018034a603();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar3._8_8_ = param_2;
  auVar3._0_8_ = uVar6;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = SUB168(auVar3 / auVar1,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = unaff_RSI;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = SUB168(auVar4 * auVar5,8);
  return SUB168((auVar4 * auVar5) / auVar2,0);
}

