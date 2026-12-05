
void FUN_180276c10(undefined8 param_1,undefined8 param_2,undefined8 param_3)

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
  undefined1 auVar21 [16];
  undefined1 auVar22 [16];
  undefined1 auVar23 [16];
  undefined1 auVar24 [16];
  undefined1 auVar25 [16];
  undefined1 auVar26 [16];
  undefined1 auVar27 [16];
  longlong lVar28;
  ulonglong uVar29;
  ulonglong uVar30;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  
  lVar28 = func_0x00018033cba0(param_1);
  auVar16._8_8_ = 0;
  auVar16._0_8_ = lVar28 * unaff_RSI;
  auVar22._8_8_ = 0;
  auVar22._0_8_ = unaff_RSI;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = SUB168(auVar16 * auVar22,8);
  auVar17._8_8_ = 0;
  auVar17._0_8_ = SUB168((auVar16 * auVar22) / auVar1,0);
  auVar23._8_8_ = 0;
  auVar23._0_8_ = unaff_RSI;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = SUB168(auVar17 * auVar23,8);
  auVar18._8_8_ = 0;
  auVar18._0_8_ = SUB168((auVar17 * auVar23) / auVar2,0);
  auVar24._8_8_ = 0;
  auVar24._0_8_ = unaff_RSI;
  auVar18 = auVar18 * auVar24;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = auVar18._8_8_;
  uVar29 = SUB168(auVar18 % auVar3,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar29;
  auVar11._8_8_ = uVar29;
  auVar11._0_8_ = SUB168(auVar18 / auVar3,0);
  uVar29 = SUB168(auVar11 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar29;
  auVar12._8_8_ = uVar29;
  auVar12._0_8_ = SUB168(auVar11 / auVar4,0);
  uVar29 = SUB168(auVar12 % auVar5,0);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar29;
  auVar13._8_8_ = uVar29;
  auVar13._0_8_ = SUB168(auVar12 / auVar5,0);
  auVar19._8_8_ = 0;
  auVar19._0_8_ = SUB168(auVar13 / auVar6,0);
  auVar25._8_8_ = 0;
  auVar25._0_8_ = unaff_RSI;
  auVar7._8_8_ = 0;
  auVar7._0_8_ = SUB168(auVar19 * auVar25,8);
  uVar29 = SUB168((auVar19 * auVar25) / auVar7,0);
  auVar20._8_8_ = 0;
  auVar20._0_8_ = uVar29;
  auVar26._8_8_ = 0;
  auVar26._0_8_ = unaff_RSI;
  auVar20 = auVar20 * auVar26;
  auVar8._8_8_ = 0;
  auVar8._0_8_ = auVar20._8_8_;
  uVar30 = SUB168(auVar20 % auVar8,0);
  auVar9._8_8_ = 0;
  auVar9._0_8_ = uVar30;
  auVar14._8_8_ = uVar30;
  auVar14._0_8_ = SUB168(auVar20 / auVar8,0);
  uVar30 = SUB168(auVar14 % auVar9,0);
  auVar10._8_8_ = 0;
  auVar10._0_8_ = uVar30;
  auVar15._8_8_ = uVar30;
  auVar15._0_8_ = SUB168(auVar14 / auVar9,0);
  auVar21._8_8_ = 0;
  auVar21._0_8_ = SUB168(auVar15 / auVar10,0);
  auVar27._8_8_ = 0;
  auVar27._0_8_ = unaff_RSI;
  do {
    uVar30 = (ulonglong)*(uint *)(unaff_RBP + 0x4c0);
    *(ulonglong *)(unaff_RBP + 0x480) = uVar30;
    *(uint *)(unaff_RBP + 0x47c) = *(uint *)(unaff_RBP + 0x4c0);
    *(ulonglong *)(unaff_RBP + 0x470) = uVar30 - 0x67;
  } while (0x66 < uVar30 && uVar30 - 0x67 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180276d95. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18027ad98 + *(int *)(&UNK_18027ad98 + *(longlong *)(unaff_RBP + 0x480) * 4)))
            (*(longlong *)(unaff_RBP + 0x480),
             &UNK_18027ad98 + *(int *)(&UNK_18027ad98 + *(longlong *)(unaff_RBP + 0x480) * 4),
             param_3,SUB168(auVar21 * auVar27,0),uVar29);
  return;
}

