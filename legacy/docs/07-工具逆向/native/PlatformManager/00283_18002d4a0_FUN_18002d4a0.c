
undefined8 FUN_18002d4a0(undefined8 param_1,ulonglong param_2)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  undefined8 uVar11;
  ulonglong unaff_RSI;
  
  uVar11 = func_0x000180052194();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar4._8_8_ = param_2;
  auVar4._0_8_ = uVar11;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = SUB168(auVar4 / auVar1,0);
  auVar8._8_8_ = 0;
  auVar8._0_8_ = unaff_RSI;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = SUB168(auVar5 * auVar8,0);
  auVar9._8_8_ = 0;
  auVar9._0_8_ = unaff_RSI;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = SUB168(auVar6 * auVar9,8);
  auVar7._8_8_ = 0;
  auVar7._0_8_ = SUB168((auVar6 * auVar9) / auVar2,0);
  auVar10._8_8_ = 0;
  auVar10._0_8_ = unaff_RSI;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = SUB168(auVar7 * auVar10,8);
  return SUB168((auVar7 * auVar10) / auVar3,0);
}

