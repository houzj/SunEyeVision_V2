
undefined8 FUN_18002fb10(undefined8 param_1,ulonglong param_2)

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
  undefined1 auVar11 [16];
  undefined1 auVar12 [16];
  undefined1 auVar13 [16];
  undefined8 uVar14;
  ulonglong uVar15;
  ulonglong unaff_RSI;
  
  uVar14 = func_0x0001800594a6();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar7._8_8_ = param_2;
  auVar7._0_8_ = uVar14;
  uVar15 = SUB168(auVar7 % auVar1,0);
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar15;
  auVar8._8_8_ = uVar15;
  auVar8._0_8_ = SUB168(auVar7 / auVar1,0);
  uVar15 = SUB168(auVar8 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar15;
  auVar9._8_8_ = uVar15;
  auVar9._0_8_ = SUB168(auVar8 / auVar2,0);
  auVar12._8_8_ = 0;
  auVar12._0_8_ = SUB168(auVar9 / auVar3,0) * unaff_RSI;
  auVar13._8_8_ = 0;
  auVar13._0_8_ = unaff_RSI;
  auVar12 = auVar12 * auVar13;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = auVar12._8_8_;
  uVar15 = SUB168(auVar12 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar15;
  auVar10._8_8_ = uVar15;
  auVar10._0_8_ = SUB168(auVar12 / auVar4,0);
  uVar15 = SUB168(auVar10 % auVar5,0);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar15;
  auVar11._8_8_ = uVar15;
  auVar11._0_8_ = SUB168(auVar10 / auVar5,0);
  return SUB168(auVar11 / auVar6,0);
}

