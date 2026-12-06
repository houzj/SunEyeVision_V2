
longlong FUN_1804549b0(undefined8 param_1)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  ulonglong uVar7;
  ulonglong unaff_RSI;
  
  uVar7 = func_0x0001804c9097(param_1);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar7;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = unaff_RSI;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = SUB168(auVar3 * auVar5,8);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = SUB168((auVar3 * auVar5) / auVar1,0);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = unaff_RSI;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = SUB168(auVar4 * auVar6,8);
  return SUB168((auVar4 * auVar6) / auVar2,0) * unaff_RSI * unaff_RSI;
}

