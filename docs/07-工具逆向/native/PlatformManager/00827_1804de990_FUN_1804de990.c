
longlong FUN_1804de990(undefined8 param_1,ulonglong param_2)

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
  undefined1 auVar14 [16];
  undefined1 auVar15 [16];
  undefined1 auVar16 [16];
  undefined1 auVar17 [16];
  undefined1 auVar18 [16];
  undefined1 auVar19 [16];
  undefined1 auVar20 [16];
  undefined8 uVar21;
  ulonglong uVar22;
  ulonglong unaff_RSI;
  
  uVar21 = func_0x000180532305(param_1);
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar8._8_8_ = param_2;
  auVar8._0_8_ = uVar21;
  auVar13._8_8_ = 0;
  auVar13._0_8_ = SUB168(auVar8 / auVar1,0);
  auVar17._8_8_ = 0;
  auVar17._0_8_ = unaff_RSI;
  auVar13 = auVar13 * auVar17;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = auVar13._8_8_;
  uVar22 = SUB168(auVar13 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar22;
  auVar9._8_8_ = uVar22;
  auVar9._0_8_ = SUB168(auVar13 / auVar2,0);
  uVar22 = SUB168(auVar9 % auVar3,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar22;
  auVar10._8_8_ = uVar22;
  auVar10._0_8_ = SUB168(auVar9 / auVar3,0);
  uVar22 = SUB168(auVar10 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar22;
  auVar11._8_8_ = uVar22;
  auVar11._0_8_ = SUB168(auVar10 / auVar4,0);
  auVar14._8_8_ = 0;
  auVar14._0_8_ = SUB168(auVar11 / auVar5,0);
  auVar18._8_8_ = 0;
  auVar18._0_8_ = unaff_RSI;
  auVar15._8_8_ = 0;
  auVar15._0_8_ = SUB168(auVar14 * auVar18,0);
  auVar19._8_8_ = 0;
  auVar19._0_8_ = unaff_RSI;
  auVar16._8_8_ = 0;
  auVar16._0_8_ = SUB168(auVar15 * auVar19,0);
  auVar20._8_8_ = 0;
  auVar20._0_8_ = unaff_RSI;
  auVar16 = auVar16 * auVar20;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = auVar16._8_8_;
  uVar22 = SUB168(auVar16 % auVar6,0);
  auVar7._8_8_ = 0;
  auVar7._0_8_ = uVar22;
  auVar12._8_8_ = uVar22;
  auVar12._0_8_ = SUB168(auVar16 / auVar6,0);
  return SUB168(auVar12 / auVar7,0) * unaff_RSI * unaff_RSI;
}

