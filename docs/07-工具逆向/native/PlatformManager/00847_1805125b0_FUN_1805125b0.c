
undefined8 FUN_1805125b0(undefined8 param_1,ulonglong param_2)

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
  undefined8 uVar13;
  ulonglong uVar14;
  
  uVar13 = func_0x00018056cbdd();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar7._8_8_ = param_2;
  auVar7._0_8_ = uVar13;
  uVar14 = SUB168(auVar7 % auVar1,0);
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar14;
  auVar8._8_8_ = uVar14;
  auVar8._0_8_ = SUB168(auVar7 / auVar1,0);
  uVar14 = SUB168(auVar8 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar14;
  auVar9._8_8_ = uVar14;
  auVar9._0_8_ = SUB168(auVar8 / auVar2,0);
  uVar14 = SUB168(auVar9 % auVar3,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar14;
  auVar10._8_8_ = uVar14;
  auVar10._0_8_ = SUB168(auVar9 / auVar3,0);
  uVar14 = SUB168(auVar10 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar14;
  auVar11._8_8_ = uVar14;
  auVar11._0_8_ = SUB168(auVar10 / auVar4,0);
  uVar14 = SUB168(auVar11 % auVar5,0);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar14;
  auVar12._8_8_ = uVar14;
  auVar12._0_8_ = SUB168(auVar11 / auVar5,0);
  return SUB168(auVar12 / auVar6,0);
}

